namespace SecretsTest.TruePositives;

// EXPECTED: the real findings live in appsettings.json, .env and web.config.
// This class just reads them, so the files are part of the project.
public static class ConfigReaderSecrets
{
    public static string Describe()
    {
        var baseDir = AppContext.BaseDirectory;
        return $"Config files expected next to binary: {baseDir}";
    }
}
