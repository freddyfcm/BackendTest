using System;
using System.Security.Cryptography;
using System.Text;

namespace Bsol.Business.Template.Core.UseCases.CaseTransaction;

public static class VoucherCodeGenerator
{
    private const string DefaultAlphabet = "ABCDEFGHJKMNPQRTUVWXY346789"; // sin 0/O, 1/I/L, 5/S, 2/Z

    public static string Generate(
        int length = 16,
        int? hyphenEvery = 4,
        string? alphabet = null,
        bool withChecksum = false)
    {
        if (length <= 0) throw new ArgumentOutOfRangeException(nameof(length));
        var chars = (alphabet ?? DefaultAlphabet).ToCharArray();
        if (chars.Length == 0) throw new ArgumentException("Alphabet must not be empty.", nameof(alphabet));

        int bodyLength = withChecksum ? Math.Max(1, length - 1) : length;

        Span<byte> rnd = stackalloc byte[bodyLength];
        RandomNumberGenerator.Fill(rnd);

        var sb = new StringBuilder(bodyLength + (hyphenEvery is > 0 ? bodyLength / hyphenEvery.Value : 0) + (withChecksum ? 1 : 0));

        for (int i = 0; i < bodyLength; i++)
        {
            int idx = rnd[i] % chars.Length;
            sb.Append(chars[idx]);

            if (hyphenEvery is > 0 &&
                (i + 1) < bodyLength &&
                (i + 1) % hyphenEvery.Value == 0)
            {
                sb.Append('-');
            }
        }

        if (withChecksum)
        {
            string bodyNoHyphens = sb.ToString().Replace("-", "");
            sb.Append(ComputeChecksumChar(bodyNoHyphens, chars));
        }

        return sb.ToString();
    }

    public static bool ValidateChecksum(string code, string? alphabet = null)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        var chars = (alphabet ?? DefaultAlphabet).ToCharArray();
        var clean = code.Replace("-", "");
        if (clean.Length < 2) return false;

        var body = clean[..^1];
        var check = clean[^1];
        var expected = ComputeChecksumChar(body, chars);
        return check == expected;
    }

    private static char ComputeChecksumChar(string body, char[] alphabet)
    {
        long sum = 0;
        for (int i = 0; i < body.Length; i++)
        {
            int idx = Array.IndexOf(alphabet, body[i]);
            if (idx < 0) idx = i % alphabet.Length;
            sum += (idx + 1L) * (i + 1L);
        }
        int checkIdx = (int)(sum % alphabet.Length);
        return alphabet[checkIdx];
    }
}
