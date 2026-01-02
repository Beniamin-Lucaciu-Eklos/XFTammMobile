using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class SampleSettings
{
    public string Setting1 { get; set; }
}

public class ConfigureSampleSettingsWithHello : IConfigureOptions<SampleSettings>
{
    public void Configure(SampleSettings options)
    {
        options.Setting1 = $"Hello - {options.Setting1}";
    }
}