using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Versioning;

namespace Uno.Native.ImageLoader.Windows
{
    [SupportedOSPlatform("windows")]
    static unsafe class WicDecoder
    {
        static readonly Guid ClsidImagingFactory = new Guid("CACAF262-9370-4615-A13B-9F5539DA4C0A");
        static readonly Guid FormatRgba = new Guid("F5C7AD2D-6A8D-43DD-A7A8-A29935261AE9");

        static readonly Guid[] GreyFormats =
        {
            new Guid("6FDDC324-4E03-4BFE-B185-3D77768DC905"),
            new Guid("6FDDC324-4E03-4BFE-B185-3D77768DC906"),
            new Guid("6FDDC324-4E03-4BFE-B185-3D77768DC907"),
            new Guid("6FDDC324-4E03-4BFE-B185-3D77768DC908"),
            new Guid("6FDDC324-4E03-4BFE-B185-3D77768DC90B"),
            new Guid("6FDDC324-4E03-4BFE-B185-3D77768DC911"),
        };

        [DllImport("shlwapi.dll")]
        static extern IntPtr SHCreateMemStream(byte* data, uint size);

        [ComImport, Guid("EC5EC8A9-C395-4314-9C77-54D7A935FF70"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IWICImagingFactory
        {
            [PreserveSig] int CreateDecoderFromFilename([MarshalAs(UnmanagedType.LPWStr)] string filename, IntPtr vendor, uint access, uint options, out IWICBitmapDecoder decoder);
            [PreserveSig] int CreateDecoderFromStream(IStream stream, IntPtr vendor, uint options, out IWICBitmapDecoder decoder);
            [PreserveSig] int CreateDecoderFromFileHandle(IntPtr file, IntPtr vendor, uint options, out IWICBitmapDecoder decoder);
            [PreserveSig] int CreateComponentInfo(ref Guid clsid, out IntPtr info);
            [PreserveSig] int CreateDecoder(ref Guid container, IntPtr vendor, out IWICBitmapDecoder decoder);
            [PreserveSig] int CreateEncoder(ref Guid container, IntPtr vendor, out IntPtr encoder);
            [PreserveSig] int CreatePalette(out IntPtr palette);
            [PreserveSig] int CreateFormatConverter(out IWICFormatConverter converter);
        }

        [ComImport, Guid("9EDDE9E7-8DEE-47EA-99DF-E6FAF2ED44BF"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IWICBitmapDecoder
        {
            [PreserveSig] int QueryCapability(IStream stream, out uint capability);
            [PreserveSig] int Initialize(IStream stream, uint cacheOptions);
            [PreserveSig] int GetContainerFormat(out Guid format);
            [PreserveSig] int GetDecoderInfo(out IntPtr info);
            [PreserveSig] int CopyPalette(IntPtr palette);
            [PreserveSig] int GetMetadataQueryReader(out IntPtr reader);
            [PreserveSig] int GetPreview(out IntPtr preview);
            [PreserveSig] int GetColorContexts(uint count, IntPtr contexts, out uint actual);
            [PreserveSig] int GetThumbnail(out IntPtr thumbnail);
            [PreserveSig] int GetFrameCount(out uint count);
            [PreserveSig] int GetFrame(uint index, out IWICBitmapFrameDecode frame);
        }

        [ComImport, Guid("3B16811B-6A43-4EC9-A813-3D930C13B940"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IWICBitmapFrameDecode
        {
            [PreserveSig] int GetSize(out uint width, out uint height);
            [PreserveSig] int GetPixelFormat(out Guid format);
            [PreserveSig] int GetResolution(out double dpiX, out double dpiY);
            [PreserveSig] int CopyPalette(IntPtr palette);
            [PreserveSig] int CopyPixels(IntPtr rect, uint stride, uint bufferSize, byte* buffer);
        }

        [ComImport, Guid("00000301-A8F2-4877-BA0A-FD2B6645FB94"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IWICFormatConverter
        {
            [PreserveSig] int GetSize(out uint width, out uint height);
            [PreserveSig] int GetPixelFormat(out Guid format);
            [PreserveSig] int GetResolution(out double dpiX, out double dpiY);
            [PreserveSig] int CopyPalette(IntPtr palette);
            [PreserveSig] int CopyPixels(IntPtr rect, uint stride, uint bufferSize, byte* buffer);
            [PreserveSig] int Initialize(IWICBitmapFrameDecode source, ref Guid format, uint dither, IntPtr palette, double alphaThresholdPercent, uint paletteTranslate);
            [PreserveSig] int CanConvert(ref Guid source, ref Guid destination, out int canConvert);
        }

        static void Check(int hr, string message)
        {
            if (hr < 0)
                throw new ImageDecodeException(message + " (0x" + hr.ToString("X8") + ")");
        }

        static bool Contains(Guid[] list, Guid value)
        {
            foreach (var g in list)
                if (g == value)
                    return true;
            return false;
        }

        public static DecodedImage Decode(byte[] bytes)
        {
            var factoryType = Type.GetTypeFromCLSID(ClsidImagingFactory);
            if (factoryType == null)
                throw new ImageDecodeException("Windows Imaging Component is not available");

            var factory = (IWICImagingFactory) Activator.CreateInstance(factoryType)!;
            IntPtr streamPtr = IntPtr.Zero;
            IStream? stream = null;
            IWICBitmapDecoder? decoder = null;
            IWICBitmapFrameDecode? frame = null;
            IWICFormatConverter? converter = null;

            try
            {
                fixed (byte* p = bytes)
                    streamPtr = SHCreateMemStream(p, (uint) bytes.Length);

                if (streamPtr == IntPtr.Zero)
                    throw new ImageDecodeException("Unable to read image data");

                stream = (IStream) Marshal.GetObjectForIUnknown(streamPtr);

                Check(factory.CreateDecoderFromStream(stream, IntPtr.Zero, 0, out decoder), "Unrecognized image format");
                Check(decoder.GetFrame(0, out frame), "Unable to decode image");
                Check(frame.GetSize(out var w, out var h), "Unable to read image size");
                Check(frame.GetPixelFormat(out var sourceFormat), "Unable to read pixel format");

                var width = checked((int) w);
                var height = checked((int) h);
                if (width <= 0 || height <= 0)
                    throw new ImageDecodeException("Image has no pixels");

                Check(factory.CreateFormatConverter(out converter), "Unable to convert image");
                var target = FormatRgba;
                Check(converter.Initialize(frame, ref target, 0, IntPtr.Zero, 0, 0), "Unable to convert image");

                var rgba = new byte[checked(width * height * 4)];
                fixed (byte* p = rgba)
                    Check(converter.CopyPixels(IntPtr.Zero, (uint) (width * 4), (uint) rgba.Length, p), "Unable to read pixels");

                var grey = Contains(GreyFormats, sourceFormat);
                var hasAlpha = false;
                for (int i = 3; i < rgba.Length; i += 4)
                    if (rgba[i] != 255)
                    {
                        hasAlpha = true;
                        break;
                    }

                return ImagePacker.Pack(rgba, width, height, hasAlpha, grey);
            }
            finally
            {
                if (converter != null) Marshal.ReleaseComObject(converter);
                if (frame != null) Marshal.ReleaseComObject(frame);
                if (decoder != null) Marshal.ReleaseComObject(decoder);
                if (stream != null) Marshal.ReleaseComObject(stream);
                if (streamPtr != IntPtr.Zero) Marshal.Release(streamPtr);
                Marshal.ReleaseComObject(factory);
            }
        }
    }
}
