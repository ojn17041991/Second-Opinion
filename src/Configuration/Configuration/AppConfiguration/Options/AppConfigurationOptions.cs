namespace Configuration.AppConfiguration.Options;

/// <summary>
/// Represents configuration settings for connecting to Azure App Configuration. Use with options binding from the "AppConfiguration" configuration section.
/// </summary>
public class AppConfigurationOptions
{
    /// <summary>
    /// Configuration section path for App Configuration settings.
    /// </summary>
    public const string SectionName = "AppConfiguration";

    /// <summary>
    /// Gets or sets the endpoint of the Azure App Configuration store.
    /// </summary>
    public string Endpoint { get; set; } = string.Empty;
}
