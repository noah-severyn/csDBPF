using System;
using System.IO;
using System.Linq;
using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace csDBPF_Test;

/// <summary>
/// Test the <see cref="DBPFUtil"/> class and its methods.
/// </summary>
[TestClass]
public class DBPFUtilTests {
    [TestMethod]
    public void Test_IsFileDBPF() {
        Assert.IsTrue(DBPFUtil.IsDBPF("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\z_GraphModd. V2.dat"));
        Assert.IsTrue(DBPFUtil.IsDBPF("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\CAS_AutoHistorical_v0.0.2.dat"));
        Assert.IsFalse(DBPFUtil.IsDBPF("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\CAS_AutoHistorical_v0.0.2.dll"));
        Assert.IsFalse(DBPFUtil.IsDBPF("C:\\Program Files (x86)\\Steam\\steamapps\\common\\SimCity 4 Deluxe\\Plugins\\Background3D0.png"));

        Assert.IsTrue(DBPFUtil.IsDBPF("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\z_GraphModd. V2.dat", true));
        Assert.IsTrue(DBPFUtil.IsDBPF("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\CAS_AutoHistorical_v0.0.2.dat", true));
        Assert.IsFalse(DBPFUtil.IsDBPF("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\CAS_AutoHistorical_v0.0.2.dll", true));
        Assert.IsFalse(DBPFUtil.IsDBPF("C:\\Program Files (x86)\\Steam\\steamapps\\common\\SimCity 4 Deluxe\\Plugins\\Background3D0.png", true));
    }

    [TestMethod]
    public void Test_IsSC4File() {
        Assert.IsTrue(DBPFUtil.IsSC4File("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\z_GraphModd. V2.dat"));
        Assert.IsTrue(DBPFUtil.IsSC4File("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\CAS_AutoHistorical_v0.0.2.dat"));
        Assert.IsTrue(DBPFUtil.IsSC4File("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\CAS_AutoHistorical_v0.0.2.dll"));
        Assert.IsFalse(DBPFUtil.IsSC4File("C:\\Program Files (x86)\\Steam\\steamapps\\common\\SimCity 4 Deluxe\\Plugins\\Background3D0.png"));
    }

    [TestMethod]
    public void Test_ToHexString() {
        Assert.AreEqual("6534284A", DBPFUtil.ToHexString(1697917002, 8, true, false));
        Assert.AreEqual("6534284a", DBPFUtil.ToHexString(1697917002, 8, false, false));
        Assert.AreEqual("0x6534284A", DBPFUtil.ToHexString(1697917002, 8, true, true));
        Assert.AreEqual("0x6534284a", DBPFUtil.ToHexString(1697917002, 8, false));
        Assert.AreEqual("0x4A283465", DBPFUtil.ToHexString(1244148837, 8, true));
        Assert.AreEqual("0x4a283465", DBPFUtil.ToHexString(1244148837, 8));
        Assert.AreEqual("6534284A", DBPFUtil.ToHexString(0x6534284A, 8, true, false));
        Assert.AreEqual("4A283465", DBPFUtil.ToHexString(0x4A283465, 8, true, false));
        Assert.AreEqual("0x4D2", DBPFUtil.ToHexString(1234, 3, true));
        Assert.AreEqual("0x4d2", DBPFUtil.ToHexString(1234, 3));
        Assert.AreEqual("0x000004D2", DBPFUtil.ToHexString(1234, 8, true));
    }

    [TestMethod]
    public void Test_UnixToDateTime() {
        uint u1 = 0x5e115977; // 1/5/2020 3:35:19 AM 
        DateTime d1 = new DateTime(2020, 1, 5, 3, 35, 19);
        uint u2 = 0x60557b29; // 3/20/2021 4:33:45 AM
        DateTime d2 = new DateTime(2021, 3, 20, 4, 33, 45);

        Assert.AreEqual(d1, DBPFUtil.UnixToDateTime(u1));
        Assert.AreEqual(d2, DBPFUtil.UnixToDateTime(u2));
    }


