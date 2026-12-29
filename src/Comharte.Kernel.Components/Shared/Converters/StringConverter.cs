namespace Comharte.Kernel.Components.Shared.Converters;

public static class StringConverter
{
    private interface IConverter
    {
        object? Convert(string value);
        bool TryConvert(string value, out object? result);
    }

    private class Converter<TTarget>(Func<string, TTarget> convert) : IConverter
    {
        public object? Convert(string value) => convert(value);

        public bool TryConvert(string value, out object? result)
        {
            try
            {
                result = convert(value);
                return true;
            }
            catch
            {
                result = default(TTarget);
                return false;
            }
        }
    }

    private static readonly Dictionary<Type, IConverter> _converters = new()
    {
        { typeof(Guid),     new Converter<Guid>(Guid.Parse) },
        { typeof(int),      new Converter<int>(int.Parse) },
        { typeof(long),     new Converter<long>(long.Parse) },
        { typeof(bool),     new Converter<bool>(bool.Parse) },
        { typeof(DateTime), new Converter<DateTime>(DateTime.Parse) },
        { typeof(double),   new Converter<double>(double.Parse) },
        { typeof(string),   new Converter<string>(s => s) },
    };

    public static TTarget Convert<TTarget>(this string value)
    {
        if (!_converters.TryGetValue(typeof(TTarget), out var converter))
            throw new NotSupportedException($"No converter registered for type {typeof(TTarget).Name}.");
        return (TTarget)converter.Convert(value)!;
    }

    public static bool TryConvert<TTarget>(this string value, out TTarget result)
    {
        if (!_converters.TryGetValue(typeof(TTarget), out var converter) || !converter.TryConvert(value, out var obj))
        {
            result = default!;
            return false;
        }
        result = (TTarget)obj!;
        return true;
    }
}
