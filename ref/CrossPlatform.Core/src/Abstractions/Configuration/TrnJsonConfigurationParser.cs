using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public class TrnJsonConfigurationParser
{
    private IDictionary<string, string> _data;
    private readonly Stack<string> _paths = new Stack<string>();

    private TrnJsonConfigurationParser()
    {
    }

    public static IDictionary<string, string> Parse(Stream input)
    {
        var jsonDocumentOptions = new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
        };

        using var reader = new StreamReader(input);

        using JsonDocument doc = JsonDocument.Parse(reader.ReadToEnd(), jsonDocumentOptions);

        return Parse(doc, null, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
    }

    public static IDictionary<string, string> Parse(JsonDocument doc, string key, IDictionary<string, string> existingData)
    {
        var parser = new TrnJsonConfigurationParser();

        if (doc.RootElement.ValueKind != JsonValueKind.Object)
        {
            throw new FormatException($"Invalid Top Level JSON Element: {doc.RootElement.ValueKind}");
        }

        if (!key.IsNullOrWhiteSpace())
        {
            parser._paths.Push(key);

            existingData.Where(x => x.Key.StartsWith(key, StringComparison.OrdinalIgnoreCase))
                        .ToList()
                        .Each(x => existingData.Remove(x.Key));
        }

        parser._data = existingData;

        parser.VisitObjectElement(doc.RootElement);

        return parser._data;
    }

    private void VisitObjectElement(JsonElement element)
    {
        var isEmpty = true;

        foreach (JsonProperty property in element.EnumerateObject())
        {
            isEmpty = false;

            EnterContext(property.Name);

            VisitValue(property.Value);

            ExitContext();
        }

        SetNullIfElementIsEmpty(isEmpty);
    }

    private void VisitArrayElement(JsonElement element)
    {
        int index = 0;

        foreach (JsonElement arrayElement in element.EnumerateArray())
        {
            EnterContext(index.ToString());

            VisitValue(arrayElement);

            ExitContext();

            index++;
        }

        SetNullIfElementIsEmpty(isEmpty: index == 0);
    }

    private void VisitValue(JsonElement value)
    {
        Debug.Assert(_paths.Count > 0);

        switch (value.ValueKind)
        {
            case JsonValueKind.Object:
                VisitObjectElement(value);
                break;

            case JsonValueKind.Array:
                VisitArrayElement(value);
                break;

            case JsonValueKind.Number:
            case JsonValueKind.String:
            case JsonValueKind.True:
            case JsonValueKind.False:
            case JsonValueKind.Null:
                {
                    string key = _paths.Peek();

                    if (_data.ContainsKey(key))
                    {
                        throw new FormatException($"duplicated key:{key}");
                    }

                    _data[key] = value.ToString();
                }
                break;

            default:
                throw new FormatException($"Unsupported JSON Token: {value.ValueKind}");
        }
    }

    private void EnterContext(string context)
    {
        _paths.Push(_paths.Count > 0 ? _paths.Peek() + ConfigurationPath.KeyDelimiter + context : context);
    }

    private void ExitContext()
    {
        _paths.Pop();
    }

    private void SetNullIfElementIsEmpty(bool isEmpty)
    {
        if (isEmpty && _paths.Count > 0)
        {
            _data[_paths.Peek()] = null;
        }
    }
}
