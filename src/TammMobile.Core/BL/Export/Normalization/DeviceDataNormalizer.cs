using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.BL.Export
{
    public interface IDeviceDataNormalizer<TDto, TDescriptor> : ITrnDIDependent<ITMContext>
        where TDescriptor : DeviceSearchResultDescriptor, new()
    {
        List<TDescriptor> Normalize(List<TDto> samples);
    }

    public abstract class DeviceDataNormalizer<TDto, TDescriptor> : IDeviceDataNormalizer<TDto, TDescriptor>
        where TDescriptor : DeviceSearchResultDescriptor, new()
    {
        public void Use(Lazy<ITMContext> dependency)
        {
            Use(dependency.Value);
        }

        public void Use(ITMContext dependency)
        {
            Context = dependency;
        }

        public abstract List<TDescriptor> Normalize(List<TDto> samples);

        protected ITMContext Context { get; private set; }
    }
}
