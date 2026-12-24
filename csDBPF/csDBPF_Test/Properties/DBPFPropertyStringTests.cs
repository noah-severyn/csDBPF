using System;
using System.Linq;
using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static csDBPF_Test.DBPFUnitTests;

namespace csDBPF_Test.Properties;

/// <summary>
/// Tests the static methods and properties of the <see cref="DBPFPropertyString"/> class.
/// </summary>
[TestClass]
public class DBPFPropertyStringTests {
    [TestMethod]
    public void Test_BinaryProperties() {
        DBPFEntryEXMP entry = new DBPFEntryEXMP(DBPFTGI.EXEMPLAR, 0, 0, 0, TestArrays.decompressedentry_b);
        entry.Decode();

        //byte[] byteparks = [0x50, 0x61, 0x72, 0x6B, 0x73];
        string stringparks = "Parks";
        //byte[] byteparksaura = [0x50, 0x61, 0x72, 0x6b, 0x73, 0x20, 0x41, 0x75, 0x72, 0x61];
        string stringparksaura = "Parks Aura";
        //byte[] bytedataviewparksaura = [0x44, 0x61, 0x74, 0x61, 0x56, 0x69, 0x65, 0x77, 0x3A, 0x20, 0x50, 0x61, 0x72, 0x6B, 0x73, 0x20, 0x41, 0x75, 0x72, 0x61];
        string stringdataviewparksaura = "DataView: Parks Aura";

        //Test a property read from file		
        DBPFProperty propb = entry.ListOfProperties.GetValueAtIndex(1);
        Assert.AreEqual((uint) 0x20, propb.ID);
        Assert.AreEqual(20, propb.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.STRING, propb.DataType);
        Assert.AreSequenceEqual(stringdataviewparksaura.ToArray(), propb.GetTypedData());

        //Compare to property with known values
        DBPFPropertyString knownprop = new DBPFPropertyString(stringdataviewparksaura) {
            ID = 0x20
        };
        Assert.AreEqual(knownprop.ID, propb.ID);
        Assert.AreEqual(knownprop.NumberOfReps, propb.NumberOfReps);
        Assert.AreEqual(knownprop.DataType, propb.DataType);
        Assert.AreSequenceEqual(knownprop.GetTypedData(), propb.GetTypedData());
        Assert.AreEqual(knownprop.ToString(), propb.ToString());

        //Check for no differences between values and valuesDecoded when each is changed
        propb.SetTypedData(stringparksaura.ToArray());
        Assert.AreSequenceEqual(stringparksaura.ToArray(), propb.GetTypedData());
        Assert.AreEqual(stringparksaura.Length, propb.NumberOfReps);
        propb.SetTypedData(stringparks.ToArray());
        Assert.AreSequenceEqual(stringparks.ToArray(), propb.GetTypedData());
        Assert.AreEqual(stringparks.Length, propb.NumberOfReps);
    }

    [TestMethod]
    public void Test_TextProperties() {
        DBPFEntryEXMP entry = new DBPFEntryEXMP(DBPFTGI.EXEMPLAR, 0, 0, 0, TestArrays.notcompressedentry_t);
        entry.Decode();

        DBPFProperty propt;
        DBPFPropertyString propknown;

        //1x String
        string val = "B62-CS$_Albertsons_60s_Grocery v 1.1";
        propt = entry.ListOfProperties.GetValueAtIndex(1);
        Assert.AreEqual(DBPFProperty.PropertyDataType.STRING, propt.DataType);
        Assert.AreEqual(1, propt.NumberOfReps);
        Assert.AreEqual(val, new string((ReadOnlySpan<char>) (char[]) propt.GetTypedData()));
        propknown = new DBPFPropertyString(val, DBPF.Encoding.Text);
        Assert.AreEqual(propknown.NumberOfReps, propt.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propt.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propt.GetTypedData());
    }
}