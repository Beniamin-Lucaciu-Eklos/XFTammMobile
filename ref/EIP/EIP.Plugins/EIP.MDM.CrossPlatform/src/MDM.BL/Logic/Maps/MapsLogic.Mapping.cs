using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Maps;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Position;
using Terranova.EIP.Plugin.MDM.DAL.ORM.Maps;

namespace Terranova.EIP.Plugin.MDM.BL.Logic.Maps
{
    public partial class MapsLogic
    {
        private ConsumerV1 MapConsumerV1(DBConsumer dbConsumer)
        {
            return new ConsumerV1()
            {
                Code = dbConsumer.Code,
                Description = dbConsumer.Description,
                Address = dbConsumer.Address,
            };
        }

        private DBConsumer MapConsumerV1(ConsumerV1 consumer)
        {
            return new DBConsumer()
            {
                Code = consumer.Code,
                Description = consumer.Description,
                Address = consumer.Address,
            };
        }

        private GPSPointV1 MapGPSPointV1(DBGPSPoint dbPoint)
        {
            return new GPSPointV1()
            {
                XCoordinate = dbPoint.Latitude,
                YCoordinate = dbPoint.Longitude

            };
        }

        private DBGPSPoint MapGPSPointV1(GPSPointV1 pointV1)
        {
            return new DBGPSPoint()
            {
                Latitude = pointV1.XCoordinate.Value,
                Longitude = pointV1.YCoordinate.Value
            };
        }

        private MeterAlarmInfoV1 MapMeterAlarmInfoV1(DBMeterAlarmInfo dbAlarmInfo)
        {
            return new MeterAlarmInfoV1()
            {
                Id = dbAlarmInfo.Id,
                Description = dbAlarmInfo.Description,
                //Status = dbAlarmInfo.Status,
                Kind = dbAlarmInfo.Kind,
                StartDate = dbAlarmInfo.StartDate,
                ResolveDate = dbAlarmInfo.ResolveDate
            };
        }

        private DBMeterAlarmInfo MapMeterAlarmInfoV1(MeterAlarmInfoV1 alarmInfoV1)
        {
            return new DBMeterAlarmInfo()
            {
                Id = alarmInfoV1.Id,
                Description = alarmInfoV1.Description,
                //Status = alarmInfoV1.Status,
                Kind = alarmInfoV1.Kind,
                StartDate = alarmInfoV1.StartDate,
                ResolveDate = alarmInfoV1.ResolveDate
            };
        }

        private MeterAlarmsV1 MapMeterAlarmsV1(DBMeterAlarms dbAlarms)
        {
            var meterAlarmsV1 = new MeterAlarmsV1();

            meterAlarmsV1.MeterInfo = MapMeterMainInfoV1(dbAlarms.MeterInfo);

            meterAlarmsV1.Alarms = new List<MeterAlarmInfoV1>();
            dbAlarms.Alarms?.Each(x => meterAlarmsV1.Alarms.Add(MapMeterAlarmInfoV1(x)));

            return meterAlarmsV1;
        }

        private DBMeterAlarms MapMeterAlarmsV1(MeterAlarmsV1 alarmsV1)
        {
            var dbMeterAlarms = new DBMeterAlarms();

            dbMeterAlarms.MeterInfo = MapMeterMainInfoV1(alarmsV1.MeterInfo);

            dbMeterAlarms.Alarms = new List<DBMeterAlarmInfo>();
            alarmsV1.Alarms?.Each(x => dbMeterAlarms.Alarms.Add(MapMeterAlarmInfoV1(x)));

            return dbMeterAlarms;
        }


        private MeterMainInfoV1 MapMeterMainInfoV1(DBMeterMainInfo dbMeterInfo)
        {
            return new MeterMainInfoV1()
            {
                Id = MeterKeysToId(dbMeterInfo),
                SerialNumber = dbMeterInfo.SerialNumber,
            };
        }

        private DBMeterMainInfo MapMeterMainInfoV1(MeterMainInfoV1 meterInfoV1)
        {
            return new DBMeterMainInfo()
            {
                Id = meterInfoV1.Id,
                SerialNumber = meterInfoV1.SerialNumber,
            };
        }
        private MeterInfoV1 MapMeterInfoV1(DBMeterInfo dbMeterInfo)
        {
            return new MeterInfoV1()
            {
                Id = dbMeterInfo.Id,
                GPSCoordinates = MapGPSPointV1(dbMeterInfo.Position),
                SerialNumber = dbMeterInfo.SerialNumber,
                Manufacturer = dbMeterInfo.Manufacturer,
                Gauge = dbMeterInfo.Gauge,
                Consumer = MapConsumerV1(dbMeterInfo.Consumer)
            };
        }

        private DBMeterInfo MapMeterInfoV1(MeterInfoV1 meterInfoV1)
        {
            return new DBMeterInfo()
            {
                Id = meterInfoV1.Id,
                Position = MapGPSPointV1(meterInfoV1.GPSCoordinates),
                SerialNumber = meterInfoV1.SerialNumber,
                Manufacturer = meterInfoV1.Manufacturer,
                Gauge = meterInfoV1.Gauge,
                Consumer = MapConsumerV1(meterInfoV1.Consumer)
            };
        }

        public string MeterKeysToId(DBMeterMainInfo meterKey)
        {
            return meterKey.Id;
        }

        public DBMeterMainInfo MeterIdToKeys(string id)
        {
            return new DBMeterMainInfo()
            {
                Id = id
            };
        }
    }
}