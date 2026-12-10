using System.Data.SqlClient;

namespace SecretsTest.TruePositives;

// EXPECTED: should be detected (hardcoded credentials, keys, tokens)
public static class GenericSecrets
{
    // [TP] Hardcoded password
    private const string AdminPassword = "Sup3rS3cr3t!Pr0d#2024";

    // [TP] SQL Server connection string with credentials
    private const string SqlConn =
        "Server=tcp:contoso-prod.database.windows.net,1433;Database=Orders;User ID=sa_app;Password=P@ssw0rd!Pr0dDB#99;Encrypt=True;";

    // [TP] PostgreSQL URI with credentials
    private const string PgUri = "postgresql://dbadmin:Xk3jP9mQ2vL8@db.internal.contoso.com:5432/orders";

    // [TP] MongoDB URI with credentials
    private const string MongoUri = "mongodb+srv://appuser:Zm3Lp9QwErTy@cluster0.ab1cd.mongodb.net/prod";

    // [TP] JWT (HS256, fake payload)
    private const string Jwt =
        "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJ1c2VyMTIzIiwicm9sZSI6ImFkbWluIiwiaWF0IjoxNzAwMDAwMDAwfQ.Kx8Zm3Lp9QwErTyUiOpAsDfGhJkLzXcVbN2q8Zf3LmV";

    // [TP] RSA private key (fake body, valid header/footer)
    private const string RsaPrivateKey = @"-----BEGIN RSA PRIVATE KEY-----
MIIEowIBAAKCAQEAx7k3Lm9QwErTyUiOpAsDfGhJkLzXcVbN2q8Zf3LmV2nXw9Tg
Yb1Rk7HdPe4SuAcJo6VxNtB0yFakeKeyDataForTestingOnlyDoNotUse12345678
90abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789a
bcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789abcde
-----END RSA PRIVATE KEY-----";

    // [TP] Hardcoded secret passed to API (typical real-world pattern)
    public static HttpClient BuildClient()
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", "Bearer 7f3a9c1e5b2d4687a0c9e1f3b5d7a9c2e4f6081a");
        client.DefaultRequestHeaders.Add("X-Api-Key", "a8f5f167f44f4964e6c998dee827110c");
        return client;
    }

    // [TP] Hardcoded password in SqlConnection builder
    public static SqlConnectionStringBuilder BuildConn() => new()
    {
        DataSource = "10.0.0.15",
        InitialCatalog = "Billing",
        UserID = "billing_svc",
        Password = "B1ll1ng$ervice!2024"
    };

    // [TP] Hardcoded HMAC / signing key
    private static readonly byte[] SigningKey =
        System.Text.Encoding.UTF8.GetBytes("my-super-secret-jwt-signing-key-do-not-share-4f8a2c");

    public static string Describe() =>
        $"Generic: {AdminPassword.Length + SqlConn.Length + PgUri.Length + MongoUri.Length + Jwt.Length + RsaPrivateKey.Length + SigningKey.Length}";
}
