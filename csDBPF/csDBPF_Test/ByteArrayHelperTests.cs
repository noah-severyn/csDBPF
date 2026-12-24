using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace csDBPF_Test;

/// <summary>
/// Test the <see cref="ByteArrayHelper"/> class and its methods.
/// </summary>
[TestClass]
public class ByteArrayHelperTests {
    //Remember here that we are not "reading" the bytes straight from the file in order; rather we are "getting" numbers from them so we are worried about endianness.
    readonly byte[] bytes = [0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x99, 0x70, 0x01, 0x00, 0x00, 0x00, 0x3C, 0x53, 0xBC, 0x70, 0x0C, 0x00, 0x00, 0x00, 0x3C, 0x53, 0xBC, 0x70];
    readonly byte[] bytesAsBools = [0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, 0x01, 0x01, 0x00, 0x00, 0x00, 0x01, 0x01, 0x01, 0x01, 0x01, 0x00, 0x00, 0x00, 0x01, 0x01, 0x01, 0x01];
    readonly bool[] bools = [false, false, false, false, false, false, true, true, true, false, false, false, true, true, true, true, true, false, false, false, true, true, true, true];
    readonly ushort[] uint16 = [0x0000, 0x0000, 0000, 0x7099, 0x0001, 0x0000, 0x533C, 0x70BC, 0x000C, 0x0000, 0x533C, 0x70BC];
    readonly int[] sint32 = [0x00000000, 0x70990000, 0x00000001, 0x70BC533C, 0x0000000C, 0x70BC533C];
    readonly float[] float32 = [0f, 3.78809652e+29f, 1.401298e-45f, 4.66270448e+29f, 1.681558e-44f, 4.66270448e+29f];
    readonly uint[] uint32 = [0x00000000, 0x70990000, 0x00000001, 0x70BC533C, 0x0000000C, 0x70BC533C];
    readonly long[] sint64 = [0x7099000000000000, 0x70BC533C00000001, 0x70BC533C0000000C];

    [TestMethod]
    public void Test_ToAType() {
        Assert.AreSequenceEqual(bools, ByteArrayHelper.ToBoolArray(bytesAsBools));
        Assert.AreSequenceEqual(bytes, ByteArrayHelper.ToUint8Array(bytes));
        Assert.AreSequenceEqual(uint16, ByteArrayHelper.ToUInt16Array(bytes));
        Assert.AreSequenceEqual(sint32, ByteArrayHelper.ToSInt32Array(bytes));
        Assert.AreSequenceEqual(float32, ByteArrayHelper.ToFloat32Array(bytes));
        Assert.AreSequenceEqual(uint32, ByteArrayHelper.ToUInt32Array(bytes));
        Assert.AreSequenceEqual(sint64, ByteArrayHelper.ToSInt64Array(bytes));
    }


    [TestMethod]
    public void Test_ToBytes_Numeric() {
        Assert.AreSequenceEqual(bytesAsBools, ByteArrayHelper.ToBytes(bools));
        Assert.AreSequenceEqual(bytes, ByteArrayHelper.ToBytes(uint16));
        Assert.AreSequenceEqual(bytes, ByteArrayHelper.ToBytes(sint32));
        Assert.AreSequenceEqual(bytes, ByteArrayHelper.ToBytes(float32));
        Assert.AreSequenceEqual(bytes, ByteArrayHelper.ToBytes(uint32));
        Assert.AreSequenceEqual(bytes, ByteArrayHelper.ToBytes(sint64));
    }


