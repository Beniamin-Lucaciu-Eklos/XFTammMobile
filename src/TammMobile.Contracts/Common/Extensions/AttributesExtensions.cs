using System;
using System.Linq;
using System.Reflection;
using System.Linq.Expressions;
using TammMobile.Contracts.IValue;
using TammMobile.Core;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Common.Extensions
{
    public static class AttributesExtensions
    {
        public static int GetMaxLength<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
            where TSource : class, new()
            where TProperty : IValueInfo<string>
        {
            PropertyInfo propInfo = source.GetPropertyInfo(propertyLambda);
            Contracts.Attributes.MaxLengthAttribute attrMaxLength = propInfo.GetCustomAttributes(typeof(Contracts.Attributes.MaxLengthAttribute), false).FirstOrDefault() as Contracts.Attributes.MaxLengthAttribute;
            return attrMaxLength != null ? attrMaxLength.MaxLength : 0;
        }

        public static int GetPdrMaxLength<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
            where TSource : class, new()
            where TProperty : IValueInfo<string>
        {
            PropertyInfo propInfo = source.GetPropertyInfo(propertyLambda);
            MeteringPointIDMaxLengthAttribute attrMaxLength = propInfo.GetCustomAttributes(typeof(MeteringPointIDMaxLengthAttribute), false).FirstOrDefault() as MeteringPointIDMaxLengthAttribute;
            return attrMaxLength != null ? attrMaxLength.PdrMaxLength : 0;
        }

        public static int GetPodMaxLength<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
            where TSource : class, new()
            where TProperty : IValueInfo<string>
        {
            PropertyInfo propInfo = source.GetPropertyInfo(propertyLambda);
            MeteringPointIDMaxLengthAttribute attrMaxLength = propInfo.GetCustomAttributes(typeof(MeteringPointIDMaxLengthAttribute), false).FirstOrDefault() as MeteringPointIDMaxLengthAttribute;
            return attrMaxLength != null ? attrMaxLength.PodMaxLength : 0;
        }

        public static string GetWSValue(this Enum enumItem)
        {
            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            WSValueAttribute attrWSValue = fi.GetCustomAttributes(typeof(WSValueAttribute), false).FirstOrDefault() as WSValueAttribute;
            return attrWSValue != null ? attrWSValue.Value : enumItem.ToString();
        }

        public static bool SupportsDLS(this Enum enumItem)
        {
            if (enumItem == null)
                return false;

            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            Core.SupportDLSAttribute attrValue = fi.GetCustomAttributes(typeof(Core.SupportDLSAttribute), false).FirstOrDefault() as SupportDLSAttribute;
            return attrValue != null ? attrValue.Value : false;
        }

        public static bool SupportsDLSBeginEndSettings(this Enum enumItem)
        {
            if (enumItem == null)
                return false;

            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            SupportDLSBeginEndSettingsAttribute attrValue = fi.GetCustomAttributes(typeof(SupportDLSBeginEndSettingsAttribute), false).FirstOrDefault() as SupportDLSBeginEndSettingsAttribute;
            return attrValue != null ? attrValue.Value : false;
        }

        public static float MaxFlow(this Enum enumItem)
        {
            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            MaxFlowAttribute attrValue = fi.GetCustomAttributes(typeof(MaxFlowAttribute), false).FirstOrDefault() as MaxFlowAttribute;
            return attrValue != null ? attrValue.Value : 0.0f;
        }
    }
}