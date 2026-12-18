using System;
using NUnit.Framework;

namespace Uno.Native.ImageLoader.Tests
{
    static class JpegFixtures
    {
        public static readonly byte[] RedOverBlue = Convert.FromBase64String(
            "/9j/4AAQSkZJRgABAQAAAQABAAD/2wBDAAIBAQEBAQIBAQECAgICAgQDAgICAgUEBAMEBgUGBgYFBgYGBwkIBgcJBwYGCAsICQoKCgoKBggLDAsKDAkKCgr/2wBDAQICAgICAgUDAwUKBwYHCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgr/wAARCAAQABADASIAAhEBAxEB/8QAHwAAAQUBAQEBAQEAAAAAAAAAAAECAwQFBgcICQoL/8QAtRAAAgEDAwIEAwUFBAQAAAF9AQIDAAQRBRIhMUEGE1FhByJxFDKBkaEII0KxwRVS0fAkM2JyggkKFhcYGRolJicoKSo0NTY3ODk6Q0RFRkdISUpTVFVWV1hZWmNkZWZnaGlqc3R1dnd4eXqDhIWGh4iJipKTlJWWl5iZmqKjpKWmp6ipqrKztLW2t7i5usLDxMXGx8jJytLT1NXW19jZ2uHi4+Tl5ufo6erx8vP09fb3+Pn6/8QAHwEAAwEBAQEBAQEBAQAAAAAAAAECAwQFBgcICQoL/8QAtREAAgECBAQDBAcFBAQAAQJ3AAECAxEEBSExBhJBUQdhcRMiMoEIFEKRobHBCSMzUvAVYnLRChYkNOEl8RcYGRomJygpKjU2Nzg5OkNERUZHSElKU1RVVldYWVpjZGVmZ2hpanN0dXZ3eHl6goOEhYaHiImKkpOUlZaXmJmaoqOkpaanqKmqsrO0tba3uLm6wsPExcbHyMnK0tPU1dbX2Nna4uPk5ebn6Onq8vP09fb3+Pn6/9oADAMBAAIRAxEAPwD4vor5Dor+qP8AimX/ANVX/wCWP/34f2p/xUM/6pn/AMvf/vQ//9k=");

        public static readonly byte[] Grey = Convert.FromBase64String(
            "/9j/4AAQSkZJRgABAQAAAQABAAD/2wBDAAIBAQEBAQIBAQECAgICAgQDAgICAgUEBAMEBgUGBgYFBgYGBwkIBgcJBwYGCAsICQoKCgoKBggLDAsKDAkKCgr/wAALCAAQABABAREA/8QAHwAAAQUBAQEBAQEAAAAAAAAAAAECAwQFBgcICQoL/8QAtRAAAgEDAwIEAwUFBAQAAAF9AQIDAAQRBRIhMUEGE1FhByJxFDKBkaEII0KxwRVS0fAkM2JyggkKFhcYGRolJicoKSo0NTY3ODk6Q0RFRkdISUpTVFVWV1hZWmNkZWZnaGlqc3R1dnd4eXqDhIWGh4iJipKTlJWWl5iZmqKjpKWmp6ipqrKztLW2t7i5usLDxMXGx8jJytLT1NXW19jZ2uHi4+Tl5ufo6erx8vP09fb3+Pn6/9oACAEBAAA/ACiiiv/Z");

        public static void AssertRedOverBlue(DecodedImage img)
        {
            NUnit.Framework.Assert.AreEqual(16, img.Width);
            NUnit.Framework.Assert.AreEqual(16, img.Height);
            NUnit.Framework.Assert.AreEqual(ImagePixelFormat.RGB888, img.PixelFormat);
            var top = 0;
            var bottom = (15 * 16 + 8) * 3;
            NUnit.Framework.Assert.That(img.Data[top], Is.GreaterThan(240));
            NUnit.Framework.Assert.That(img.Data[top + 2], Is.LessThan(15));
            NUnit.Framework.Assert.That(img.Data[bottom], Is.LessThan(15));
            NUnit.Framework.Assert.That(img.Data[bottom + 2], Is.GreaterThan(240));
        }

        public static void AssertGrey(DecodedImage img)
        {
            NUnit.Framework.Assert.AreEqual(ImagePixelFormat.L8, img.PixelFormat);
            NUnit.Framework.Assert.AreEqual(256, img.Data.Length);
            NUnit.Framework.Assert.That(img.Data[100], Is.EqualTo(128).Within(2));
        }
    }
}
