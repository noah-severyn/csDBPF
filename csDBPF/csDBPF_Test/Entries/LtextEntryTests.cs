using System.IO;
using System.Linq;
using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static csDBPF_Test.DBPFUnitTests;

namespace csDBPF_Test.Entries;

/// <summary>
/// Test the <see cref="DBPFEntryFSH"/> class and its methods.
/// </summary>
[TestClass]
public class LtextEntryTests: IEntryTests {
    [TestMethod]
    public void Test_Create() {
        DBPFEntryLTEXT entry = new DBPFEntryLTEXT {
            Text = "Local Medical Facility Pockets Picked"
        };
        entry.Encode();

        DBPFEntryLTEXT entry2 = new DBPFEntryLTEXT("Local Medical Facility Pockets Picked");
        entry2.Encode();

        DBPFEntryLTEXT entry3 = new DBPFEntryLTEXT(new TGI(0x2026960B, 0x6A231EA7, 0xEA5655D2), "Local Medical Facility Pockets Picked");
        entry3.Encode();

        Assert.AreSequenceEqual(entry.ByteData, entry2.ByteData);
        Assert.AreSequenceEqual(entry.ByteData, entry3.ByteData);
        Assert.AreSequenceEqual(entry2.ByteData, entry3.ByteData);

    }

    [TestMethod]
    public void Test_Decode() {
        //Parse from bytes
        DBPFEntryLTEXT entryb = new DBPFEntryLTEXT(DBPFTGI.LTEXT, 0, 0, 0, TestArrays.notcompressedentry_b);
        entryb.Decode();
        Assert.AreEqual("Parks Aura (by Cori)", entryb.Text);

        //Parse from file
        DBPFFile dbpf = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\z_DataView - Parks Aura.dat");
        DBPFEntryLTEXT ltext = (DBPFEntryLTEXT) dbpf.GetEntry(1);
        ltext.Decode();
        Assert.AreEqual("Parks Aura (by Cori)", ltext.Text);
    }

    [TestMethod]
    public void Test_ModifyText() {
        DBPFEntryLTEXT ltext = new DBPFEntryLTEXT();
        Assert.AreEqual(ltext.Text, string.Empty);
        ltext.Text = "Test String";
        Assert.AreEqual("Test String", ltext.Text);
    }

    [TestMethod]
    public void Test_Encode() {
        DBPFEntryLTEXT entryknown = new DBPFEntryLTEXT(DBPFTGI.LTEXT) {
            Text = "Parks Aura (by Cori)"
        };
        entryknown.Encode();
        Assert.AreSequenceEqual(TestArrays.notcompressedentry_b, entryknown.ByteData);


        string baseFile = "C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\FUN - onlyltext_uncomp_base.dat";
        string outFile = "C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\FUN - onlyltext_uncomp_out.dat";
        string refFile = "C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\FUN - onlyltext_uncomp_ref.dat";

        DBPFFile dbpf = new DBPFFile(baseFile);
        dbpf.DecodeAllEntries();

        File.Delete(outFile);
        DBPFFile dbpf2 = new DBPFFile();
        dbpf2.AddEntries(dbpf.ListOfEntries.Where(e => e.MatchesEntryType(DBPFTGI.LTEXT)));
        dbpf2.AddEntry(new DBPFEntryLTEXT("Local Medical Facility Pockets Picked"));
        dbpf2.EncodeAllEntries();
        dbpf2.SaveAs(outFile);

        byte[] dbpfoutbytes = File.ReadAllBytes(outFile)[32..274]; //Skip the first 32 bytes to skip the date modified/created which will be different between the two
        byte[] dbpfrefbytes = File.ReadAllBytes(refFile)[32..274]; //Also the last bytes will be different because a random G and I will be assigned each time
        Assert.AreSequenceEqual(dbpfrefbytes, dbpfoutbytes);


        File.Delete(outFile);
        DBPFFile dbpf3 = new DBPFFile();
        dbpf3.AddEntries(dbpf.ListOfEntries.Where(e => e.MatchesEntryType(DBPFTGI.LTEXT)));
        dbpf3.AddEntry(new DBPFEntryLTEXT(new TGI(0x2026960b, 0x6a231ea5, 0x2a5655d6), "Local Medical Facility Pockets Picked"));
        dbpf3.EncodeAllEntries();
        dbpf3.SaveAs(outFile);

        dbpfoutbytes = File.ReadAllBytes(outFile)[32..]; //Skip the first 32 bytes to skip the date modified/created which will be different between the two
        dbpfrefbytes = File.ReadAllBytes(refFile)[32..];
        Assert.AreSequenceEqual(dbpfrefbytes, dbpfoutbytes);
    }
}
