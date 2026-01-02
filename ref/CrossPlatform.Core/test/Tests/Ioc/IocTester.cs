using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Tests.App;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.DependencyInjection;

public partial class IocTester : Tester
{
    [Fact]
    public void ScopedUnitOfWork()
    {
        using var scope = Application.Services.CreateScope();

        var firstUow = scope.ServiceProvider.GetRequiredService<IUnitOfWorkStub>();
        var secondUow = scope.ServiceProvider.GetRequiredService<IUnitOfWorkStub>();

        Assert.Equal(firstUow, secondUow);

        using var anotherScope = scope.ServiceProvider.CreateScope();

        var anotherUow = anotherScope.ServiceProvider.GetRequiredService<IUnitOfWorkStub>();

        Assert.NotEqual(anotherUow, firstUow);
    }

    [Fact]
    public void DisposeScope()
    {
        var builder = new AppBuilderStub();

        builder.Services.AddScoped<IServiceA>(sp => new ServiceA());

        var app = builder.Build();

        IServiceA service;
        ITrnDILazy<IServiceA> lazyService;

        using (var scope = app.Services.CreateScope())
        {
            service = scope.ServiceProvider.GetRequiredService<IServiceA>();
            lazyService = scope.ServiceProvider.GetRequiredService<ITrnDILazy<IServiceA>>();
            _ = lazyService.Value;
        }

        Assert.Equal(service, lazyService.Value);
        Assert.True(service.Disposed);
        Assert.True(lazyService.Value.Disposed);
    }

    [Fact]
    public void DisposeTransientCreatedByFactory()
    {
        var builder = new AppBuilderStub();

        builder.Services.AddTransient<IServiceA>(sp => new ServiceA());

        var app = builder.Build();

        IServiceA service = app.Services.GetRequiredService<IServiceA>();
        ITrnDILazy<IServiceA> lazyService = app.Services.GetRequiredService<ITrnDILazy<IServiceA>>();
        _ = lazyService.Value;

        (((IDisposable)app.Services)).Dispose();

        Assert.NotEqual(service, lazyService.Value);
        Assert.True(service.Disposed);
        Assert.True(lazyService.Value.Disposed);
    }

    [Fact]
    public void DisposeTransientCreatedByTrnDILazyFactory()
    {
        var builder = new AppBuilderStub();

        builder.Services.AddTransient<IServiceA, ServiceA>();

        var app = builder.Build();

        ITrnDILazy<IServiceA> lazyService = app.Services.GetRequiredService<ITrnDILazy<IServiceA>>();
        var service = lazyService.Value;

        (((IDisposable)app.Services)).Dispose();

        Assert.True(service.Disposed);
    }

    [Fact]
    public void DisposeTransientCreatedByCustomFactory()
    {
        var builder = new AppBuilderStub();

        builder.Services.AddTransient<IServiceA, ServiceA>();
        builder.Services.AddTransient<IServiceAFactory, ServiceAFactory>();

        var app = builder.Build();

        IServiceA service = app.Services.GetRequiredService<IServiceAFactory>().Create();
        ITrnDILazy<IServiceAFactory> lazyService = app.Services.GetRequiredService<ITrnDILazy<IServiceAFactory>>();
        var lazyServiceValue = lazyService.Value.Create();

        (((IDisposable)app.Services)).Dispose();

        Assert.NotEqual(service, lazyServiceValue);
        Assert.True(service.Disposed);
        Assert.True(lazyServiceValue.Disposed);
    }

    [Fact]
    public void DisposeTransientCreatedByCustomFactoryInConsumerCostructor()
    {
        var builder = new AppBuilderStub();

        builder.Services.AddTransient<IServiceAFactory, ServiceAFactory>();
        builder.Services.AddTransient<IServiceA, ServiceA>();
        builder.Services.AddTransient<IServiceAConsumer, ServiceAConsumer>();

        var app = builder.Build();

        IServiceAConsumer service = app.Services.GetRequiredService<IServiceAConsumer>();
        ITrnDILazy<IServiceAConsumer> lazyService = app.Services.GetRequiredService<ITrnDILazy<IServiceAConsumer>>();
        _ = lazyService.Value;

        (((IDisposable)app.Services)).Dispose();

        Assert.NotEqual(service, lazyService.Value);
        Assert.True(service.Disposed);
        Assert.True(lazyService.Value.Disposed);
        Assert.True(service.ServiceA.Disposed);
    }


    //        [Fact(Skip = "To be completed")]
    //        public void Test()
    //        {
    //            Application.DependencyResolver.RegisterTrnServices<SampleData.IAssemblyMarker>();
    //            Application.DependencyResolver.RegisterTrnRepositories<SampleData.IAssemblyMarker>();
    //            //resolver.RegisterTrnRepositories<SampleData.IAssemblyMarker>();

