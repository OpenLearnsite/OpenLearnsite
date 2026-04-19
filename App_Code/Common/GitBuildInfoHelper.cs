using System;
using System.IO;

namespace LearnSite.Common
{
    public class GitBuildInfo
    {
        public GitBuildInfo()
        {
            Branch = String.Empty;
            CommitShort = String.Empty;
        }

        public string Branch { get; set; }
        public string CommitShort { get; set; }
        public bool IsRepositoryCheckout { get; set; }
        public bool IsDetachedHead { get; set; }

        public bool HasBuildMetadata
        {
            get
            {
                return !String.IsNullOrEmpty(Branch) || !String.IsNullOrEmpty(CommitShort);
            }
        }

        public bool IsReleaseLineBranch()
        {
            if (String.IsNullOrEmpty(Branch))
            {
                return false;
            }

            return String.Equals(Branch, "master", StringComparison.OrdinalIgnoreCase)
                || String.Equals(Branch, "main", StringComparison.OrdinalIgnoreCase)
                || Branch.StartsWith("release/", StringComparison.OrdinalIgnoreCase);
        }

        public bool IsDevelopmentLine()
        {
            return IsRepositoryCheckout && HasBuildMetadata && !IsReleaseLineBranch();
        }

        public string GetDisplayText()
        {
            if (!HasBuildMetadata)
            {
                return String.Empty;
            }

            if (!String.IsNullOrEmpty(Branch) && !String.IsNullOrEmpty(CommitShort))
            {
                return Branch + " @ " + CommitShort;
            }

            if (!String.IsNullOrEmpty(Branch))
            {
                return Branch;
            }

            return CommitShort ?? String.Empty;
        }
    }

    public class SiteBuildInfo
    {
        public SiteBuildInfo()
        {
            Version = ReleaseLogHelper.ReleaseLogFallbackVersion;
            Git = new GitBuildInfo();
        }

        public string Version { get; set; }
        public GitBuildInfo Git { get; set; }

        public string GetVersionLabel()
        {
            return " 版本" + (Version ?? ReleaseLogHelper.ReleaseLogFallbackVersion);
        }

        public string GetBuildLabel()
        {
            if (Git == null)
            {
                return String.Empty;
            }

            return Git.GetDisplayText();
        }
    }

    public static class GitBuildInfoHelper
    {
        public static GitBuildInfo ReadFromWorkingTree(string siteRootPath)
        {
            GitBuildInfo info = new GitBuildInfo();
            try
            {
                if (String.IsNullOrEmpty(siteRootPath) || !Directory.Exists(siteRootPath))
                {
                    return info;
                }

                GitLocation gitLocation = ResolveGitLocation(siteRootPath);
                if (gitLocation == null || String.IsNullOrEmpty(gitLocation.GitDirectory))
                {
                    return info;
                }

                string headPath = Path.Combine(gitLocation.GitDirectory, "HEAD");
                if (!File.Exists(headPath))
                {
                    return info;
                }

                string headContent = SafeReadAllText(headPath);
                if (String.IsNullOrWhiteSpace(headContent))
                {
                    return info;
                }

                info.IsRepositoryCheckout = true;
                headContent = headContent.Trim();
                if (headContent.StartsWith("ref:", StringComparison.OrdinalIgnoreCase))
                {
                    string refPath = headContent.Substring(4).Trim();
                    info.Branch = ExtractBranchName(refPath);
                    info.CommitShort = ResolveCommitShort(gitLocation, refPath);
                }
                else
                {
                    info.IsDetachedHead = true;
                    info.Branch = "detached";
                    info.CommitShort = ShortCommit(headContent);
                }
            }
            catch
            {
                return new GitBuildInfo();
            }

            return info;
        }

