using System.Collections.Generic;
using csDBPF;
using csDBPF.Properties;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace csDBPF_Test.Properties;

/// <summary>
/// Test the <see cref="XMLProperties"/> static class and its methods and properties.
/// </summary>
[TestClass]
public class XMLPropertyTests {
    [TestMethod]
    public void Test_AllProperties_Count() {
        Assert.HasCount(0x56f, XMLProperties.AllProperties);
    }

    [TestMethod]
    public void Test_GetPropertyById() {
        //< PROPERTY Name = "Item Button ID" ID = "0x8a2602bb" Type = "Uint32" Default = "0x00000000" ShowAsHex = "Y" >
        XMLExemplarProperty exmp = XMLProperties.GetXMLProperty(0x8a2602bb);
        Assert.AreEqual(0x8a2602bb, exmp.ID);
        Assert.AreEqual("Item Button ID", exmp.Name);
        Assert.AreEqual(DBPFProperty.PropertyDataType.UINT32, exmp.DataType);
        Assert.IsTrue(exmp.ShowAsHex);
        Assert.AreSequenceEqual(new List<string> { "0x00000000" }, exmp.DefaultValue);
        Assert.IsNull(exmp.MaxValue);

        //<PROPERTY Name="Path Offset Range for Peds" ID="0x29dd40c1" Type="Float32" Count="2" Default="-1 3" ShowAsHex="Y">
        exmp = XMLProperties.GetXMLProperty(0x29dd40c1);
        Assert.AreEqual((uint) 0x29dd40c1, exmp.ID);
        Assert.AreEqual("Path Offset Range for Peds", exmp.Name);
        Assert.AreEqual(DBPFProperty.PropertyDataType.FLOAT32, exmp.DataType);
        Assert.IsTrue(exmp.ShowAsHex);
        Assert.AreSequenceEqual(new List<string> { "-1", "3" }, exmp.DefaultValue);
        Assert.AreEqual((short) 2, exmp.Count);

        //<PROPERTY Name="WaveMinTimeInState" ID="0x6932dc06" Type="Float32" Count="4" Default="12 0.230 0.5 2" ShowAsHex="Y">
        exmp = XMLProperties.GetXMLProperty(0x6932dc06);
        Assert.AreEqual((uint) 0x6932dc06, exmp.ID);
        Assert.AreEqual("WaveMinTimeInState", exmp.Name);
        Assert.AreEqual(DBPFProperty.PropertyDataType.FLOAT32, exmp.DataType);
        Assert.IsTrue(exmp.ShowAsHex);
        Assert.AreSequenceEqual(new List<string> { "12", "0.230", "0.5", "2" }, exmp.DefaultValue);
        Assert.AreEqual((short) 4, exmp.Count);
        Assert.IsNull(exmp.Step);

        //<PROPERTY Name="Health Effectiveness vs. Distance Effect" ID="0x891b3ae6" Type="Float32" Count="-2" Default="0 100" MinValue="0" MaxValue="100" ShowAsHex="Y">
        exmp = XMLProperties.GetXMLProperty(0x891b3ae6);
        Assert.AreEqual(0x891b3ae6, exmp.ID);
        Assert.AreEqual("Health Effectiveness vs. Distance Effect", exmp.Name);
        Assert.AreEqual(DBPFProperty.PropertyDataType.FLOAT32, exmp.DataType);
        Assert.IsTrue(exmp.ShowAsHex);
        Assert.AreSequenceEqual(new List<string> { "0", "100" }, exmp.DefaultValue);
        Assert.AreEqual((short) -2, exmp.Count);
        Assert.AreEqual("0", exmp.MinValue);
        Assert.AreEqual("100", exmp.MaxValue);
        Assert.IsNull(exmp.MaxLength);
    }

