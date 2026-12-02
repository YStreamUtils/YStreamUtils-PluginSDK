namespace YStreamUtils.SDK.Plugin;

/// <summary>
/// Declares the assembly-level metadata for a YStreamUtils plugin, used to generate its <see cref="PluginManifest"/>.
/// </summary>
/// <param name="name">The unique name of the plugin.</param>
/// <param name="version">The semantic version of the plugin (e.g., <c>v1.0.0</c>).</param>
/// <param name="description">A short summary of what the plugin does.</param>
/// <param name="sourceOwner">The GitHub owner or organization hosting the plugin source.</param>
/// <param name="sourceRepository">The GitHub repository name hosting the plugin source.</param>
/// <param name="tags">Descriptive tags indicating what the plugin does (no security implications).</param>
/// <param name="authors">The list of plugin authors.</param>
/// <param name="settingsType">Optional settings type associated with the plugin.</param>
[AttributeUsage(AttributeTargets.Assembly)]
public sealed class PluginManifestAttribute(
    string name,
    string version,
    string description,
    string sourceOwner,
    string sourceRepository,
    string[] tags,
    string[] authors,
    Type? settingsType = null)
    : Attribute
{
    /// <summary>Gets the unique name of the plugin.</summary>
    public string Name { get; } = name;

    /// <summary>Gets the version string of the plugin.</summary>
    public string Version { get; } = version;

    /// <summary>Gets the plugin description.</summary>
    public string Description { get; } = description;

    /// <summary>Gets the source repository owner or organization.</summary>
    public string SourceOwner { get; } = sourceOwner;

    /// <summary>Gets the source repository name.</summary>
    public string SourceRepository { get; } = sourceRepository;

    /// <summary>Gets the permission identifiers requested by the plugin.</summary>

    /// <summary>Gets the descriptive tags indicating what the plugin does (no security implications).</summary>
    public string[] Tags { get; } = tags;

    /// <summary>Gets the plugin authors.</summary>

    /// <summary>Gets the plugin authors.</summary>
    public string[] Authors { get; } = authors;

    /// <summary>Gets the optional settings model type for the plugin.</summary>
    public Type? SettingsType { get; } = settingsType;

    /// <summary>
    /// Gets or sets an optional URL overriding the default repository-root <c>README.md</c> location.
    /// Useful for monorepo plugins or plugins with custom documentation paths.
    /// </summary>
    public string? ReadmeUrl { get; set; }

    /// <summary>
    /// Gets or sets an optional URL overriding the default repository-root <c>CHANGELOG.md</c> location.
    /// Useful for monorepo plugins or plugins with custom documentation paths.
    /// </summary>
    public string? ChangelogUrl { get; set; }

    /// <summary>
    /// Converts this attribute into a serializable <see cref="PluginManifest"/> instance.
    /// </summary>
    /// <returns>A populated <see cref="PluginManifest"/>.</returns>
    public PluginManifest ToManifest() => new()
    {
        Name = Name,
        Version = Version,
        Tags = [.. Tags],
        Authors = [.. Authors],
        Source = new SourceConfig { Owner = SourceOwner, Repository = SourceRepository },
        Documentation = new DocumentationConfig
        {
            Description = Description,
            ReadmeUrl = ReadmeUrl,
            ChangelogUrl = ChangelogUrl
        }
    };
}