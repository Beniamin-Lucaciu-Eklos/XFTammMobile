using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Tests.App
{
    public class DataSupportOptionsConfigurerStub : TrnDIOptionsConfigurer<TrnDataSupportOptions>
    {
        public DataSupportOptionsConfigurerStub(IServiceProvider serviceProvider)
            : base(serviceProvider)
        {
        }

        protected override void OnConfigure(TrnDataSupportOptions settings, IServiceProvider scopedProvider)
        {
            var dataSupportsSettingsFactory = scopedProvider.GetRequiredService<IDataSupportOptionsServiceFactoryStub>();

            var svcDataSupportSettings = dataSupportsSettingsFactory[DataSupportOptionsServiceStub.LocalDbSectionKey];
            settings.Acquire( svcDataSupportSettings().GetOptions());
        }
    }
}
