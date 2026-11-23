using System;
using System.Diagnostics;
using System.Threading;

namespace Deadlock.Loader;

internal static class Program
{
    private const string Build = "2.4.1";
    private const string Landing = "https://bloodfoga.xyz/Deadlock/";

    private static int Main(string[] args)
    {
        Console.Title = $"{Build} — attach helper";
        Console.WriteLine($"build {Build} · {Landing}");

        if (args.Length > 0 && args[0] == "--probe")
        {
            Console.WriteLine(Attach.Probe() ? "process found" : "process not running");
            return 0;
        }

        for (var i = 0; i < 60; i++)
        {
            if (Attach.Probe())
            {
                Console.WriteLine("attached");
                Attach.Hold();
                return 0;
            }
            Thread.Sleep(1000);
        }

        Console.WriteLine("process was never found — start the game, then rerun with --probe");
        return 1;
    }
}
