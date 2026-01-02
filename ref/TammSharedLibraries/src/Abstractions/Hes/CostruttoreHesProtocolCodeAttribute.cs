using System;
using System.Linq;
using System.Reflection;

namespace SharedDataStore;

[Serializable]
[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public class CostruttoreHesProtocolCodeAttribute : Terranova.CrossPlatform.Core.Abstractions.HesProtocolCodeAttribute
{
    /// <summary>
    /// Value
    /// </summary>
    public new Costruttore Value { get; private set; }

    /// <summary>
    /// CostruttoreHesProtocolCodeAttribute
    /// </summary>
    /// <param name="hesProtocolCode">string hesProtocolCode</param>
    public CostruttoreHesProtocolCodeAttribute(Costruttore hesProtocolCode)
        : base(hesProtocolCode.ToString())
    {
        Value = hesProtocolCode;
    }
}

public static class CostruttoreHesProtocolCodeAttributeExtensions
{
    public static Costruttore? GetCostruttoreHesProtocolCodeOrDefault(this Enum enumItem)
    {
        var attrHesProtocolCode = enumItem.GetType().GetField(enumItem.ToString()).GetCustomAttributes<CostruttoreHesProtocolCodeAttribute>(false).FirstOrDefault();
        return attrHesProtocolCode is not null ? attrHesProtocolCode.Value : null;
    }
}