namespace SecretsTest.TruePositives;

// EXPECTED: should be detected (fake values in realistic vendor formats)
public static class SaasTokens
{
    // [TP] GitHub personal access token (classic)
    private const string GitHubPat = "ghp_Kx8Zm3Lp9QwErTyUiOpAsDfGhJkLzXcVbN2q";

    // [TP] GitHub fine-grained PAT
    private const string GitHubFinePat =
        "github_pat_11ABCDEFG0xK8Zm3Lp9QwE_rTyUiOpAsDfGhJkLzXcVbN2q8Zf3LmV2nXw9TgYb1Rk7HdPe4SuAcJo6VxNtB0yQwErTy";

    // [TP] Slack bot token
    private const string SlackBotToken = "xoxb-123456789012-1234567890123-Kx8Zm3Lp9QwErTyUiOpAsDfG";

    // [TP] Slack webhook URL
    private const string SlackWebhook =
        "https://hooks.slack.com/services/T01ABCDEF23/B01GHIJKL45/Kx8Zm3Lp9QwErTyUiOpAsDfG";

    // [TP] Stripe live secret key
    private const string StripeSecret = "sk_live_51Kx8Zm3Lp9QwErTyUiOpAsDfGhJkLzXcVbN2q8Zf3LmV2nXw9TgYb1Rk7HdPe";

    // [TP] Twilio Account SID + Auth Token
    private const string TwilioSid = "ACa1b2c3d4e5f60718293a4b5c6d7e8f90";
    private const string TwilioAuthToken = "9f8e7d6c5b4a39281706f5e4d3c2b1a0";

    // [TP] SendGrid API key
    private const string SendGridKey =
        "SG.Kx8Zm3Lp9QwErTyUiOpAs.DfGhJkLzXcVbN2q8Zf3LmV2nXw9TgYb1Rk7HdPe4SuAc";

    // [TP] Mailgun API key
    private const string MailgunKey = "key-3ax6xnjp29jd6fds4gc373sgvjxteol0";

    // [TP] NPM token
    private const string NpmToken = "npm_Kx8Zm3Lp9QwErTyUiOpAsDfGhJkLzXcVbN2q";

    public static string Describe() =>
        $"SaaS: {GitHubPat.Length + GitHubFinePat.Length + SlackBotToken.Length + SlackWebhook.Length + StripeSecret.Length + TwilioSid.Length + TwilioAuthToken.Length + SendGridKey.Length + MailgunKey.Length + NpmToken.Length}";
}
