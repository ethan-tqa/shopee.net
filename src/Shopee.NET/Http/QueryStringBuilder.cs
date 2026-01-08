using System.Collections;
using System.Text;
using System.Web;

namespace Shopee.NET.Http;

/// <summary>
/// Utility class for building URL query strings.
/// </summary>
internal sealed class QueryStringBuilder
{
    private readonly List<(string Key, string Value)> _params = [];

    /// <summary>
    /// Adds a parameter to the query string.
    /// </summary>
    /// <param name="key">The parameter name.</param>
    /// <param name="value">The parameter value.</param>
    /// <returns>This instance for method chaining.</returns>
    public QueryStringBuilder Add(string key, object? value)
    {
        if (value is null) return this;

        var stringValue = ConvertToString(value);
        if (stringValue is not null)
        {
            _params.Add((key, stringValue));
        }
        return this;
    }

    /// <summary>
    /// Adds a parameter only if the value is not null.
    /// </summary>
    /// <param name="key">The parameter name.</param>
    /// <param name="value">The parameter value.</param>
    /// <returns>This instance for method chaining.</returns>
    public QueryStringBuilder AddIfNotNull(string key, object? value)
    {
        if (value is not null)
        {
            Add(key, value);
        }
        return this;
    }

    /// <summary>
    /// Adds parameters from an anonymous object's properties.
    /// Property names are converted to snake_case.
    /// </summary>
    /// <param name="obj">The object containing properties to add.</param>
    /// <returns>This instance for method chaining.</returns>
    public QueryStringBuilder AddFromObject(object? obj)
    {
        if (obj is null) return this;

        foreach (var prop in obj.GetType().GetProperties())
        {
            var value = prop.GetValue(obj);
            if (value is not null)
            {
                var name = ToSnakeCase(prop.Name);
                Add(name, value);
            }
        }

        return this;
    }

    /// <summary>
    /// Converts the query string builder to a URL-encoded query string.
    /// </summary>
    /// <returns>The URL-encoded query string.</returns>
    public override string ToString()
    {
        if (_params.Count == 0) return string.Empty;

        return string.Join("&", _params.Select(p =>
            $"{HttpUtility.UrlEncode(p.Key)}={HttpUtility.UrlEncode(p.Value)}"));
    }

    private static string? ConvertToString(object value)
    {
        return value switch
        {
            bool b => b ? "true" : "false",
            DateTime dt => new DateTimeOffset(dt, TimeSpan.Zero).ToUnixTimeSeconds().ToString(),
            DateTimeOffset dto => dto.ToUnixTimeSeconds().ToString(),
            IEnumerable<string> strList => string.Join(",", strList),
            IEnumerable<long> longList => string.Join(",", longList),
            IEnumerable<int> intList => string.Join(",", intList),
            IEnumerable enumerable when value is not string => string.Join(",", enumerable.Cast<object>()),
            _ => value.ToString()
        };
    }

    private static string ToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        var result = new StringBuilder();
        for (var i = 0; i < input.Length; i++)
        {
            var c = input[i];
            if (char.IsUpper(c))
            {
                if (i > 0) result.Append('_');
                result.Append(char.ToLowerInvariant(c));
            }
            else
            {
                result.Append(c);
            }
        }
        return result.ToString();
    }
}
