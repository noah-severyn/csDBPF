using System.Collections.Generic;
using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static csDBPF_Test.DBPFUnitTests;

namespace csDBPF_Test.Entries;

/// <summary>
/// Test the <see cref="DBPFEntryEXMP"/> class and its methods.
/// </summary>
[TestClass]
public class ExmpEntryTests : IEntryTests {
    [TestMethod]
    public void Test_EncodingKind() {
        DBPFFile dbpf = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\RJ - Block Road Barriers 1.0.dat");
        List<DBPFEntry> entries = dbpf.ListOfEntries;

        Assert.AreEqual(DBPF.Encoding.Binary, ((DBPFEntryEXMP) entries[0]).Encoding); //Compressed binary-encoding
        Assert.AreEqual(DBPF.Encoding.Binary, ((DBPFEntryEXMP) entries[1]).Encoding); //Uncompressed binary-encoding

        DBPFFile dbpf2 = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\R$$6_1x2_Beacon Apartments L _7097cb41.SC4Lot");
        entries = dbpf2.ListOfEntries;
        Assert.AreEqual(DBPF.Encoding.Text, ((DBPFEntryEXMP) entries[0]).Encoding); //Uncompressed text-encoding
    }

    [Ignore]
    [TestMethod]
    public void Test_Decode() {

    }

    [TestMethod]
    public void Test_DecodeNoProperties() {
        DBPFEntryEXMP entry = new DBPFEntryEXMP(DBPFTGI.EXEMPLAR, 0, 0, 0, TestArrays.entrynullproperty);
        entry.Decode();
        Assert.IsEmpty(entry.ListOfProperties);

        entry = new DBPFEntryEXMP(DBPFTGI.EXEMPLAR, 0, 0, 0, TestArrays.entrynullproperty_extradata);
        Assert.IsEmpty(entry.ListOfProperties);

        //Use an IRL example
        DBPFFile jimspack = new DBPFFile("C:\\Users\\Administrator\\OneDrive\\SC4 Deps\\new\\Jim CarProp Pack 1.2\\Jim CarProp Pack 1.2.dat");
        entry = (DBPFEntryEXMP) jimspack.GetEntry(0);
        entry.Decode();
        Assert.IsEmpty(entry.ListOfProperties);
        entry = (DBPFEntryEXMP) jimspack.GetEntry(178);
        entry.Decode();
        Assert.IsEmpty(entry.ListOfProperties);
    }

