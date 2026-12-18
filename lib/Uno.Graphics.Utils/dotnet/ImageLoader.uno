using Uno.Compiler.ExportTargetInterop;

namespace Uno.Native.ImageLoader
{
    [extern(CIL) DotNetType]
    [extern(CIL) Require("template", "Uno.Native.ImageLoader")]
    extern(DOTNET) enum ImagePixelFormat
    {
        L8,
        LA88,
        RGB888,
        RGBA8888,
    }

    [extern(CIL) DotNetType]
    [extern(CIL) Require("template", "Uno.Native.ImageLoader")]
    extern(DOTNET) class DecodedImage
    {
        public extern int Width { get; }
        public extern int Height { get; }
        public extern ImagePixelFormat PixelFormat { get; }
        public extern byte[] Data { get; }
    }

    [extern(CIL) DotNetType]
    [extern(CIL) Require("template", "Uno.Native.ImageLoader")]
    extern(DOTNET) static class ImageDecoder
    {
        public static extern DecodedImage Decode(byte[] data);
    }
}
