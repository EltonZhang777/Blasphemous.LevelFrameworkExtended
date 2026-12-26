#nullable enable
using Blasphemous.LevelFrameworkExtended.LedgeGrabFixtureTests;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LedgeGrabFixturePackagingTests;

/// <summary>
/// Guards the boundary between test fixtures and the deployable mod package. It reads the real
/// build files and, when the Release package exists, the publish directory and its zip archive.
/// </summary>
public class LedgeGrabFixturePackagingTests
{
    private const string PackageOptInCondition =
        "<DeployPackage Condition=\"'$(DeployToGame)' == 'true' AND '$(DevFolder)' != '' AND Exists('$(DevFolder)')\">true</DeployPackage>";

    private static readonly string[] ForbiddenPackageMarkers =
    [
        "ledge-grab-fixtures",
        "LedgeGrabFixture",
        "Blasphemous.LevelFrameworkExtended.Tests",
        "D08Z01S01.json",
        "xunit",
        "testhost",
        ".Tests",
        "TestResults",
        "tests/",
    ];

    [Fact]
    public void FixturesAreIncludedOnlyByTheNonPackableTestProject()
    {
        string root = FindRepositoryRoot();
        string fixtureSource = Path.Combine(root, "test", "ledge-grab-fixtures");
        string[] sourceFiles = Directory.GetFiles(fixtureSource, "*.json", SearchOption.AllDirectories);
        Assert.Equal(LedgeGrabFixtureMatrix.Fixtures.Count, sourceFiles.Length);
        Assert.Equal(
            LedgeGrabFixtureMatrix.Fixtures.Keys.OrderBy(name => name, StringComparer.Ordinal),
            sourceFiles.Select(path => Path.GetFileName(Path.GetDirectoryName(path)) ?? string.Empty)
                .OrderBy(name => name, StringComparer.Ordinal));

        string testProjectPath = Path.Combine(
            root,
            "Blasphemous.LevelFrameworkExtended.Tests",
            "Blasphemous.LevelFrameworkExtended.Tests.csproj");
        string testProject = File.ReadAllText(testProjectPath);
        Assert.Contains("<IsPackable>false</IsPackable>", testProject, StringComparison.Ordinal);
        Assert.Contains("Include=\"xunit\"", testProject, StringComparison.Ordinal);
        Assert.Contains("Include=\"Microsoft.NET.Test.Sdk\"", testProject, StringComparison.Ordinal);
        Assert.Contains(
            "<None Include=\"..\\test\\ledge-grab-fixtures\\**\\*.json\"",
            testProject,
            StringComparison.Ordinal);
        Assert.Contains("CopyToOutputDirectory=\"PreserveNewest\"", testProject, StringComparison.Ordinal);

        string modDirectory = Path.Combine(root, "Blasphemous.LevelFrameworkExtended");
        string modProject = File.ReadAllText(
            Path.Combine(modDirectory, "Blasphemous.LevelFrameworkExtended.csproj"));
        Assert.DoesNotContain("ledge-grab-fixtures", modProject, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("LedgeGrabFixture", modProject, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Microsoft.NET.Test.Sdk", modProject, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("xunit", modProject, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("testhost", modProject, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(
            "Blasphemous.LevelFrameworkExtended.Tests.csproj",
            modProject,
            StringComparison.OrdinalIgnoreCase);
        Assert.False(Directory.Exists(Path.Combine(modDirectory, "test")));
        Assert.False(Directory.Exists(Path.Combine(modDirectory, "fixtures")));
        Assert.Empty(Directory.GetFiles(modDirectory, "D08Z01S01.json", SearchOption.AllDirectories));

        string packageTargets = File.ReadAllText(Path.Combine(root, "PackageMod.targets"));
        Assert.DoesNotContain("ledge-grab-fixtures", packageTargets, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("LedgeGrabFixture", packageTargets, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(".Tests", packageTargets, StringComparison.Ordinal);
        Assert.DoesNotContain("test\\", packageTargets, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("test/", packageTargets, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("fixtures", packageTargets, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Microsoft.NET.Test.Sdk", packageTargets, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("xunit", packageTargets, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("testhost", packageTargets, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("TestResults", packageTargets, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ReleasePublishDirectoryAndZipDoNotContainFixtures()
    {
        string root = FindRepositoryRoot();
        string publishDirectory = Path.Combine(root, "publish", "LevelFrameworkExtended");
        string zipPath = Path.Combine(root, "publish", "LevelFrameworkExtended.zip");
        Assert.True(
            Directory.Exists(publishDirectory),
            "The Release package directory was not produced; build the test project in Release first.");
        Assert.True(
            File.Exists(zipPath),
            "The Release package zip was not produced; build the test project in Release first.");

        string[] publishedFiles = Directory.GetFiles(publishDirectory, "*", SearchOption.AllDirectories);
        Assert.NotEmpty(publishedFiles);
        foreach (string publishedFile in publishedFiles)
        {
            string relative = publishedFile.Substring(publishDirectory.Length + 1);
            AssertAllowedPackagePath(relative);
        }

        using FileStream stream = File.OpenRead(zipPath);
        using ZipArchive archive = new(stream, ZipArchiveMode.Read);
        Assert.NotEmpty(archive.Entries);
        bool foundAssembly = false;
        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            string normalized = entry.FullName.Replace('\\', '/');
            AssertAllowedPackagePath(normalized);
            if (string.Equals(normalized, "plugins/LevelFrameworkExtended.dll", StringComparison.Ordinal))
            {
                foundAssembly = true;
            }
        }
        Assert.True(foundAssembly);
    }

    [Fact]
    public void DeploymentRemainsExplicitlyOptInAndIsNotEnabledByProjectFiles()
    {
        string root = FindRepositoryRoot();
        string packageTargets = File.ReadAllText(Path.Combine(root, "PackageMod.targets"));
        Assert.Contains(PackageOptInCondition, packageTargets, StringComparison.Ordinal);
        Assert.Contains(
            "<ItemGroup Condition=\"'$(DeployPackage)' == 'true'\">",
            packageTargets,
            StringComparison.Ordinal);
        Assert.Contains(
            "<Copy Condition=\"'$(DeployPackage)' == 'true'\"",
            packageTargets,
            StringComparison.Ordinal);

        List<string> buildFiles = [];
        foreach (string pattern in new[] { "*.props", "*.targets" })
        {
            buildFiles.AddRange(Directory.GetFiles(root, pattern, SearchOption.TopDirectoryOnly));
        }
        buildFiles.Add(Path.Combine(
            root,
            "Blasphemous.LevelFrameworkExtended",
            "Blasphemous.LevelFrameworkExtended.csproj"));
        buildFiles.Add(Path.Combine(
            root,
            "Blasphemous.LevelFrameworkExtended.Tests",
            "Blasphemous.LevelFrameworkExtended.Tests.csproj"));
        Assert.NotEmpty(buildFiles);
        foreach (string buildFile in buildFiles)
        {
            string text = File.ReadAllText(buildFile);
            Assert.False(
                Regex.IsMatch(
                    text,
                    @"<\s*DeployToGame\s*>\s*true\s*<\s*/\s*DeployToGame\s*>",
                    RegexOptions.IgnoreCase),
                $"Permanent DeployToGame opt-in found in '{buildFile}'.");
            Assert.False(
                Regex.IsMatch(
                    text,
                    @"<\s*DeployPackage\s*>\s*true\s*<\s*/\s*DeployPackage\s*>",
                    RegexOptions.IgnoreCase),
                $"Permanent DeployPackage opt-in found in '{buildFile}'.");
        }
    }

    private static void AssertAllowedPackagePath(string relativePath)
    {
        string normalized = relativePath.Replace('\\', '/');
        foreach (string marker in ForbiddenPackageMarkers)
        {
            Assert.DoesNotContain(marker, normalized, StringComparison.OrdinalIgnoreCase);
        }
        Assert.False(
            normalized.IndexOf("ledge-grab", StringComparison.OrdinalIgnoreCase) >= 0,
            $"Ledge-grab artifact unexpectedly belongs to the release package: '{normalized}'.");
        Assert.False(
            normalized.IndexOf("fixture", StringComparison.OrdinalIgnoreCase) >= 0,
            $"Fixture artifact unexpectedly belongs to the release package: '{normalized}'.");
        Assert.True(
            normalized.EndsWith(".dll", StringComparison.OrdinalIgnoreCase),
            $"Release package contains a non-assembly artifact: '{normalized}'.");
    }

    internal static string FindRepositoryRoot()
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current != null)
        {
            if (File.Exists(Path.Combine(current.FullName, "PackageMod.targets"))
                && File.Exists(Path.Combine(current.FullName, "Blasphemous.LevelFrameworkExtended.sln")))
            {
                return current.FullName;
            }
            current = current.Parent;
        }
        throw new InvalidOperationException(
            "Could not locate the repository root above the test output directory.");
    }
}
