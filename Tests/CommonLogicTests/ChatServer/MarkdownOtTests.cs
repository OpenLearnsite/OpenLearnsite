using System;
using System.Collections.Generic;
using LearnSite.ChatServer;
using Newtonsoft.Json.Linq;
using Xunit;

namespace CommonLogicTests.ChatServer
{
    public class MarkdownOtTests
    {
        private static List<MdOpPart> Parse(string json)
        {
            string error;
            List<MdOpPart> op = MarkdownOt.Parse(JArray.Parse(json), out error);
            Assert.NotNull(op);
            Assert.Equal("", error);
            return op;
        }

        private static string Apply(string doc, string json)
        {
            return MarkdownOt.Apply(doc, Parse(json));
        }

        [Fact]
        public void Apply_InsertDeleteRetain_Works()
        {
            string doc = "abcdef";
            List<MdOpPart> op = MarkdownOt.Diff(doc, "abXef");
            Assert.Equal("abXef", MarkdownOt.Apply(doc, op));
            // [2, -1, "X", 3] => 保留 ab，删除 c，插入 X，保留 def
            Assert.Equal("abXdef", Apply(doc, "[2,-1,\"X\",3]"));
        }

        [Fact]
        public void Diff_RoundTrips_RandomPairs()
        {
            var rnd = new Random(20261220);
            const string alphabet = "ab \n中";
            for (int t = 0; t < 300; t++)
            {
                string a = RandomText(rnd, alphabet, rnd.Next(0, 12));
                string b = RandomText(rnd, alphabet, rnd.Next(0, 12));
                List<MdOpPart> op = MarkdownOt.Diff(a, b);
                Assert.Equal(b, MarkdownOt.Apply(a, op));
            }
        }

        [Fact]
        public void Transform_ConcurrentInsertAtSamePosition_Converges()
        {
            const string doc = "abc";
            var a = MarkdownOt.Diff(doc, "aXbc");
            var b = MarkdownOt.Diff(doc, "aYbc");
            List<List<MdOpPart>> pair = MarkdownOt.Transform(a, b);
            string afterBThenA = MarkdownOt.Apply(MarkdownOt.Apply(doc, b), pair[0]);
            string afterAThenB = MarkdownOt.Apply(MarkdownOt.Apply(doc, a), pair[1]);
            Assert.Equal(afterBThenA, afterAThenB);
            Assert.Equal("aXYbc", afterBThenA);
        }

        [Fact]
        public void Transform_ConcurrentDeleteAndInsert_Converges()
        {
            const string doc = "abcdef";
            var a = MarkdownOt.Diff(doc, "aef");      // 删除 bcd
            var b = MarkdownOt.Diff(doc, "abXcdef");  // 在 bc 之间插入 X
            List<List<MdOpPart>> pair = MarkdownOt.Transform(a, b);
            string r1 = MarkdownOt.Apply(MarkdownOt.Apply(doc, b), pair[0]);
            string r2 = MarkdownOt.Apply(MarkdownOt.Apply(doc, a), pair[1]);
            Assert.Equal(r1, r2);
        }

        [Fact]
        public void Transform_RandomOperations_Converges()
        {
            var rnd = new Random(1216);
            const string alphabet = "abc 中";
            for (int t = 0; t < 500; t++)
            {
                string doc = RandomText(rnd, alphabet, rnd.Next(1, 10));
                string nextA = Mutate(rnd, doc, alphabet);
                string nextB = Mutate(rnd, doc, alphabet);
                var a = MarkdownOt.Diff(doc, nextA);
                var b = MarkdownOt.Diff(doc, nextB);
                List<List<MdOpPart>> pair = MarkdownOt.Transform(a, b);
                string r1 = MarkdownOt.Apply(MarkdownOt.Apply(doc, b), pair[0]);
                string r2 = MarkdownOt.Apply(MarkdownOt.Apply(doc, a), pair[1]);
                Assert.Equal(r1, r2);
            }
        }

        [Fact]
        public void Normalize_AppendsTrailingRetain_AndRejectsOverrun()
        {
            string error;
            List<MdOpPart> op = MarkdownOt.Normalize(new List<MdOpPart> { MdOpPart.Retain(2) }, 5, out error);
            Assert.NotNull(op);
            Assert.Equal("", error);
            Assert.Equal("abcde", MarkdownOt.Apply("abcde", op));
            Assert.Equal(1, op.Count);
            Assert.Equal(5, op[0].Count);

            List<MdOpPart> bad = MarkdownOt.Normalize(new List<MdOpPart> { MdOpPart.Delete(6) }, 5, out error);
            Assert.Null(bad);
            Assert.NotEqual("", error);
        }

        [Fact]
        public void Parse_RejectsInvalidToken()
        {
            string error;
            JArray arr = new JArray();
            arr.Add(new JObject());
            List<MdOpPart> op = MarkdownOt.Parse(arr, out error);
            Assert.Null(op);
            Assert.NotEqual("", error);
        }

        private static string RandomText(Random rnd, string alphabet, int len)
        {
            var chars = new char[len];
            for (int i = 0; i < len; i++) chars[i] = alphabet[rnd.Next(alphabet.Length)];
            return new string(chars);
        }

        private static string Mutate(Random rnd, string doc, string alphabet)
        {
            int pos = rnd.Next(0, doc.Length + 1);
            int mode = rnd.Next(0, 3);
            if (mode == 0)
            {
                return doc.Insert(pos, alphabet[rnd.Next(alphabet.Length)].ToString());
            }
            if (mode == 1 && doc.Length > 0)
            {
                int delPos = Math.Min(pos, doc.Length - 1);
                int len = Math.Min(rnd.Next(1, 3), doc.Length - delPos);
                return doc.Remove(delPos, len);
            }
            int insertPos = Math.Min(pos, doc.Length);
            int cutPos = Math.Min(pos, doc.Length);
            int cutLen = Math.Min(rnd.Next(0, 3), doc.Length - cutPos);
            string removed = doc.Remove(cutPos, cutLen);
            return removed.Insert(Math.Min(insertPos, removed.Length), alphabet[rnd.Next(alphabet.Length)].ToString());
        }
    }
}
