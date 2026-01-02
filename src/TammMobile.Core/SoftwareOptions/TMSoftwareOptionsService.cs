using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using TammMobile.Core.Data;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace TammMobile.Core.SoftwareOptions;

public interface ITMSoftwareOptionsService : ITrnOptionsService<TMSoftwareOptions>
{
    DbSwSetting Find(string companyId, string key);

    List<DbSwSetting> GetByCompany(string companyId);

    TimeSpan GetDefaultStartOfConventionalGasDay(string companyId);

    List<string> GetEnabledByCompany(string companyId);

    string GetOpticalPortInformation(string companyId, DeviceModelKind model);

    bool IsEnabled(string companyId, string setting);
}

public class TMSoftwareOptionsService : TrnOptionsMonitorService<TMSoftwareOptions>, ITMSoftwareOptionsService
{
    public TMSoftwareOptionsService(IOptionsMonitor<TMSoftwareOptions> settings)
        : base(settings)
    {
    }

    public DbSwSetting Find(string companyId, string key) => Options.Find(companyId, key);

    public List<DbSwSetting> GetByCompany(string companyId) => Options.GetByCompany(companyId);

    public TimeSpan GetDefaultStartOfConventionalGasDay(string companyId) => Options.GetDefaultStartOfConventionalGasDay(companyId);

    public List<string> GetEnabledByCompany(string companyId) => Options.GetEnabledByCompany(companyId);

    public string GetOpticalPortInformation(string companyId, DeviceModelKind modelKind)
    {
        var opticalInfo = Options.Find(companyId, $"OPAINFO_{modelKind.GetDbValue()}");
        return opticalInfo?.Value;
    }


    public bool IsEnabled(string companyId, string setting) => Options.IsEnabled(companyId, setting);
}
