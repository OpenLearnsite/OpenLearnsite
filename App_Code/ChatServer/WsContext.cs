using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace LearnSite.ChatServer
{
    /// <summary>
    /// WebSocket 连接上下文：握手、收发帧
    /// </summary>
    public class WsContext
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private byte[] _recvBuf = new byte[8192];

        public string ClientId { get; private set; }
        public bool Connected { get; private set; }

        public WsContext(TcpClient client)
        {
            _client = client;
            _stream = client.GetStream();
            ClientId = Guid.NewGuid().ToString("N").Substring(0, 8);
        }

        public void Close()
        {
            Connected = false;
            try { _stream.Close(); } catch { }
            try { _client.Close(); } catch { }
        }

        /// <summary>
        /// 处理 WebSocket 升级握手
        /// </summary>
        public bool Handshake()
        {
            var request = ReadHttpRequest();
            if (request == null) return false;

            string key = "";
            foreach (var h in request.Headers)
            {
                if (h.Key.Equals("Sec-WebSocket-Key", StringComparison.OrdinalIgnoreCase))
                {
                    key = h.Value.Trim();
                    break;
                }
            }
            if (string.IsNullOrEmpty(key)) return false;

            var acceptKey = ComputeAcceptKey(key);
            var response = "HTTP/1.1 101 Switching Protocols\r\n" +
                           "Upgrade: websocket\r\n" +
                           "Connection: Upgrade\r\n" +
                           "Sec-WebSocket-Accept: " + acceptKey + "\r\n\r\n";
            var respBytes = Encoding.UTF8.GetBytes(response);
            _stream.Write(respBytes, 0, respBytes.Length);
            _stream.Flush();
            Connected = true;
            return true;
        }

        /// <summary>
        /// 读取一个 WebSocket 帧，返回 payload 字符串（文本帧）或 null（关闭/错误）
        /// </summary>
        public string ReadFrame()
        {
            try
            {
                while (true)
                {
                    // 读取帧头（至少 2 字节）
                    if (!ReadExact(2)) return null;
                    byte b0 = _recvBuf[0];
                    byte b1 = _recvBuf[1];

                    bool fin = (b0 & 0x80) != 0;
                    int opcode = b0 & 0x0F;
                    bool masked = (b1 & 0x80) != 0;
                    int payloadLen = b1 & 0x7F;

                    // 扩展长度
                    if (payloadLen == 126)
                    {
                        if (!ReadExact(2)) return null;
                        payloadLen = (_recvBuf[0] << 8) | _recvBuf[1];
                    }
                    else if (payloadLen == 127)
                    {
                        if (!ReadExact(8)) return null;
                        payloadLen = (int)(((long)_recvBuf[0] << 56) | ((long)_recvBuf[1] << 48) |
                                          ((long)_recvBuf[2] << 40) | ((long)_recvBuf[3] << 32) |
                                          ((long)_recvBuf[4] << 24) | ((long)_recvBuf[5] << 16) |
                                          ((long)_recvBuf[6] << 8) | (long)_recvBuf[7]);
                    }

                    // 读取 mask key
                    byte[] maskKey = null;
                    if (masked)
                    {
                        if (!ReadExact(4)) return null;
                        maskKey = new byte[4];
                        Buffer.BlockCopy(_recvBuf, 0, maskKey, 0, 4);
                    }

                    // 读取 payload
                    var payload = new byte[payloadLen];
                    if (payloadLen > 0)
                    {
                        int offset = 0;
                        while (offset < payloadLen)
                        {
                            int toRead = Math.Min(payloadLen - offset, _recvBuf.Length);
                            int read = _stream.Read(_recvBuf, 0, toRead);
                            if (read <= 0) return null;
                            Buffer.BlockCopy(_recvBuf, 0, payload, offset, read);
                            offset += read;
                        }
                    }

                    // Unmask
                    if (masked && maskKey != null)
                    {
                        for (int i = 0; i < payload.Length; i++)
                            payload[i] = (byte)(payload[i] ^ maskKey[i % 4]);
                    }

                    if (opcode == 8) // Close
                    {
                        SendClose();
                        return null;
                    }

                    if (opcode == 9) // Ping
                    {
                        SendFrame(0xA, payload); // Pong
                        continue;
                    }

                    if (opcode == 0xA) // Pong
                        continue;

                    if (opcode == 1 || opcode == 0) // Text or continuation
                    {
                        if (fin)
                            return Encoding.UTF8.GetString(payload);
                        // For simplicity, accumulate continuation frames (rare in practice)
                        var sb = new StringBuilder(Encoding.UTF8.GetString(payload));
                        while (!fin)
                        {
                            var cont = ReadFrameRaw();
                            if (cont == null) return null;
                            if (cont.Opcode == 0)
                            {
                                sb.Append(Encoding.UTF8.GetString(cont.Payload));
                                fin = cont.Fin;
                            }
                            else if (cont.Opcode == 8)
                            {
                                SendClose();
                                return null;
                            }
                        }
                        return sb.ToString();
                    }

                    // Unknown opcode — ignore
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 发送文本帧
        /// </summary>
        public void SendText(string message)
        {
            var payload = Encoding.UTF8.GetBytes(message);
            SendFrame(0x1, payload);
        }

        /// <summary>
        /// 发送 Ping
        /// </summary>
        public void SendPing()
        {
            SendFrame(0x9, new byte[0]);
        }

        private void SendClose()
        {
            try { SendFrame(0x8, new byte[0]); } catch { }
            Connected = false;
        }

        private void SendFrame(int opcode, byte[] payload)
        {
            try
            {
                var frame = new List<byte>();
                frame.Add((byte)(0x80 | opcode)); // FIN + opcode

                if (payload.Length < 126)
                {
                    frame.Add((byte)payload.Length);
                }
                else if (payload.Length < 65536)
                {
                    frame.Add(126);
                    frame.Add((byte)((payload.Length >> 8) & 0xFF));
                    frame.Add((byte)(payload.Length & 0xFF));
                }
                else
                {
                    frame.Add(127);
                    var len = (long)payload.Length;
                    for (int i = 7; i >= 0; i--)
                        frame.Add((byte)((len >> (i * 8)) & 0xFF));
                }

                frame.AddRange(payload);
                var data = frame.ToArray();
                _stream.Write(data, 0, data.Length);
            }
            catch { }
        }

        private class RawFrame
        {
            public bool Fin;
            public int Opcode;
            public byte[] Payload;
        }

        private RawFrame ReadFrameRaw()
        {
            try
            {
                if (!ReadExact(2)) return null;
                byte b0 = _recvBuf[0], b1 = _recvBuf[1];
                bool fin = (b0 & 0x80) != 0;
                int opcode = b0 & 0x0F;
                bool masked = (b1 & 0x80) != 0;
                int len = b1 & 0x7F;

                if (len == 126) { if (!ReadExact(2)) return null; len = (_recvBuf[0] << 8) | _recvBuf[1]; }
                else if (len == 127) { if (!ReadExact(8)) return null; len = (int)(((long)_recvBuf[0] << 56) | ((long)_recvBuf[1] << 48) | ((long)_recvBuf[2] << 40) | ((long)_recvBuf[3] << 32) | ((long)_recvBuf[4] << 24) | ((long)_recvBuf[5] << 16) | ((long)_recvBuf[6] << 8) | (long)_recvBuf[7]); }

                byte[] mask = null;
                if (masked) { if (!ReadExact(4)) return null; mask = new byte[4]; Buffer.BlockCopy(_recvBuf, 0, mask, 0, 4); }

                var payload = new byte[len];
                int offset = 0;
                while (offset < len)
                {
                    int r = _stream.Read(_recvBuf, 0, Math.Min(len - offset, _recvBuf.Length));
                    if (r <= 0) return null;
                    Buffer.BlockCopy(_recvBuf, 0, payload, offset, r);
                    offset += r;
                }
                if (masked && mask != null)
                    for (int i = 0; i < payload.Length; i++)
                        payload[i] = (byte)(payload[i] ^ mask[i % 4]);

                return new RawFrame { Fin = fin, Opcode = opcode, Payload = payload };
            }
            catch { return null; }
        }

        private bool ReadExact(int count)
        {
            int offset = 0;
            while (offset < count)
            {
                try
                {
                    int read = _stream.Read(_recvBuf, offset, count - offset);
                    if (read <= 0) return false;
                    offset += read;
                }
                catch { return false; }
            }
            return true;
        }

        /// <summary>
        /// 简单的 HTTP 请求解析
        /// </summary>
        private HttpRequest ReadHttpRequest()
        {
            try
            {
                var sb = new StringBuilder();
                int totalRead = 0;
                while (totalRead < 8192)
                {
                    int read = _stream.Read(_recvBuf, 0, 1);
                    if (read <= 0) return null;
                    sb.Append((char)_recvBuf[0]);
                    totalRead++;
                    if (sb.Length >= 4 && sb[sb.Length - 4] == '\r' && sb[sb.Length - 3] == '\n' &&
                        sb[sb.Length - 2] == '\r' && sb[sb.Length - 1] == '\n')
                        break;
                }
                return ParseHttpRequest(sb.ToString());
            }
            catch { return null; }
        }

        private HttpRequest ParseHttpRequest(string raw)
        {
            var req = new HttpRequest { Headers = new Dictionary<string, string>() };
            var lines = raw.Split(new[] { "\r\n" }, StringSplitOptions.None);
            if (lines.Length < 1) return req;

            var firstLine = Regex.Split(lines[0], @"\s+");
            if (firstLine.Length >= 2) req.Path = firstLine[1];

            for (int i = 1; i < lines.Length; i++)
            {
                var colonIdx = lines[i].IndexOf(':');
                if (colonIdx > 0)
                {
                    var key = lines[i].Substring(0, colonIdx).Trim();
                    var val = lines[i].Substring(colonIdx + 1).Trim();
                    req.Headers[key] = val;
                }
            }
            return req;
        }

        private static string ComputeAcceptKey(string key)
        {
            var guid = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";
            using (var sha1 = SHA1.Create())
            {
                var hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(key + guid));
                return Convert.ToBase64String(hash);
            }
        }

        class HttpRequest
        {
            public string Path;
            public Dictionary<string, string> Headers;
        }
    }
}
