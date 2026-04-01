using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Impostor.Api.Innersloth;
using Impostor.Api.Net.Manager;
using Impostor.Api.Plugins;
using Microsoft.Extensions.Logging;

namespace ImpostorAnyVersion
{
    public class AnyVersionConfig
    {
        public List<string> SupportedVersions { get; set; } = new List<string>();
    }

    [ImpostorPlugin(id: "net.sabafly.anyversion")]
    public class ImpostorAnyVersion : PluginBase
    {
        private readonly ILogger<ImpostorAnyVersion> _logger;
        private readonly ICompatibilityManager _compatibilityManager;
        private readonly string _configPath;

        public ImpostorAnyVersion(ILogger<ImpostorAnyVersion> logger, ICompatibilityManager compatibilityManager)
        {
            _logger = logger;
            _compatibilityManager = compatibilityManager;
            _configPath = Path.Combine(Directory.GetCurrentDirectory(), "plugins", "ImpostorAnyVersion.json");
        }

        public override ValueTask EnableAsync()
        {
            _logger.LogInformation("AnyVersion is enabling and loading versions from file.");

            var group = _compatibilityManager.CompatibilityGroups.FirstOrDefault();
            if (group == null)
            {
                _logger.LogWarning("No compatibility groups found.");
                return default;
            }

            LoadAndRegisterVersions(group);

            return default;
        }

        private void LoadAndRegisterVersions(ICompatibilityManager.CompatibilityGroup group)
        {
            AnyVersionConfig config;

            if (File.Exists(_configPath))
            {
                try
                {
                    var json = File.ReadAllText(_configPath);
                    config = JsonSerializer.Deserialize<AnyVersionConfig>(json) ?? new AnyVersionConfig();
                    _logger.LogInformation("Loaded configuration from {Path}", _configPath);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to load configuration from {Path}", _configPath);
                    config = new AnyVersionConfig();
                }
            }
            else
            {
                _logger.LogInformation("Configuration file not found. Creating default at {Path}", _configPath);
                config = CreateDefaultConfig();
                SaveConfig(config);
            }

            foreach (var versionStr in config.SupportedVersions)
            {
                if (TryParseVersion(versionStr, out var version))
                {
                    _compatibilityManager.AddSupportedVersion(group, version);
                    _logger.LogDebug("Registered version {Version}", version);
                }
                else
                {
                    _logger.LogWarning("Failed to parse version string: {VersionStr}", versionStr);
                }
            }

            _logger.LogInformation("Registered {Count} additional game versions.", config.SupportedVersions.Count);
        }

        private AnyVersionConfig CreateDefaultConfig()
        {
            var config = new AnyVersionConfig();
            // Add some samples
            config.SupportedVersions.Add("2021.6.30");
            config.SupportedVersions.Add("2024.1.1");
            return config;
        }

        private void SaveConfig(AnyVersionConfig config)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(config, options);
                Directory.CreateDirectory(Path.GetDirectoryName(_configPath)!);
                File.WriteAllText(_configPath, json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save configuration to {Path}", _configPath);
            }
        }

        private bool TryParseVersion(string versionStr, out GameVersion version)
        {
            version = default;
            var parts = versionStr.Split('.');
            if (parts.Length < 3) return false;

            if (int.TryParse(parts[0], out int year) &&
                int.TryParse(parts[1], out int month) &&
                int.TryParse(parts[2], out int day))
            {
                int revision = 0;
                if (parts.Length > 3)
                {
                    int.TryParse(parts[3], out revision);
                }

                version = new GameVersion(year, month, day, revision);
                return true;
            }

            return false;
        }

        public override ValueTask DisableAsync()
        {
            _logger.LogInformation("AnyVersion is disabling.");
            return default;
        }
    }
}
