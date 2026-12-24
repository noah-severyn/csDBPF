using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace csDBPF_Test;
/// <summary>
/// Test the <see cref="DBPFTGI"/> class and its methods.
/// </summary>
[TestClass]
public class DBPFTGITests {
    [TestMethod]
    public void Test_CreateFromUints() {
        TGI tgi1 = new TGI(0x6534284a, 0, 0);
        Assert.AreEqual<uint>(0x6534284a, tgi1.TypeID);
        Assert.AreNotEqual<uint>(0, tgi1.GroupID);
        Assert.AreNotEqual<uint>(0, tgi1.InstanceID);

        TGI tgi2 = DBPFTGI.EXEMPLAR_AVENUE;
        Assert.AreEqual<uint>(0x6534284A, tgi2.TypeID);
        Assert.AreEqual<uint>(0xCB730FAC, tgi2.GroupID);
        Assert.AreEqual<uint>(0, tgi2.InstanceID);
        Assert.AreEqual("EXMP", tgi2.GetEntryType());
        Assert.AreEqual("EXEMPLAR_AVENUE", tgi2.GetEntryDetail());

        Assert.AreEqual(tgi1.TypeID, tgi2.TypeID);
        Assert.AreNotEqual(tgi1.GroupID, tgi2.GroupID);
        Assert.AreNotEqual(tgi1.InstanceID, tgi2.InstanceID);

        TGI tgi3 = DBPFTGI.LUA;
        Assert.AreEqual<uint>(0xCA63E2A3, tgi3.TypeID);
        Assert.AreEqual<uint>(0x4A5E8EF6, tgi3.GroupID);
        Assert.AreEqual<uint>(0, tgi3.InstanceID);
        Assert.AreEqual("LUA", tgi3.GetEntryType());
        Assert.AreEqual("LUA", tgi3.GetEntryDetail());
    }

    [TestMethod]
    public void Test_CreateFromTGI() {
        TGI tgi1 = new TGI(DBPFTGI.EXEMPLAR);
        Assert.AreEqual<uint>(0x6534284a, tgi1.TypeID);
        Assert.AreNotEqual<uint>(0, tgi1.GroupID);
        Assert.AreNotEqual<uint>(0, tgi1.InstanceID);

        TGI tgi2 = new TGI(DBPFTGI.INI);
        Assert.AreEqual((uint) 0, tgi2.TypeID);
        Assert.AreEqual(0x8a5971c5, tgi2.GroupID);
        Assert.AreNotEqual<uint>(0, tgi2.InstanceID);

        TGI tgi3 = new TGI(DBPFTGI.LUA);
        Assert.AreEqual<uint>(0xCA63E2A3, tgi3.TypeID);
        Assert.AreEqual<uint>(0x4A5E8EF6, tgi3.GroupID);
        Assert.AreNotEqual<uint>(0, tgi3.InstanceID);
    }

    [TestMethod]
    public void Test_CreateFromString() {
        string s1 = "0x5ad0e817 0x5283112c 0x00030000";
        string s2 = "0x6534284a-0xbf3fbe81-0xe1278c85";
        string s3 = "0x5ad0e817_____0x7c051bc2_____0x00030000";
        string s4 = "0x6534284a, 0xbf3fbe81, 0x6208ab6f";
        string s5 = "0x5ad0 0x5 0x003";

        Assert.IsTrue(new TGI(0x5ad0e817, 0x5283112c, 0x00030000).Equals(new TGI(s1)));
        Assert.IsTrue(new TGI(0x6534284a, 0xbf3fbe81, 0xe1278c85).Equals(new TGI(s2)));
        Assert.IsTrue(new TGI(0x5ad0e817, 0x7c051bc2, 0x00030000).Equals(new TGI(s3)));
        Assert.IsTrue(new TGI(0x6534284a, 0xbf3fbe81, 0x6208ab6f).Equals(new TGI(s4)));
        Assert.IsTrue(new TGI(0x5ad0, 0x5, 0x3).Equals(new TGI(s5)));

    }


    [TestMethod]
    public void Test_ToString() {
        TGI tgi1 = new TGI(0x6534284a, 0, 1000001);
        Assert.AreEqual($"0x6534284a, {DBPFUtil.ToHexString(tgi1.GroupID)}, 0x000f4241", tgi1.ToString());
        tgi1 = new TGI(100, 100, 100);
        Assert.AreEqual("0x00000064, 0x00000064, 0x00000064", tgi1.ToString());
    }


    [TestMethod]
    public void Test_Equals() {
        TGI tgi1 = new TGI(0, 0, 0);
        TGI tgi2 = new TGI(0, 0, 0);
        TGI tgi3 = new TGI(0xe86b1eef, 0xe86b1eef, 0x286b1f03);
        TGI tgi4 = new TGI(0xe86b1eef, 0xe86b1eef, 0x286b1f03);

        Assert.AreNotEqual(tgi1, tgi2);
        Assert.IsFalse(tgi1.Equals(tgi2));
        Assert.IsFalse(tgi2.Equals(tgi1));

        Assert.AreEqual(tgi3, tgi4);
        Assert.IsTrue(tgi3.Equals(tgi4));
        Assert.IsTrue(tgi4.Equals(tgi3));

        Assert.AreNotEqual(tgi2, tgi3);
        Assert.IsFalse(tgi1.Equals(tgi3));
        Assert.IsFalse(tgi3.Equals(tgi1));

        Assert.IsFalse(tgi1.Equals("string"));
        Assert.IsFalse(tgi1.Equals(0));
    }


