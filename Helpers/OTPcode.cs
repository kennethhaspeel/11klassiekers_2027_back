namespace _11klassiekers_2027_back.Helpers
{
    using System.Globalization;
    using System.Security.Cryptography;
    using System.Text;

    public static class OtpCode
    {
        public static string Generate() =>
            RandomNumberGenerator.GetInt32(1_000_000)
                .ToString("D6", CultureInfo.InvariantCulture);

        public static byte[] CreateVerifier(Guid aanvraagId, string code, byte[] secretKey)
        {
            var input = Encoding.UTF8.GetBytes($"{aanvraagId:N}:{code}");
            return HMACSHA256.HashData(secretKey, input);
        }

        public static bool Verify(
            Guid aanvraagId, string code, byte[] secretKey, byte[] opgeslagenVerifier)
        {
            var verifier = CreateVerifier(aanvraagId, code, secretKey);
            return CryptographicOperations.FixedTimeEquals(verifier, opgeslagenVerifier);
        }
    }
}