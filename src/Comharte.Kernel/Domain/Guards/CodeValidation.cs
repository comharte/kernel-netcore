namespace Comharte.Kernel.Domain.Guards;

public static partial class CodeValidation
{
    [GeneratedRegex("^[A-Za-z0-9\\-.]+$")]
    private static partial Regex AllowedCharactersRegex();

    public static bool IsValid(string input)
    {
        if (string.IsNullOrEmpty(input))
            return false;

        return AllowedCharactersRegex().IsMatch(input);
    }
}
