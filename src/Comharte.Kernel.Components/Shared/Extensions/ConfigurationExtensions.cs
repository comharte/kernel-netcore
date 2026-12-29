namespace Comharte.Kernel.Components.Shared.Extensions;

public static class ConfigurationExtensions
{
    private const string ConfigurationSuffix = "Configuration";

    private static string SanitizeSectionKey(string key)
        => key.EndsWith(ConfigurationSuffix, StringComparison.Ordinal) && key.Length > ConfigurationSuffix.Length
            ? key[..^ConfigurationSuffix.Length]
            : key;

    public static bool TryGetSectionValue<T>(this IConfiguration configuration, string section, [MaybeNullWhen(false)] out T sectionValue)
    {
        sectionValue = configuration.GetSection(section).Get<T>();
        return sectionValue != null;
    }

    public static bool TryGetSectionValue<T>(this IConfiguration configuration, [MaybeNullWhen(false)] out T sectionValue)
        => configuration.TryGetSectionValue<T>(SanitizeSectionKey(typeof(T).Name), out sectionValue);

    public static T GetSectionValueOrDefault<T>(this IConfiguration configuration, T defaultValue)
        => configuration.TryGetSectionValue<T>(out var value) ? value : defaultValue;

    public static T GetRequiredSectionValue<T>(this IConfiguration configuration, string section)
        => configuration.TryGetSectionValue<T>(section, out var sectionValue)
            ? sectionValue!
            : throw new ArgumentException($"Configuration missing section: {section}");
}
