using OpenGL;
using Uno.Collections;

namespace Uno.Graphics.OpenGL
{
    internal static extern(OPENGL) class GLBufferReaper
    {
        static readonly object _lock = new object();
        static readonly List<GLBufferHandle> _pending = new List<GLBufferHandle>();
        static int _count;

        public static void Schedule(GLBufferHandle handle)
        {
            lock (_lock)
            {
                _pending.Add(handle);
                _count = _pending.Count;
            }
        }

        public static void Collect()
        {
            if (_count == 0)
                return;

            GLBufferHandle[] handles = null;

            lock (_lock)
            {
                handles = _pending.ToArray();
                _pending.Clear();
                _count = 0;
            }

            for (int i = 0; i < handles.Length; i++)
                GL.DeleteBuffer(handles[i]);
        }
    }
}
