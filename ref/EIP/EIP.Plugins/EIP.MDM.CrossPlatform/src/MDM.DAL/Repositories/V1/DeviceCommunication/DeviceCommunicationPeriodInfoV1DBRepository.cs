using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Dashboard;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunicationPeriod
{
    public class DeviceCommunicationPeriodInfoV1DBRepository : MdmV1DbRepository<IMdmUnitOfWork>, IDeviceCommunicationPeriodInfoV1Repository
    {
        public List<WebDeviceCommunicationPeriodInfoV1> Search(MdmServiceKind service, WebDeviceCommunicationPeriodInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new WebDeviceCommunicationPeriodInfoV1Filters();

                var SINFOKEY = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<M_LYCOMDSTATXLYCOMDEx> dtos = M_LYCOMDSTATDB.Search(
                    SINFOKEY,
                    null,
                    service,
                    filters.DailyDeviceCommunicationDate,
                    filters.DailyDeviceCommunicationIsExpected,
                    filters.DailyDeviceCommunicationOutcome,
                    filters.DeviceSerialNumber,
                    filters.ElectricMeterCategory,
                    filters.HesProtocolCode,
                    MdmRepositoryMappingV1Helper.ConvertToOrmPhysicalDeliveryPointsCategory(filters.PhysicalDeliveryPointsCategory),
                    filters.SupplyPointCode,
                    filters.DailyDeviceCommunicationOutcomeCriteria,
                    filters.IsSupplyActive,
                    settings.MaxItems, UnitOfWork);

                var result = new List<WebDeviceCommunicationPeriodInfoV1>();

                var groupedDevices = dtos.GroupBy(item => new { item.KSE, item.IDN }, (key, group) => new { deviceKey = key, Items = group.ToList() }).ToList();

                groupedDevices.ForEach(tt =>
                {
                    result.Add(DeviceCommunicationPeriodInfoV1DBRepositoryMappingHelper.Map(tt.Items, filters.DailyDeviceCommunicationDate, UnitOfWork.Context));
                });

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WebDailyDeviceCommunicationInfoV1 Load(MdmServiceKind service, string day, string deviceId, TrnSearchSettingsV1 settings)
        {
            try
            {

                MSEKEY MSE = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);

                TrnModelKeyArrayFilter<MSEKEY> MSEKEY = new(MSE, UnitOfWork.Encryptor);

                TrnModelKeyArrayFilter<SINFOKEY> SINFOKEY = new(new SINFOKEY { IDN = MSE.IDN }.GetId(UnitOfWork.Encryptor), UnitOfWork.Encryptor);

                DateTime dateToSearch = DateTime.ParseExact(day, "yyyyMMdd", CultureInfo.InvariantCulture);

                TrnDateTimeFilter communicationDate = new TrnDateTimeFilter()
                {
                    FromValue = dateToSearch,
                    ToValue = dateToSearch,
                    Mode = TrnFilterMode.Between
                };

                List<M_LYCOMDSTATXLYCOMDEx> dtos = M_LYCOMDSTATDB.Search(SINFOKEY, MSEKEY, service, communicationDate, null, null, null, null, null, null, null, null, null, settings.MaxItems, UnitOfWork);

                var result = DeviceCommunicationPeriodInfoV1DBRepositoryMappingHelper.Map(dtos, dateToSearch, UnitOfWork.Context);

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TammDeviceCommunicationDashboardV1> SearchForDashboard(MdmServiceKind service, string companyId, TammDeviceCommunicationDashboardV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammDeviceCommunicationDashboardV1> result = new();
            filters = filters ?? new TammDeviceCommunicationDashboardV1Filters() { ChartType = new TrnEnumArrayFilter<TammDeviceCommunicationChartType>(), Timestamp = DateTime.Now };
            settings = settings ?? new TrnSearchSettingsV1();
            foreach (var chartType in filters.ChartType.Value)
            {
                result.Add(LoadForDashboard(service, companyId, chartType, filters.Timestamp, settings));
            }
            return result;
        }
        private TammDeviceCommunicationDashboardV1 LoadForDashboard(MdmServiceKind service, string companyId, TammDeviceCommunicationChartType typeChart, DateTime day, TrnSearchSettingsV1 settings)
        {
            try
            {
                var dashboard = new TammDeviceCommunicationDashboardV1();
                dashboard.ChartType = typeChart;
                dashboard.Columns = new();
                dashboard.Rows = new();
                dashboard.Filters = new();
                dashboard.Data = new();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(companyId, UnitOfWork.Encryptor);
                string aliasValueName = "Value";
                var reader = M_COMDSTATDB.Search(typeChart, day, service, keySinfo, UnitOfWork);
                TammDashboardRowV1 row = null;
                for (int i = 0; i < reader.ColumnsName.Count; i++)
                {
                    dashboard.Rows.Add(new TammDashboardAttributeInfoV1() { Description = UnitOfWork.Context.Resources.GetResource(reader.ColumnsName[i].ToString(), UnitOfWork.Context.User.GetCultureInfo()), ResourceKey = reader.ColumnsName[i] });
                }
                foreach (var itemReader in reader.Data)
                {
                    row = new TammDashboardRowV1() { Cells = new List<TammDashboardCellV1>() };
                    for (int i = 0; i < dashboard.Rows.Count; i++)
                    {
                        var celltype = dashboard.Rows[i].ResourceKey.Equals(aliasValueName) ? TammCellType.Value : TammCellType.RowMember;
                        row.Cells.Add(new TammDashboardCellV1() { CellType = celltype, Value = itemReader[i] });
                    }
                    dashboard.Data.Add(row);
                }


                return dashboard;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}