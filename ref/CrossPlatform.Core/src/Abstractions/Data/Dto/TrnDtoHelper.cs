using System;
using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    internal static class TrnDtoHelper
    {
        private static readonly Func<MappedProperty, string> GetPropertyName = new Func<MappedProperty, string>(mp => mp.Name);
        private static readonly Func<MappedProperty, string> GetPropertyUniqueName = new Func<MappedProperty, string>(mp => mp.UniqueName);

        private static DtoDescriptor GetRightDescriptor<T>(IEnumerable<TrnPropertyInfo> properties)
            where T : ITrnDto
        {
            DtoDescriptor descriptor = properties is not null && properties.Count() > 0
                                        ? DtoDescriptor.Create<T>(properties)
                                        : DtoDescriptor.Create<T>(withAllMappedProperties: true);
            return descriptor;
        }

        public static TrnDtoCollection GetAllProperties(this IEnumerable<dynamic> dtoItems, TrnDtoSettings dtoSettings)
        {
            TrnDtoCollection apiDtoItems = new TrnDtoCollection(dtoItems, dtoSettings);
            return apiDtoItems;
        }

        public static TrnDtoCollection FilterProperties<T>(IEnumerable<T> dtoItems, IEnumerable<TrnPropertyInfo> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            DtoDescriptor descriptor = GetRightDescriptor<T>(properties);

            TrnDtoCollection apiDtoItems = new TrnDtoCollection(properties, dtoSettings, descriptor);

            foreach (T dto in dtoItems)
            {
                apiDtoItems.Add(TraverseAndFilterProperties(dto, dtoSettings, descriptor));
            }

            return apiDtoItems;
        }

        public static TrnDto FilterProperties<T>(T dto, IEnumerable<TrnPropertyInfo> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            DtoDescriptor descriptor = GetRightDescriptor<T>(properties);

            TrnDto apiDto = TraverseAndFilterProperties(dto, dtoSettings, descriptor);
            return apiDto;
        }

        private static TrnDto TraverseAndFilterProperties<T>(T dto, TrnDtoSettings dtoSettings, DtoDescriptor descriptor)
            where T : ITrnDto
        {
            TrnDto apiDto = new TrnDto(dtoSettings);

            FillWithProperties(dto, descriptor.RootProperties, apiDto, GetPropertyName);

            foreach (var childDescriptor in descriptor.Children)
            {
                ITrnDto childDto = childDescriptor.GetValue(dto);

                TrnDto child = TraverseAndFilterProperties(childDto, dtoSettings, childDescriptor);
                
                apiDto.Add(childDescriptor.Property.Name, child);
            }

            return apiDto;
        }

        public static TrnDtoCollection FlatFilterProperties<T>(IEnumerable<T> dtoItems, IEnumerable<TrnPropertyInfo> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            DtoDescriptor descriptor = GetRightDescriptor<T>(properties);

            var apiDtoItems = new TrnDtoCollection(properties, dtoSettings, descriptor);

            foreach (T dto in dtoItems)
            {
                TrnDto apiDto = new TrnDto(dtoSettings);

                FlatTraverseAndFilterProperties(dto, descriptor, apiDto);

                apiDtoItems.Add(apiDto);
            }

            return apiDtoItems;
        }

        public static TrnDto FlatFilterProperties<T>(T dto, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            return FlatFilterProperties(dto, null, dtoSettings);
        }

        public static TrnDto FlatFilterProperties<T>(T dto, IEnumerable<TrnPropertyInfo> properties, TrnDtoSettings dtoSettings)
            where T : ITrnDto
        {
            DtoDescriptor descriptor = GetRightDescriptor<T>(properties);

            TrnDto apiDto = new TrnDto(dtoSettings);

            FlatTraverseAndFilterProperties(dto, descriptor, apiDto);

            return apiDto;
        }

        private static void FlatTraverseAndFilterProperties<T>(T dto, DtoDescriptor descriptor, TrnDto apiDto)
            where T : ITrnDto
        {
            FillWithProperties(dto, descriptor.RootProperties, apiDto, GetPropertyUniqueName);

            foreach (var childDescriptor in descriptor.Children)
            {
                ITrnDto childDto = childDescriptor.GetValue(dto);

                FlatTraverseAndFilterProperties(childDto, childDescriptor, apiDto);
            }
        }

        private static void FillWithProperties<T>(T dto, IEnumerable<MappedProperty> properties,
                                                    TrnDto apiDto, Func<MappedProperty, string> getRightName)
            where T : ITrnDto
        {
            foreach (var property in properties)
            {
                apiDto.Add(getRightName(property), property.GetValue(dto));
            }
        }
    }
}