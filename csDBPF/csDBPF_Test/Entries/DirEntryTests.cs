using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace csDBPF_Test.Entries;
/// <summary>
/// Test the <see cref="DBPFEntryDIR"/> class and its methods.
/// </summary>
[TestClass]
public class DirEntryTests: IEntryTests {
    [TestMethod]
    public void Test_Decode() {
        //sample from: z_DataView - Parks Aura.dat
        byte[] dirbytes = [0x4A, 0x28, 0x34, 0x65, 0x3F, 0x69, 0x0F, 0x69, 0x19, 0x68, 0x0B, 0x4A, 0xBE, 0x01, 0x00, 0x00];

        //Parse from bytes
        DBPFEntryDIR entryd = new DBPFEntryDIR(0, 0, 0, dirbytes);
        entryd.Decode();
        Assert.HasCount(1, entryd.CompressedItems);
        Assert.AreEqual((uint) 0x6534284A, entryd.CompressedItems[0].TID);
        Assert.AreEqual((uint) 0x690F693F, entryd.CompressedItems[0].GID);
        Assert.AreEqual((uint) 0x4A0B6819, entryd.CompressedItems[0].IID);
        Assert.AreEqual((uint) 446, entryd.CompressedItems[0].Size);

        //Parse from file
        DBPFFile dbpf = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\z_DataView - Parks Aura.dat");
        DBPFEntryDIR dir = (DBPFEntryDIR) dbpf.GetEntry(12);
        dir.Decode();
        Assert.HasCount(1, dir.CompressedItems);
        Assert.AreEqual((uint) 0x6534284A, dir.CompressedItems[0].TID);
        Assert.AreEqual((uint) 0x690F693F, dir.CompressedItems[0].GID);
        Assert.AreEqual((uint) 0x4A0B6819, dir.CompressedItems[0].IID);
        Assert.AreEqual((uint) 446, dir.CompressedItems[0].Size);
    }

    [TestMethod]
    public void Test_Build() {
        //File with single DIR entry
        DBPFFile dbpf = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\z_DataView - Parks Aura.dat");
        DBPFEntryDIR dir = (DBPFEntryDIR) dbpf.GetEntry(12);
        dir.Decode();
        dbpf.RebuildDirectory();
        Assert.HasCount(1, dir.CompressedItems);
        Assert.AreEqual((uint) 0x6534284A, dir.CompressedItems[0].TID);
        Assert.AreEqual((uint) 0x690F693F, dir.CompressedItems[0].GID);
        Assert.AreEqual((uint) 0x4A0B6819, dir.CompressedItems[0].IID);
        Assert.AreEqual((uint) 446, dir.CompressedItems[0].Size);

        //File with multiple DIR entries
        DBPFFile dbpf2 = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\z_DataviewModd_RH.dat");
        DBPFEntryDIR dir2 = (DBPFEntryDIR) dbpf2.GetEntry(13);
        dir2.Decode();
        dbpf2.RebuildDirectory();
        Assert.HasCount(7, dir2.CompressedItems);
        Assert.AreEqual((uint) 0x6534284A, dir2.CompressedItems[0].TID);
        Assert.AreEqual((uint) 0x690F693F, dir2.CompressedItems[0].GID);
        Assert.AreEqual((uint) 0x4A0B684C, dir2.CompressedItems[0].IID);
        Assert.AreEqual((uint) 396, dir2.CompressedItems[0].Size);
        Assert.AreEqual((uint) 0x6534284A, dir2.CompressedItems[6].TID);
        Assert.AreEqual((uint) 0x690F693F, dir2.CompressedItems[6].GID);
        Assert.AreEqual((uint) 0x4A0B68F2, dir2.CompressedItems[6].IID);
        Assert.AreEqual((uint) 464, dir2.CompressedItems[6].Size);

    }

    [TestMethod]
    public void Test_Encode() {
        //File with single DIR entry
        byte[] target = [0x4A, 0x28, 0x34, 0x65, 0x3F, 0x69, 0x0F, 0x69, 0x19, 0x68, 0x0B, 0x4A, 0xBE, 0x01, 0x00, 0x00];
        DBPFFile dbpf = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\z_DataView - Parks Aura.dat");
        DBPFEntryDIR dir = (DBPFEntryDIR) dbpf.GetEntry(12);
        dir.Decode();
        Assert.AreSequenceEqual(target, dir.ByteData);
        dir.Encode();
        Assert.AreSequenceEqual(target, dir.ByteData);

        //File with multiple DIR entries
        byte[] target2 = [0x4A, 0x28, 0x34, 0x65, 0x3F, 0x69, 0x0F, 0x69, 0x4C, 0x68, 0x0B, 0x4A, 0x8C, 0x01, 0x00, 0x00, 0x4A, 0x28, 0x34, 0x65, 0x3F, 0x69, 0x0F, 0x69, 0x4E, 0x68, 0x0B, 0x4A, 0x83, 0x01, 0x00, 0x00, 0x4A, 0x28, 0x34, 0x65, 0x3F, 0x69, 0x0F, 0x69, 0x4F, 0x68, 0x0B, 0x4A, 0x83, 0x01, 0x00, 0x00, 0x4A, 0x28, 0x34, 0x65, 0x3F, 0x69, 0x0F, 0x69, 0x51, 0x68, 0x0B, 0x4A, 0x8F, 0x01, 0x00, 0x00, 0x4A, 0x28, 0x34, 0x65, 0x3F, 0x69, 0x0F, 0x69, 0x53, 0x68, 0x0B, 0x4A, 0x8D, 0x01, 0x00, 0x00, 0x4A, 0x28, 0x34, 0x65, 0x3F, 0x69, 0x0F, 0x69, 0x55, 0x68, 0x0B, 0x4A, 0x88, 0x01, 0x00, 0x00, 0x4A, 0x28, 0x34, 0x65, 0x3F, 0x69, 0x0F, 0x69, 0xF2, 0x68, 0x0B, 0x4A, 0xD0, 0x01, 0x00, 0x00];
        DBPFFile dbpf2 = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\z_DataviewModd_RH.dat");
        DBPFEntryDIR dir2 = (DBPFEntryDIR) dbpf2.GetEntry(13);
        dir2.Decode();
        Assert.AreSequenceEqual(target2, dir2.ByteData);
        dir2.Encode();
        Assert.AreSequenceEqual(target2, dir2.ByteData);
    }
}
