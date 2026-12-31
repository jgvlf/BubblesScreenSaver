using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

internal static class Bolhas60
{
    static uint Delay = 60000;
    internal static void Reload(string path)
    {
        try {
            uint seconds;
            if (uint.TryParse(File.ReadAllText(path).Trim(), out seconds)
                && seconds >= 1 && seconds <= 86400)
                Delay = seconds * 1000;
        } catch (IOException) { }
          catch (UnauthorizedAccessException) { }
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Input { public uint size, time; }

    [DllImport("user32.dll")]
    static extern bool GetLastInputInfo(ref Input info);

    [DllImport("user32.dll")]
    static extern IntPtr OpenInputDesktop(uint flags, bool inherit, uint access);
    [DllImport("user32.dll")]
    static extern bool CloseDesktop(IntPtr desktop);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern bool GetUserObjectInformation(IntPtr obj, int index,
        System.Text.StringBuilder name, uint bytes, out uint required);

    static bool UserDesktop()
    {
        IntPtr desk = OpenInputDesktop(0, false, 1);
        if (desk == IntPtr.Zero) return false;
        try {
            uint needed;
            var name = new System.Text.StringBuilder(256);
            return GetUserObjectInformation(desk, 2, name, 512, out needed)
                && name.ToString() == "Default";
        } finally { CloseDesktop(desk); }
    }

    internal static bool Ready(uint now, uint last, uint? handled)
    {
        uint idle = unchecked(now - last);
        return idle >= Delay && idle < 0x80000000U && handled != last;
    }

    static void Main()
    {
        bool first;
        using (var mutex = new Mutex(false, @"Local\Bolhas60_40B5A896", out first)) {
            if (!first) return;
            string path = Path.Combine(Environment.SystemDirectory, "Bubbles.scr");
            if (!File.Exists(path)) return;
            var input = new Input { size = (uint)Marshal.SizeOf(typeof(Input)) };
            uint? handled = null;
            string config = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tempo.txt");
            int count = 0;
            while (true) {
                if (count == 0) Reload(config);
                count = (count + 1) % 4;
                Thread.Sleep(500);
                if (!GetLastInputInfo(ref input) ||
                    !Ready(unchecked((uint)Environment.TickCount), input.time, handled)) continue;
                handled = input.time;
                if (!UserDesktop()) continue;
                try {
                    using (var saver = Process.Start(new ProcessStartInfo(path, "/s")
                        { UseShellExecute = false })) {
                        if (saver != null) saver.WaitForExit();
                    }
                } catch (System.ComponentModel.Win32Exception) {
                    // Tentar novamente somente depois de nova entrada do usuario.
                }
            }
        }
    }
}
