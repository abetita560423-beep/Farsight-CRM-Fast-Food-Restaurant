using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Farsight.domain.entities;
using Microsoft.Extensions.Configuration;

namespace Farsight.api.Services
{
    public class TokenService
    {
        private readonly byte[] _signingKey;

        public TokenService(IConfiguration configuration)
        {
            string configuredKey = configuration["Jwt:Key"] ?? "FarsightCRM_Default_Signing_Key_Change_In_Prod_2026_Secure!";
            _signingKey = Encoding.UTF8.GetBytes(configuredKey);
        }

        public string GenerateToken(AppUser user, string companyName)
        {
            var header = new { alg = "HS256", typ = "JWT" };
            long iat = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            long exp = DateTimeOffset.UtcNow.AddHours(12).ToUnixTimeSeconds();

            var payload = new Dictionary<string, object>
            {
                ["UserId"] = user.UserId.ToString(),
                ["Role"] = user.Role,
                ["CompanyId"] = user.CompanyId.HasValue ? user.CompanyId.Value.ToString() : string.Empty,
                ["CompanyName"] = companyName ?? string.Empty,
                ["BranchId"] = user.BranchId.HasValue ? user.BranchId.Value.ToString() : string.Empty,
                ["email"] = user.Email,
                ["name"] = user.FullName,
                ["iat"] = iat,
                ["exp"] = exp
            };

            string headerEncoded = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(header));
            string payloadEncoded = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(payload));
            string signingInput = headerEncoded + "." + payloadEncoded;
            string signature = ComputeSignature(signingInput);

            return signingInput + "." + signature;
        }

        public ClaimsPrincipal? ValidateToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;

            string[] parts = token.Split('.');
            if (parts.Length != 3) return null;

            string signingInput = parts[0] + "." + parts[1];
            string expectedSig = ComputeSignature(signingInput);

            if (!CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(expectedSig),
                    Encoding.UTF8.GetBytes(parts[2])))
            {
                return null;
            }

            try
            {
                byte[] payloadBytes = Base64UrlDecode(parts[1]);
                using var doc = JsonDocument.Parse(payloadBytes);
                var root = doc.RootElement;

                if (root.TryGetProperty("exp", out var expEl) && expEl.ValueKind == JsonValueKind.Number)
                {
                    long exp = expEl.GetInt64();
                    if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > exp)
                    {
                        return null;
                    }
                }

                var claims = new List<Claim>();
                foreach (var prop in root.EnumerateObject())
                {
                    if (prop.Name == "iat" || prop.Name == "exp") continue;
                    string val = prop.Value.ValueKind == JsonValueKind.String
                        ? prop.Value.GetString() ?? string.Empty
                        : prop.Value.ToString();

                    claims.Add(new Claim(prop.Name, val));

                    if (prop.Name == "UserId") claims.Add(new Claim(ClaimTypes.NameIdentifier, val));
                    else if (prop.Name == "Role") claims.Add(new Claim(ClaimTypes.Role, val));
                    else if (prop.Name == "email") claims.Add(new Claim(ClaimTypes.Email, val));
                    else if (prop.Name == "name") claims.Add(new Claim(ClaimTypes.Name, val));
                }

                var identity = new ClaimsIdentity(claims, "Bearer");
                return new ClaimsPrincipal(identity);
            }
            catch
            {
                return null;
            }
        }

        private string ComputeSignature(string input)
        {
            using var hmac = new HMACSHA256(_signingKey);
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Base64UrlEncode(hash);
        }

        private static string Base64UrlEncode(byte[] bytes)
        {
            return Convert.ToBase64String(bytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        private static byte[] Base64UrlDecode(string input)
        {
            string s = input.Replace('-', '+').Replace('_', '/');
            switch (s.Length % 4)
            {
                case 2: s += "=="; break;
                case 3: s += "="; break;
            }
            return Convert.FromBase64String(s);
        }
    }

    public static class SubscriptionPlanLimits
    {
        public static int? GetMaxUsers(string? planName)
        {
            if (string.IsNullOrWhiteSpace(planName)) return null;

            switch (planName.Trim().ToLowerInvariant())
            {
                case "basic":
                    return 5;
                case "standard":
                    return 15;
                case "premium":
                    return 50;
                case "enterprise":
                    return null; // Unlimited
                default:
                    return null;
            }
        }

        public static bool IsSubscriptionInactive(string? planOrStatus)
        {
            if (string.IsNullOrWhiteSpace(planOrStatus)) return false;
            string val = planOrStatus.Trim();
            return string.Equals(val, "Inactive", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(val, "Suspended", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(val, "Expired", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(val, "Cancelled", StringComparison.OrdinalIgnoreCase);
        }
    }
}
