using System;
using System.Runtime.InteropServices;

namespace Uno.Native.ImageLoader
{
    public static class ImageDecoder
    {
        public static DecodedImage Decode(byte[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (data.Length == 0)
                throw new ImageDecodeException("Image data is empty");

            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return MacOS.ImageIODecoder.Decode(data);

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return Windows.WicDecoder.Decode(data);

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                return Linux.LinuxDecoder.Decode(data);

            throw new PlatformNotSupportedException("No image decoder available on this platform");
        }
    }

    public sealed class ImageDecodeException : Exception
    {
        public ImageDecodeException(string message) : base(message)
        {
        }
    }
}
