using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace TammMobile.Core.Data
{
    public interface ICompanyRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<DbCompany> LoadAsync(string id, CancellationToken cancellationToken);
        Task<DbCompany> LoadByExternalIdAsync(string externalId, CancellationToken cancellationToken);
        Task<IEnumerable<DbCompany>> SearchAsync(CancellationToken cancellationToken);
        Task SyncCompaniesAsync(IEnumerable<CompanyV1> companyItems, CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(ICompanyRepository), Lifetime = ServiceLifetime.Transient)]
    public class CompanyRepository : TMRepository<ITMUnitOfWork>, ICompanyRepository
    {
        public async Task<DbCompany> LoadAsync(string id, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                TrnValidation.Against.InvalidKey(id, () => UnitOfWork.Resources, p => p.Add(nameof(id)));

                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from Companies where Id=@Id");
                qb.AddParam("Id", id);

                var item = await qb.QuerySingleOrDefaultAsync<DbCompany>(cancellationToken).ConfigureAwait(false);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, id);
                throw;
            }
        }


        public async Task<DbCompany> LoadByExternalIdAsync(string externalId, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                TrnValidation.Against.InvalidKey(externalId, () => UnitOfWork.Resources, p => p.Add(nameof(externalId)));

                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from Companies where ExternalId=@ExternalId");
                qb.AddParam("ExternalId", externalId);

                var item = await qb.QuerySingleOrDefaultAsync<DbCompany>(cancellationToken).ConfigureAwait(false);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, externalId);
                throw;
            }
        }

        public async Task<IEnumerable<DbCompany>> SearchAsync(CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from Companies");

                IEnumerable<DbCompany> items = await qb.QueryAsync<DbCompany>(cancellationToken).ConfigureAwait(false);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbCompany>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private async Task<DbCompany> CreateAsync(DbCompany company, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into Companies (Id, ExternalId, InternalId, Name) values (@Id, @ExternalId, @InternalId, @Name)");
                qb.AddParams(company);

                var affected = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return company;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbCompany>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public async Task SyncCompaniesAsync(IEnumerable<CompanyV1> companyItems, CancellationToken cancellationToken)
        {
            try
            {
                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {
                    await TruncateCompaniesAsync(cancellationToken).ConfigureAwait(false);

                    foreach (var company in companyItems)
                    {
                        var dbCompany = CompanyMappingHelper.MapDbCompany(company);
                        await CreateAsync(dbCompany, cancellationToken).ConfigureAwait(false);
                    }
                }).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private Task TruncateCompaniesAsync(CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"delete from Companies");

                return qb.ExecuteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbCompany>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}