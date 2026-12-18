using System;
using System.Runtime.InteropServices;

namespace Uno.Native.ImageLoader.MacOS
{
    static unsafe class ImageIODecoder
    {
        const string CoreFoundation = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation";
        const string CoreGraphics = "/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics";
        const string ImageIO = "/System/Library/Frameworks/ImageIO.framework/ImageIO";

        const uint AlphaPremultipliedLast = 1;
        const int ColorModelMonochrome = 0;

        [StructLayout(LayoutKind.Sequential)]
        struct CGRect
        {
            public double X, Y, Width, Height;
        }

        [DllImport(CoreFoundation)] static extern IntPtr CFDataCreate(IntPtr allocator, byte* bytes, nint length);
        [DllImport(CoreFoundation)] static extern void CFRelease(IntPtr cf);

        [DllImport(ImageIO)] static extern IntPtr CGImageSourceCreateWithData(IntPtr data, IntPtr options);
        [DllImport(ImageIO)] static extern IntPtr CGImageSourceCreateImageAtIndex(IntPtr source, nuint index, IntPtr options);

        [DllImport(CoreGraphics)] static extern nuint CGImageGetWidth(IntPtr image);
        [DllImport(CoreGraphics)] static extern nuint CGImageGetHeight(IntPtr image);
        [DllImport(CoreGraphics)] static extern uint CGImageGetAlphaInfo(IntPtr image);
        [DllImport(CoreGraphics)] static extern IntPtr CGImageGetColorSpace(IntPtr image);
        [DllImport(CoreGraphics)] static extern int CGColorSpaceGetModel(IntPtr space);
        [DllImport(CoreGraphics)] static extern IntPtr CGColorSpaceCreateDeviceRGB();
        [DllImport(CoreGraphics)] static extern void CGColorSpaceRelease(IntPtr space);
        [DllImport(CoreGraphics)] static extern IntPtr CGBitmapContextCreate(IntPtr data, nuint width, nuint height, nuint bitsPerComponent, nuint bytesPerRow, IntPtr space, uint bitmapInfo);
        [DllImport(CoreGraphics)] static extern void CGContextDrawImage(IntPtr context, CGRect rect, IntPtr image);
        [DllImport(CoreGraphics)] static extern void CGContextRelease(IntPtr context);
        [DllImport(CoreGraphics)] static extern void CGImageRelease(IntPtr image);

        public static DecodedImage Decode(byte[] bytes)
        {
            IntPtr cfData = IntPtr.Zero, source = IntPtr.Zero, image = IntPtr.Zero;
            IntPtr space = IntPtr.Zero, context = IntPtr.Zero;

            try
            {
                fixed (byte* p = bytes)
                    cfData = CFDataCreate(IntPtr.Zero, p, bytes.Length);

                if (cfData == IntPtr.Zero)
                    throw new ImageDecodeException("Unable to read image data");

                source = CGImageSourceCreateWithData(cfData, IntPtr.Zero);
                if (source == IntPtr.Zero)
                    throw new ImageDecodeException("Unrecognized image format");

                image = CGImageSourceCreateImageAtIndex(source, 0, IntPtr.Zero);
                if (image == IntPtr.Zero)
                    throw new ImageDecodeException("Unable to decode image");

                var width = (int) CGImageGetWidth(image);
                var height = (int) CGImageGetHeight(image);
                if (width <= 0 || height <= 0)
                    throw new ImageDecodeException("Image has no pixels");

                var alphaInfo = CGImageGetAlphaInfo(image);
                var hasAlpha = alphaInfo >= 1 && alphaInfo <= 4;
                var grey = CGColorSpaceGetModel(CGImageGetColorSpace(image)) == ColorModelMonochrome;

                var rgba = new byte[checked(width * height * 4)];
                space = CGColorSpaceCreateDeviceRGB();
                fixed (byte* p = rgba)
                {
                    context = CGBitmapContextCreate((IntPtr) p, (nuint) width, (nuint) height, 8, (nuint) (width * 4), space, AlphaPremultipliedLast);
                    if (context == IntPtr.Zero)
                        throw new ImageDecodeException("Unable to allocate image buffer");

                    CGContextDrawImage(context, new CGRect { X = 0, Y = 0, Width = width, Height = height }, image);
                }

                return ImagePacker.Pack(rgba, width, height, hasAlpha, grey);
            }
            finally
            {
                if (context != IntPtr.Zero) CGContextRelease(context);
                if (space != IntPtr.Zero) CGColorSpaceRelease(space);
                if (image != IntPtr.Zero) CGImageRelease(image);
                if (source != IntPtr.Zero) CFRelease(source);
                if (cfData != IntPtr.Zero) CFRelease(cfData);
            }
        }
    }
}
