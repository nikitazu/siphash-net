using System.Diagnostics;
using System.Globalization;

namespace SipHash.Benchmarks;

public static class Benchmark
{
    private static readonly Random _random = new();
    private static readonly CultureInfo _uiCulture = CultureInfo.CurrentUICulture;

    public static void Run(TextWriter output)
    {
        // JIT + heat up the CPU
        BenchmarkSipHash(2621440, 4 * 1024);
        // Real benchmark - digest 4 KiB 2 621 440 times (10 GiB of data)
        BenchmarkSipHash(2621440, 4 * 1024, output);
        // And 7 bytes 153391689 times (1 GiB of data)
        BenchmarkSipHash(153391689, 7, output);
    }

    private static void BenchmarkSipHash(int iterations, int length, TextWriter? output = null)
    {
        // Initialize SipHash engine with a random key
        var siphash = new SipHash(GetRandomBytes(16));

        // Generate specified amount of random data
        var data = GetRandomBytes(length);

        // Benchmark
        var stopWatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            siphash.Compute(data, 0, data.Length);
        }

        var elapsed = stopWatch.Elapsed;
        if (output != null)
        {
            output.WriteLine("SipHash benchmark results:");
            output.WriteLine(string.Format(_uiCulture, "- Digested {0} {1} times", BytesToString(data.Length), iterations));
            output.WriteLine(string.Format(_uiCulture, "- Elapsed: {0}", elapsed.ToString(@"hh\:mm\:ss\.fff")));
            output.WriteLine(string.Format(_uiCulture, "- Speed: {0}/s", BytesToString(data.Length / elapsed.TotalSeconds * iterations)));
        }
    }

    private static byte[] GetRandomBytes(int count)
    {
        var bytes = new byte[count];
        _random.NextBytes(bytes);
        return bytes;
    }

    private static string BytesToString(double bytes)
    {
        if (bytes < 1024)
        {
            return bytes.ToString("N0", _uiCulture) + " B";
        }

        double kiloBytes = bytes / 1024d;
        if (kiloBytes < 1024)
        {
            return kiloBytes.ToString("N1", _uiCulture) + " KiB";
        }

        double megaBytes = kiloBytes / 1024d;
        return megaBytes.ToString("N1", _uiCulture) + " MiB";
    }
}
