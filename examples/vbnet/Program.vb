Imports System
Imports RenderLabels.VrelonCrypto

Module Program
    Function Main() As Integer
        Dim violations As Integer = 0
        Using c As New VrelonCryptoSession()
            AddHandler c.PolicyViolation, Sub(s, j) violations += 1
            c.PolicyProfile = "REGULATORY_BSI"
            Dim bad = c.IsAlgorithmApproved("SHA-1", "hash")
            If bad OrElse violations < 1 Then Return 1
            Console.WriteLine($"VB.NET VrelonCrypto OO SDK PASS (violations={violations})")
        End Using
        Return 0
    End Function
End Module