    [TestMethod]
    public void Test_GetPropertyByName() {
        //< PROPERTY Name = "Item Button ID" ID = "0x8a2602bb" Type = "Uint32" Default = "0x00000000" ShowAsHex = "Y" >
        XMLExemplarProperty exmp = XMLProperties.GetXMLProperty("Item Button ID");
        Assert.AreEqual(0x8a2602bb, exmp.ID);
        Assert.AreEqual("Item Button ID", exmp.Name);
        Assert.AreEqual(DBPFProperty.PropertyDataType.UINT32, exmp.DataType);
        Assert.IsTrue(exmp.ShowAsHex);
        Assert.AreSequenceEqual(new List<string> { "0x00000000" }, exmp.DefaultValue);
        Assert.IsNull(exmp.MaxValue);

        exmp = XMLProperties.GetXMLProperty("ItembuTTonID");
        Assert.AreEqual(0x8a2602bb, exmp.ID);
        Assert.AreEqual("Item Button ID", exmp.Name);

        //<PROPERTY Name="Path Offset Range for Peds" ID="0x29dd40c1" Type="Float32" Count="2" Default="-1 3" ShowAsHex="Y">
        exmp = XMLProperties.GetXMLProperty("Path Offset Range for Peds");
        Assert.AreEqual((uint) 0x29dd40c1, exmp.ID);
        Assert.AreEqual("Path Offset Range for Peds", exmp.Name);
        Assert.AreEqual(DBPFProperty.PropertyDataType.FLOAT32, exmp.DataType);
        Assert.IsTrue(exmp.ShowAsHex);
        Assert.AreSequenceEqual(new List<string> { "-1", "3" }, exmp.DefaultValue);
        Assert.AreEqual((short) 2, exmp.Count);

        //<PROPERTY Name="WaveMinTimeInState" ID="0x6932dc06" Type="Float32" Count="4" Default="12 0.230 0.5 2" ShowAsHex="Y">
        exmp = XMLProperties.GetXMLProperty("WaveMinTimeInState");
        Assert.AreEqual((uint) 0x6932dc06, exmp.ID);
        Assert.AreEqual("WaveMinTimeInState", exmp.Name);
        Assert.AreEqual(DBPFProperty.PropertyDataType.FLOAT32, exmp.DataType);
        Assert.IsTrue(exmp.ShowAsHex);
        Assert.AreSequenceEqual(new List<string> { "12", "0.230", "0.5", "2" }, exmp.DefaultValue);
        Assert.AreEqual((short) 4, exmp.Count);
        Assert.IsNull(exmp.Step);

        //<PROPERTY Name="Health Effectiveness vs. Distance Effect" ID="0x891b3ae6" Type="Float32" Count="-2" Default="0 100" MinValue="0" MaxValue="100" ShowAsHex="Y">
        exmp = XMLProperties.GetXMLProperty("Health Effectiveness vs. Distance Effect");
        Assert.AreEqual(0x891b3ae6, exmp.ID);
        Assert.AreEqual("Health Effectiveness vs. Distance Effect", exmp.Name);
        Assert.AreEqual(DBPFProperty.PropertyDataType.FLOAT32, exmp.DataType);
        Assert.IsTrue(exmp.ShowAsHex);
        Assert.AreSequenceEqual(new List<string> { "0", "100" }, exmp.DefaultValue);
        Assert.AreEqual((short) -2, exmp.Count);
        Assert.AreEqual("0", exmp.MinValue);
        Assert.AreEqual("100", exmp.MaxValue);
        Assert.IsNull(exmp.MaxLength);
    }

    [TestMethod]
    public void Test_GetPropertyIdFromName() {
        Assert.AreEqual((uint) 0x10, XMLProperties.GetPropertyID("Exemplar Type"));
        Assert.AreEqual((uint) 0x10, XMLProperties.GetPropertyID("ExemplarType"));
        Assert.AreEqual((uint) 0x10, XMLProperties.GetPropertyID("exemplar type"));
        Assert.AreEqual((uint) 0x10, XMLProperties.GetPropertyID("EXEMPLARTYPE"));
        Assert.AreEqual(0x879d12e7, XMLProperties.GetPropertyID("MaxSlopeAlongNetwork"));
        Assert.AreEqual((uint) 0, XMLProperties.GetPropertyID("property not found"));
    }

    [TestMethod]
    public void Test_GetPropertyFromListById() {
        XMLExemplarProperty first = XMLProperties.GetXMLProperty(0x8a2602bb);
        XMLExemplarProperty expected = XMLProperties.GetXMLProperty(0x29dd40c1);
        List<XMLExemplarProperty> properties = [first, expected];

        Assert.AreSame(expected, properties.GetXMLProperty(0x29dd40c1));
        Assert.ThrowsExactly<System.InvalidOperationException>(() => properties.GetXMLProperty(0x6932dc06));
    }   

    [TestMethod]
    public void Test_GetPropertyFromListByName() {
        XMLExemplarProperty first = XMLProperties.GetXMLProperty(0x29dd40c1);
        XMLExemplarProperty expected = XMLProperties.GetXMLProperty(0x8a2602bb);
        List<XMLExemplarProperty> properties = [first, expected];

        Assert.AreSame(expected, properties.GetXMLProperty("  iTeM buttON id  "));
        Assert.ThrowsExactly<System.InvalidOperationException>(() => properties.GetXMLProperty("WaveMinTimeInState"));
    }
}

