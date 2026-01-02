using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.App;
using TammMobile.Core.UnitsOfWork;
using Xunit;

namespace TammMobile.Tests.Core.Data;

public class DatabaseTester : Tester
{
    public DatabaseTester()
    {
    }

    [Theory, MemberData(nameof(GetCancellationTokenNone))]
    public async Task TestLoadConfigurationDataAsync(CancellationToken cancellationToken)
    {
        var uowFactory = TMApplication.Current.Services.GetRequiredService<ITMUnitOfWorkFactory<ITMUnitOfWork>>();
        using var uow = uowFactory.Create().Value;

        string eipMode;

        eipMode = uow.Context.Application.Options.EipMode;

        await uow.DbService.LoadAndConsolidateAppSettingsAsync(cancellationToken);

        //Assert.True(!settings.EipMode.IsNullOrWhiteSpace());
    }

    //[Fact]
    //public async Task TestSearchDbCompanies()
    //{
    //    using (var uow = new DbUnitOfWorkForTests())
    //    {
    //        var companies = await uow.DbService.SearchCompaniesAsync();
    //        Assert.True(companies.Count() > 0);
    //    }
    //}

    //[Fact]
    //public async Task TestLoadCompanyByExternalIdAsync()
    //{
    //    using (var uow = new DbUnitOfWorkForTests())
    //    {
    //        await Assert.ThrowsAsync<TrnMissingParameterException>(async () => await uow.DbService.LoadCompanyByExternalIdAsync(null));
    //        //Assert.True(companies.Count() > 0);
    //    }
    //}
}
