using SwimGo.Core.Global;
using System;
namespace SwimGo.Core.Helper
{
    public static class Helpers
    {
        public static bool IsPowerOfTwo(int n) => n > 0 && (n & (n - 1)) == 0;
        public static int NextPowerOfTwo(int n)
        {
            int p = 1;
            while (p < n) p <<= 1;
            return p;
        }
    }
    public static class BracketGenerator
    {
        public static List<Tuple<long, long>> Generate(List<long> seededIds)
        {
            var res = new List<Tuple<long, long>>();
            int n = seededIds.Count;
            for (int i = 0; i < n / 2; i++)
            {
                res.Add(new Tuple<long, long>(seededIds[i], seededIds[n - 1 - i]));
            }
            return res;
        }
    }
    public static class JoinLinkGenerator
    {
        public static string GenerateCode()
        {
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(); // Get current time in seconds
            string shortTimestamp = Convert.ToString(timestamp, 16).ToUpper(); // Convert to Base36 (shorter than hex)
            string randomString = Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper(); // 4-character random string

            return $"{shortTimestamp}{randomString}"; // Combine timestamp + random part
        }
        public static string BuildShareUrl(string baseUrl, string code)
        {
            if (string.IsNullOrEmpty(baseUrl)) baseUrl = "https://SwimGo.app";
            return $"{baseUrl.TrimEnd('/')}/join-team/{code}";
        }
    }
    public static class EnumExtensions
    {
        public static string GetEnglish(this Enum value)
        {
            var attr = value.GetType()
                .GetField(value.ToString())
                ?.GetCustomAttributes(typeof(DescriptionCustomAttribute), false)
                .Cast<DescriptionCustomAttribute>()
                .FirstOrDefault();

            return attr?.English ?? value.ToString();
        }

        public static string GetArabic(this Enum value)
        {
            var attr = value.GetType()
                .GetField(value.ToString())
                ?.GetCustomAttributes(typeof(DescriptionCustomAttribute), false)
                .Cast<DescriptionCustomAttribute>()
                .FirstOrDefault();

            return attr?.Arabic ?? value.ToString();
        }
    }
}

