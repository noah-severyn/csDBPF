using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static csDBPF_Test.DBPFUnitTests;

namespace csDBPF_Test.Properties;

/// <summary>
/// Tests the static methods and properties of the <see cref="DBPFPropertyFloat"/> class.
/// </summary>
[TestClass]
public class DBPFPropertyFloatTests {
    [TestMethod]
    public void Test_BinaryProperties() {
        DBPFEntryEXMP entry = new DBPFEntryEXMP(DBPFTGI.EXEMPLAR, 0, 0, 0, TestArrays.decompressedentry2_b);
        entry.Decode();

        DBPFProperty propb;
        DBPFPropertyFloat propknown;
        float[] vals;

        //5 floats
        vals = [6000f, 1024f, 288f, 48f, 16f];
        propb = entry.ListOfProperties.GetValueAtIndex(4);
        propknown = new DBPFPropertyFloat(vals);
        Assert.AreEqual((uint) 0x8A020202, propb.ID);
        Assert.AreEqual(5, propb.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.FLOAT32, propb.DataType);
        Assert.AreSequenceEqual(vals, propb.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propb.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propb.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propb.GetTypedData());
    }

    [TestMethod]
    public void Test_TextProperties() {
        DBPFEntryEXMP entry = new DBPFEntryEXMP(DBPFTGI.EXEMPLAR, 0, 0, 0, TestArrays.notcompressedentry_t);
        entry.Decode();

        DBPFProperty propt;
        DBPFPropertyFloat propknown;
        float[] vals;

        //3x Float32
        vals = [81.589798f, 13.947300f, 39.442501f];
        propt = entry.ListOfProperties.GetValueAtIndex(3);
        propknown = new DBPFPropertyFloat(vals, DBPF.Encoding.Text);
        Assert.AreEqual<uint>(0x27812810, propt.ID);
        Assert.AreEqual(3, propt.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.FLOAT32, propt.DataType);
        Assert.AreSequenceEqual(vals, propt.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propt.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propt.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propt.GetTypedData());

        //1x Float32
        vals = [0.5f];
        propt = entry.ListOfProperties.GetValueAtIndex(4);
        propknown = new DBPFPropertyFloat(0.5f, DBPF.Encoding.Text);
        Assert.AreEqual<uint>(0x27812811, propt.ID);
        Assert.AreEqual(1, propt.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.FLOAT32, propt.DataType);
        Assert.AreSequenceEqual(vals, propt.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propt.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propt.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propt.GetTypedData());
    }
}
