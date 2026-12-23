using System.IO;
using csDBPF;
using ImageMagick;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace csDBPF_Test.Entries;

/// <summary>
/// Test the <see cref="DBPFEntryPNG"/> class and its methods.
/// </summary>
[TestClass]
public class PngEntryTests: IEntryTests {
    [TestMethod]
    public void Test_Decode() {
        DBPFFile dbpf = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\Jigsaw 2010 tilesets.dat");
        Assert.AreEqual(8, dbpf.CountEntries());

        DBPFEntryPNG pngentry1 = (DBPFEntryPNG) dbpf.GetEntry(4);
        pngentry1.Decode();
        MagickImage png1 = new MagickImage("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\Jigsaw 2010 tilesets 1.png");
        Assert.AreEqual(png1.Depth, pngentry1.Image.Depth);
        Assert.AreEqual(png1.Height, pngentry1.Image.Height);
        Assert.AreEqual(png1.Width, pngentry1.Image.Width);

        string expectedURI = png1.ToBase64(png1.Format);
        string actualURI = pngentry1.Image.ToBase64(pngentry1.Image.Format);
        Assert.AreEqual(expectedURI, actualURI);
    }

    [TestMethod]
    public void Test_SaveImage() {
        DBPFFile dbpf = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\Jigsaw 2010 tilesets.dat");
        DBPFEntryPNG pngentry = (DBPFEntryPNG) dbpf.GetEntry(4);
        pngentry.Decode();

        string path = "C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\testsave.png";
        pngentry.SaveImage(path);
        Assert.IsTrue(File.Exists(path));
        File.Delete(path);
    }

    [TestMethod]
    public void Test_SetImage() {
        DBPFFile dbpf = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\Jigsaw 2010 tilesets.dat");
        DBPFEntryPNG pngentry = (DBPFEntryPNG) dbpf.GetEntry(4);
        pngentry.Decode();

        string path2 = "C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\Jigsaw 2010 tilesets 2.png";
        string path3 = "C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\Jigsaw 2010 tilesets 3.png";

        var target = new MagickImage(path2);
        Assert.AreNotEqual(target.ToBase64(target.Format), pngentry.Image.ToBase64(pngentry.Image.Format));
        pngentry.SetImage(target);
        Assert.AreEqual(target.ToBase64(target.Format), pngentry.Image.ToBase64(pngentry.Image.Format));

        target = new MagickImage(path3);
        Assert.AreNotEqual(target.ToBase64(target.Format), pngentry.Image.ToBase64(pngentry.Image.Format));
        pngentry.SetImage(path3);
        Assert.AreEqual(target.ToBase64(target.Format), pngentry.Image.ToBase64(pngentry.Image.Format));
    }

    [TestMethod]
    public void Test_Encode() {
        DBPFFile dbpf = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\Jigsaw 2010 tilesets.dat");
        DBPFEntryPNG pngentry = (DBPFEntryPNG) dbpf.GetEntry(4);
        pngentry.Decode();

        var targetimg = new MagickImage("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\Jigsaw 2010 tilesets 1.png");
        DBPFEntryPNG target = new DBPFEntryPNG(DBPFTGI.PNG);
        target.SetImage(targetimg);
        target.Encode();
        pngentry.Encode();
        Assert.AreSequenceEqual(target.ByteData, pngentry.ByteData);
    }
}
