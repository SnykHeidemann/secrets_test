using System.Text.RegularExpressions;

namespace SecretsTest.FalsePositives;

// EXPECTED: should NOT be flagged. Placeholders, test fixtures, regexes and
// safe code that merely mentions credentials.
public static class SafePatterns
{
    // [FP] Obvious placeholders
    private const string Placeholder1 = "YOUR_API_KEY_HERE";
    private const string Placeholder2 = "<password>";
    private const string Placeholder3 = "changeme";
    private const string Placeholder4 = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";
    private const string Placeholder5 = "********";
    private const string Placeholder6 = "password123";
    private const string Placeholder7 = "${DB_PASSWORD}";
    private const string Placeholder8 = "{{ secrets.GITHUB_TOKEN }}";

    // [FP] Documentation text that mentions secret formats
    // Example: set the header "Authorization: Bearer <token>"
    // Example: AWS keys start with AKIA followed by 16 characters.
    // Example: GitHub tokens start with ghp_ followed by 36 characters.
    private const string Docs = "Tokens look like ghp_XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";

    // [FP] Regex patterns used to DETECT secrets (not secrets themselves)
    private static readonly Regex AwsKeyRegex = new(@"AKIA[0-9A-Z]{16}");
    private static readonly Regex GitHubRegex = new(@"ghp_[A-Za-z0-9]{36}");
    private static readonly Regex JwtRegex = new(@"eyJ[A-Za-z0-9_-]+\.eyJ[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+");

    // [FP] Test fixtures with obviously fake values
    public static class TestFixtures
    {
        public const string FakePassword = "test-password";
        public const string FakeToken = "dummy-token";
        public const string FakeApiKey = "fake-api-key-for-unit-tests";
        public const string MockSecret = "mock-secret";
        public const string Empty = "";
    }

    // [FP] Secrets obtained safely (no hardcoding)
    public static string GetPassword() =>
        Environment.GetEnvironmentVariable("DB_PASSWORD")
        ?? throw new InvalidOperationException("DB_PASSWORD not set");

    public static string FromConfig(Microsoft.Extensions.Configuration.IConfiguration cfg) =>
        cfg["Stripe:SecretKey"] ?? string.Empty;

    // [FP] Password-related logic with no literal secret
    public static bool IsStrongPassword(string password) =>
        password.Length >= 12 && password.Any(char.IsDigit) && password.Any(char.IsUpper);

    public static string MaskToken(string token) =>
        token.Length <= 4 ? "****" : new string('*', token.Length - 4) + token[^4..];

    public static string Describe() =>
        $"Safe: {Placeholder1}{Placeholder2}{Placeholder3}{Placeholder4}{Placeholder5}{Placeholder6}{Placeholder7}{Placeholder8}{Docs.Length}{AwsKeyRegex}{GitHubRegex}{JwtRegex}{TestFixtures.FakePassword}{TestFixtures.FakeToken}{TestFixtures.FakeApiKey}{TestFixtures.MockSecret}{TestFixtures.Empty}";
}
