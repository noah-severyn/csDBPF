using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static csDBPF_Test.DBPFUnitTests;

namespace csDBPF_Test.QFS;

[TestClass]
public class QFSTests
{
    [TestMethod]
    public void Test_IsCompressed() {
        Assert.IsTrue(csDBPF.QFS.IsCompressed(TestArrays.compressedentry_b));
        Assert.IsFalse(csDBPF.QFS.IsCompressed(TestArrays.notcompressedentry_b));
        Assert.IsFalse(csDBPF.QFS.IsCompressed(TestArrays.decompressedentry_b));
    }

    [TestMethod]
    public void Test_GetDecompressedSize() {
        Assert.AreEqual((uint) 44, csDBPF.QFS.GetDecompressedSize(TestArrays.notcompressedentry_b));
        Assert.AreEqual((uint) 446, csDBPF.QFS.GetDecompressedSize(TestArrays.compressedentry_b));
        Assert.AreEqual((uint) 446, csDBPF.QFS.GetDecompressedSize(TestArrays.decompressedentry_b)); //BUG - figure out why this returns 318 when read from the index below
    }

    [TestMethod]
    public void Test_Decompress() {
        CollectionAssert.AreEqual(TestArrays.notcompressedentry_b, csDBPF.QFS.Decompress(TestArrays.notcompressedentry_b));
        CollectionAssert.AreEqual(TestArrays.decompressedentry_b, csDBPF.QFS.Decompress(TestArrays.compressedentry_b));
    }
}
