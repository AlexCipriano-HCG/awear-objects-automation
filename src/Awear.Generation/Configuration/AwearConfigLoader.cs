using Microsoft.Extensions.Configuration;

namespace Awear.Generation.Configuration;

/// <summary>
/// Loads <see cref="AwearGenerationOptions"/> from appsettings.json, an optional
/// gitignored appsettings.Local.json override, and AWEAR_-prefixed environment variables
/// (highest precedence) — replacing the legacy per-developer-name-keyed config file.
/// </summary>
public static class AwearConfigLoader
{
    private const string EnvironmentVariablePrefix = "AWEAR_";

    public static AwearGenerationOptions Load(string? basePath = null)
    {
        basePath ??= Directory.GetCurrentDirectory();

        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Local.json", optional: true)
            .AddEnvironmentVariables(EnvironmentVariablePrefix)
            .Build();

        return FromConfiguration(config);
    }

    public static AwearGenerationOptions FromConfiguration(IConfiguration config)
    {
        return new AwearGenerationOptions
        {
            UnityProjectPath = RequireValue(config, "UnityProjectPath"),
            UnityExePath = RequireValue(config, "UnityExePath"),
        };
    }

    private static string RequireValue(IConfiguration config, string key)
    {
        var value = config[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Setting '{key}' is missing or empty. Set it in appsettings.Local.json " +
                $"(gitignored, per-developer) or the {EnvironmentVariablePrefix}{key} environment variable.");
        }

        return value;
    }
}