    [TestMethod]
    public void Test_ToBytes_String() {
        string s1 = "Test";
        byte[] b1 = [ 0x54, 0x65, 0x73, 0x74] ;
        string s2 = "Parks Aura";
        byte[] b2 = [ 0x50, 0x61, 0x72, 0x6b, 0x73, 0x20, 0x41, 0x75, 0x72, 0x61 ];
        Assert.AreSequenceEqual(b1, ByteArrayHelper.ToBytes(s1, true));
        Assert.AreSequenceEqual(b1, s1.ToBytes(true));
        Assert.AreSequenceEqual(b2, ByteArrayHelper.ToBytes(s2, true));
        Assert.AreSequenceEqual(b2, s2.ToBytes(true));

        string s3 = "Local Medical Facility Pockets Picked";
        byte[] b3 = [ 0x4c, 0x00, 0x6f, 0x00, 0x63, 0x00, 0x61, 0x00, 0x6c, 0x00, 0x20, 0x00, 0x4d, 0x00, 0x65, 0x00, 0x64, 0x00, 0x69, 0x00, 0x63, 0x00, 0x61, 0x00, 0x6c, 0x00, 0x20, 0x00, 0x46, 0x00, 0x61, 0x00, 0x63, 0x00, 0x69, 0x00, 0x6c, 0x00, 0x69, 0x00, 0x74, 0x00, 0x79, 0x00, 0x20, 0x00, 0x50, 0x00, 0x6f, 0x00, 0x63, 0x00, 0x6b, 0x00, 0x65, 0x00, 0x74, 0x00, 0x73, 0x00, 0x20, 0x00, 0x50, 0x00, 0x69, 0x00, 0x63, 0x00, 0x6b, 0x00, 0x65, 0x00, 0x64, 0x00 ];
        byte[] b3_single = [ 0x4c, 0x6f, 0x63, 0x61, 0x6c, 0x20, 0x4d, 0x65, 0x64, 0x69, 0x63, 0x61, 0x6c, 0x20, 0x46, 0x61, 0x63, 0x69, 0x6c, 0x69, 0x74, 0x79, 0x20, 0x50, 0x6f, 0x63, 0x6b, 0x65, 0x74, 0x73, 0x20, 0x50, 0x69, 0x63, 0x6b, 0x65, 0x64 ];
        Assert.AreSequenceEqual(b3, ByteArrayHelper.ToBytes(s3));
        Assert.AreSequenceEqual(b3, s3.ToBytes());
        Assert.AreSequenceEqual(b3_single, ByteArrayHelper.ToBytes(s3, true));
        Assert.AreSequenceEqual(b3_single, s3.ToBytes(true));

        string s4 = "지역 의료 시설 포켓 피킹"; //"Local Medical Facility Pockets Picked"
        byte[] b4 = [0xc0, 0xc9, 0xed, 0xc5, 0x20, 0x00, 0x58, 0xc7, 0xcc, 0xb8, 0x20, 0x00, 0xdc, 0xc2, 0x24, 0xc1, 0x20, 0x00, 0xec, 0xd3, 0x13, 0xcf, 0x20, 0x00, 0x3c, 0xd5, 0xb9, 0xd0];
        Assert.AreSequenceEqual(b4, ByteArrayHelper.ToBytes(s4));
        Assert.AreSequenceEqual(b4, s4.ToBytes());
        Assert.AreEqual(s4, System.Text.Encoding.Unicode.GetString(b4));
    }

    [TestMethod]
    public void Test_ReadIntoUshort() {
        byte[] dbpf = [0x44, 0x42, 0x50, 0x46];
        Assert.AreEqual((ushort) 0x4442, ByteArrayHelper.ReadIntoUshort(dbpf, 0, DBPF.Encoding.Binary));
        Assert.AreEqual((ushort) 0x4442, dbpf.ReadIntoUshort(0, DBPF.Encoding.Binary));
        Assert.AreEqual((ushort) 0x5046, ByteArrayHelper.ReadIntoUshort(dbpf, 2, DBPF.Encoding.Binary));
        Assert.AreEqual((ushort) 0x5046, dbpf.ReadIntoUshort(2, DBPF.Encoding.Binary));

        byte[] arr = [0x31, 0x32, 0x33, 0x34];
        Assert.AreEqual((ushort) 0x1234, ByteArrayHelper.ReadIntoUshort(arr, 0, DBPF.Encoding.Text));
        Assert.AreEqual((ushort) 0x1234, arr.ReadIntoUshort(0, DBPF.Encoding.Text));
        Assert.AreEqual((ushort) 0x3132, ByteArrayHelper.ReadIntoUshort(arr, 0, DBPF.Encoding.Binary));
        Assert.AreEqual((ushort) 0x3132, arr.ReadIntoUshort(0, DBPF.Encoding.Binary));

        byte[] arrZeros = [0x30, 0x30, 0x30, 0x30];
        Assert.AreEqual((ushort) 0x00, ByteArrayHelper.ReadIntoUshort(arrZeros, 0, DBPF.Encoding.Text));
        Assert.AreEqual((ushort) 0x3030, ByteArrayHelper.ReadIntoUshort(arrZeros, 0, DBPF.Encoding.Binary));
    }

