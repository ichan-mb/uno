using System;
using System.Runtime.InteropServices;

namespace Uno.Native.ImageLoader.Linux
{
    static class LibraryLoader
    {
        public static IntPtr Load(string envVar, params string[] names)
        {
            var custom = Environment.GetEnvironmentVariable(envVar);
            if (!string.IsNullOrEmpty(custom) && NativeLibrary.TryLoad(custom, out var handle))
                return handle;

            foreach (var name in names)
                if (NativeLibrary.TryLoad(name, out handle))
                    return handle;

            return IntPtr.Zero;
        }

        public static T Function<T>(IntPtr library, string name) where T : Delegate
        {
            if (!NativeLibrary.TryGetExport(library, name, out var address))
                throw new ImageDecodeException("Missing native function " + name);

            return Marshal.GetDelegateForFunctionPointer<T>(address);
        }
    }
}