    [TestMethod]
    public void Test_Encode() {
        //Binary Encoding
        DBPFFile dbpf = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\z_DataView - Parks Aura.dat");
        DBPFEntry entry = dbpf.GetEntry(0);
        entry.Decode();
        entry.Encode();
        Assert.AreEqual((uint) 446, entry.UncompressedSize);
        Assert.AreSequenceEqual(TestArrays.decompressedentry_b, entry.ByteData);

        //Text Encoding
        dbpf = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\b62-albertsons_60s v 1.1-0x6534284a-0xd3a3e650-0xd4ebfbfa.SC4Desc");
        entry = dbpf.GetEntry(0);
        entry.Decode();
        entry.Encode();
        string expected = "EQZT1###..ParentCohort=Key:{0x00000000,0x00000000,0x00000000}..PropCount=0x00000018..0x00000010:{\"Exemplar Type\"}=Uint32:0:{0x00000002}..0x00000020:{\"Exemplar Name\"}=String:1:{\"B62-CS$_Albertsons_60s_Grocery v 1.1\"}..0x099afacd:{\"Bulldoze Cost\"}=Sint64:0:{0x00000000000000a9}..0x27812810:{\"Occupant Size\"}=Float32:3:{81.58979797,13.94729996,39.44250107}..0x27812811:{\"Unknown\"}=Float32:1:{0.5}..0x27812821:{\"ResourceKeyType1\"}=Uint32:3:{0x5ad0e817,0xb2d6debe,0x00030000}..0x27812832:{\"Wealth\"}=Uint8:0:{0x01}..0x27812833:{\"Purpose\"}=Uint8:0:{0x02}..0x27812834:{\"Capacity Satisfied\"}=Uint32:2:{0x00003110,0x000002ef}..0x27812851:{\"Pollution at centre\"}=Sint32:4:{0x00000007,0x00000003,0x00000016,0x00000000}..0x27812854:{\"Power Consumed\"}=Uint32:0:{0x00000010}..0x29244db5:{\"Flammability\"}=Uint8:0:{0x2d}..0x2a499f85:{\"Query exemplar GUID\"}=Uint32:0:{0xca56783a}..0x2c8f8746:{\"Exemplar Category\"}=Uint32:0:{0x8c8fbbcc}..0x499afa38:{\"Construction Time\"}=Uint8:0:{0x10}..0x49beda31:{\"MaxFireStage\"}=Uint8:0:{0x04}..0x68ee9764:{\"Pollution Radius\"}=Float32:4:{5,5,0,0}..0x8a1c3e72:{\"Worth\"}=Sint64:0:{0x00000000000000a9}..0x8cb3511f:{\"Occupant Types\"}=Uint32:1:{0x00003110}..0xaa1dd396:{\"OccupantGroups\"}=Uint32:4:{0x00001001,0x00002000,0x00002001,0x00013110}..0xaa1dd397:{\"SFX:Query Sound\"}=Uint32:0:{0x2a8916ab}..0xaa83558f:{\"Crane Hints\"}=Uint8:0:{0x00}..0xc8ed2d84:{\"Water Consumed\"}=Uint32:0:{0x00000098}..0xe91a0b5f:{\"Building value\"}=Sint64:0:{0x0000000000001678}..r";
        string actual = ByteArrayHelper.ToAString(entry.ByteData);
        Assert.AreEqual(expected[..85], actual[..85]); //Entry header
        Assert.AreEqual(expected[85..137], actual[85..137]); //Property 1: Exemplar Type
        Assert.AreEqual(expected[137..217], actual[137..217]); //Property 2: Exemplar Name
        Assert.AreEqual(expected[217..277], actual[217..277]); //Property 3: Bulldoze Cost
        Assert.AreEqual(expected[277..355], actual[277..355]); //Property 4: Occupant Size
        Assert.AreEqual(expected[355..395], actual[355..395]); //Property 5: Unknown
        Assert.AreEqual(expected[395..472], actual[395..472]); //Property 6: ResourceKeyType1
        Assert.AreEqual(expected[472..510], actual[472..510]); //Property 7: Wealth
        Assert.AreEqual(expected[510..549], actual[510..549]); //Property 8: Purpose
        Assert.AreEqual(expected[549..617], actual[549..617]); //Property 9: Capacity Satisfied
        Assert.AreEqual(expected[617..708], actual[617..708]); //Property 10: Pollution at center
        Assert.AreEqual(expected[708..761], actual[708..761]); //Property 11: Power Consumed
        Assert.AreEqual(expected[761..805], actual[761..805]); //Property 12: Flammability
        Assert.AreEqual(expected[805..863], actual[805..863]); //Property 13: Query exemplar GUID
        Assert.AreEqual(expected[863..919], actual[863..919]); //Property 14: Exemplar Category
        Assert.AreEqual(expected[919..968], actual[919..968]); //Property 15: Construction Time
        Assert.AreEqual(expected[968..1012], actual[968..1012]); //Property 16: MaxFireStage
        Assert.AreEqual(expected[1012..1065], actual[1012..1065]); //Property 17: Pollution Radius
        Assert.AreEqual(expected[1065..1117], actual[1065..1117]); //Property 18: Worth
        Assert.AreEqual(expected[1117..1170], actual[1117..1170]); //Property 19: Occupant Types
        Assert.AreEqual(expected[1170..1256], actual[1170..1256]); //Property 20: OccupantGroups
        Assert.AreEqual(expected[1256..1310], actual[1256..1310]); //Property 21: SFX:Query Sound
        Assert.AreEqual(expected[1310..1353], actual[1310..1353]); //Property 22: Crane Hints
        Assert.AreEqual(expected[1353..1406], actual[1353..1406]); //Property 23: Water Consumed
        Assert.AreEqual(expected[1406..1467], actual[1406..1467]); //Property 24: Building Value

        Assert.AreEqual((uint) 0x5BB, entry.CompressedSize);
        //Assert.IsFalse(entry.ShouldBeCompressed);
    }
}
