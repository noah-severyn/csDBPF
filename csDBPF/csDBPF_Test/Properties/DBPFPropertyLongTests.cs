using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static csDBPF_Test.DBPFUnitTests;
using System;
namespace csDBPF_Test.Properties;

/// <summary>
/// Tests the static methods and properties of the <see cref="DBPFPropertyLong"/> class.
/// </summary>
[TestClass]
public class DBPFPropertyLongTests {
    [TestMethod]
    public void Test_BinaryProperties() {
        DBPFEntryEXMP entry = new DBPFEntryEXMP(DBPFTGI.EXEMPLAR, 0, 0, 0, TestArrays.decompressedentry_b);
        entry.Decode();

        DBPFProperty propb;
        DBPFPropertyLong propknown;
        Array vals;

        //Single UInt32 value
        vals = new uint[1] { 0x23 };
        propb = entry.ListOfProperties.GetValueAtIndex(0);
        propknown = new DBPFPropertyLong(DBPFProperty.PropertyDataType.UINT32, 0x23);
        Assert.AreEqual((uint) 0x10, propb.ID);
        Assert.AreEqual(0, propb.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.UINT32, propb.DataType);
        Assert.AreSequenceEqual(vals, propb.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propb.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propb.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propb.GetTypedData());

        //7 repetitions of 0 (for 8 total values of 8)
        vals = new uint[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
        propb = entry.ListOfProperties.GetValueAtIndex(2);
        propknown = new DBPFPropertyLong(DBPFProperty.PropertyDataType.UINT32, vals);
        Assert.AreEqual((uint) 0x4A0B47E0, propb.ID);
        Assert.AreEqual(8, propb.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.UINT32, propb.DataType);
        Assert.AreSequenceEqual(vals, propb.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propb.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propb.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propb.GetTypedData());

        //Single True boolean value
        vals = new bool[1] { true };
        propb = entry.ListOfProperties.GetValueAtIndex(3);
        propknown = new DBPFPropertyLong(DBPFProperty.PropertyDataType.BOOL, vals);
        Assert.AreEqual((uint) 0x4A0B47E1, propb.ID);
        Assert.AreEqual(0, propb.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.BOOL, propb.DataType);
        Assert.AreSequenceEqual(vals, propb.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propb.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propb.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propb.GetTypedData());

        //Single False boolean value
        vals = new bool[1] { false };
        propb = entry.ListOfProperties.GetValueAtIndex(4);
        propknown = new DBPFPropertyLong(DBPFProperty.PropertyDataType.BOOL, vals);
        Assert.AreEqual((uint) 0x4A0B47E2, propb.ID);
        Assert.AreEqual(0, propb.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.BOOL, propb.DataType);
        Assert.AreSequenceEqual(vals, propb.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propb.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propb.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propb.GetTypedData());

        //Single UInt32 value of 0
        vals = new uint[1] { 0 };
        propb = entry.ListOfProperties.GetValueAtIndex(5);
        propknown = new DBPFPropertyLong(DBPFProperty.PropertyDataType.UINT32, vals);
        Assert.AreEqual((uint) 0x4A0B47E3, propb.ID);
        Assert.AreEqual(0, propb.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.UINT32, propb.DataType);
        Assert.AreSequenceEqual(vals, propb.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propb.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propb.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propb.GetTypedData());

        //28 UInt32s
        vals = new uint[28] { 0x00000000, 0x70990000, 0x00000001, 0x70BC533C, 0x0000000C, 0x70BC533C, 0x0000000D, 0x70D98C79, 0x00000046, 0x70D98C79, 0x0000007F, 0x70F0C5BA, 0x00000080, 0x70FFFFFF, 0x00000081, 0x70E2F1DD, 0x000000B8, 0x70C5E3BB, 0x000000B9, 0x70A8D49A, 0x000000F2, 0x708AC679, 0x000000F3, 0x706AB758, 0x000000FE, 0x7046A836, 0x000000FF, 0x70009900 };
        propb = entry.ListOfProperties.GetValueAtIndex(6);
        propknown = new DBPFPropertyLong(DBPFProperty.PropertyDataType.UINT32, vals);
        Assert.AreEqual((uint) 0x4A0B47E4, propb.ID);
        Assert.AreEqual(28, propb.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.UINT32, propb.DataType);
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
        DBPFPropertyLong propknown;
        Array vals;

        //TODO - text property parsing: remaining single: Sint64, , , Bool, , , UInt16,
        //TODO - text property parsing: remaining multi : , , , Bool, UInt8, SInt64, UInt16,


        //1x Uint32
        vals = new uint[1] { 0x2 };
        propt = entry.ListOfProperties.GetValueAtIndex(0);
        propknown = new DBPFPropertyLong(DBPFProperty.PropertyDataType.UINT32, vals, DBPF.Encoding.Text);
        Assert.AreEqual((uint) 0x00000010, propt.ID);
        Assert.AreEqual(0, propt.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.UINT32, propt.DataType);
        Assert.AreSequenceEqual(vals, propt.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propt.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propt.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propt.GetTypedData());

        //1x Sint64
        vals = new long[1] { 0x00000000000000A9 };
        propt = entry.ListOfProperties.GetValueAtIndex(2);
        propknown = new DBPFPropertyLong(DBPFProperty.PropertyDataType.SINT64, vals, DBPF.Encoding.Text);
        Assert.AreEqual((uint) 0x099AFACD, propt.ID);
        Assert.AreEqual(0, propt.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.SINT64, propt.DataType);
        Assert.AreSequenceEqual(vals, propt.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propt.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propt.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propt.GetTypedData());

        //1x Uint8
        vals = new byte[1] { 0x01 };
        propt = entry.ListOfProperties.GetValueAtIndex(6);
        propknown = new DBPFPropertyLong(DBPFProperty.PropertyDataType.UINT8, vals, DBPF.Encoding.Text);
        Assert.AreEqual((uint) 0x27812832, propt.ID);
        Assert.AreEqual(0, propt.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.UINT8, propt.DataType);
        Assert.AreSequenceEqual(vals, propt.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propt.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propt.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propt.GetTypedData());

        //4x Sint32
        vals = new int[4] { 0x07, 0x03, 0x16, 0x00 };
        propt = entry.ListOfProperties.GetValueAtIndex(9);
        propknown = new DBPFPropertyLong(DBPFProperty.PropertyDataType.SINT32, vals, DBPF.Encoding.Text);
        Assert.AreEqual((uint) 0x27812851, propt.ID);
        Assert.AreEqual(4, propt.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.SINT32, propt.DataType);
        Assert.AreSequenceEqual(vals, propt.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propt.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propt.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propt.GetTypedData());

        //4x Uint32
        vals = new uint[4] { 0x1001, 0x2000, 0x2001, 0x13110 };
        propt = entry.ListOfProperties.GetValueAtIndex(19);
        propknown = new DBPFPropertyLong(DBPFProperty.PropertyDataType.UINT32, vals, DBPF.Encoding.Text);
        Assert.AreEqual(0xAA1DD396, propt.ID);
        Assert.AreEqual(4, propt.NumberOfReps);
        Assert.AreEqual(DBPFProperty.PropertyDataType.UINT32, propt.DataType);
        Assert.AreSequenceEqual(vals, propt.GetTypedData());
        Assert.AreEqual(propknown.NumberOfReps, propt.NumberOfReps);
        Assert.AreEqual(propknown.DataType, propt.DataType);
        Assert.AreSequenceEqual(propknown.GetTypedData(), propt.GetTypedData());
    }
}
