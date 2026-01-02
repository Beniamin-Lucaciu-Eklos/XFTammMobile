using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Options.ConfigurationExtensions.Tests;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Tests.App;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public partial class ConfigurationTester : Tester
{

    [Fact]
    public void ConfigureFlagDictionary()
    {
        var appBuilder = new AppBuilderStub();

        appBuilder.Services.Configure<DiagnosticsOptions>(appBuilder.Configuration.GetSection(DiagnosticsOptions.SectionKey), b =>
        {
            b.BindNonPublicProperties = true;
        });

        var application = appBuilder.Build();

        var options = application.Services.GetRequiredService<IOptions<DiagnosticsOptions>>().Value;

        Assert.False(options.LogTags.GetFlag(LogFlagsDictionary.UnhandledFlag));

        var optionsToBeSaved = new DiagnosticsOptions();

        optionsToBeSaved.LogTags.Enable(true);
        optionsToBeSaved.LogTags.SetFlag(LogFlagsDictionary.UnhandledFlag);

        application.RootConfigurationProvider.Set(DiagnosticsOptions.SectionKey, optionsToBeSaved);

        var changedOptions = application.Services.GetRequiredService<IOptionsMonitor<DiagnosticsOptions>>().CurrentValue;

        Assert.True(changedOptions.LogTags.Enabled);
        Assert.True(changedOptions.LogTags.GetFlag(LogFlagsDictionary.UnhandledFlag));
    }

    //TMBL [SHARING ConfigurationManager replacing]
    [Fact]
    public void ConfigureSacSectionManually()
    {
        var appBuilder = new AppBuilderStub();

        appBuilder.Services.Configure<AccessServerOptions>(appBuilder.Configuration.GetSection(AccessServerOptions.SectionKey));

        var application = appBuilder.Build();

        var options = application.Services.GetRequiredService<IOptions<AccessServerOptions>>().Value;

        Assert.Null(options.AccessServerMembers);

        var accounts = new List<AccessServerAccount>();

        accounts.Add(new AccessServerAccount { Addr = "Pippo 1" });
        accounts.Add(new AccessServerAccount { Addr = "Pluto 1" });

        application.RootConfigurationProvider.Set(AccessServerOptions.SectionKey, new AccessServerOptions
        {
            AccessServerMembers = accounts
        });

        var changedOptions = application.Services.GetRequiredService<IOptionsMonitor<AccessServerOptions>>().CurrentValue;

        Assert.Equal("Pippo 1", changedOptions.AccessServerMembers.First().Addr);
        Assert.Equal("Pluto 1", changedOptions.AccessServerMembers.Skip(1).First().Addr);
    }

    //TMBL [SHARING ConfigurationManager replacing]
    [Fact]
    public void ConfigureSacSectionFromAppConfig()
    {
        var appBuilder = new AppBuilderStub();

        appBuilder.Services.AddOptions<AccessServerOptions>();
        appBuilder.Services.TryAddSingleton<IConfigureOptions<AccessServerOptions>, AccessServerOptionsFromAppConfigConfigurer>();

        var application = appBuilder.Build();

        var options = application.Services.GetRequiredService<IOptions<AccessServerOptions>>().Value;

        Assert.Equal("10.62.60.24:7004", options.AccessServerMembers[0].Addr);
        Assert.Equal("192.178.0.1:5100", options.AccessServerMembers[1].Addr);
    }

    [Fact]
    public void MemoryConfigurationProviderWithReload()
    {
        var appBuilder = new AppBuilderStub();

        appBuilder.Services.Configure<FileStorageSettingsStub2>(appBuilder.Configuration.GetSection(nameof(FileStorageSettingsStub2)));

        var application = appBuilder.Build();

        var options = application.Services.GetRequiredService<IOptionsMonitor<FileStorageSettingsStub2>>();

        bool updateHasRun = false;

        options.OnChange((opts, name) =>
        {
            updateHasRun = true;
        });

        Console.WriteLine(application.Configuration[nameof(FileStorageSettingsStub2)]);

        var settings = new FileStorageSettingsStub2();
        settings.CustomPath2 = Path.Combine(Directory.GetCurrentDirectory(), "Pippo");

        application.RootConfigurationProvider.Set(nameof(FileStorageSettingsStub2), settings);

        var settingsFromConfiguration = application.Configuration.GetSection(nameof(FileStorageSettingsStub2)).Get<FileStorageSettingsStub2>(b =>
        {
            b.BindNonPublicProperties = true;
        });


        Assert.Equal(settings.CustomPath2, options.CurrentValue.CustomPath2);
        Assert.Equal(settings.CustomPath2, settingsFromConfiguration.CustomPath2);

        var updatedSettings = new FileStorageSettingsStub2();
        updatedSettings.CustomPath2 = Path.Combine(Directory.GetCurrentDirectory(), "Pluto");

        application.RootConfigurationProvider.Set(nameof(FileStorageSettingsStub2), updatedSettings);

        Assert.True(updateHasRun);

        settingsFromConfiguration = application.Configuration.GetSection(nameof(FileStorageSettingsStub2)).Get<FileStorageSettingsStub2>(b =>
        {
            b.BindNonPublicProperties = true;
        });

        Assert.Equal(updatedSettings.CustomPath2, options.CurrentValue.CustomPath2);
        Assert.Equal(updatedSettings.CustomPath2, settingsFromConfiguration.CustomPath2);
    }

    [Fact]
    public void CustomConfigurationProviderSimpleValue()
    {
        var appBuilder = new AppBuilderStub();

        var settings = new FileStorageSettingsStub2();
        settings.CustomPath2 = Path.Combine(Directory.GetCurrentDirectory(), "Pippo");

        var configSource = new FakeConfigurationSource()
        {
            InitialData = new Dictionary<string, string>
            {
                ["FileStorageSettingsStub2:CustomPath2"] = settings.CustomPath2
            }
        };

        appBuilder.Configuration.Add(configSource);
        appBuilder.Services.Configure<FileStorageSettingsStub2>(appBuilder.Configuration.GetSection(nameof(FileStorageSettingsStub2)));

        var application = appBuilder.Build();

        var options = application.Services.GetRequiredService<IOptionsMonitor<FileStorageSettingsStub2>>();

        bool updateHasRun = false;

        options.OnChange((opts, name) =>
        {
            updateHasRun = true;
        });

        var configuration = application.Configuration;

        var settingsFromConfiguration = application.Configuration.GetSection(nameof(FileStorageSettingsStub2)).Get<FileStorageSettingsStub2>(b =>
        {
            b.BindNonPublicProperties = true;
        });

        Assert.Equal(settings.CustomPath2, options.CurrentValue.CustomPath2);
        Assert.Equal(settings.CustomPath2, settingsFromConfiguration.CustomPath2);

        var updatedSettings = new FileStorageSettingsStub2();
        updatedSettings.CustomPath2 = Path.Combine(Directory.GetCurrentDirectory(), "Pluto");

        configSource.Provider.Set("FileStorageSettingsStub2:CustomPath2", updatedSettings.CustomPath2);

        Assert.True(updateHasRun);

        settingsFromConfiguration = application.Configuration.GetSection(nameof(FileStorageSettingsStub2)).Get<FileStorageSettingsStub2>(b =>
        {
            b.BindNonPublicProperties = true;
        });

        Assert.Equal(updatedSettings.CustomPath2, options.CurrentValue.CustomPath2);
        Assert.Equal(updatedSettings.CustomPath2, settingsFromConfiguration.CustomPath2);
    }

    [Fact]
    public void ClassicConfigurationManagerAppConfig()
    {
        Assert.Equal("1", System.Configuration.ConfigurationManager.AppSettings["MAX_REQUEST"]);
    }

    [Fact]
    public void WithPrivatePropertiesSependencyInjection1()
    {
        var appBuilder = new AppBuilderStub();

        appBuilder.Services.AddOptions<FileStorageSettingsStub2>();

        var settings = new FileStorageSettingsStub2();
        settings.CustomPath2 = Path.Combine(Directory.GetCurrentDirectory(), "Pippo");

        var json = settings.SerializeAsJson(TrnJsonSettings.Default.With(b => b.PrivateProperties()));
        json = "{" + $"\"FileStorageSettingsStub2\":" + json + "}";
        appBuilder.Configuration.AddJsonStream(json.ToStream());


        appBuilder.Services.Configure<FileStorageSettingsStub2>(appBuilder.Configuration.GetSection(nameof(FileStorageSettingsStub2)), b =>
        {
            b.BindNonPublicProperties = true;
        });

        //appBuilder.Configuration.Bind(settings, b =>
        //{
        //    b.BindNonPublicProperties = true;
        //});

        //appBuilder.Services.AddOptions<FileStorageSettingsStub2>();

        var application = appBuilder.Build();

        //application.GetConfiguration().GetSection(nameof(FileStorageSettingsStub2)).Bind(settings, b =>
        //{
        //    b.BindNonPublicProperties = true;
        //});

        var options = application.Services.GetRequiredService<IOptionsMonitor<FileStorageSettingsStub2>>();

        var optionsValue = options.CurrentValue;

        var configuration = application.Configuration;

        var settingsFromConfiguration = application.Configuration.GetSection(nameof(FileStorageSettingsStub2)).Get<FileStorageSettingsStub2>(b =>
        {
            b.BindNonPublicProperties = true;
        });

        Assert.Equal(settings.CustomPath2, settingsFromConfiguration.CustomPath2);
    }

    [Fact]
    public void InMemoryJsonWithPrivateProperties()
    {
        var settings = new FileStorageOptionsStub();
        settings.AppPath = "Pippo";

        var json = settings.SerializeAsJson(TrnJsonSettings.Default.With(b => b.PrivateProperties()));

        ConfigurationBuilder builder = new ConfigurationBuilder();

        builder.AddJsonStream(json.ToStream());

        var configuration = builder.Build();

        var settingsFromConfiguration = configuration.Get<FileStorageOptionsStub>(b =>
        {
            b.BindNonPublicProperties = true;
        });

        Assert.Equal(settings.AppPath, settingsFromConfiguration.AppPath);
    }

    [Fact]
    public void SettingsOnDatabase()
    {
        const string NewName = "Pluto";

        var appBuilder = new AppBuilderStub();

        appBuilder.Services.AddScoped<DbOptionsRepository>();

        appBuilder.Services.TryAddSingleton<IConfigureOptions<DbOptions>, DbOptionsConfigurer>();

        appBuilder.Services.ConfigureWritableDbSettings(appBuilder.Configuration.GetSection(nameof(DbOptions)));

        var application = appBuilder.Build();

        var dbSettingsMonitor = application.Services.GetRequiredService<IOptionsMonitor<DbOptions>>();

        _ = dbSettingsMonitor.CurrentValue; //ensure loading

        dbSettingsMonitor.OnChange((options, name) =>
        {
            Assert.Equal(NewName, options.Name);
        });

        var configuration = application.Configuration;

        Assert.Equal(configuration.GetSection(nameof(DbOptions)).Get<DbOptions>().Name, dbSettingsMonitor.CurrentValue.Name);

        var writable = application.Services.GetRequiredService<ITrnWritableOptions<DbOptions>>();

        writable.Update(x => x.Name = NewName);

        Assert.Equal(configuration.GetSection(nameof(DbOptions)).Get<DbOptions>().Name, dbSettingsMonitor.CurrentValue.Name);
    }

    [Fact]
    public void MultipleSources()
    {
        const string OtherNewName = "Other Pluto";
        const string NewName = "Pluto";

        var appBuilder = new AppBuilderStub();

        appBuilder.Configuration.Sources.Add(new DbSettingsConfigurationSource
        {
            OptionsRepository = repo => { },
            ReloadPeriodically = false,
            PeriodInSeconds = 5
        });

        appBuilder.Services.Configure<DbOptions>(appBuilder.Configuration.GetSection(nameof(DbOptions)));
        appBuilder.Services.TryAddSingleton<IConfigureOptions<DbOptions>, DbOptionsConfigurer>();

        appBuilder.Services.AddScoped<DbOptionsRepository>();

        appBuilder.Configuration.Sources.Add(new OtherOptionsConfigurationSource
        {
            OptionsRepository = () => null,
            ReloadPeriodically = false,
            PeriodInSeconds = 5
        });

        appBuilder.Services.Configure<OtherOptions>(appBuilder.Configuration.GetSection(nameof(DbOptions)));

        //appBuilder.Configuration.AddInMemoryCollection(configuration);

        //appBuilder.Services.ConfigureWritableDbOptions(appBuilder.Configuration.GetSection(nameof(DbOptions)));

        //appBuilder.Services.AddTransient<WritableOptionsConsumer>();

        var application = appBuilder.Build();

        var dbSettings = application.Services.GetRequiredService<IOptionsMonitor<DbOptions>>();
        var otherSettings = application.Services.GetRequiredService<IOptionsMonitor<OtherOptions>>();

        var dbSettingsValue = dbSettings.CurrentValue;

        dbSettings.OnChange((options, name) => Assert.Equal(NewName, options.Name));

        Assert.Equal(DbOptionsRepository.OldName, dbSettingsValue.Name);

        var consumer = application.Services.GetRequiredService<WritableDbOptionsConsumer>();

        consumer.Change(NewName);

        var optionsAfterChange = application.Services.GetRequiredService<IOptionsMonitor<DbOptions>>();

        var optionsValueAfterChange = optionsAfterChange.CurrentValue;

        Assert.Equal(NewName, optionsValueAfterChange.Name);
    }

    [Fact]
    public void DbAppSettingsConfiguration()
    {
        const string NewName = "Pluto";

        var appBuilder = new AppBuilderStub();

        appBuilder.Configuration.Sources.Add(new DbSettingsConfigurationSource
        {
            OptionsRepository = repo => { },
            ReloadPeriodically = false,
            PeriodInSeconds = 5
        });

        appBuilder.Services.Configure<DbOptions>(appBuilder.Configuration.GetSection(nameof(DbOptions)));

        //appBuilder.Configuration.AddInMemoryCollection(configuration);

        //appBuilder.Services.ConfigureWritableDbOptions(appBuilder.Configuration.GetSection(nameof(DbOptions)));

        //appBuilder.Services.AddTransient<WritableOptionsConsumer>();

        var application = appBuilder.Build();

        var options = application.Services.GetRequiredService<IOptionsMonitor<DbOptions>>();

        var optionsValue = options.CurrentValue;

        options.OnChange((options, name) => Assert.Equal(NewName, options.Name));

        Assert.Equal(DbOptionsRepository.OldName, optionsValue.Name);

        var consumer = application.Services.GetRequiredService<WritableDbOptionsConsumer>();

        consumer.Change(NewName);

        var optionsAfterChange = application.Services.GetRequiredService<IOptionsMonitor<DbOptions>>();

        var optionsValueAfterChange = optionsAfterChange.CurrentValue;

        Assert.Equal(NewName, optionsValueAfterChange.Name);

    }

    [Fact]
    public void MultipleConfigurationManager()
    {
        File.WriteAllText("pippo.json", "{}");
        File.WriteAllText("pluto.json", "{}");

        var manager1 = new ConfigurationManager();

        manager1.AddJsonFile("pippo.json");

        var manager2 = new ConfigurationManager();

        manager2.AddJsonFile("pluto.json");

        var section1 = manager1.GetSection(nameof(DbOptions));

        var dbOptions1 = section1.Get<DbOptions>();

        dbOptions1.Name = "Pippo";

        var section2 = manager2.GetSection(nameof(DbOptions));

        var dbOptions2 = section2.Get<DbOptions>();
    }

    [Fact]
    public void WritableSettingsChange()
    {
        const string OldName = "Pippo";
        const string NewName = "Pluto";

        var appBuilder = new AppBuilderStub();

        Dictionary<string, string> configuration = new Dictionary<string, string>
        {
            { $"{nameof(DbOptions)}:Name", OldName },
            { $"{nameof(DbOptions)}:Enabled", "True" }
        };

        appBuilder.Configuration.AddInMemoryCollection(configuration);

        appBuilder.Services.ConfigureWritableDbSettings(appBuilder.Configuration.GetSection(nameof(DbOptions)));

        appBuilder.Services.AddTransient<WritableDbOptionsConsumer>();

        var application = appBuilder.Build();

        var options = application.Services.GetRequiredService<IOptionsMonitor<DbOptions>>();

        var optionsValue = options.CurrentValue;

        options.OnChange((options, name) => Assert.Equal(NewName, options.Name));

        Assert.Equal(OldName, optionsValue.Name);

        var consumer = application.Services.GetRequiredService<WritableDbOptionsConsumer>();

        consumer.Change(NewName);

        var optionsAfterChange = application.Services.GetRequiredService<IOptionsMonitor<DbOptions>>();

        var optionsValueAfterChange = optionsAfterChange.CurrentValue;

        Assert.Equal(NewName, optionsValueAfterChange.Name);
    }

    [Fact]
    public void FileWritableSettingsChange()
    {
        const string OldName = "Pippo";
        const string NewName = "Pluto";

        var appBuilder = new AppBuilderStub();

        appBuilder.Configuration.AddJsonFile($"appsettings.json", true, true);

        appBuilder.Services.ConfigureFileWritableOptions<DbOptions>(appBuilder.Configuration.GetSection(nameof(DbOptions)));

        appBuilder.Services.AddTransient<FileWritableSettingsConsumer>();

        var application = appBuilder.Build();

        var options = application.Services.GetRequiredService<IOptionsMonitor<DbOptions>>();

        var optionsValue = options.CurrentValue;

        options.OnChange((options, name) => Assert.Equal(NewName, options.Name));

        Assert.Equal(OldName, optionsValue.Name);

        var consumer = application.Services.GetRequiredService<FileWritableSettingsConsumer>();

        consumer.Change(NewName);

        var optionsAfterChange = application.Services.GetRequiredService<IOptionsMonitor<DbOptions>>();

        var optionsValueAfterChange = optionsAfterChange.CurrentValue;

        Assert.Equal(NewName, optionsValueAfterChange.Name);
    }
}
