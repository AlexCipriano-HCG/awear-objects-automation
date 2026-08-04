using Awear.Generation.Configuration;
using Microsoft.Extensions.Configuration;

namespace Awear.Generation.Tests.Configuration;

[TestClass]
public sealed class AwearConfigLoaderTests
{
    [TestMethod]
    public void FromConfiguration_AllValuesPresent_ReturnsOptions()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["UnityProjectPath"] = @"C:\Projects\Awear-Webview2",
                ["UnityExePath"] = @"C:\Program Files\Unity\Editor\Unity.exe",
            })
            .Build();

        var options = AwearConfigLoader.FromConfiguration(config);

        Assert.AreEqual(@"C:\Projects\Awear-Webview2", options.UnityProjectPath);
        Assert.AreEqual(@"C:\Program Files\Unity\Editor\Unity.exe", options.UnityExePath);
    }

    [TestMethod]
    public void FromConfiguration_MissingValue_Throws()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["UnityProjectPath"] = @"C:\Projects\Awear-Webview2",
            })
            .Build();

        var ex = Assert.ThrowsExactly<InvalidOperationException>(() => AwearConfigLoader.FromConfiguration(config));
        StringAssert.Contains(ex.Message, "UnityExePath");
    }

    [TestMethod]
    public void FromConfiguration_BlankValue_Throws()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["UnityProjectPath"] = "   ",
                ["UnityExePath"] = @"C:\Program Files\Unity\Editor\Unity.exe",
            })
            .Build();

        Assert.ThrowsExactly<InvalidOperationException>(() => AwearConfigLoader.FromConfiguration(config));
    }

    [TestMethod]
    public void Load_LocalOverrideFile_TakesPrecedenceOverBaseFile()
    {
        var tempDir = Directory.CreateTempSubdirectory(nameof(AwearConfigLoaderTests));
        try
        {
            File.WriteAllText(Path.Combine(tempDir.FullName, "appsettings.json"),
                """
                {
                  "UnityProjectPath": "C:/placeholder/Awear-Webview2",
                  "UnityExePath": "C:/placeholder/Unity.exe"
                }
                """);
            File.WriteAllText(Path.Combine(tempDir.FullName, "appsettings.Local.json"),
                """
                {
                  "UnityProjectPath": "C:/Users/dev/Awear-Webview2"
                }
                """);

            var options = AwearConfigLoader.Load(tempDir.FullName);

            Assert.AreEqual("C:/Users/dev/Awear-Webview2", options.UnityProjectPath);
            Assert.AreEqual("C:/placeholder/Unity.exe", options.UnityExePath);
        }
        finally
        {
            tempDir.Delete(recursive: true);
        }
    }

    [TestMethod]
    [DoNotParallelize] // mutates a process-wide environment variable
    public void Load_EnvironmentVariable_TakesPrecedenceOverFiles()
    {
        var tempDir = Directory.CreateTempSubdirectory(nameof(AwearConfigLoaderTests));
        try
        {
            File.WriteAllText(Path.Combine(tempDir.FullName, "appsettings.json"),
                """
                {
                  "UnityProjectPath": "C:/placeholder/Awear-Webview2",
                  "UnityExePath": "C:/placeholder/Unity.exe"
                }
                """);

            Environment.SetEnvironmentVariable("AWEAR_UnityExePath", @"C:\from\env\Unity.exe");
            try
            {
                var options = AwearConfigLoader.Load(tempDir.FullName);
                Assert.AreEqual(@"C:\from\env\Unity.exe", options.UnityExePath);
            }
            finally
            {
                Environment.SetEnvironmentVariable("AWEAR_UnityExePath", null);
            }
        }
        finally
        {
            tempDir.Delete(recursive: true);
        }
    }
}
