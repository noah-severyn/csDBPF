using System;
using System.IO;
using System.Linq;
using csDBPF;
using ImageMagick;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static csDBPF.DBPFEntryFSH;

namespace csDBPF_Test.Entries;

/// <summary>
/// Test the <see cref="DBPFEntryFSH"/> class and its methods.
/// </summary>
[TestClass]
public class FshEntryTests: IEntryTests {
    [TestMethod]
    public void Test_Decode() {
        DBPFFile file1 = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\b62- blue cart corral v.1.0-0x5ad0e817_0xf00f7c4_0x2580000.SC4Model");
        DBPFEntryFSH fsh1 = (DBPFEntryFSH) file1.GetEntry(1);
        fsh1.Decode();
        using var img1 = fsh1.Image;
        img1.Write("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\img1.png");


        DBPFFile file2 = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\ALN_Dirt_Path_Textures.dat");
        DBPFEntryFSH fsh2 = (DBPFEntryFSH) file2.GetEntry(0);
        fsh2.Decode();
        using var img2 = fsh2.Image;
        img2.Write("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\img2.png");


        var file3 = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\DiegoDL-432ParkAvenue-LM-DN.SC4Model");
        var entries = file3.ListOfEntries.Where(e => e.MatchesEntryType(DBPFTGI.FSH));

        foreach (DBPFEntryFSH entry in entries.Cast<DBPFEntryFSH>()) {
            entry.Decode();
            foreach (var fshEntry in entry.Entries) {
                foreach (var mipmap in fshEntry.Mipmaps) {
                    var width = mipmap.Width;
                    var height = mipmap.Height;
                    mipmap.Decompress();
                    Assert.HasCount(width * height * 4, mipmap.Bitmap);
                }
            }
        }
    }

    [Ignore]
    [TestMethod]
    public void Test_Encode() {

    }





    [TestMethod]
    public void ToImage_ImportsRgbaPixelsAndCanBeCalledTwice() {
        var data = new FSHImageData(BitmapType.ThirtyTwoBit, 2, 2, [
            128, 10, 20, 30, 255, 40, 50, 60,
            0, 70, 80, 90, 64, 100, 110, 120
        ]);
        byte[] expected = [10, 20, 30, 128, 40, 50, 60, 255, 70, 80, 90, 0, 100, 110, 120, 64];

        using var first = data.ToImage();
        using var second = data.ToImage();
        using var firstPixels = first.GetPixels();
        using var secondPixels = second.GetPixels();
        Assert.AreEqual(2u, first.Width);
        Assert.AreEqual(2u, first.Height);
        Assert.AreSequenceEqual(expected, firstPixels.ToByteArray(PixelMapping.RGBA));
        Assert.AreSequenceEqual(expected, secondPixels.ToByteArray(PixelMapping.RGBA));
    }

    [TestMethod]
    public void ToImage_ImportsOpaque24BitPixels() {
        var data = new FSHImageData(BitmapType.TwentyFourBit, 2, 1, [1, 2, 3, 10, 20, 30]);

        using var image = data.ToImage();
        using var pixels = image.GetPixels();
        Assert.AreSequenceEqual(new byte[] { 1, 2, 3, 255, 10, 20, 30, 255 }, pixels.ToByteArray(PixelMapping.RGBA));
    }

    [TestMethod]
    public void ToImage_ImportsDxt1BgraPixels() {
        var data = new FSHImageData(BitmapType.DXT1, 4, 4, [0x00, 0xf8, 0x00, 0x00, 0, 0, 0, 0]);
        byte[] expected = new byte[4 * 4 * 4];
        for (int i = 0; i < expected.Length; i += 4) {
            expected[i] = 255;
            expected[i + 3] = 255;
        }

        using var image = data.ToImage();
        using var pixels = image.GetPixels();
        Assert.AreSequenceEqual(expected, pixels.ToByteArray(PixelMapping.RGBA));
    }

    [TestMethod]
    public void ToImage_ImportsDxt3BgraPixelsAndAlpha() {
        var data = new FSHImageData(BitmapType.DXT3, 4, 4, [
            0x80, 0x80, 0x80, 0x80, 0x80, 0x80, 0x80, 0x80,
            0x1f, 0x00, 0x00, 0x00, 0, 0, 0, 0
        ]);
        byte[] expected = new byte[4 * 4 * 4];
        for (int i = 0; i < expected.Length; i += 4) {
            expected[i + 2] = 255;
            expected[i + 3] = (byte) ((i / 4 % 2 == 0) ? 0 : 136);
        }

        using var image = data.ToImage();
        using var pixels = image.GetPixels();
        Assert.AreSequenceEqual(expected, pixels.ToByteArray(PixelMapping.RGBA));
    }

    [TestMethod]
    public void ToImage_RejectsInsufficientBitmapData() {
        var data = new FSHImageData(BitmapType.TwentyFourBit, 2, 1, [1, 2, 3]);
        Assert.ThrowsExactly<InvalidDataException>(() => data.ToImage());
    }

    [TestMethod]
    public void ToImage_RejectsMissingData() {
        var data = new FSHImageData(BitmapType.ThirtyTwoBit, 1, 1, []);
        Assert.ThrowsExactly<InvalidOperationException>(() => data.ToImage());
    }

    [TestMethod]
    public void ToImage_RejectsInvalidDimensionsBeforeDecompression() {
        var zeroWidth = new FSHImageData(BitmapType.DXT1, 0, 4, [0]);
        var oversized = new FSHImageData(BitmapType.DXT1, int.MaxValue, int.MaxValue, [0]);
        Assert.ThrowsExactly<InvalidDataException>(() => zeroWidth.ToImage());
        Assert.ThrowsExactly<InvalidDataException>(() => oversized.ToImage());
    }
}

//it('decompresses a grayscale 8-bit FSH', async function() {

// let file = resource('fsh/0x7b.fsh');
// let buffer = await fs.readFile(file);
// let fsh = new FSH().parse(buffer);
// let data = fsh.entries[0].image.decompress();
// for (let i = 0; i < data.length; i += 4) {
//  expect(data[i]).to.equal(data[i+1]);
//  expect(data[i]).to.equal(data[i+2]);
//  expect(data[i+3]).to.equal(0xff);
// }

//});

//it('decompresses a 32-bit A8R8G8B8 bitmap', async function() {

// let file = resource('fsh/0x7d.fsh');
// let buffer = await fs.readFile(file);
// let fsh = new FSH().parse(buffer);
// let bitmap = fsh.entries[0].image.decompress();
// expect(bitmap).to.eql(new Uint8Array([
//  0, 0, 0xff, 0,
//  0, 0, 0xff, 0,
//  0, 0, 0xff, 0,
//  0, 0, 0xff, 0,
// ]));

//});

//it('decompresses a 24-bit R8G8B8 bitmap', async function() {

// let file = resource('fsh/0x7f.fsh');
// let buffer = await fs.readFile(file);
// let fsh = new FSH().parse(buffer);
// let bitmap = fsh.entries[0].image.decompress();
// expect(bitmap).to.eql(new Uint8Array([
//  0, 0, 0, 0xff,
//  0, 0, 0, 0xff,
//  0, 0, 0, 0xff,
//  0, 0, 0, 0xff,
// ]));

//});
