using System.IO;
using ImageMagick;

namespace csDBPF {
    /// <summary>
    /// An implementation of <see cref="DBPFEntry"/> for PNG entries. Object data is stored in <see cref="Image"/>.
    /// </summary>
    /// <see href="https://www.wiki.sc4devotion.com/index.php?title=PNG"/>
    public class DBPFEntryPNG : DBPFEntry {
        /// <summary>
        /// PNG image in this entry.
        /// </summary>
        public MagickImage? Image { get; private set; }


        /// <summary>
		/// Create a new instance. Use when creating a new exemplar.
		/// </summary>
		/// <param name="tgi">TGI set to assign</param>
        public DBPFEntryPNG(TGI tgi) : base(tgi) {
        }

        /// <summary>
		/// Create a new instance. Use when reading an existing image from a file.
		/// </summary>
		/// <param name="tgi">TGI object representing the entry</param>
		/// <param name="offset">Offset (location) of the entry within the DBPF file</param>
		/// <param name="size">Compressed size of data for the entry, in bytes. Uncompressed size is also temporarily set to this to this until the data is set</param>
		/// <param name="index">Entry position in the file, 0-n</param>
		/// <param name="bytes">Byte data for this entry</param>
        public DBPFEntryPNG(TGI tgi, uint offset, uint size, uint index, byte[] bytes) : base(tgi, offset, size, index, bytes) {

        }


        /// <summary>
		/// Sets the <see cref="Image"/> property from this entry's byte sequence.
		/// </summary>
		/// <remarks>
		/// Use when reading from a file.
		/// </remarks>
        public override void Decode() {
            if (IsDecoded) return;
            if (IsCompressed) {
                ByteData = QFS.Decompress(ByteData);
            }

            using var PNGImage = new MagickImage(ByteData);
            IsDecoded = true;
        }

        /// <summary>
        /// Build <see cref="DBPFEntry.ByteData"/> from the current state of <see cref="Image"/>.
        /// </summary>
		/// <param name="compress">This has no effect as PNG entries are always uncompressed</param>
        public override void Encode(bool compress = false) {
            if (Image is null) return;

            using MemoryStream ms = new MemoryStream();
            Image.Write(ms, MagickFormat.Png);
            Image.Dispose();
            ByteData = ms.ToArray();
        }


        /// <summary>
        /// Saves this image to a file.
        /// </summary>
        /// <param name="path">File path to save to</param>
        public void SaveImage(string path) {
            Image?.Write(path);
        }

        /// <summary>
        /// Set this entry's image to an image loaded from a file.
        /// </summary>
        /// <param name="path">File path to load from</param>
        public void SetImage(string path) {
            using var img = new MagickImage(new FileStream(path, FileMode.Open));
            Image = img;
        }
        /// <summary>
        /// Set this entry's image to an existing MagickImage.
        /// </summary>
        /// <param name="img">Image to use</param>
        public void SetImage(MagickImage img) {
            Image = img;
        }
    }
}
