using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class ObjectsExtensions
{
    /// <summary>
    /// Compare all the public fields and properties of the two provided values 
    /// to ensure they contain the same values, even if they aren’t the same type
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="first"></param>
    /// <param name="second"></param>
    /// <returns></returns>
    public static bool Equivalent<T>(this T first, T second)
    {
        if (object.ReferenceEquals(first, second))
            return true;

        JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            Formatting = Formatting.Indented,
            ContractResolver = TrnNullOrEmptyExcludedResolver.Instance
        };

        string jsonFirst = JsonConvert.SerializeObject(first, settings);
        string jsonSecond = JsonConvert.SerializeObject(second, settings);

        return jsonFirst == jsonSecond;
    }

    /// <summary>
    /// Converts object to dynamic expando object
    /// </summary>
    /// <param name="obj">Converting object</param>
    /// <param name="ignoreNullValues"></param>
    /// <returns>Dynamic expando object</returns>
    public static dynamic ToDynamic(this object obj, bool ignoreNullValues = false)
    {
        IDictionary<string, object> expando = new ExpandoObject();

        foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(obj.GetType()))
        {
            var value = property.GetValue(obj);

            if (!ignoreNullValues || value is not null)
            {
                expando.Add(property.Name, value);
            }
        }

        return expando as ExpandoObject;
    }
}