        private static GitLocation ResolveGitLocation(string siteRootPath)
        {
            string dotGitPath = Path.Combine(siteRootPath, ".git");
            if (Directory.Exists(dotGitPath))
            {
                return new GitLocation(dotGitPath, dotGitPath);
            }

            if (!File.Exists(dotGitPath))
            {
                return null;
            }

            string dotGitContent = SafeReadAllText(dotGitPath);
            if (String.IsNullOrWhiteSpace(dotGitContent))
            {
                return null;
            }

            string marker = "gitdir:";
            int markerIndex = dotGitContent.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (markerIndex < 0)
            {
                return null;
            }

            string gitDirectory = dotGitContent.Substring(markerIndex + marker.Length).Trim();
            if (!Path.IsPathRooted(gitDirectory))
            {
                gitDirectory = Path.GetFullPath(Path.Combine(siteRootPath, gitDirectory));
            }

            string commonDirectory = gitDirectory;
            string commonDirMarkerPath = Path.Combine(gitDirectory, "commondir");
            if (File.Exists(commonDirMarkerPath))
            {
                string commonDirValue = SafeReadAllText(commonDirMarkerPath);
                if (!String.IsNullOrWhiteSpace(commonDirValue))
                {
                    commonDirectory = commonDirValue.Trim();
                    if (!Path.IsPathRooted(commonDirectory))
                    {
                        commonDirectory = Path.GetFullPath(Path.Combine(gitDirectory, commonDirectory));
                    }
                }
            }

            return new GitLocation(gitDirectory, commonDirectory);
        }

        private static string ResolveCommitShort(GitLocation gitLocation, string refPath)
        {
            string commit = ResolveCommit(gitLocation, refPath);
            return ShortCommit(commit);
        }

        private static string ResolveCommit(GitLocation gitLocation, string refPath)
        {
            string looseRefPath = refPath.Replace('/', Path.DirectorySeparatorChar);
            string commit = TryReadRef(Path.Combine(gitLocation.GitDirectory, looseRefPath));
            if (!String.IsNullOrEmpty(commit))
            {
                return commit;
            }

            commit = TryReadRef(Path.Combine(gitLocation.CommonDirectory, looseRefPath));
            if (!String.IsNullOrEmpty(commit))
            {
                return commit;
            }

            commit = ReadPackedRef(Path.Combine(gitLocation.GitDirectory, "packed-refs"), refPath);
            if (!String.IsNullOrEmpty(commit))
            {
                return commit;
            }

            return ReadPackedRef(Path.Combine(gitLocation.CommonDirectory, "packed-refs"), refPath);
        }

        private static string TryReadRef(string refFilePath)
        {
            if (!File.Exists(refFilePath))
            {
                return String.Empty;
            }

            return SafeReadAllText(refFilePath).Trim();
        }

        private static string ReadPackedRef(string packedRefsPath, string refPath)
        {
            if (!File.Exists(packedRefsPath))
            {
                return String.Empty;
            }

            string[] lines = SafeReadAllLines(packedRefsPath);
            foreach (string rawLine in lines)
            {
                string line = rawLine == null ? String.Empty : rawLine.Trim();
                if (String.IsNullOrEmpty(line) || line.StartsWith("#", StringComparison.Ordinal) || line.StartsWith("^", StringComparison.Ordinal))
                {
                    continue;
                }

                string[] parts = line.Split(new char[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2 && String.Equals(parts[1], refPath, StringComparison.Ordinal))
                {
                    return parts[0].Trim();
                }
            }

            return String.Empty;
        }

        private static string ExtractBranchName(string refPath)
        {
            const string prefix = "refs/heads/";
            if (refPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return refPath.Substring(prefix.Length);
            }

            return refPath;
        }

        private static string ShortCommit(string commit)
        {
            if (String.IsNullOrWhiteSpace(commit))
            {
                return String.Empty;
            }

            commit = commit.Trim();
            return commit.Length <= 7 ? commit : commit.Substring(0, 7);
        }

        private static string SafeReadAllText(string filePath)
        {
            try
            {
                return File.ReadAllText(filePath);
            }
            catch
            {
                return String.Empty;
            }
        }

        private static string[] SafeReadAllLines(string filePath)
        {
            try
            {
                return File.ReadAllLines(filePath);
            }
            catch
            {
                return new string[0];
            }
        }

        private class GitLocation
        {
            public GitLocation(string gitDirectory, string commonDirectory)
            {
                GitDirectory = gitDirectory;
                CommonDirectory = commonDirectory;
            }

            public string GitDirectory { get; private set; }
            public string CommonDirectory { get; private set; }
        }
    }
}
