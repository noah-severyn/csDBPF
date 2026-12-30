using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using csDBPF;

namespace csDBPF_Test {
    [TestClass]
    public class TextFormattingTests {
        private static string Ascii(byte[] data) {
            return Encoding.ASCII.GetString(data);
        }

        [TestMethod]
        public void ReadIntoFloat_Text_UsesInvariantCulture() {
            CultureInfo previous = Thread.CurrentThread.CurrentCulture;
            try {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");
                byte[] data = Encoding.ASCII.GetBytes("15.997");
                Assert.AreEqual(15.997f, ByteArrayHelper.ReadIntoFloat(data, 0, data.Length, DBPF.Encoding.Text));
            } finally {
                Thread.CurrentThread.CurrentCulture = previous;
            }
        }

        [TestMethod]
        public void PropertyFloat_TextToBytes_UsesInvariantCultureAndSingleBraces() {
            CultureInfo previous = Thread.CurrentThread.CurrentCulture;
            try {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");
                DBPFPropertyFloat prop = new DBPFPropertyFloat(new float[] { 15.997f }, DBPF.Encoding.Text) { ID = 0x27812810 };
                string text = Ascii(prop.ToBytes());
                Assert.AreEqual("0x27812810:{\"Occupant Size\"}=Float32:1:{15.997}\r\n", text);
            } finally {
                Thread.CurrentThread.CurrentCulture = previous;
            }
        }

        [TestMethod]
        public void PropertyLong_TextToBytes_HasSingleHexPrefixAndBrace() {
            DBPFPropertyLong prop = new DBPFPropertyLong(DBPFProperty.PropertyDataType.UINT32, new uint[] { 2 }, DBPF.Encoding.Text) { ID = 0x10 };
            Assert.AreEqual("0x00000010:{\"Exemplar Type\"}=UINT32:0:{0x00000002}\r\n", Ascii(prop.ToBytes()));
        }

        [TestMethod]
        public void PropertyString_TextToBytes_WritesText() {
            DBPFPropertyString prop = new DBPFPropertyString("hello", DBPF.Encoding.Text) { ID = 0x20 };
            Assert.AreEqual("0x00000020:{\"Exemplar Name\"}=String:1:{\"hello\"}\r\n", Ascii(prop.ToBytes()));
        }

        [TestMethod]
        public void Exemplar_TextEncode_WritesPropertyText() {
            byte[] fixture = DBPFUnitTests.TestArrays.notcompressedentry_t;
            DBPFEntryEXMP entry = new DBPFEntryEXMP(DBPFTGI.EXEMPLAR, 0, 0, 0, fixture);
            entry.Decode();
            typeof(DBPFEntryEXMP).GetField("_isDecoded", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(entry, true);
            entry.Encode();
            byte[] data = entry.ByteData;
            if (data[0] != (byte)'E') {
                data = QFS.Decompress(data);
            }
            string text = Ascii(data);
            Assert.IsFalse(text.Contains("System.Byte[]"));
            Assert.IsFalse(text.Contains("System.Char[]"));
            Assert.IsFalse(text.Contains("0x0x"));
            Assert.IsFalse(text.Contains("}}"));
            StringAssert.Contains(text, "ParentCohort=Key:{0x");
            StringAssert.Contains(text, "PropCount=0x00000018");
            StringAssert.Contains(text, "0x00000010:{\"Exemplar Type\"}=UINT32:0:{0x00000002}");
            StringAssert.Contains(text, "=String:1:{\"B62-CS$_Albertsons_60s_Grocery v 1.1\"}");
        }
    }
}