    [TestMethod]
    public void Test_ReadIntoInt() {
        byte[] dbpf = [0x44, 0x42, 0x50, 0x46];
        Assert.AreEqual(0x44425046, ByteArrayHelper.ReadIntoInt(dbpf, 0, DBPF.Encoding.Binary));
        Assert.AreEqual(0x44425046, dbpf.ReadIntoInt(0, DBPF.Encoding.Binary));

        byte[] arr = [0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38];
        Assert.AreEqual(0x12345678, ByteArrayHelper.ReadIntoInt(arr, 0, DBPF.Encoding.Text));
        Assert.AreEqual(0x31323334, ByteArrayHelper.ReadIntoInt(arr, 0, DBPF.Encoding.Binary));
        Assert.AreEqual(0x35363738, ByteArrayHelper.ReadIntoInt(arr, 4, DBPF.Encoding.Binary));

        byte[] arr2 = [0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x33];
        Assert.AreEqual(0x03, ByteArrayHelper.ReadIntoInt(arr2, 0, DBPF.Encoding.Text));
        Assert.AreEqual(0x30303030, ByteArrayHelper.ReadIntoInt(arr2, 0, DBPF.Encoding.Binary));
        Assert.AreEqual(0x30303033, ByteArrayHelper.ReadIntoInt(arr2, 4, DBPF.Encoding.Binary));
    }


    [TestMethod]
    public void Test_ReadIntoUint() {
        byte[] dbpf = [0x44, 0x42, 0x50, 0x46];
        Assert.AreEqual((uint) 0x44425046, ByteArrayHelper.ReadIntoUint(dbpf, 0, DBPF.Encoding.Binary));
        Assert.AreEqual((uint) 0x44425046, dbpf.ReadIntoUint(0, DBPF.Encoding.Binary));

        byte[] arr1 = [0x00, 0x00, 0x10, 0x00];
        Assert.AreEqual((uint) 0x00001000, ByteArrayHelper.ReadIntoUint(arr1, 0, DBPF.Encoding.Binary));
        Assert.AreEqual((uint) 0x00001000, arr1.ReadIntoUint(0, DBPF.Encoding.Binary));

        byte[] arr2 = [0x07, 0x00, 0x00, 0x30];
        Assert.AreEqual((uint) 0x07000030, ByteArrayHelper.ReadIntoUint(arr2, 0, DBPF.Encoding.Binary));
        Assert.AreEqual((uint) 0x07000030, arr2.ReadIntoUint(0, DBPF.Encoding.Binary));

        byte[] arr3 = [0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30];
        Assert.AreEqual((uint) 0x00, ByteArrayHelper.ReadIntoUint(arr3, 0, DBPF.Encoding.Text));
        Assert.AreEqual((uint) 0x00, arr3.ReadIntoUint(0, DBPF.Encoding.Text));
        Assert.AreEqual((uint) 0x30303030, ByteArrayHelper.ReadIntoUint(arr3, 0, DBPF.Encoding.Binary));
        Assert.AreEqual((uint) 0x30303030, arr3.ReadIntoUint(0, DBPF.Encoding.Binary));

        byte[] arr4 = [0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38];
        Assert.AreEqual((uint) 0x12345678, ByteArrayHelper.ReadIntoUint(arr4, 0, DBPF.Encoding.Text));
        Assert.AreEqual((uint) 0x12345678, arr4.ReadIntoUint(0, DBPF.Encoding.Text));
        Assert.AreEqual((uint) 0x31323334, ByteArrayHelper.ReadIntoUint(arr4, 0, DBPF.Encoding.Binary));
        Assert.AreEqual((uint) 0x31323334, arr4.ReadIntoUint(0, DBPF.Encoding.Binary));
    }

    [TestMethod]
    public void Test_ReadIntoLong() {
        byte[] dbpf = [0x70, 0x99, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00];
        Assert.AreEqual(0x7099000000000000, ByteArrayHelper.ReadIntoLong(dbpf, 0, DBPF.Encoding.Binary));
        Assert.AreEqual(0x7099000000000000, dbpf.ReadIntoLong(0, DBPF.Encoding.Binary));

        byte[] arr = [0x30, 0x30, 0x65, 0x62, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x35, 0x34, 0x33, 0x32, 0x31];
        Assert.AreEqual(0x00eb000000054321, arr.ReadIntoLong(0, DBPF.Encoding.Text));
    }

