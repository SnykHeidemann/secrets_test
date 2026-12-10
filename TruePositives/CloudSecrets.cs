namespace SecretsTest.TruePositives;

// EXPECTED: should be detected (fake values in realistic formats)
public static class CloudSecrets
{
    // [TP] AWS access key id + secret access key
    private const string AwsAccessKeyId = "AKIAJ7QW3XMNB5ZT2KLP";
    private const string AwsSecretAccessKey = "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";

    // [TP] Azure Storage connection string
    private const string AzureStorage =
        "DefaultEndpointsProtocol=https;AccountName=contosoprodstore;" +
        "AccountKey=Xk3jP9mQ2vL8wN5tR7yB1cD4fG6hJ0kZ3xC5vB7nM9qW2eR4tY6uI8oP0aS1dF3gH5jK7lZ9xC1vB3nM5qW7e==;" +
        "EndpointSuffix=core.windows.net";

    // [TP] Azure Service Bus / Event Hub shared access key
    private const string ServiceBus =
        "Endpoint=sb://contoso-prod.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;" +
        "SharedAccessKey=7Hk2Lp9Qw3Er5Ty8Ui1Op4As6Df0Gh2Jk4Lz6Xc8Vb0=";

    // [TP] Azure AD client secret
    private const string AzureAdClientSecret = "Qx8~Zk3mL9vN2wR5tY7uI1oP4aS6dF8gH0jK2lZ";

    // [TP] Google API key
    private const string GoogleApiKey = "AIzaSyD7k3Lm9QwErTyUiOpAsDfGhJkLzXcVbN2";

    // [TP] GCP service account private key embedded in JSON
    private const string GcpServiceAccount = @"{
  ""type"": ""service_account"",
  ""project_id"": ""contoso-prod-123456"",
  ""private_key_id"": ""a1b2c3d4e5f60718293a4b5c6d7e8f9012345678"",
  ""private_key"": ""-----BEGIN PRIVATE KEY-----\nMIIEvQIBADANBgkqhkiG9w0BAQEFAASCBKcwggSjAgEAAoIBAQC7k3Lm9QwErTyU\niOpAsDfGhJkLzXcVbN2q8Zf3LmV2nXw9TgYb1Rk7HdPe4SuAcJo6VxNtB0yFakeK\neyDataForTestingOnlyDoNotUse1234567890abcdefghijklmnopqrstuvwxyzABCD\n-----END PRIVATE KEY-----\n"",
  ""client_email"": ""deploy@contoso-prod-123456.iam.gserviceaccount.com""
}";

    public static string Describe() =>
        $"Cloud: {AwsAccessKeyId.Length + AwsSecretAccessKey.Length + AzureStorage.Length + ServiceBus.Length + AzureAdClientSecret.Length + GoogleApiKey.Length + GcpServiceAccount.Length}";
}
