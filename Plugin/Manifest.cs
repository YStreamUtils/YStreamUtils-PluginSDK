using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace YStreamUtils.SDK.Plugin;

/// <summary>
/// Represents the JSON-serializable manifest describing a YStreamUtils plugin.
/// </summary>
public record PluginManifest
{
    /// <summary>Gets the unique name of the plugin.</summary>
    [Required]
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Gets the version string of the plugin.</summary>
    [Required]
    [JsonPropertyName("version")]
    public required string Version { get; init; }

    /// <summary>Gets the descriptive tags indicating what the plugin does (no security implications).</summary>
    [Required]
    [JsonPropertyName("tags")]
    public required List<string> Tags { get; init; }

    /// <summary>Gets the list of plugin authors.</summary>
    [Required]
    [JsonPropertyName("authors")]
    public required List<string> Authors { get; init; }

    /// <summary>Gets the source repository configuration for the plugin.</summary>
    [Required]
    [JsonPropertyName("source")]
    public required SourceConfig Source { get; init; }

    /// <summary>Gets the documentation configuration for the plugin.</summary>
    [Required]
    [JsonPropertyName("documentation")]
    public required DocumentationConfig Documentation { get; init; }
}

/// <summary>
/// Identifies the source repository hosting a plugin or registry distribution.
/// </summary>
public record SourceConfig
{
    /// <summary>Gets the repository name.</summary>
    [Required]
    [JsonPropertyName("repository")]
    public required string Repository { get; init; }

    /// <summary>Gets the repository owner or organization.</summary>
    [Required]
    [JsonPropertyName("owner")]
    public required string Owner { get; init; }
}

/// <summary>
/// Describes a plugin's documentation metadata and optional URL overrides.
/// </summary>
public record DocumentationConfig
{
    /// <summary>Gets the short description of the plugin.</summary>
    [Required]
    [JsonPropertyName("description")]
    public required string Description { get; init; }

    /// <summary>
    /// Gets an optional URL overriding the default repository-root <c>README.md</c> path.
    /// </summary>
    [JsonPropertyName("readmeUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ReadmeUrl { get; init; }

    /// <summary>
    /// Gets an optional URL overriding the default repository-root <c>CHANGELOG.md</c> path.
    /// </summary>
    [JsonPropertyName("changelogUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ChangelogUrl { get; init; }
}