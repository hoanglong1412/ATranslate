using System.Runtime.InteropServices;

namespace ATranslate.Infrastructure.Windows;

/// <summary>
/// A copy of everything on the clipboard that is stored as memory: text, rich formats, device-independent
/// bitmaps and file lists. Formats held only as GDI handles cannot be copied; Windows rebuilds the common
/// bitmap ones from the device-independent bitmap.
/// </summary>
public sealed class ClipboardSnapshot
{
    private const int OpenAttempts = 10;
    private const int OpenDelayMilliseconds = 20;
    private const uint MovableMemory = 0x0002;  // GMEM_MOVEABLE

    // Clipboard formats whose data is a GDI or private handle instead of global memory:
    // CF_BITMAP, CF_METAFILEPICT, CF_PALETTE, CF_ENHMETAFILE, CF_OWNERDISPLAY and the CF_DSP* variants.
    private static readonly uint[] _handleFormats = [2, 3, 9, 14, 0x0080, 0x0082, 0x0083, 0x008E];

    private readonly IReadOnlyList<(uint Format, byte[] Data)> _items;

    private ClipboardSnapshot(IReadOnlyList<(uint, byte[])> items) => _items = items;

    /// <summary>Returns null when the clipboard cannot be opened.</summary>
    public static ClipboardSnapshot? Take(IntPtr owner)
    {
        if (!Open(owner))
        {
            return null;
        }

        try
        {
            var items = new List<(uint, byte[])>();
            var format = 0u;
            while ((format = NativeMethods.EnumClipboardFormats(format)) != 0)
            {
                if (!_handleFormats.Contains(format) && Read(format) is { } data)
                {
                    items.Add((format, data));
                }
            }

            return new ClipboardSnapshot(items);
        }
        finally
        {
            NativeMethods.CloseClipboard();
        }
    }

    public bool Restore(IntPtr owner)
    {
        if (!Open(owner))
        {
            return false;
        }

        try
        {
            NativeMethods.EmptyClipboard();
            foreach (var (format, data) in _items)
            {
                Write(format, data);
            }

            return true;
        }
        finally
        {
            NativeMethods.CloseClipboard();
        }
    }

    // Another process can hold the clipboard for a moment.
    private static bool Open(IntPtr owner)
    {
        for (var attempt = 0; attempt < OpenAttempts; attempt++)
        {
            if (NativeMethods.OpenClipboard(owner))
            {
                return true;
            }

            Thread.Sleep(OpenDelayMilliseconds);
        }

        return false;
    }

    private static byte[]? Read(uint format)
    {
        var memory = NativeMethods.GetClipboardData(format);
        if (memory == IntPtr.Zero)
        {
            return null;
        }

        var size = (int)NativeMethods.GlobalSize(memory);
        var pointer = NativeMethods.GlobalLock(memory);
        if (pointer == IntPtr.Zero)
        {
            return null;
        }

        try
        {
            var data = new byte[size];
            Marshal.Copy(pointer, data, 0, size);
            return data;
        }
        finally
        {
            NativeMethods.GlobalUnlock(memory);
        }
    }

    private static void Write(uint format, byte[] data)
    {
        var memory = NativeMethods.GlobalAlloc(MovableMemory, (UIntPtr)data.Length);
        if (memory == IntPtr.Zero)
        {
            return;
        }

        var pointer = NativeMethods.GlobalLock(memory);
        Marshal.Copy(data, 0, pointer, data.Length);
        NativeMethods.GlobalUnlock(memory);

        // On success the clipboard owns the memory.
        if (NativeMethods.SetClipboardData(format, memory) == IntPtr.Zero)
        {
            NativeMethods.GlobalFree(memory);
        }
    }
}
