using csDBPF;
using Microsoft.VisualStudio.TestTools.UnitTesting;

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
        var img1 = fsh1.Image;
        img1.SaveAsPng("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\img1.png");


        DBPFFile file2 = new DBPFFile("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\ALN_Dirt_Path_Textures.dat");
        DBPFEntryFSH fsh2 = (DBPFEntryFSH) file2.GetEntry(0);
        fsh2.Decode();
        var img2 = fsh2.Image;
        img2.SaveAsPng("C:\\source\\repos\\csDBPF\\csDBPF\\csDBPF_Test\\Test Files\\img2.png");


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
