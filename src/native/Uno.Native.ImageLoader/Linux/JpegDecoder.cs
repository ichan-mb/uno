using System;
using System.Runtime.InteropServices;

namespace Uno.Native.ImageLoader.Linux
{
    static unsafe class JpegDecoder
    {
        const int PixelFormatRgb = 0;
        const int PixelFormatGray = 6;
        const int ColorspaceGray = 2;

        delegate IntPtr InitDecompress();
        delegate int DecompressHeader(IntPtr handle, byte* buffer, nuint size, out int width, out int height, out int subsampling, out int colorspace);
        delegate int Decompress(IntPtr handle, byte* buffer, nuint size, byte* destination, int width, int pitch, int height, int pixelFormat, int flags);
        delegate int Destroy(IntPtr handle);
        delegate IntPtr GetErrorStr();

        static readonly object Sync = new object();
        static bool _loaded;
        static InitDecompress? _init;
        static DecompressHeader? _header;
        static Decompress? _decompress;
        static Destroy? _destroy;
        static GetErrorStr? _error;

        static void EnsureLoaded()
        {
            lock (Sync)
            {
                if (_loaded)
                    return;

                var lib = LibraryLoader.Load("UNO_LIBTURBOJPEG", "libturbojpeg.so.0", "libturbojpeg.so", "libturbojpeg.0.dylib", "libturbojpeg.dylib");
                if (lib == IntPtr.Zero)
                    throw new ImageDecodeException("libturbojpeg was not found. Install libjpeg-turbo (for example the libturbojpeg0 package)");

                _init = LibraryLoader.Function<InitDecompress>(lib, "tjInitDecompress");
                _header = LibraryLoader.Function<DecompressHeader>(lib, "tjDecompressHeader3");
                _decompress = LibraryLoader.Function<Decompress>(lib, "tjDecompress2");
                _destroy = LibraryLoader.Function<Destroy>(lib, "tjDestroy");
                _error = LibraryLoader.Function<GetErrorStr>(lib, "tjGetErrorStr");
                _loaded = true;
            }
        }

        public static DecodedImage Decode(byte[] bytes)
        {
            EnsureLoaded();

            var handle = _init!();
            if (handle == IntPtr.Zero)
                throw new ImageDecodeException("Unable to create JPEG decoder");

            try
            {
                fixed (byte* p = bytes)
                {
                    if (_header!(handle, p, (nuint) bytes.Length, out var width, out var height, out _, out var colorspace) != 0)
                        throw new ImageDecodeException("JPEG decoding failed: " + Marshal.PtrToStringAnsi(_error!()));

                    if (width <= 0 || height <= 0)
                        throw new ImageDecodeException("Image has no pixels");

                    var grey = colorspace == ColorspaceGray;
                    var format = grey ? ImagePixelFormat.L8 : ImagePixelFormat.RGB888;
                    var data = new byte[checked(width * height * DecodedImage.ChannelCount(format))];

                    fixed (byte* d = data)
                        if (_decompress!(handle, p, (nuint) bytes.Length, d, width, 0, height, grey ? PixelFormatGray : PixelFormatRgb, 0) != 0)
                            throw new ImageDecodeException("JPEG decoding failed: " + Marshal.PtrToStringAnsi(_error!()));

                    return new DecodedImage(width, height, format, data);
                }
            }
            finally
            {
                _destroy!(handle);
            }
        }
    }
}
