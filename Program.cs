// Test project for evaluating Snyk Code secret detection.
// ALL credentials in this project are FAKE and generated for testing only.
using SecretsTest.TruePositives;
using SecretsTest.FalsePositives;

Console.WriteLine("Snyk secrets detection test project");
Console.WriteLine(CloudSecrets.Describe());
Console.WriteLine(SaasTokens.Describe());
Console.WriteLine(GenericSecrets.Describe());
Console.WriteLine(ConfigReaderSecrets.Describe());
Console.WriteLine(LookalikeValues.Describe());
Console.WriteLine(SafePatterns.Describe());
