using System;
using System.Text;
using RenderLabels.VrelonCrypto;

class Program
{
    static int Main()
    {
        int violations = 0, audits = 0;
        using var crypto = new VrelonCryptoSession();
        crypto.PolicyViolation += (_, _) => violations++;
        crypto.AuditLogEmitted += (_, _) => audits++;

        crypto.PolicyProfile = "REGULATORY_BSI";
        bool okPqc = crypto.IsAlgorithmApproved("ML-DSA-65", "sign");
        bool badSha1 = crypto.IsAlgorithmApproved("SHA-1", "hash");
        byte[] hash = crypto.Sha256(Encoding.UTF8.GetBytes("RenderLabels"));
        if (!okPqc || badSha1 || hash.Length != 32 || violations < 1 || audits < 1) return 1;

        Console.WriteLine($"C# VrelonCrypto OO SDK PASS (version={VrelonCryptoSession.EngineVersion}, violations={violations}, audits={audits})");
        return 0;
    }
}
