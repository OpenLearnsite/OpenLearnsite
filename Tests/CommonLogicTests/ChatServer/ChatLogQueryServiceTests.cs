using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LearnSite.ChatServer;

namespace CommonLogicTests.ChatServer;

public class ChatLogQueryServiceTests : IDisposable
{
    private readonly string _tempDir;

    public ChatLogQueryServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "ChatLogQueryServiceTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    [Fact]
    public void QueryByDate_ParsesStandardChatLogLine()
    {
        WriteLog("2026-05-24",
            "[08:30:15] [小组:一组] 张三(202401): 大家好");

        var service = new ChatLogQueryService(_tempDir);

        var result = service.Query(new DateTime(2026, 5, 24), null, null, 20).ToList();

        var entry = Assert.Single(result);
        Assert.Equal("08:30:15", entry.Time);
        Assert.Equal("一组", entry.Group);
        Assert.Equal("张三", entry.Sname);
        Assert.Equal("202401", entry.Snum);
        Assert.Equal("大家好", entry.Message);
    }

    [Fact]
    public void QueryByDate_IgnoresSensitiveWordMetadataWhenReadingMessage()
    {
        WriteLog("2026-05-24",
            "[09:10:00] [小组:二组] 李四(202402): 过滤后内容 [敏感词命中: 坏词] [原文: 原始内容]");

        var service = new ChatLogQueryService(_tempDir);

        var result = service.Query(new DateTime(2026, 5, 24), null, null, 20).ToList();

        var entry = Assert.Single(result);
        Assert.Equal("过滤后内容", entry.Message);
    }

    [Fact]
    public void QueryByDate_FiltersByKeywordAndGroupAndSkipsBrokenLines()
    {
        WriteLog("2026-05-24",
            "损坏日志行",
            "[09:00:00] [小组:一组] 王五(202403): 图形很有趣",
            "[09:02:00] [小组:二组] 赵六(202404): 今天讨论分数",
            "[09:05:00] [小组:二组] 小王(202405): 分数卡片准备好了");

        var service = new ChatLogQueryService(_tempDir);

        var result = service.Query(new DateTime(2026, 5, 24), "王", "二组", 20).ToList();

        var entry = Assert.Single(result);
        Assert.Equal("二组", entry.Group);
        Assert.Equal("小王", entry.Sname);
        Assert.Equal("分数卡片准备好了", entry.Message);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, true);
        }
    }

    private void WriteLog(string date, params string[] lines)
    {
        string path = Path.Combine(_tempDir, "chat-" + date + ".log");
        File.WriteAllLines(path, lines, Encoding.UTF8);
    }
}
