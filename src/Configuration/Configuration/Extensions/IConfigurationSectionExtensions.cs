using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace Configuration.Extensions
{
    /// <summary>
    /// Provides extension methods for validating configuration sections and required options.
    /// </summary>
    public static class IConfigurationSectionExtensions
    {
        /// <summary>
        /// Validates that the configuration section exists.
        /// </summary>
        /// <param name="section">Configuration section to validate.</param>
        /// <exception cref="InvalidOperationException">The configuration section is missing.</exception>
        public static void ValidateConfigurationSection(this IConfigurationSection section)
        {
            ArgumentNullException.ThrowIfNull(section);

            if (!section.Exists())
            {
                throw new InvalidOperationException(
                    $"Configuration section '{section.Key}' is missing. " +
                    $"Ensure it is defined in appsettings.json with expected properties.");
            }
        }

        /// <summary>
        /// Validates that the configuration section contains the required values for options type T.
        /// </summary>
        /// <typeparam name="T">The options type that defines the required configuration property names.</typeparam>
        /// <param name="section">The configuration section to validate.</param>
        /// <exception cref="InvalidOperationException">One or more required properties are missing or blank.</exception>
        public static void ValidateConfigurationProperties<T>(this IConfigurationSection section) where T : class
        {
            ArgumentNullException.ThrowIfNull(section);

            var properties = typeof(T)
                .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(p => p.CanRead);

            var missingOrEmptyProperties = new List<string>();

            foreach (var property in properties)
            {
                var value = section[property.Name];

                if (property.PropertyType == typeof(string))
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        missingOrEmptyProperties.Add(property.Name);
                    }
                }
                else
                {
                    var isNullableType = Nullable.GetUnderlyingType(property.PropertyType) != null;
                    if (!isNullableType && string.IsNullOrWhiteSpace(value))
                    {
                        missingOrEmptyProperties.Add(property.Name);
                    }
                }
            }

            if (missingOrEmptyProperties.Count > 0)
            {
                var propertyList = string.Join(", ", missingOrEmptyProperties);
                throw new InvalidOperationException(
                    $"Configuration section '{section.Key}' is incomplete. The following required properties are missing or empty: {propertyList}. " +
                    $"Ensure all properties are defined in appsettings.json under the '{section.Key}' section.");
            }
        }
    }
}