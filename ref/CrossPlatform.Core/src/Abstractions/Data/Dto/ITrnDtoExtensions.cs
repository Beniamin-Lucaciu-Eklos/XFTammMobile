using System;
using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public static class ITrnDtoExtensions
    {
        /// <summary>
        /// IsDto
        /// </summary>
        /// <param name="type">Type type</param>
        /// <returns>bool</returns>
        public static bool IsDto(this Type type)
        {
            bool isITrnDto = type is not null && AbstractionsTypeCache.ITrnDto.IsAssignableFrom(type);
            return isITrnDto;
        }

        /// <summary>
        /// GetAllProperties
        /// </summary>
        /// <param name="dtoItems">IEnumerable dynamic dtoItems</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDtoCollection</returns>
        public static TrnDtoCollection GetAllProperties(this IEnumerable<dynamic> dtoItems, TrnDtoSettings dtoSettings)
        {
            TrnDtoCollection items = TrnDtoHelper.GetAllProperties(dtoItems, dtoSettings);
            return items;
        }

        /// <summary>
        /// FilterPropertiesMany
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dtoItems">IEnumerable T dtoItems</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDtoCollection</returns>
        public static TrnDtoCollection FilterPropertiesMany<T>(this IEnumerable<T> dtoItems, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDtoCollection items = TrnDtoHelper.FilterProperties(dtoItems, null, dtoSettings);
            return items;
        }

        /// <summary>
        /// FilterPropertiesMany
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dtoItems">IEnumerable T dtoItems</param>
        /// <param name="properties">IEnumerable string properties</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDtoCollection</returns>
        public static TrnDtoCollection FilterPropertiesMany<T>(this IEnumerable<T> dtoItems, IEnumerable<string> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDtoCollection items = TrnDtoHelper.FilterProperties(dtoItems, properties.ToPropertyInfoMany(), dtoSettings);
            return items;
        }

        /// <summary>
        /// FilterPropertiesMany
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dtoItems">IEnumerable T dtoItems</param>
        /// <param name="properties">IEnumerable TrnPropertyInfo properties</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDtoCollection</returns>
        public static TrnDtoCollection FilterPropertiesMany<T>(this IEnumerable<T> dtoItems, IEnumerable<TrnPropertyInfo> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDtoCollection items = TrnDtoHelper.FilterProperties(dtoItems, properties, dtoSettings);
            return items;
        }

        /// <summary>
        /// FilterProperties
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dto">T dto</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDto</returns>
        public static TrnDto FilterProperties<T>(this T dto, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDto apiDto = TrnDtoHelper.FilterProperties(dto, null, dtoSettings);
            return apiDto;
        }

        /// <summary>
        /// FilterProperties
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dto">T dto</param>
        /// <param name="properties">IEnumerable string properties</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDto</returns>
        public static TrnDto FilterProperties<T>(this T dto, IEnumerable<string> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDto apiDto = TrnDtoHelper.FilterProperties(dto, properties.ToPropertyInfoMany(), dtoSettings);
            return apiDto;
        }

        /// <summary>
        /// FilterProperties
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dto">T dto</param>
        /// <param name="properties">IEnumerable TrnPropertyInfo properties</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDto</returns>
        public static TrnDto FilterProperties<T>(this T dto, IEnumerable<TrnPropertyInfo> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDto apiDto = TrnDtoHelper.FilterProperties(dto, properties, dtoSettings);
            return apiDto;
        }

        /// <summary>
        /// FlatFilterPropertiesMany
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dtoItems">IEnumerable ITrnDto dtoItems</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDtoCollection</returns>
        public static TrnDtoCollection FlatFilterPropertiesMany<T>(this IEnumerable<T> dtoItems, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDtoCollection items = TrnDtoHelper.FlatFilterProperties(dtoItems, null, dtoSettings);
            return items;
        }

        /// <summary>
        /// FlatFilterPropertiesMany
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dtoItems">IEnumerable ITrnDto dtoItems</param>
        /// <param name="properties">IEnumerable string properties</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDtoCollection</returns>
        public static TrnDtoCollection FlatFilterPropertiesMany<T>(this IEnumerable<T> dtoItems, IEnumerable<string> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDtoCollection items = TrnDtoHelper.FlatFilterProperties(dtoItems, properties.ToPropertyInfoMany(), dtoSettings);
            return items;
        }

        /// <summary>
        /// FlatFilterPropertiesMany
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dtoItems">IEnumerable ITrnDto dtoItems</param>
        /// <param name="properties">IEnumerable string properties</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDtoCollection</returns>
        public static TrnDtoCollection FlatFilterPropertiesMany<T>(this IEnumerable<T> dtoItems, IEnumerable<TrnPropertyInfo> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDtoCollection items = TrnDtoHelper.FlatFilterProperties(dtoItems, properties, dtoSettings);
            return items;
        }

        /// <summary>
        /// FlatFilterProperties
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dto">T dto</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDto</returns>
        public static TrnDto FlatFilterProperties<T>(this T dto, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDto apiDto = TrnDtoHelper.FlatFilterProperties(dto, dtoSettings);
            return apiDto;
        }

        /// <summary>
        /// FlatFilterProperties
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dto">T dto</param>
        /// <param name="properties">IEnumerable string properties</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDto</returns>
        public static TrnDto FlatFilterProperties<T>(this T dto, IEnumerable<string> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDto apiDto = TrnDtoHelper.FlatFilterProperties(dto, properties.ToPropertyInfoMany(), dtoSettings);
            return apiDto;
        }

        /// <summary>
        /// FlatFilterProperties
        /// </summary>
        /// <typeparam name="T">T ITrnDto</typeparam>
        /// <param name="dto">T dto</param>
        /// <param name="properties">IEnumerable TrnPropertyInfo properties</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        /// <returns>TrnDto</returns>
        public static TrnDto FlatFilterProperties<T>(this T dto, IEnumerable<TrnPropertyInfo> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            TrnDto apiDto = TrnDtoHelper.FlatFilterProperties(dto, properties, dtoSettings);
            return apiDto;
        }
    }
}