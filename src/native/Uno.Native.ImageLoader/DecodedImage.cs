using System;

namespace Uno.Native.ImageLoader
{
    public sealed class DecodedImage
    {
        public int Width { get; }
        public int Height { get; }
        public ImagePixelFormat PixelFormat { get; }
        public byte[] Data { get; }

        public DecodedImage(int width, int height, ImagePixelFormat pixelFormat, byte[] data)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentOutOfRangeException(nameof(width), "Image size must be positive");

            if (data.Length != width * height * ChannelCount(pixelFormat))
                throw new ArgumentException("Data length does not match the image size", nameof(data));

            Width = width;
            Height = height;
            PixelFormat = pixelFormat;
            Data = data;
        }

        public static int ChannelCount(ImagePixelFormat format)
        {
            switch (format)
            {
                case ImagePixelFormat.L8: return 1;
                case ImagePixelFormat.LA88: return 2;
                case ImagePixelFormat.RGB888: return 3;
                default: return 4;
            }
        }
    }
}
