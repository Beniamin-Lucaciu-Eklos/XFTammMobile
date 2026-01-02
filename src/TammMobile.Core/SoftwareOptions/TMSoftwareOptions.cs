using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace TammMobile.Core.SoftwareOptions;

public class TMSoftwareOptions : TrnOptions,
                                    ITrnAcquireService<TMSoftwareOptions>,
                                    ITrnAcquireService<IEnumerable<DbSwSetting>, TMSoftwareOptions>
{
    private readonly string DefaultStartOfConventionalGasDayParam = "OFG";

    public List<DbSwSetting> SwSettings { get; set; }

    public TMSoftwareOptions()
    {
        SwSettings = new List<DbSwSetting>();
    }

    public TMSoftwareOptions Acquire(TMSoftwareOptions other)
    {
        if (other is not null && other != this)
        {
            Acquire(other.SwSettings);
        }

        return this;
    }

    public TMSoftwareOptions Acquire(IEnumerable<DbSwSetting> other)
    {
        if (other is not null)
        {
            SwSettings.Clear();
            SwSettings.AddRange(other);
        }

        return this;
    }

    public DbSwSetting Find(string companyId, string key)
    {
        var setting = SwSettings.FirstOrDefault(x => x.CompanyId == companyId && x.Key == key);
        return setting;
    }

    public List<DbSwSetting> GetByCompany(string companyId)
    {
        TrnValidation.Against.MissingParameter(companyId, null, p => p.Add(nameof(companyId)));

        return SwSettings.Where(x => x.CompanyId == companyId).ToList();
    }

    public bool IsEnabled(string companyId, string setting)
    {
        bool isEnabled = GetByCompany(companyId)
                            .Any(x => x.Key == setting && x.Value == DbSwSetting.EnabledSettingValue);
        return isEnabled;
    }

    public List<string> GetEnabledByCompany(string companyId)
    {
        var enabledItems = GetByCompany(companyId)
                            .Where(x => x.Value == DbSwSetting.EnabledSettingValue)
                            .Select(x => x.Key)
                            .ToList();
        return enabledItems;
    }

    public TimeSpan GetDefaultStartOfConventionalGasDay(string companyId)
    {
        var dbSettingDefaultStartOfConventionalGasDay = Find(companyId, DefaultStartOfConventionalGasDayParam);
        return dbSettingDefaultStartOfConventionalGasDay is not null && int.TryParse(dbSettingDefaultStartOfConventionalGasDay.Value, out int hours)
            ? TimeSpan.FromHours(hours) : Constants.DefaultStartOfConventionalDay;
    }

    public override string ToString()
    {
        return new TrnStringBuilder("Items", SwSettings.Count);
    }
}