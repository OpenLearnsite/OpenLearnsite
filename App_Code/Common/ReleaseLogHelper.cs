using System;
using System.IO;
using System.Text.RegularExpressions;

namespace LearnSite.Common
{
    public static class ReleaseLogHelper
    {
        public const string ReleaseLogFallbackVersion = "v1.6.0.0";

        private static readonly Regex VersionLineRegex = new Regex(@"^(version|release|tag|tag_name)\s*[:=]\s*(?<version>v?\d+(?:\.\d+){0,3})$", RegexOptions.IgnoreCase);
        private static readonly Regex VersionTokenRegex = new Regex(@"(?<version>v?\d+(?:\.\d+){0,3})", RegexOptions.IgnoreCase);

        public static string ReadCurrentVersion(string releaseLogPath)
        {
            return ReadCurrentVersion(releaseLogPath, ReleaseLogFallbackVersion);
        }

        public static string ReadCurrentVersion(string releaseLogPath, string fallbackVersion)
        {
            if (String.IsNullOrWhiteSpace(fallbackVersion))
            {
                fallbackVersion = ReleaseLogFallbackVersion;
            }

            try
            {
                if (String.IsNullOrWhiteSpace(releaseLogPath) || !File.Exists(releaseLogPath))
                {
                    return fallbackVersion;
                }

                return ParseCurrentVersion(File.ReadAllText(releaseLogPath), fallbackVersion);
            }
            catch
            {
                return fallbackVersion;
            }
        }

        public static string ParseCurrentVersion(string content)
        {
            return ParseCurrentVersion(content, ReleaseLogFallbackVersion);
        }

        public static string ParseCurrentVersion(string content, string fallbackVersion)
        {
            if (String.IsNullOrWhiteSpace(fallbackVersion))
            {
                fallbackVersion = ReleaseLogFallbackVersion;
            }

            if (String.IsNullOrWhiteSpace(content))
            {
                return fallbackVersion;
            }

            string[] lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (String.IsNullOrEmpty(line) || line.StartsWith("#"))
                {
                    continue;
                }

                Match namedMatch = VersionLineRegex.Match(line);
                if (namedMatch.Success)
                {
                    return NormalizeVersion(namedMatch.Groups["version"].Value, fallbackVersion);
                }

                Match tokenMatch = VersionTokenRegex.Match(line);
                if (tokenMatch.Success)
                {
                    return NormalizeVersion(tokenMatch.Groups["version"].Value, fallbackVersion);
                }
            }

            return fallbackVersion;
        }

        public static string NormalizeVersion(string version)
        {
            return NormalizeVersion(version, ReleaseLogFallbackVersion);
        }

        public static string NormalizeVersion(string version, string fallbackVersion)
        {
            if (String.IsNullOrWhiteSpace(fallbackVersion))
            {
                fallbackVersion = ReleaseLogFallbackVersion;
            }

            if (String.IsNullOrWhiteSpace(version))
            {
                return fallbackVersion;
            }

            string cleanVersion = version.Trim();
            Match versionMatch = VersionTokenRegex.Match(cleanVersion);
            if (!versionMatch.Success)
            {
                return fallbackVersion;
            }

            string normalized = versionMatch.Groups["version"].Value.Trim();
            if (!normalized.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            {
                normalized = "v" + normalized;
            }

            return normalized;
        }
    }
}
