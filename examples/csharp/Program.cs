using System;
using System.IO;
using System.Runtime.InteropServices;

// CleanCrypto v1.0.0 — .NET 8 P/Invoke Integration Example
// Download native library from: https://renderlabels.com/cleancrypto/cleancrypto-sdk-1.0.0.zip
class Program
{
    [DllImport("cleancrypto_ffi", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr cleancrypto_abi_version([MarshalAs(UnmanagedType.LPUTF8Str)] string input);

    static void Main()
    {
        string samplePath = Path.Combine("samples", "inputs", "cbom_scan_policy.json");
        Console.WriteLine("CleanCrypto v1.0.0 (.NET 8 Demo)");
        Console.WriteLine($"Synthetic fixture: {samplePath} (exists={File.Exists(samplePath)})");
        Console.WriteLine("Docs: https://renderlabels.com/cleancrypto/manual.html");
    }
}
