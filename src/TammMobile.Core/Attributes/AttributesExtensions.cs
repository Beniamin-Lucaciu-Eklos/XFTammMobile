using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using TammMobile.Core.Attributes;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core
{
    public static class AttributesExtensions
    {
        public static int GetPdrMaxLength<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
            where TSource : class
            where TProperty : IValueInfo<string>
        {
            PropertyInfo propInfo = source.GetPropertyInfo(propertyLambda);
            SupplyPointCodeMaxLengthAttribute attrMaxLength = propInfo.GetCustomAttributes(typeof(SupplyPointCodeMaxLengthAttribute), false).FirstOrDefault() as SupplyPointCodeMaxLengthAttribute;
            return attrMaxLength is not null ? attrMaxLength.PdrMaxLength : 0;
        }

        public static int GetPodMaxLength<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
            where TSource : class
            where TProperty : IValueInfo<string>
        {
            PropertyInfo propInfo = source.GetPropertyInfo(propertyLambda);
            SupplyPointCodeMaxLengthAttribute attrMaxLength = propInfo.GetCustomAttributes(typeof(SupplyPointCodeMaxLengthAttribute), false).FirstOrDefault() as SupplyPointCodeMaxLengthAttribute;
            return attrMaxLength is not null ? attrMaxLength.PodMaxLength : 0;
        }

        public static bool SupportsDLS(this Enum enumItem)
        {
            if (enumItem is null)
                return false;

            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            SupportDLSAttribute attrValue = fi.GetCustomAttributes(typeof(SupportDLSAttribute), false).FirstOrDefault() as SupportDLSAttribute;
            return attrValue is not null ? attrValue.Value : false;
        }

        public static bool SupportsDLSBeginEndSettings(this Enum enumItem)
        {
            if (enumItem is null)
                return false;

            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            SupportDLSBeginEndSettingsAttribute attrValue = fi.GetCustomAttributes(typeof(SupportDLSBeginEndSettingsAttribute), false).FirstOrDefault() as SupportDLSBeginEndSettingsAttribute;
            return attrValue is not null ? attrValue.Value : false;
        }

//TMBL TO BE CHCKED
        public static short GetTimeZoneDeviation(this Enum enumItem)
        {
            if (enumItem is null)
                return 0;

            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            TimeZoneDeviationAttribute attrValue = fi.GetCustomAttributes(typeof(TimeZoneDeviationAttribute), false).FirstOrDefault() as TimeZoneDeviationAttribute;
            return attrValue is not null ? attrValue.Value : (short)0;
        }

        public static float MaxFlow(this Enum enumItem)
        {
            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            MaxFlowAttribute attrValue = fi.GetCustomAttributes(typeof(MaxFlowAttribute), false).FirstOrDefault() as MaxFlowAttribute;
            return attrValue is not null ? attrValue.Value : 0.0f;
        }
    }
}