// Compile with .NET Framework csc.exe /r:LEContextMenuHandler.dll CheckMenuGdi.cs
// Run next to the built DLLs and Lang directory in a disposable build folder.
// The handler can create a default LEConfig.xml. No shell registration is needed.
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using LEContextMenuHandler;

internal static class CheckMenuGdi
{
    [DllImport("user32.dll")]
    private static extern int GetGuiResources(IntPtr process, uint flags);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CreateHandler()
    {
        GC.KeepAlive(new FileContextMenuExt());
    }

    private static int Measure(IntPtr process)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        return GetGuiResources(process, 0);
    }

    [STAThread]
    private static int Main()
    {
        using (var process = Process.GetCurrentProcess())
        {
            CreateHandler();
            int baseline = Measure(process.Handle);
            int current = baseline;
            for (int batch = 1; batch <= 5; batch++)
            {
                for (int i = 0; i < 100; i++)
                    CreateHandler();

                current = Measure(process.Handle);
                Console.WriteLine("{0} handlers: {1} GDI objects (baseline {2})",
                                  batch * 100, current, baseline);
            }
            return baseline > 0 && current == baseline ? 0 : 1;
        }
    }
}