    [TestMethod]
    public void Test_Matches() {
        Assert.IsTrue(DBPFTGI.BLANKTGI.Matches(DBPFTGI.BLANKTGI));
        Assert.IsTrue(DBPFTGI.EXEMPLAR.Matches(DBPFTGI.EXEMPLAR));
        Assert.IsTrue(DBPFTGI.EXEMPLAR_RAIL.Matches(DBPFTGI.EXEMPLAR_RAIL));
        Assert.IsTrue(DBPFTGI.EXEMPLAR_RAIL.Matches(DBPFTGI.EXEMPLAR));
        Assert.IsFalse(DBPFTGI.EXEMPLAR.Matches(DBPFTGI.EXEMPLAR_RAIL));

        TGI tgi_exemplar = new TGI(0x6534284a, 0, 0);
        TGI tgi_exemplarRail = new TGI(0x6534284a, 0xe8347989, 0);
        TGI tgi_exemplarRail2 = new TGI(0x6534284a, 0xe8347989, 0x1ab4e56a);

        Assert.IsTrue(tgi_exemplar.Matches(DBPFTGI.EXEMPLAR));
        Assert.IsTrue(tgi_exemplarRail.Matches(DBPFTGI.EXEMPLAR_RAIL));
        Assert.IsTrue(tgi_exemplarRail2.Matches(DBPFTGI.EXEMPLAR_RAIL));
        Assert.IsTrue(tgi_exemplarRail2.Matches(DBPFTGI.EXEMPLAR));
        Assert.IsFalse(tgi_exemplar.Matches(DBPFTGI.COHORT));
        Assert.IsTrue(tgi_exemplar.Matches(DBPFTGI.BLANKTGI));
        Assert.IsFalse(tgi_exemplar.Matches(DBPFTGI.PNG));
    }


    [TestMethod]
    public void Test_MatchesAnyKnown() {
        TGI tgi_blank = new TGI(0, 0, 0);
        TGI tgi_exemplar = new TGI(0x6534284a, 0, 0);
        TGI tgi_exemplarRail = new TGI(0x6534284a, 0xe8347989, 0);
        TGI tgi_exemplarRail2 = new TGI(0x6534284a, 0xe8347989, 0x1ab4e56a);
        TGI tgi_PNG_Icon = new TGI(0x856ddbac, 0x6a386d26, 0x1ab4e56f);
        TGI tgi_PNG = new TGI(0x856ddbac, 0x6a386d27, 0x1ab4e56f);

        TGI returned = tgi_blank.MatchesAnyKnown();
        Assert.AreEqual(DBPFTGI.BLANKTGI, returned);
        Assert.AreEqual("BLANK", returned.GetEntryType());

        returned = tgi_exemplar.MatchesAnyKnown();
        Assert.AreEqual(DBPFTGI.EXEMPLAR, returned);
        Assert.AreEqual("EXMP", returned.GetEntryType());
        Assert.AreEqual("EXEMPLAR", returned.GetEntryDetail());

        returned = tgi_exemplarRail.MatchesAnyKnown();
        Assert.AreEqual("EXMP", returned.GetEntryType());
        Assert.AreEqual("EXEMPLAR_RAIL", returned.GetEntryDetail());

        returned = tgi_exemplarRail2.MatchesAnyKnown();
        Assert.AreEqual("EXMP", returned.GetEntryType());
        Assert.AreEqual("EXEMPLAR_RAIL", returned.GetEntryDetail());

        returned = tgi_PNG_Icon.MatchesAnyKnown();
        Assert.AreEqual("PNG", returned.GetEntryType());
        Assert.AreEqual("PNG_ICON", returned.GetEntryDetail());

        returned = tgi_PNG.MatchesAnyKnown();
        Assert.AreEqual("PNG", returned.GetEntryType());
        Assert.AreEqual("PNG", returned.GetEntryDetail());
    }


    [TestMethod]
    public void Test_RandomizeGroupOrInstance() {
        TGI tgi1 = new TGI(DBPFTGI.EXEMPLAR);
        tgi1.RandomizeInstance();
        tgi1.RandomizeGroup();
        Assert.AreEqual(DBPFTGI.EXEMPLAR.GetEntryType(), tgi1.GetEntryType());

        TGI tgi2 = new TGI(DBPFTGI.EXEMPLAR_ROAD);
        tgi2.RandomizeInstance();
        Assert.AreEqual(DBPFTGI.EXEMPLAR_ROAD.GetEntryType(), tgi2.GetEntryType());
        tgi2.RandomizeGroup();
        Assert.AreEqual(DBPFTGI.EXEMPLAR_ROAD.GetEntryType(), tgi2.GetEntryType());
        Assert.AreNotEqual(DBPFTGI.EXEMPLAR_ROAD.GetEntryDetail(), tgi2.GetEntryDetail());
        Assert.AreEqual(DBPFTGI.EXEMPLAR.GetEntryType(), tgi2.GetEntryType());

        uint group = tgi2.GroupID;
        tgi2.RandomizeGroup();
        Assert.AreNotEqual(group, tgi2.GroupID);
    }
}
