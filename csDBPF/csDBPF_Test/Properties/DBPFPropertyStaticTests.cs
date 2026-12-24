using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace csDBPF_Test.Properties;

/// <summary>
/// Tests the static methods and properties of the <see cref="DBPFProperty"/> class.
/// </summary>
[TestClass]
public class DBPFPropertyStaticTests {
    [TestMethod]
    public void Test_LookupDataType() {
        Assert.AreEqual(DBPFProperty.PropertyDataType.SINT32, DBPFProperty.LookupDataType("SINT32"));
        Assert.AreEqual(DBPFProperty.PropertyDataType.SINT32, DBPFProperty.LookupDataType("sint32"));
        Assert.AreEqual(DBPFProperty.PropertyDataType.STRING, DBPFProperty.LookupDataType("string"));
    }

    [TestMethod]
    public void Test_LookupDataTypeName() {
        Assert.AreEqual("SINT32", DBPFProperty.LookupDataTypeName(DBPFProperty.PropertyDataType.SINT32));
        Assert.AreEqual("BOOL", DBPFProperty.LookupDataTypeName(DBPFProperty.PropertyDataType.BOOL));
        Assert.AreEqual("BOOL", DBPFProperty.LookupDataTypeName((DBPFProperty.PropertyDataType) 0xB00));
        Assert.AreEqual("UINT32", DBPFProperty.LookupDataTypeName((DBPFProperty.PropertyDataType) 0x300));
    }

    [TestMethod]
    public void Test_LookupDataTypeLength() {
        Assert.AreEqual(4, DBPFProperty.LookupDataTypeLength(DBPFProperty.PropertyDataType.SINT32));
        Assert.AreEqual(1, DBPFProperty.LookupDataTypeLength(DBPFProperty.PropertyDataType.BOOL));
        Assert.AreEqual(1, DBPFProperty.LookupDataTypeLength(DBPFProperty.PropertyDataType.STRING));
        Assert.AreEqual(4, DBPFProperty.LookupDataTypeLength((DBPFProperty.PropertyDataType) 0x300));
    }
}
