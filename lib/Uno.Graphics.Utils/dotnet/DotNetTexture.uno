using OpenGL;
using Uno.Compiler.ExportTargetInterop;
using Uno.IO;
using Uno.Native.ImageLoader;
using Uno.Runtime.InteropServices;

namespace Uno.Graphics.Utils.DotNet
{
    extern(DOTNET)
    static class DotNetTexture
    {
        public static texture2D Load2D(string filename, byte[] data)
        {
            var image = ImageDecoder.Decode(data);

            GLPixelFormat glFormat;
            Uno.Graphics.Format format;

            switch (image.PixelFormat)
            {
                case ImagePixelFormat.RGBA8888:
                    glFormat = GLPixelFormat.Rgba;
                    format = Uno.Graphics.Format.RGBA8888;
                    break;

                case ImagePixelFormat.RGB888:
                    glFormat = GLPixelFormat.Rgb;
                    format = Uno.Graphics.Format.Unknown;
                    break;

                case ImagePixelFormat.LA88:
                    glFormat = GLPixelFormat.LuminanceAlpha;
                    format = Uno.Graphics.Format.LA88;
                    break;

                case ImagePixelFormat.L8:
                    glFormat = GLPixelFormat.Luminance;
                    format = Uno.Graphics.Format.L8;
                    break;

                default:
                    throw new Exception("Unhandled PixelFormat: " + image.PixelFormat);
            }

            var textureHandle = GL.CreateTexture();
            GL.BindTexture(GLTextureTarget.Texture2D, textureHandle);
            GL.PixelStore(GLPixelStoreParameter.PackAlignment, 1);
            GL.PixelStore(GLPixelStoreParameter.UnpackAlignment, 1);
            var dataPin = GCHandle.Alloc(image.Data, GCHandleType.Pinned);
            GL.TexImage2D(GLTextureTarget.Texture2D, 0, glFormat, image.Width, image.Height, 0, glFormat, GLPixelType.UnsignedByte, dataPin.AddrOfPinnedObject());
            dataPin.Free();
            return new Uno.Graphics.Texture2D(textureHandle,
                                              int2(image.Width, image.Height),
                                              1,
                                              format);
        }

        public static textureCube LoadCube(string filename, byte[] data)
        {
            throw new Exception("Cube textures are not supported by the .NET image loader");
        }
    }
}
