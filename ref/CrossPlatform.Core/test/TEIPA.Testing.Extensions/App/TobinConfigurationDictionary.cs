using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.TOBIN.Application.ConfigurationDictionary;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions.Tests;

internal class TobinConfigurationDictionary : IConfigurationDictionary
{
    private static readonly Type ResModuleType = typeof(Resources.Modules);
    private static readonly Type ResApplicationParametersType = typeof(Resources.ApplicationParameters);

    public IEnumerable<ModuleItem> Modules() => new ModuleItem[]
    {
        //new ModuleItem(
        //    AMDMCModules.SolaceIntegration,
        //    ResModuleType,
        //    nameof(Resources.Modules.T_GCON008))
    };

    public IEnumerable<ApplicationParameterItem> Parameters() => new ApplicationParameterItem[]
    {
        new ApplicationParameterItem(
            TestCompanyApplicationParameterKeys.RetiAmmExternalIDN,
            ResApplicationParametersType,
            nameof(Resources.ApplicationParameters.RetiAmmExternalIDN)),
    };

    public IEnumerable<PrivilegeGroupItem> Privileges()
    {
        return Enumerable.Empty<PrivilegeGroupItem>();
    }

    public IEnumerable<NotificationItem> Notifications()
    {
        return Enumerable.Empty<NotificationItem>();
    }

    public IEnumerable<CommunicationItem> Communications()
    {
        return Enumerable.Empty<CommunicationItem>();
    }
}
/* #end-template microservice-root/tobin/configuration/tobin-config-dictionary.ejs */