    [TestMethod]
    public void Test_ReadIntoFloat() {
        // Binary: 1.0f -> 0x3F800000 (big-endian)
        byte[] oneBytes = [0x3F, 0x80, 0x00, 0x00];
        Assert.AreEqual(1.0f, ByteArrayHelper.ReadIntoFloat(oneBytes, 0, 4, DBPF.Encoding.Binary));
        Assert.AreEqual(1.0f, oneBytes.ReadIntoFloat(0, 4, DBPF.Encoding.Binary));

        // Text: "0.5"
        byte[] halfText = System.Text.Encoding.ASCII.GetBytes("0.5");
        Assert.AreEqual(0.5f, ByteArrayHelper.ReadIntoFloat(halfText, 0, halfText.Length, DBPF.Encoding.Text));

        // Non-numeric text -> float.TryParse will fail and method returns 0
        byte[] badText = System.Text.Encoding.ASCII.GetBytes("abcd");
        Assert.AreEqual(0f, ByteArrayHelper.ReadIntoFloat(badText, 0, badText.Length, DBPF.Encoding.Text));
    }


    [TestMethod]
    public void Test_ToAString() {
        byte[] dbpfB = [0x44, 0x42, 0x50, 0x46];
        byte[] dbpfB1 = [68, 66, 80, 70];
        Assert.AreEqual("DBPF", ByteArrayHelper.ToAString(dbpfB));
        Assert.AreEqual("DBPF", dbpfB.ToAString());
        Assert.AreEqual(ByteArrayHelper.ToAString(dbpfB), ByteArrayHelper.ToAString(dbpfB1));
        Assert.AreEqual(dbpfB.ToAString(), dbpfB1.ToAString());
        Assert.AreEqual("DBPF", ByteArrayHelper.ToAString(dbpfB, 0));
        Assert.AreEqual("DBPF", dbpfB.ToAString(0));
        Assert.AreEqual("DBPF", ByteArrayHelper.ToAString(dbpfB, 0, dbpfB.Length));
        Assert.AreEqual("DBPF", dbpfB.ToAString(0, dbpfB.Length));
        Assert.AreEqual("BPF", ByteArrayHelper.ToAString(dbpfB, 1));
        Assert.AreEqual("BPF", dbpfB.ToAString(1));
        Assert.AreEqual("DB", ByteArrayHelper.ToAString(dbpfB, 0, 2));
        Assert.AreEqual("DB", dbpfB.ToAString(0, 2));
        Assert.AreEqual("P", ByteArrayHelper.ToAString(dbpfB, 2, 1));
        Assert.AreEqual("P", dbpfB.ToAString(2, 1));


        string lettersS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        byte[] lettersB = [0x61, 0x62, 0x63, 0x64, 0x65, 0x66, 0x67, 0x68, 0x69, 0x6A, 0x6B, 0x6C, 0x6D, 0x6E, 0x6F, 0x70, 0x71, 0x72, 0x73, 0x74, 0x75, 0x76, 0x77, 0x78, 0x79, 0x7A, 0x41, 0x42, 0x43, 0x44, 0x45, 0x46, 0x47, 0x48, 0x49, 0x4A, 0x4B, 0x4C, 0x4D, 0x4E, 0x4F, 0x50, 0x51, 0x52, 0x53, 0x54, 0x55, 0x56, 0x57, 0x58, 0x59, 0x5A];
        Assert.AreEqual(lettersS, ByteArrayHelper.ToAString(lettersB));
        Assert.AreEqual(lettersS, lettersB.ToAString());

        string numbersS = "01213456789";
        byte[] numbersB = [0x30, 0x31, 0x32, 0x31, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38, 0x39];
        Assert.AreEqual(numbersS, ByteArrayHelper.ToAString(numbersB));
        Assert.AreEqual(numbersS, numbersB.ToAString());

        string specialS = "~`!@#$%^&*()_+-=[]\\{}|;':\",./<>?";
        byte[] specialB = [0x7E, 0x60, 0x21, 0x40, 0x23, 0x24, 0x25, 0x5E, 0x26, 0x2A, 0x28, 0x29, 0x5F, 0x2B, 0x2D, 0x3D, 0x5B, 0x5D, 0x5C, 0x7B, 0x7D, 0x7C, 0x3B, 0x27, 0x3A, 0x22, 0x2C, 0x2E, 0x2F, 0x3C, 0x3E, 0x3F];
        Assert.AreEqual(specialS, ByteArrayHelper.ToAString(specialB));
        Assert.AreEqual(specialS, specialB.ToAString());

        Assert.AreEqual(string.Empty, ByteArrayHelper.ToAString(null));
    }
}
