using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Maps;
using Terranova.EIP.Plugin.MDM.DAL.ORM.Maps;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Logic.Maps
{
    public partial class MapsLogic
    {
        /*
        public TrnDataOutcome<TrnDto> LoadMeterForApiV1(string id, TrnSearchSettingsV1 settings, ITrnUnitOfWork uow)
        {
            try
            {
                MeterInfoV1 item = LoadMeterV1(id, uow);
                return item.FilterProperties(settings.Properties, uow.Context.Data.Settings.Dto).AsCompleted();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteError(ex);
                throw;
            }
        }

        public MeterInfoV1 LoadMeterV1(string id, ITrnUnitOfWork uow)
        {
            try
            {
                TrnValidation.Against.MissingParameter(id, () => uow.Resources, p => p.Add(MdmProperty.Id));

                DBMeterMainInfo keyMeter = MeterIdToKeys(id);
                DBMeterInfo meter = MAPSDB.LoadMeter(keyMeter.Id, uow);

                TrnValidation.Against.NotFound(meter, () => uow.Resources, p => p.Add(MdmProperty.Id, id));

                MeterInfoV1 item = MapMeterInfoV1(meter);
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<IEnumerable<MeterAlarmsV1>> SearchMetersAlarmsV1(MeterAlarmsFilters filters, TrnSearchSettingsV1 settings, ITrnUnitOfWork uow)
        {
            try
            {
                filters.Date?.Validate(TrnFilterMode.Between);
                filters.Kind?.Validate(TrnFilterMode.Equal);
                filters.MeterId?.Validate(TrnFilterMode.Equal);

                var dbMetersAlarms = MAPSDB.SearchMetersAlarms(filters.Date, filters.Status, filters.Kind, filters.MeterId, uow);

                List<MeterAlarmsV1> metersV1 = new List<MeterAlarmsV1>();

                dbMetersAlarms.Each(dbMeter => metersV1.Add(MapMeterAlarmsV1(dbMeter)));

                return metersV1.AsCompleted<IEnumerable<MeterAlarmsV1>>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteError(ex);
                throw;
            }
        }
        */
    }
}