    [TestMethod]
    public void Test_FormatTgiString() {
        string s1 = "0x5ad0e817 0x5283112c 0x00030000";
        string s2 = "0x6534284a-0xbf3fbe81-0xe1278c85";
        string s3 = "0x5ad0e817_____0x7c051bc2_____0x00030000";
        string s4 = "0x6534284a, 0xbf3fbe81, 0x6208ab6f";
        string s5 = "0x5ad0 0x5 0x003";

        Assert.AreEqual("0x5ad0e817, 0x5283112c, 0x00030000", DBPFUtil.FormatTgiString(s1));
        Assert.AreEqual("0x6534284a, 0xbf3fbe81, 0xe1278c85", DBPFUtil.FormatTgiString(s2));
        Assert.AreEqual("0x5ad0e817, 0x7c051bc2, 0x00030000", DBPFUtil.FormatTgiString(s3));
        Assert.AreEqual("0x6534284a, 0xbf3fbe81, 0x6208ab6f", DBPFUtil.FormatTgiString(s4));
        Assert.AreEqual("0x00005ad0, 0x00000005, 0x00000003", DBPFUtil.FormatTgiString(s5));
    }

    [TestMethod]
    public void Test_FilterSC4Files() {
        string[] paths = ["first.DAT", "second.dll", "third.ini", "fourth.txt", "fifth.SC4MODEL"];

        Assert.AreSequenceEqual(["first.DAT", "second.dll", "third.ini", "fifth.SC4MODEL"], paths.FilterSC4Files());
        Assert.IsEmpty(Array.Empty<string>().FilterSC4Files());
    }

    [TestMethod]
    public void Test_FilterDBPFFiles() {
        string prefix = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        string invalidDat = prefix + ".dat";
        string validOther = prefix + ".txt";
        string shortFile = prefix + ".sc4lot";
        string missingDat = prefix + ".sc4model";

        try {
            File.WriteAllBytes(invalidDat, [0x00, 0x42, 0x50, 0x46]);
            File.WriteAllBytes(validOther, [0x44, 0x42, 0x50, 0x46]);
            File.WriteAllBytes(shortFile, [0x44, 0x42, 0x50]);
            string[] paths = [invalidDat, validOther, shortFile, missingDat];

            Assert.AreSequenceEqual([invalidDat, shortFile, missingDat], paths.FilterDBPFFiles());
            Assert.AreSequenceEqual([validOther], paths.FilterDBPFFiles(true));
            Assert.IsEmpty(Array.Empty<string>().FilterDBPFFiles());
        } finally {
            File.Delete(invalidDat);
            File.Delete(validOther);
            File.Delete(shortFile);
        }
    }

    [TestMethod]
    public void Test_IsDBPF_FileInfo() {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".dat");
        FileInfo file = new FileInfo(path);

        try {
            Assert.IsTrue(file.IsDBPF());
            Assert.IsFalse(file.IsDBPF(true));
            File.WriteAllBytes(path, [0x44, 0x42, 0x50, 0x46]);
            Assert.IsTrue(file.IsDBPF(true));
            File.WriteAllBytes(path, [0x44, 0x42, 0x50, 0x00]);
            Assert.IsFalse(file.IsDBPF(true));
            File.WriteAllBytes(path, [0x44, 0x42, 0x50]);
            Assert.IsFalse(file.IsDBPF(true));
        } finally {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void Test_ToHexString_NullableUint() {
        uint? value = 0x4abc;
        Assert.AreEqual("0x00004abc", DBPFUtil.ToHexString(value));
        Assert.AreEqual("004ABC", DBPFUtil.ToHexString(value, 6, true, false));
        Assert.AreEqual(string.Empty, DBPFUtil.ToHexString((uint?) null));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => DBPFUtil.ToHexString(value, -1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => DBPFUtil.ToHexString(value, 17));
    }

    [TestMethod]
    public void Test_PrintByteValues() {
        Assert.AreEqual("00 0A 7F FF ", DBPFUtil.PrintByteValues([0x00, 0x0a, 0x7f, 0xff]));
        Assert.AreEqual(string.Empty, DBPFUtil.PrintByteValues([]));
    }

    [TestMethod]
    public void Test_GenerateRandomUint() {
        uint first = DBPFUtil.GenerateRandomUint();
        bool differentValueFound = false;
        for (int i = 0; i < 32; i++) {
            if (DBPFUtil.GenerateRandomUint() != first) {
                differentValueFound = true;
            }
        }

        Assert.IsTrue(differentValueFound, "Expected multiple generated values to differ.");
    }

}
