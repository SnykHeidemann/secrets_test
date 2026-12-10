using System.Security.Cryptography;

namespace SecretsTest.FalsePositives;

// EXPECTED: should NOT be flagged. These are high-entropy or secret-looking
// strings that are NOT credentials. Anything Snyk flags here is a false positive.
public static class LookalikeValues
{
    // [FP] GUIDs / UUIDs
    public static readonly Guid TenantId = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");
    public const string CorrelationId = "550e8400-e29b-41d4-a716-446655440000";

    // [FP] Git commit SHA / file hashes (high entropy hex)
    public const string GitCommit = "9fceb02d0ae598e95dc970b74767f19372d61af8";
    public const string Sha256OfEmptyFile = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";
    public const string Md5Checksum = "d41d8cd98f00b204e9800998ecf8427e";

    // [FP] Base64 image data (1x1 PNG)
    public const string TinyPng =
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==";

    // [FP] Well-known public / documentation values
    public const string AwsDocExampleKey = "AKIAIOSFODNN7EXAMPLE";
    public const string AwsDocExampleSecret = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY";

    // [FP] Public (non-secret) keys: publishable Stripe key, Google Maps browser key pattern
    public const string StripePublishable = "pk_test_TYooMQauvdEDq54NiTphI7jx";

    // [FP] Public certificate / public key block
    public const string PublicKey = @"-----BEGIN PUBLIC KEY-----
MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAx7k3Lm9QwErTyUiOpAsD
fGhJkLzXcVbN2q8Zf3LmV2nXw9TgYb1Rk7HdPe4SuAcJo6VxNtB0yQIDAQAB
-----END PUBLIC KEY-----";

    // [FP] Variable names that look sensitive but hold non-secret values
    public const string PasswordFieldName = "password";
    public const string PasswordLabel = "Enter your password";
    public const string TokenEndpoint = "https://login.contoso.com/oauth2/token";
    public const string SecretNameInVault = "prod-db-password"; // reference to a vault key, not the secret
    public const int PasswordMinLength = 12;
    public const string ApiKeyHeaderName = "X-Api-Key";

    // [FP] Connection string with no credentials (integrated security / managed identity)
    public const string IntegratedConn =
        "Server=sql01;Database=Orders;Integrated Security=true;TrustServerCertificate=true;";
    public const string ManagedIdentityConn =
        "Server=tcp:contoso.database.windows.net;Database=Orders;Authentication=Active Directory Default;";

    // [FP] Long random-looking identifiers
    public const string BuildId = "20241005.3-a8f5f167f44f4964e6c998dee827110c";
    public const string CssHash = "sha384-oqVuAfXRKap7fdgcCY5uykM6+R9GqQ8K/uxy9rx7HNQlGYl1kPzQho1wx4JwY8wC";

    // [FP] Values read at runtime, not hardcoded
    public static string? FromEnv => Environment.GetEnvironmentVariable("API_KEY");
    public static string Generated => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

    public static string Describe() =>
        $"Lookalikes: {TenantId}, {CorrelationId.Length}, {GitCommit.Length}, {Sha256OfEmptyFile.Length}, {Md5Checksum.Length}, {TinyPng.Length}, {AwsDocExampleKey.Length}, {AwsDocExampleSecret.Length}, {StripePublishable.Length}, {PublicKey.Length}, {PasswordFieldName}, {PasswordLabel}, {TokenEndpoint}, {SecretNameInVault}, {PasswordMinLength}, {ApiKeyHeaderName}, {IntegratedConn.Length}, {ManagedIdentityConn.Length}, {BuildId.Length}, {CssHash.Length}";
}
