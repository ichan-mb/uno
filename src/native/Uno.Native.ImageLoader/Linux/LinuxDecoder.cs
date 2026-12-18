namespace Uno.Native.ImageLoader.Linux
{
    static class LinuxDecoder
    {
        public static DecodedImage Decode(byte[] data)
        {
            if (data.Length >= 8 && data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47)
                return PngDecoder.Decode(data);

            if (data.Length >= 3 && data[0] == 0xFF && data[1] == 0xD8 && data[2] == 0xFF)
                return JpegDecoder.Decode(data);

            throw new ImageDecodeException("Unrecognized image format");
        }
    }
}
