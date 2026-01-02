using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{
    public interface IFirmwareVersionRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<DbFirmwareVersion> LoadAsync(string fid, string dfr, string cia, string vf, string fln, string cost, CancellationToken cancellationToken);
        Task<IEnumerable<DbFirmwareVersion>> SearchAsync(string idn, DeviceModelKind? deviceModelKind, CancellationToken cancellationToken);
        Task<IEnumerable<DbFirmwareVersion>> SearchAsync(string idn, DeviceModelKind? deviceModelKind, string dfr, string cia, string vf, string fln, CancellationToken cancellationToken);
        Task SaveAsync(DbFirmwareVersion firmwareVersion, CancellationToken cancellationToken);
        Task DeleteAsync(long id, CancellationToken cancellationToken);
        Task DeleteAsync(DeviceModelKind modelName, CancellationToken cancellationToken);
        Task TruncateFirmwareVersionsAsync(CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(IFirmwareVersionRepository), Lifetime = ServiceLifetime.Transient)]
    public class FirmwareVersionRepository : TMRepository<ITMUnitOfWork>, IFirmwareVersionRepository
    {
        public async Task<DbFirmwareVersion> LoadAsync(string fid, string dfr, string cia, string vf, string fln, string cost, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                TrnValidation.Against.InvalidKey(fid, () => UnitOfWork.Resources, p => p.Add(nameof(fid)));
                TrnValidation.Against.InvalidKey(dfr, () => UnitOfWork.Resources, p => p.Add(nameof(dfr)));
                TrnValidation.Against.InvalidKey(cia, () => UnitOfWork.Resources, p => p.Add(nameof(cia)));
                TrnValidation.Against.InvalidKey(vf, () => UnitOfWork.Resources, p => p.Add(nameof(vf)));
                TrnValidation.Against.InvalidKey(fln, () => UnitOfWork.Resources, p => p.Add(nameof(fln)));
                TrnValidation.Against.InvalidKey(cost, () => UnitOfWork.Resources, p => p.Add(nameof(cost)));

                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from tblFirmwareVersions where Id=@Id");
                qb.Append("WHERE FID=@FID");
                qb.AddParam("FID", fid);

                qb.Append("AND DFR=@DFR");
                qb.AddParam("DFR", dfr);

                qb.Append("AND CIA=@CIA");
                qb.AddParam("CIA", cia);

                qb.Append("AND VF=@VF");
                qb.AddParam("VF", vf);

                qb.Append("AND FLN=@FLN");
                qb.AddParam("FLN", fln);

                qb.Append("AND COST=@COST");
                qb.AddParam("COST", cost);

                var item = await qb.QuerySingleOrDefaultAsync<DbFirmwareVersion>(cancellationToken).ConfigureAwait(false);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, fid, dfr, cia, vf, fln, cost);
                throw;
            }
        }

        public Task<IEnumerable<DbFirmwareVersion>> SearchAsync(string idn, DeviceModelKind? deviceModelKind, CancellationToken cancellationToken)
        {
            return SearchAsync(idn, deviceModelKind, null, null, null, null, cancellationToken);
        }

        public Task<IEnumerable<DbFirmwareVersion>> SearchAsync(string idn, DeviceModelKind? deviceModelKind, string dfr, string cia, string vf, string fln, CancellationToken cancellationToken)
        {
            return SearchCoreAsync(idn, deviceModelKind, dfr, cia, vf, fln, cancellationToken);
        }

        private async Task<IEnumerable<DbFirmwareVersion>> SearchCoreAsync(string idn, DeviceModelKind? deviceModelKind, string dfr, string cia, string vf, string fln, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from tblFirmwareVersions where 1=1");

                qb.AddFilterClause(new TrnEnumFilter<DeviceModelKind>(deviceModelKind), "COST");
                qb.AddFilterClause(new TrnStringFilter(dfr), "DFR");
                qb.AddFilterClause(new TrnStringFilter(cia), "CIA");
                qb.AddFilterClause(new TrnStringFilter(vf), "VF");
                qb.AddFilterClause(new TrnStringFilter(fln), "FLN");

                var dbItems = await qb.QueryAsync<DbFirmwareVersion>(cancellationToken).ConfigureAwait(false);

                var firmwarePath = UnitOfWork.Context.Application.FileStorageOptions.FirmwarePath;
                dbItems.Each(fw =>
                FirmwareVersionRepositoryMappingHelper.MapDbFirmwareVersion(firmwarePath,
                                                                            idn,
                                                                            deviceModelKind ?? DeviceModelKind.Undefined,
                                                                            fw,
                                                                            UnitOfWork.Logger
                                                                            )
                );

                return dbItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbFirmwareVersion>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public Task SaveAsync(DbFirmwareVersion firmwareVersion, CancellationToken cancellationToken)
        {
            return UnitOfWork.TransactionalAsync(async inTransaction =>
            {
                var savedFirmwareVersion = await UpdateAsync(firmwareVersion, cancellationToken).ConfigureAwait(false);

                if (savedFirmwareVersion is null)
                    await CreateAsync(firmwareVersion, cancellationToken).ConfigureAwait(false);
            });
        }

        private async Task<DbFirmwareVersion> UpdateAsync(DbFirmwareVersion firmwareVersion, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"update tblFirmwareVersions 
                      set DFR = @DFR, CIA = @CIA, VF = @VF, FID = @FID, FLN = @FLN, COST = @COST, UPD = @UPD 
                      where Id = @Id");

                qb.AddParam("DFR", firmwareVersion.DFR);
                qb.AddParam("CIA", firmwareVersion.CIA);
                qb.AddParam("VF", firmwareVersion.VF);
                qb.AddParam("FID", firmwareVersion.FID);
                qb.AddParam("FLN", firmwareVersion.ImageFileName);
                qb.AddParam("COST", firmwareVersion.COST);
                qb.AddParam("UPD", firmwareVersion.UPD.PackDateTimeSec());

                qb.AddParam("Id", firmwareVersion.Id);

                int affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount == 1 ? firmwareVersion : null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbFirmwareVersion>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        private async Task<DbFirmwareVersion> CreateAsync(DbFirmwareVersion firmwareVersion, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into tblFirmwareVersions (DFR, CIA, VF, FID, FLN, COST, UPD) values (@DFR, @CIA, @VF, @FID, @FLN, @COST, @UPD)");

                qb.AddParam("DFR", firmwareVersion.DFR);
                qb.AddParam("CIA", firmwareVersion.CIA);
                qb.AddParam("VF", firmwareVersion.VF);
                qb.AddParam("FID", firmwareVersion.FID);
                qb.AddParam("FLN", firmwareVersion.ImageFileName);
                qb.AddParam("COST", firmwareVersion.COST);
                qb.AddParam("UPD", firmwareVersion.UPD.PackDateTimeSec());

                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return firmwareVersion;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbFirmwareVersion>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public Task DeleteAsync(long id, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append("DELETE FROM tblFirmwareVersions WHERE Id=@Id");
                qb.AddParam("Id", id.ToString(CultureInfo.InvariantCulture));

                return qb.ExecuteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbFirmwareVersion>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public Task DeleteAsync(DeviceModelKind modelName, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append("DELETE FROM tblFirmwareVersions WHERE COST=@COST");
                qb.AddParam("COST", modelName.ToString());

                return qb.ExecuteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbFirmwareVersion>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public Task TruncateFirmwareVersionsAsync(CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"delete from tblFirmwareVersions");

                return qb.ExecuteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbFirmwareVersion>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}
