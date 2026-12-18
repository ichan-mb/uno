using System;
using System.Runtime.InteropServices;

namespace Uno.Native.ImageLoader.Linux
{
    static unsafe class PngDecoder
    {
        const uint ImageVersion = 1;
        const uint FormatAlpha = 1;
        const uint FormatColor = 2;
        const uint FormatColormap = 8;

        [StructLayout(LayoutKind.Sequential)]
        struct PngImage
        {
            public IntPtr Opaque;
            public uint Version;
            public uint Width;
            public uint Height;
            public uint Format;
            public uint Flags;
            public uint ColormapEntries;
            public uint WarningOrError;
            public fixed byte Message[64];
        }

        delegate int BeginReadFromMemory(PngImage* image, byte* memory, nuint size);
        delegate int FinishRead(PngImage* image, IntPtr background, byte* buffer, int rowStride, IntPtr colormap);
        delegate void Free(PngImage* image);

        static readonly object Sync = new object();
        static bool _loaded;
        static BeginReadFromMemory? _begin;
        static FinishRead? _finish;
        static Free? _free;

        static void EnsureLoaded()
        {
            lock (Sync)
            {
                if (_loaded)
                    return;

                var lib = LibraryLoader.Load("UNO_LIBPNG", "libpng16.so.16", "libpng16.so", "libpng.so", "libpng16.16.dylib", "libpng16.dylib");
                if (lib == IntPtr.Zero)
                    throw new ImageDecodeException("libpng was not found. Install libpng (for example the libpng16-16 package)");

                _begin = LibraryLoader.Function<BeginReadFromMemory>(lib, "png_image_begin_read_from_memory");
                _finish = LibraryLoader.Function<FinishRead>(lib, "png_image_finish_read");
                _free = LibraryLoader.Function<Free>(lib, "png_image_free");
                _loaded = true;
            }
        }

        public static DecodedImage Decode(byte[] bytes)
        {
            EnsureLoaded();

            var image = new PngImage { Version = ImageVersion };
            try
            {
                fixed (byte* p = bytes)
                {
                    if (_begin!(&image, p, (nuint) bytes.Length) == 0)
                        throw new ImageDecodeException(Message(&image));

                    var hasAlpha = (image.Format & FormatAlpha) != 0;
                    var color = (image.Format & FormatColor) != 0;
                    var colormap = (image.Format & FormatColormap) != 0;

                    if (colormap)
                    {
                        color = true;
                        hasAlpha = true;
                    }

                    image.Format = (color ? FormatColor : 0) | (hasAlpha ? FormatAlpha : 0);

                    var format = color
                        ? (hasAlpha ? ImagePixelFormat.RGBA8888 : ImagePixelFormat.RGB888)
                        : (hasAlpha ? ImagePixelFormat.LA88 : ImagePixelFormat.L8);

                    var width = checked((int) image.Width);
                    var height = checked((int) image.Height);
                    var data = new byte[checked(width * height * DecodedImage.ChannelCount(format))];

                    fixed (byte* d = data)
                        if (_finish!(&image, IntPtr.Zero, d, 0, IntPtr.Zero) == 0)
                            throw new ImageDecodeException(Message(&image));

                    return new DecodedImage(width, height, format, data);
                }
            }
            finally
            {
                _free!(&image);
            }
        }

        static string Message(PngImage* image)
        {
            return "PNG decoding failed: " + Marshal.PtrToStringAnsi((IntPtr) image->Message);
        }
    }
}
