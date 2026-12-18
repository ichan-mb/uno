using System;

namespace Uno.Native.ImageLoader
{
    static class ImagePacker
    {
        public static DecodedImage Pack(byte[] rgba, int width, int height, bool hasAlpha, bool grey)
        {
            var count = width * height;

            if (hasAlpha)
                for (int i = 0; i < count; i++)
                {
                    var o = i * 4;
                    var a = rgba[o + 3];
                    if (a == 0 || a == 255)
                        continue;

                    rgba[o] = (byte) Math.Min(255, (rgba[o] * 255 + a / 2) / a);
                    rgba[o + 1] = (byte) Math.Min(255, (rgba[o + 1] * 255 + a / 2) / a);
                    rgba[o + 2] = (byte) Math.Min(255, (rgba[o + 2] * 255 + a / 2) / a);
                }

            if (grey)
            {
                if (hasAlpha)
                {
                    var la = new byte[count * 2];
                    for (int i = 0; i < count; i++)
                    {
                        la[i * 2] = rgba[i * 4];
                        la[i * 2 + 1] = rgba[i * 4 + 3];
                    }
                    return new DecodedImage(width, height, ImagePixelFormat.LA88, la);
                }

                var l = new byte[count];
                for (int i = 0; i < count; i++)
                    l[i] = rgba[i * 4];
                return new DecodedImage(width, height, ImagePixelFormat.L8, l);
            }

            if (hasAlpha)
                return new DecodedImage(width, height, ImagePixelFormat.RGBA8888, rgba);

            var rgb = new byte[count * 3];
            for (int i = 0; i < count; i++)
            {
                rgb[i * 3] = rgba[i * 4];
                rgb[i * 3 + 1] = rgba[i * 4 + 1];
                rgb[i * 3 + 2] = rgba[i * 4 + 2];
            }
            return new DecodedImage(width, height, ImagePixelFormat.RGB888, rgb);
        }
    }
}
