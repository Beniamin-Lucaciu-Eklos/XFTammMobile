using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.AccessServer;
using SACObjects.Abstractions.Configuration.TimeLimits;
using SACObjects.Abstractions.Configuration.WebApi.WebApiClients;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using SACObjects.Abstractions.Configuration.WebApiSender;
using SACObjects.Abstractions.IO;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.SharedLibraries.Test.App;
using Xunit;

namespace Terranova.Tamm.SharedLibraries.Test.Sac;

public class SacAppOptionsTester : SacTester
{
    [Fact]
    public void SacAppOptionsFromAppConfig()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddAppOptions(appBuilder.Configuration, sp => new SacAppOptionsFromAppConfigInitializer());

        var application = appBuilder.Build();

        SacAppOptionsConfigurationCore(application);
    }

    [Fact]
    public void SacAppOptionsFromFakeValues()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddAppOptions(appBuilder.Configuration, sp => new SacAppOptionsFakeInitializer());

        var application = appBuilder.Build();

        SacAppOptionsConfigurationCore(application);
    }

    private void SacAppOptionsConfigurationCore(ISacApplication application)
    {
        ISacAppOptionsService options = application.Options;

        Assert.Equal(SacAppOptions.ApplicationName, options.Name);
        Assert.Equal(SacAppOptions.ApplicationName, options.Description);
        Assert.Equal(application.PlatformService.GetVersion().FullVersion, options.Version.FullVersion);
        Assert.Equal(Environment.MachineName, options.HostId);
        Assert.Equal(1000000, options.MaxSerializableItems);
        Assert.False(options.HideDisturbedValidationLandis);
        Assert.False(options.HideFlowValidation);
        Assert.False(options.HideInternalErrorValidation);
        Assert.False(options.HideGenericErrorValidation);
        Assert.False(options.HideClockValidation);
        Assert.Equal("80,80,80,80", options.FiorentiniAquosValveTiming);
        Assert.Equal(30, options.NBIoTCommandResponseTimeout);
        Assert.Equal(1500, options.DelayForSwitchLandis);
        Assert.False(options.MetersitHourlyProfile);
        Assert.Equal((ushort?)3, options.MetersitMaxDaysNumberPerRequest);
        Assert.Equal(15, options.ReceiveTimeout);
        Assert.Equal(5, options.SendingAttempts);
        Assert.Equal(30, options.MaxBlocksDownloadSession);
        Assert.Equal(115, options.MaxConnectionLengthInSeconds);
        Assert.Equal(20, options.IEC62056MaxRetry);
        Assert.Equal(20, options.CtzRatTimer);
        Assert.False(options.Prepaid);
    }

    [Fact]
    public void SacFileStorageOptionsFromAppConfig()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddFileStorageOptions(appBuilder.Configuration, sp => new SacFileStorageOptionsFromAppConfigInitializer());

        var application = appBuilder.Build();

        SacFileStorageOptionsConfigurationCore(application.FileStorageOptions);
    }

    [Fact]
    public void SacFileStorageOptionsFromFakeValues()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddFileStorageOptions(appBuilder.Configuration, sp => new SacFileStorageOptionsFakeInitializer());

        var application = appBuilder.Build();

        SacFileStorageOptionsConfigurationCore(application.FileStorageOptions);
    }

    private void SacFileStorageOptionsConfigurationCore(ISacFileStorageOptionsService options)
    {
        Assert.Equal("..\\..\\..\\Deploy\\SACData\\Registries", options.PdrStorePath);
        Assert.Equal("..\\..\\..\\Deploy\\SACData\\Results", options.ResultsPath);
        Assert.Equal("..\\..\\..\\Deploy\\SACData\\Communications", options.CommunicationsPath);
        Assert.Equal("..\\..\\..\\Deploy\\SACData\\Directives", options.DirectivesPath);
        Assert.Equal("..\\..\\..\\Deploy\\SACData\\Network", options.NetworkPath);
        Assert.Equal("..\\..\\..\\Deploy\\SACData\\Pushes", options.PushPath);
        Assert.Equal("..\\..\\..\\Deploy\\SACData\\Commands", options.CommandsPath);
        Assert.Equal(SacFileStorageOptions.VALUE_MOVE_AFTERNOTIFYACTION, options.AfterNotifyAction);
    }

    [Fact]
    public void AccessServerOptionsFromAppConfig()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddAccessServerOptions(appBuilder.Configuration, sp => new AccessServerOptionsFromAppConfigInitializer());

        var application = appBuilder.Build();

        AccessServerOptionsConfigurationCore(application.AccessServerOptions);
    }

    [Fact]
    public void AccessServerOptionsFromFakeValues()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddAccessServerOptions(appBuilder.Configuration, sp => new AccessServerOptionsFakeInitializer());

        var application = appBuilder.Build();

        AccessServerOptionsConfigurationCore(application.AccessServerOptions);
    }

    private void AccessServerOptionsConfigurationCore(IAccessServerOptionsService options)
    {
        Assert.Equal("XB1000", options.AccessServerMembers[0].Name);
        Assert.Equal("10.62.60.24:7004", options.AccessServerMembers[0].Addr);
        Assert.Equal("*", options.AccessServerMembers[0].Disco);

        Assert.Equal("Fake", options.AccessServerMembers[1].Name);
        Assert.Equal("192.178.0.1:5100", options.AccessServerMembers[1].Addr);
        Assert.Equal("00AF", options.AccessServerMembers[1].Disco);
    }

    [Fact]
    public void WebApiSenderOptionsFromAppConfig()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddWebApiSenderOptions(appBuilder.Configuration, sp => new WebApiSenderOptionsFromAppConfigInitializer());

        var application = appBuilder.Build();

        WebApiSenderOptionsConfigurationCore(application.WebApiSenderOptions);
    }

    [Fact]
    public void WebApiSenderOptionsFromFakeValues()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddWebApiSenderOptions(appBuilder.Configuration, sp => new WebApiSenderOptionsFakeInitializer());

        var application = appBuilder.Build();

        WebApiSenderOptionsConfigurationCore(application.WebApiSenderOptions);
    }

    private void WebApiSenderOptionsConfigurationCore(IWebApiSenderOptionsServiceFactory options)
    {
        var mdmOptions = options[WebApiSenderOptions.MdmSectionKey]();
        var patavinaOptions = options[WebApiSenderOptions.PatavinaSectionKey]();
        var ttsOptions = options[WebApiSenderOptions.TtsSectionKey]();
        var chsOptions = options[WebApiSenderOptions.ChsSectionKey]();
        var tpsOptions = options[WebApiSenderOptions.TPSManagerSectionKey]();
        var urmOptions = options[WebApiSenderOptions.URMSenderSectionKey]();
        var ntmOptions = options[WebApiSenderOptions.NTMSenderSectionKey]();

        Assert.Equal("ClientForMDM", mdmOptions.Content["WebApiClient"]);
        Assert.Equal("ClientForPatavina", patavinaOptions.Content["WebApiClient"]);
        Assert.Equal("ClientForPatavina1", patavinaOptions.Content["WebApiClient1"]);
        Assert.Equal("ClientForTTS", ttsOptions.Content["WebApiClient1"]);
        Assert.Equal("ClientForCHS", chsOptions.Content["WebApiClient1"]);
        Assert.Empty(ntmOptions.Content);
        Assert.Empty(tpsOptions.Content);
        Assert.Empty(urmOptions.Content);
    }

    [Fact]
    public void WebApiLoginClientOptionsFromAppConfig()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddWebApiLoginClientOptions(appBuilder.Configuration, sp => new WebApiLoginClientOptionsFromAppConfigInitializer());

        var application = appBuilder.Build();

        WebApiLoginClientOptionsConfigurationCore(application.WebApiLoginClientOptions);
    }

    [Fact]
    public void WebApiLoginClientOptionsFromFakeValues()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddWebApiLoginClientOptions(appBuilder.Configuration, sp => new WebApiLoginClientOptionsFakeInitializer());

        var application = appBuilder.Build();

        WebApiLoginClientOptionsConfigurationCore(application.WebApiLoginClientOptions);
    }

    private void WebApiLoginClientOptionsConfigurationCore(IWebApiLoginClientOptionsService options)
    {
        AssertEquivalent(new WebApiLoginClientInfo
        {
            Name = "LoginForURM",
            Url = new Uri("https://217.57.132.245:10443"),
            Mode = "TWS",
            Auth = "terranovatest;S4rI#odru=ra",
            Application = "@AMM",
            AuthKind = TrnAuthenticationKind.Form,
            Type = "URM"
        },
        options.Clients[0]);

        AssertEquivalent(new WebApiLoginClientInfo
        {
            Name = "LoginForMDM",
            Url = new Uri("http://10.0.0.245:8081"),
            Mode = "MDM",
            Auth = "9GAs5UI53bQIxF7fBq3vtUg7TyTjY6GkSKw3/MjkHiIGrOISgyfLc21OTXnKANBH",
            Application = "@AMM",
            AuthKind = TrnAuthenticationKind.Form,
            Type = "Terranova"
        },
        options.Clients[1]);

        AssertEquivalent(new WebApiLoginClientInfo
        {
            Name = "LoginForMDMCina",
            Url = new Uri("http://180.169.51.182:8081"),
            Mode = "TWS",
            Auth = "LFUzvxBkuZEfkkV0Xd4hxPZ9uScOFN+Do8jQETlokw=",
            Application = "@AMM",
            AuthKind = TrnAuthenticationKind.Form,
            Type = "Terranova"
        },
        options.Clients[2]);

        AssertEquivalent(new WebApiLoginClientInfo
        {
            Name = "LoginForPatavina",
            Url = new Uri("https://ptnetsuite.a2asmartcity.io"),
            Mode = "TWS",
            Auth = "35FxU8Ikef8LfeJX3ilVow==",
            Application = "@AMM",
            AuthKind = TrnAuthenticationKind.Form,
            Type = "Patavina"
        },
        options.Clients[3]);

        AssertEquivalent(new WebApiLoginClientInfo
        {
            Name = "LoginForPatavina1",
            Url = new Uri("https://ptnetsuite.a2asmartcity.io"),
            Mode = "TWS",
            Auth = "35FxU8Ikef8LfeJX3ilVow==",
            Application = "@AMM",
            AuthKind = TrnAuthenticationKind.Form,
            Type = "Patavina"
        },
        options.Clients[4]);

        AssertEquivalent(new WebApiLoginClientInfo
        {
            Name = "LoginForCHS",
            Url = new Uri("http://lns.iqmenic.com:8090"),
            Mode = "TWS",
            Auth = "UNUSED",
            Application = "@AMM",
            AuthKind = TrnAuthenticationKind.Form,
            Type = "Patavina"
        },
        options.Clients[5]);
    }

    [Fact]
    public void WebApiClientOptionsFromAppConfig()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddWebApiClientOptions(appBuilder.Configuration, sp => new WebApiClientOptionsFromAppConfigInitializer());

        var application = appBuilder.Build();

        WebApiClientOptionsConfigurationCore(application.WebApiClientOptions);
    }

    [Fact]
    public void WebApiClientOptionsFromFakeValues()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddWebApiClientOptions(appBuilder.Configuration, sp => new WebApiClientOptionsFakeInitializer());

        var application = appBuilder.Build();

        WebApiClientOptionsConfigurationCore(application.WebApiClientOptions);
    }

    private void WebApiClientOptionsConfigurationCore(IWebApiClientOptionsService options)
    {
        AssertEquivalent(new WebApiClientInfo
        {
            Name = "ClientForUrmet",
            LoginClientName = "LoginForURM",
            Url = new Uri("https://217.57.132.245:10443"),
            Mode = "MDM",
            Type = "URM"
        },
        options.Clients[0]);

        AssertEquivalent(new WebApiClientInfo
        {
            Name = "ClientForMDM",
            LoginClientName = "LoginForMDM",
            Url = new Uri("http://10.0.0.245:8081"),
            Mode = "MDM",
            Type = "Terranova"
        },
        options.Clients[1]);

        AssertEquivalent(new WebApiClientInfo
        {
            Name = "ClientForPatavina",
            LoginClientName = "LoginForPatavina",
            Url = new Uri("https://ptnetsuite.a2asmartcity.io"),
            Mode = "MDM",
            Type = "Patavina",
            User = "lereti"
        },
        options.Clients[2]);

        AssertEquivalent(new WebApiClientInfo
        {
            Name = "ClientForPatavina1",
            LoginClientName = "LoginForPatavina1",
            Url = new Uri("https://ptnetsuite.a2asmartcity.io"),
            Mode = "MDM",
            Type = "Patavina",
            User = "lereti"
        },
        options.Clients[3]);

        AssertEquivalent(new WebApiClientInfo
        {
            Name = "ClientForCHS",
            LoginClientName = "LoginForCHS",
            Url = new Uri("http://lns.iqmenic.com:8090"),
            Mode = "MDM",
            Type = "CHS",
            User = "Unused",
            Token = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJhdWQiOiJjaGlycHN0YWNrIiwiaXNzIjoiY2hpcnBzdGFjayIsInN1YiI6IjQ2YTcxN2ZlLTg5YzctNGNkOC05ZTFkLTM0NmVmMWUxYzUwMSIsInR5cCI6ImtleSJ9.bo86ZJbFnyDJc0t5HQdgwY_dRozFD32A28GdYRwcKYo"
        },
        options.Clients[4]);
    }

    [Fact]
    public void TimeLimitsOptionsFromAppConfig()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddTimeLimitsOptions(appBuilder.Configuration, sp => new TimeLimitsOptionsFromAppConfigInitializer());

        var application = appBuilder.Build();

        TimeLimitsOptionsConfigurationCore(application.TimeLimitsOptions);
    }

    [Fact]
    public void TimeLimitsOptionsFromFakeValues()
    {
        var appBuilder = new SacAppBuilderFake();

        appBuilder.Services.AddTimeLimitsOptions(appBuilder.Configuration, sp => new TimeLimitsOptionsFakeInitializer());

        var application = appBuilder.Build();

        LoggerManager.Debug("pippo");

        TimeLimitsOptionsConfigurationCore(application.TimeLimitsOptions);
    }

    private void TimeLimitsOptionsConfigurationCore(ITimeLimitsOptionsService options)
    {
        AssertEquivalent(new TimeLimits
        {
            Id = "1",
            Disco = "0000",
            Type = "GPRS",
            UpperLimitOfMinutes = 30,
            LowerLimitOfMinutes = 10
        },
        options.Limits[0]);

        AssertEquivalent(new TimeLimits
        {
            Id = "2",
            Disco = "0000",
            Type = "NBIOT",
            UpperLimitOfMinutes = 30,
            LowerLimitOfMinutes = 10
        },
        options.Limits[1]);

        AssertEquivalent(new TimeLimits
        {
            Id = "3",
            Disco = "0000",
            Type = "RF",
            UpperLimitOfMinutes = 30,
            LowerLimitOfMinutes = 10
        },
        options.Limits[2]);
    }
}
