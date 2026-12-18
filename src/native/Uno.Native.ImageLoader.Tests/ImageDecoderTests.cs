using System;
using System.IO;
using System.IO.Compression;
using NUnit.Framework;

namespace Uno.Native.ImageLoader.Tests
{
    public class ImageDecoderTests
    {
        internal static byte[] Png(int width, int height, int colorType, byte[] pixels)
        {
            var channels = colorType == 0 ? 1 : colorType == 4 ? 2 : colorType == 2 ? 3 : 4;
            var raw = new MemoryStream();
            for (int y = 0; y < height; y++)
            {
                raw.WriteByte(0);
                raw.Write(pixels, y * width * channels, width * channels);
            }

            var idat = new MemoryStream();
            using (var z = new ZLibStream(idat, CompressionLevel.Optimal, true))
                z.Write(raw.ToArray());

            var ihdr = new MemoryStream();
            WriteInt(ihdr, width);
            WriteInt(ihdr, height);
            ihdr.Write(new byte[] { 8, (byte) colorType, 0, 0, 0 });

            var png = new MemoryStream();
            png.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
            Chunk(png, "IHDR", ihdr.ToArray());
            Chunk(png, "IDAT", idat.ToArray());
            Chunk(png, "IEND", new byte[0]);
            return png.ToArray();
        }

        static void WriteInt(Stream s, uint v)
        {
            s.Write(new[] { (byte) (v >> 24), (byte) (v >> 16), (byte) (v >> 8), (byte) v });
        }

        static void WriteInt(Stream s, int v) => WriteInt(s, (uint) v);

        static void Chunk(Stream s, string type, byte[] data)
        {
            WriteInt(s, data.Length);
            var body = new byte[4 + data.Length];
            for (int i = 0; i < 4; i++) body[i] = (byte) type[i];
            Array.Copy(data, 0, body, 4, data.Length);
            s.Write(body);
            WriteInt(s, Crc(body));
        }

        static uint Crc(byte[] data)
        {
            uint c = 0xFFFFFFFF;
            foreach (var b in data)
            {
                c ^= b;
                for (int k = 0; k < 8; k++)
                    c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
            }
            return ~c;
        }

        [Test]
        public void RgbaPngKeepsStraightAlpha()
        {
            var px = new byte[] { 200, 100, 50, 255, 200, 100, 50, 128, 10, 20, 30, 0, 255, 255, 255, 255 };
            var img = ImageDecoder.Decode(Png(2, 2, 6, px));
            Assert.AreEqual(ImagePixelFormat.RGBA8888, img.PixelFormat);
            Assert.AreEqual(2, img.Width);
            Assert.AreEqual(2, img.Height);
            CollectionAssert.AreEqual(new byte[] { 200, 100, 50, 255 }, img.Data[0..4]);
            for (int i = 0; i < 3; i++)
                Assert.That(img.Data[4 + i], Is.EqualTo(px[4 + i]).Within(1));
            Assert.AreEqual(128, img.Data[7]);
            Assert.AreEqual(0, img.Data[11]);
            CollectionAssert.AreEqual(new byte[] { 255, 255, 255, 255 }, img.Data[12..16]);
        }

        [Test]
        public void RgbPngHasNoAlphaChannel()
        {
            var px = new byte[] { 1, 2, 3, 4, 5, 6 };
            var img = ImageDecoder.Decode(Png(2, 1, 2, px));
            Assert.AreEqual(ImagePixelFormat.RGB888, img.PixelFormat);
            CollectionAssert.AreEqual(px, img.Data);
        }

        [Test]
        public void GreyPngIsLuminance()
        {
            var px = new byte[] { 0, 64, 128, 255 };
            var img = ImageDecoder.Decode(Png(2, 2, 0, px));
            Assert.AreEqual(ImagePixelFormat.L8, img.PixelFormat);
            for (int i = 0; i < px.Length; i++)
                Assert.That(img.Data[i], Is.EqualTo(px[i]).Within(1));
        }

        [Test]
        public void GreyAlphaPngIsLuminanceAlpha()
        {
            var px = new byte[] { 100, 255, 100, 255, 50, 255, 255, 255 };
            var img = ImageDecoder.Decode(Png(2, 2, 4, px));
            Assert.AreEqual(ImagePixelFormat.LA88, img.PixelFormat);
            Assert.AreEqual(8 / 2 * 2, img.Data.Length);
        }

        [Test]
        public void RowsAreTopToBottom()
        {
            var px = new byte[] { 255, 0, 0, 255, 0, 0, 255, 255 };
            var img = ImageDecoder.Decode(Png(1, 2, 6, px));
            CollectionAssert.AreEqual(new byte[] { 255, 0, 0, 255 }, img.Data[0..4]);
            CollectionAssert.AreEqual(new byte[] { 0, 0, 255, 255 }, img.Data[4..8]);
        }

        [Test]
        public void JpegDecodesToRgb()
        {
            var jpeg = Convert.FromBase64String(
                "/9j/4AAQSkZJRgABAQEASABIAAD/2wBDAP//////////////////////////////////////////////////////////////////////////////////////wgALCAABAAEBAREA/8QAFBABAAAAAAAAAAAAAAAAAAAAAP/aAAgBAQABPxA=");
            var img = ImageDecoder.Decode(jpeg);
            Assert.AreEqual(1, img.Width);
            Assert.AreEqual(1, img.Height);
        }

        [Test]
        public void InvalidDataThrows()
        {
            Assert.Throws<ImageDecodeException>(() => ImageDecoder.Decode(new byte[] { 1, 2, 3, 4, 5 }));
            Assert.Throws<ImageDecodeException>(() => ImageDecoder.Decode(new byte[0]));
        }
    }
}