    //            //application.DependencyResolver.RegisterType<ISampleRepositoryWithoutParameters, SampleRepositoryWithoutParameters>();
    //            //application.DependencyResolver.RegisterType<ISampleService, SampleService>();

    //            var uow = Application.DependencyResolver.Resolve<SampleUnitOfWork>();

    //            var sampleService = uow.SampleService;
    //            var sampleService2 = uow.SampleService2;
    //            var sampleService3 = uow.SampleService3;
    //            var repository = sampleService.Repository;
    //            var repository2 = sampleService.Repository2;

    //            Assert.NotNull(repository);
    //            Assert.NotNull(repository2);
    //        }

    //        [Fact]
    //        public void TestRegisterTypeWithInjectionCtorParameters()
    //        {
    //            //var application = new SampleApplication();
    //            //application.DependencyResolver.RegisterInstance<ISampleApplication>(application);
    //            //application.DependencyResolver.RegisterType<ISampleDataContext, SampleDataContext>();
    //            //application.DependencyResolver.RegisterType<ISampleContext, SampleContext>();

    //            //string param1 = "param 1";
    //            //int param2 = 2;
    //            //application.DependencyResolver.RegisterType<ISampleRepositoryWithParameters, SampleRepositoryWithParameters>(new InjectionConstructor(new object[] { param1, param2 }));

    //            //var repo = application.DependencyResolver.Resolve<ISampleRepositoryWithParameters>();

    //            //Assert.Equal(repo.Param1, param1);
    //            //Assert.Equal(repo.Param2, param2);
    //        }

    //        [Fact(Skip = "To be completed")]
    //        public void TestOverrides()
    //        {
    //            //var application = new SampleApplication();
    //            //application.DependencyResolver.RegisterInstance<ISampleApplication>(application);
    //            //application.DependencyResolver.RegisterType<ISampleDataContext, SampleDataContext>();
    //            //application.DependencyResolver.RegisterType<ISampleContext, SampleContext>();

    //            //var container = application.DependencyResolver;

    //            //container.RegisterType<ISampleService, SampleServiceWithParameters>(new InjectionConstructor("7"));

    //            //var svcAtRegisterTime = container.Resolve<ISampleService>();
    //            //Assert.Equal("7", svcAtRegisterTime.Value);

    //            //var svcWithParmeterOverride = container.Resolve<ISampleService>(new ParameterOverride("value", "3"));
    //            //Assert.Equal("3", svcWithParmeterOverride.Value);
    //        }

    //        [Fact(Skip = "To be completed")]
    //        public void TestFactory()
    //        {
    //            //var application = new SampleApplication();
    //            //application.DependencyResolver.RegisterInstance<ISampleApplication>(application);
    //            //application.DependencyResolver.RegisterType<ISampleDataContext, SampleDataContext>();
    //            //application.DependencyResolver.RegisterType<ISampleContext, SampleContext>();

    //            //var container = application.DependencyResolver;

    //            //container.RegisterType<ISampleService, SampleService>();

    //            //var factory = container.Resolve<SampleServiceFactory>();
    //            //var service = factory.CreateLazy(() => "The value");
    //            //Assert.Equal("The value", service.Value.Value);
    //        }

    //        [Fact(Skip = "Tobe completed")]
    //        public void TestFactoryWithUnitOfWork()
    //        {
    //            var application = new SampleApplication();
    //            application.DependencyResolver.RegisterInstance<ISampleApplication>(application);
    //            application.DependencyResolver.RegisterType<ISampleDataContext, SampleDataContext>();
    //            application.DependencyResolver.RegisterType<ISampleContext, SampleContext>();

    //            var container = application.DependencyResolver;

    //            container.RegisterType<ISampleService, SampleService>();

    //            var factory = container.Resolve<SampleServiceFactoryWithUnitOfWork>();
    //            var service = factory.CreateLazy(() => "The value", () => factory.DependencyResolver.Resolve<SampleUnitOfWork>());

    //            Assert.Equal("The value", service.Value.Value);
    //        }

    //        [Fact(Skip = "Tobe completed")]
    //        public void TestFactoryWithInterfaceExtensions()
    //        {
    //            //var application = new SampleApplication();
    //            //application.DependencyResolver.RegisterInstance<ISampleApplication>(application);
    //            //application.DependencyResolver.RegisterType<ISampleDataContext, SampleDataContext>();
    //            //application.DependencyResolver.RegisterType<ISampleContext, SampleContext>();

    //            //var container = application.DependencyResolver;

    //            //var factory = container.Resolve<ITrnDependencyFactory<ISampleRepositoryWithParameters>>();
    //            //var repoWithParameters = factory.CreateLazy("p1", 2).Value;

    //            //Assert.Equal("p1", repoWithParameters.Param1);
    //            //Assert.Equal(2, repoWithParameters.Param2);
    //        }
}