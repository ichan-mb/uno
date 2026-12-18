using System;
using System.IO;
using NUnit.Framework;
using Uno.Native.ImageLoader.Linux;

namespace Uno.Native.ImageLoader.Tests
{
    public class LinuxDecoderTests
    {
        static DecodedImage Decode(byte[] png)
        {
            try
            {
                return LinuxDecoder.Decode(png);
            }
            catch (ImageDecodeException e) when (e.Message.Contains("was not found"))
            {
                Assert.Ignore(e.Message);
                throw;
            }
        }

        [Test]
        public void RgbaPngKeepsStraightAlpha()
        {
            var px = new byte[] { 200, 100, 50, 255, 200, 100, 50, 128, 10, 20, 30, 0, 255, 255, 255, 255 };
            var img = Decode(ImageDecoderTests.Png(2, 2, 6, px));
            Assert.AreEqual(ImagePixelFormat.RGBA8888, img.PixelFormat);
            Assert.AreEqual(2, img.Width);
            Assert.AreEqual(2, img.Height);
            Assert.AreEqual(px.Length, img.Data.Length);
            for (int i = 0; i < 8; i++)
                Assert.That(img.Data[i], Is.EqualTo(px[i]).Within(1));
        }

        [Test]
        public void RgbPngHasNoAlphaChannel()
        {
            var px = new byte[] { 1, 2, 3, 4, 5, 6 };
            var img = Decode(ImageDecoderTests.Png(2, 1, 2, px));
            Assert.AreEqual(ImagePixelFormat.RGB888, img.PixelFormat);
            CollectionAssert.AreEqual(px, img.Data);
        }

        [Test]
        public void GreyPngIsLuminance()
        {
            var px = new byte[] { 0, 64, 128, 255 };
            var img = Decode(ImageDecoderTests.Png(2, 2, 0, px));
            Assert.AreEqual(ImagePixelFormat.L8, img.PixelFormat);
            CollectionAssert.AreEqual(px, img.Data);
        }

        [Test]
        public void GreyAlphaPngIsLuminanceAlpha()
        {
            var px = new byte[] { 100, 255, 100, 128, 50, 255, 255, 0 };
            var img = Decode(ImageDecoderTests.Png(2, 2, 4, px));
            Assert.AreEqual(ImagePixelFormat.LA88, img.PixelFormat);
            CollectionAssert.AreEqual(px, img.Data);
        }

        [Test]
        public void JpegDecodesToRgb()
        {
            JpegFixtures.AssertRedOverBlue(Decode(JpegFixtures.RedOverBlue));
        }

        [Test]
        public void GreyJpegIsLuminance()
        {
            JpegFixtures.AssertGrey(Decode(JpegFixtures.Grey));
        }

        [Test]
        public void InvalidDataThrows()
        {
            Assert.Throws<ImageDecodeException>(() => LinuxDecoder.Decode(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }));
        }
    }
}
