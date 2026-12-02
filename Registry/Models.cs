using System.Text.Json.Serialization;
using YStreamUtils.SDK.Plugin;

namespace YStreamUtils.SDK.Registry;

/// <summary>
/// Represents a plugin registry distribution index containing metadata and available plugin manifests.
/// </summary>
public class RegistryDistribution
{
    /// <summary>Gets or sets the display name of the registry distribution.</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } =  string.Empty;
    
    /// <summary>Gets or sets the description of the registry distribution.</summary>
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    
    /// <summary>Gets or sets the source repository hosting the registry.</summary>
    [JsonPropertyName("source")]
    public SourceConfig Source { get; set; } = new()
    {
        Repository = "Not Initialized",
        Owner =  "Not Initialized"
    };
    
    /// <summary>Gets the list of plugin manifests published in this distribution.</summary>
    [JsonPropertyName("plugins")]
    public List<PluginManifest> Plugins { get; init; } = [];
}