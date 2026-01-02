using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using Terranova.NETCore.TEIPA;
using Terranova.NETCore.TEIPA.Abstractions.Cultures;
using Terranova.NETCore.TEIPA.Extensions;
using Terranova.NETCore.TEIPA.Startup;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions.Tests;

public class TestStartup : ITeipaStartup
{
    public string AppName => "AMDMC";

    public void ConfigureBuilder(ITeipaApplicationBuilder builder)
    {
        var assemblyMarkers = new Type[]
        {
            this.GetType(),
        };

        builder
          .SetMarkers(assemblyMarkers)
          .SetCultures(TeipaCulture.Italian, TeipaCulture.EnglishUnitedStates)
          .RegisterMarkedAssemblies()
          .AddConfigurationProvider()
          .AddSignalR()
          .AddOpenTelemetry()
          .AddCryptography()
          .AddControllers()
          .AddSwagger()
          .AddAutoMapper()
          .AddMiniProfiler()
          .AddSqlServer()
          .AddDbContext<TestDbContext>()
          //.AddBackgroundService<KeepCountingService>()
          //.AddHealthCheck<SampleRequestHealthCheck>("fw-req")
          //.AddHealthCheck<DBContextHealthCheckAMDMCDbContext>>("app-db")
          //.AddCertificate(Certificates.Test)
          //.AddCustomConnection(CustomConnectionType.MongoDB, CustomConnections.Mongo1)
          //.AddWithCondition("RTCode", b => { })
          //.AddHttpClient(nameof(TestController), opt => opt.IgnoreCertificateValidation = true)
          .AddSerilog();

        builder
            .AddTobin()
            .AddDbContext<TestDbContext>()
            .AddConfigurationDictionary<TobinConfigurationDictionary>()
            .AddAuthentication()
            .AddIntegration();
    }

    public void ConfigureApplication(ITeipaApplication teipa)
    {
        var app = teipa.App;
        app.UseResponseCaching();
        app.UseResponseCompression();
        app.UseHttpTrace();
        app.UseMiniProfiler();
        app.UseAuthentication();
        app.UseAuthorization();
        teipa.UseHttps();
        teipa.UseSwagger();
        teipa.MapControllers();
        teipa.MapHealthChecks();
        teipa.MapHubs();
        teipa.UseSerilog();
        teipa.UseSpa();
        //teipa.UseWithCondition("RTCode", b => { });
    }
}
/* #end-template microservice-root/startup.ejs */
