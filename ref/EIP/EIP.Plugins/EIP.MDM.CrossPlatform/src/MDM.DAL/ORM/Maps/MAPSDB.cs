using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.Maps
{
    public static class MAPSDB
    {
        /*
        public static DBMeterInfo LoadMeter(string id, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (id.IsNullOrEmpty())
                    throw new TrnDataInvalidKeyException(uow.Resources, "ID");

                qb = uow.CreateQueryBuilder();
                qb.Append("select * from Meters where 'conditions'='conditions'");

                var item = MapsDemoStore.Instance.Meters.FirstOrDefault(x => x.Id == id);
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, id);
                throw;
            }
        }

        public static IEnumerable<DBMeterAlarms> SearchMetersAlarms(TrnDateTimeFilter date,
                                                                    TrnEnumArrayFilter<MdmAlarmStatus> status,
                                                                    TrnEnumArrayFilter<AbbyAlarmKind> kind,
                                                                    TrnStringFilter meterId,
                                                                    ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append("select * from Alarms where 'conditions'='conditions'");

                var items = (from alarm in MapsDemoStore.Instance.Alarms
                             group alarm by alarm.MeterId into meterAlarms
                             select new DBMeterAlarms()
                             {
                                 MeterInfo = MapsDemoStore.Instance.Meters.Find(meter => meter.Id == meterAlarms.Key),
                                 Alarms = new List<DBMeterAlarmInfo>(meterAlarms)
                             }).ToList();

                Action<Func<DBMeterAlarmInfo, bool>> removeIf = condition =>
                {
                    items.Each(item =>
                    {
                        item.Alarms.ToList().Each(alarm =>
                        {
                            if (condition(alarm))
                                item.Alarms.Remove(alarm);
                        });
                    });
                };

                if (date.IsApplicable())
                {
                    removeIf(alarm => !(alarm.StartDate >= date.FromValue && alarm.StartDate <= date.ToValue));
                }

                if (status.IsApplicable())
                {
                    if (status.Mode == TrnFilterMode.Equal)
                    {
                        foreach (var alarmStatus in status.Value)
                            removeIf(alarm => alarm.Status != alarmStatus);
                    }
                    else
                    {
                        foreach (var alarmStatus in status.Value)
                            removeIf(alarm => alarm.Status == alarmStatus);
                    }
                }

                if (kind.IsApplicable())
                {
                    removeIf(alarm => !kind.Value.Contains(alarm.Kind.IfNull(() => AbbyAlarmKind.Event)));
                }

                items = items.Where(x => x.Alarms.Count > 0).ToList();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<DBMeterAlarms>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private class MapsDemoStore
        {
            private static readonly Lazy<MapsDemoStore> _instance = new Lazy<MapsDemoStore>(() => new MapsDemoStore());

            private MapsDemoStore()
            {
                Initialize();
            }

            public static MapsDemoStore Instance => _instance.Value;

            private void Initialize()
            {
                InitializeConsumers();
                InitializeMeters();
                InitializeAlarms();
            }

            private void InitializeConsumers()
            {
                Consumers = new List<DBConsumer>()
                {
                    new DBConsumer{ Code ="Bezzini Code", Description="Andrea Bezzini", Address="via dei Bezzini, 50" },
                    new DBConsumer{ Code ="Bondì Code", Description="Giuseppe Bondì", Address="via del Bondì, 31" },
                    new DBConsumer{ Code ="Bricca Code", Description="Elena Bricca", Address="via della Bricca, 60" },
                    new DBConsumer{ Code ="Callori Code", Description="Andrea Callori", Address="via del Callori, 13" },
                    new DBConsumer{ Code ="Magistrato Code", Description="Luigi Magistrato", Address="via del Magistrato, 9" },
                };
            }

            private void InitializeMeters()
            {
                Meters = new List<DBMeterInfo>()
                {
                    new DBMeterInfo { Id ="1", Position = new DBGPSPoint { Latitude = 43.837086, Longitude = 11.312820 },
                                        SerialNumber = "SerialNumber1", Gauge = "G1_6", Manufacturer = "SAMGAS", Consumer = Consumers[0] },
                    new DBMeterInfo { Id ="2", Position = new DBGPSPoint { Latitude = 43.755019, Longitude = 11.192810 },
                                        SerialNumber = "SerialNumber2", Gauge = "G2_5", Manufacturer = "FIORENTINI", Consumer = Consumers[1] },
                    new DBMeterInfo { Id ="3", Position = new DBGPSPoint { Latitude = 43.832441, Longitude = 11.209687 },
                                        SerialNumber = "SerialNumber3", Gauge = "G4", Manufacturer = "DIGICOM", Consumer = Consumers[2] },
                    new DBMeterInfo { Id ="4", Position = new DBGPSPoint { Latitude = 43.727508, Longitude = 11.319794 },
                                        SerialNumber = "SerialNumber4", Gauge = "G6", Manufacturer = "AEM", Consumer = Consumers[3] },
                    new DBMeterInfo { Id ="5", Position = new DBGPSPoint { Latitude = 43.754511, Longitude = 11.322268 },
                                        SerialNumber = "SerialNumber5", Gauge = "G10", Manufacturer = "ITRON", Consumer = Consumers[4] },
                    new DBMeterInfo { Id ="6", Position = new DBGPSPoint { Latitude = 43.755255, Longitude = 11.253805 },
                                        SerialNumber = "SerialNumber6", Gauge = "G16", Manufacturer = "METERITALIA", Consumer = Consumers[0] },
                    new DBMeterInfo { Id ="7", Position = new DBGPSPoint { Latitude = 43.786123, Longitude = 11.273757},
                                        SerialNumber = "SerialNumber7", Gauge = "G25", Manufacturer = "METERSIT", Consumer = Consumers[1] },
                    new DBMeterInfo { Id ="8", Position = new DBGPSPoint { Latitude = 43.831520, Longitude = 11.204776 },
                                        SerialNumber = "SerialNumber8", Gauge = "G1_6", Manufacturer = "CEWE", Consumer = Consumers[2] },
                    new DBMeterInfo { Id ="9", Position = new DBGPSPoint { Latitude = 43.758685, Longitude = 11.148712 },
                                        SerialNumber = "SerialNumber9", Gauge = "G2_5", Manufacturer = "TIESSE", Consumer = Consumers[3] },
                    new DBMeterInfo { Id ="10",Position = new DBGPSPoint { Latitude = 43.783264, Longitude = 11.097045 },
                                        SerialNumber = "SerialNumber10", Gauge = "G4", Manufacturer = "ELGAS", Consumer = Consumers[4] }
                };
            }

            private void InitializeAlarms()
            {
                Func<int, int, AbbyAlarmKind, MdmAlarmStatus, DBMeterAlarmInfo> buildAlarm = (index, meterIndex, kind, status) =>
                {
                    return new DBMeterAlarmInfo
                    {
                        Id = $"Alarm{index}",
                        MeterId = Meters[meterIndex].Id,
                        Description = $"Alarm n°{index}",
                        Kind = kind.Wrap(),
                        Status = status.Wrap(),
                        StartDate = DateTime.Today.AddDays(-((index + 1))),
                        ResolveDate = status == MdmAlarmStatus.Solved ? (DateTime?)DateTime.Today : null
                    };
                };

                Alarms = new List<DBMeterAlarmInfo>
                {
                    buildAlarm(1, 0, AbbyAlarmKind.BatteryLevel1, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(2, 0, AbbyAlarmKind.Signal, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(3, 0, AbbyAlarmKind.CommunicationError, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(4, 0, AbbyAlarmKind.CommunicationProblem, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(5, 0, AbbyAlarmKind.NeverCommunicating, MdmAlarmStatus.Solved),

                    buildAlarm(6, 1, AbbyAlarmKind.BatteryLevel2, MdmAlarmStatus.Solved),
                    buildAlarm(7, 1, AbbyAlarmKind.Signal, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(8, 1, AbbyAlarmKind.CommunicationError, MdmAlarmStatus.ToBeSolved),

                    buildAlarm(9, 2, AbbyAlarmKind.BatteryLevel1, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(10, 2, AbbyAlarmKind.Signal, MdmAlarmStatus.Solved),
                    buildAlarm(11, 2, AbbyAlarmKind.NeverCommunicating, MdmAlarmStatus.ToBeSolved),

                    buildAlarm(12, 3, AbbyAlarmKind.BatteryLevel2, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(13, 3, AbbyAlarmKind.CommunicationError, MdmAlarmStatus.Solved),
                    buildAlarm(14, 3, AbbyAlarmKind.NeverCommunicating, MdmAlarmStatus.ToBeSolved),

                    buildAlarm(15, 4, AbbyAlarmKind.Signal, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(16, 4, AbbyAlarmKind.CommunicationError, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(17, 4, AbbyAlarmKind.CommunicationProblem, MdmAlarmStatus.Solved),
                    buildAlarm(18, 4, AbbyAlarmKind.NeverCommunicating, MdmAlarmStatus.Solved),

                    buildAlarm(19, 5, AbbyAlarmKind.BatteryLevel1, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(20, 5, AbbyAlarmKind.Signal, MdmAlarmStatus.Solved),
                    buildAlarm(21, 5, AbbyAlarmKind.CommunicationError, MdmAlarmStatus.Solved),
                    buildAlarm(22, 5, AbbyAlarmKind.CommunicationProblem, MdmAlarmStatus.Solved),
                    buildAlarm(23, 5, AbbyAlarmKind.NeverCommunicating, MdmAlarmStatus.Solved),

                    buildAlarm(24, 6, AbbyAlarmKind.BatteryLevel2, MdmAlarmStatus.Solved),
                    buildAlarm(25, 6, AbbyAlarmKind.Signal, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(26, 6, AbbyAlarmKind.CommunicationError, MdmAlarmStatus.Solved),
                    buildAlarm(27, 6, AbbyAlarmKind.CommunicationProblem, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(28, 6, AbbyAlarmKind.NeverCommunicating, MdmAlarmStatus.Solved),

                    buildAlarm(29, 7, AbbyAlarmKind.BatteryLevel1, MdmAlarmStatus.Solved),
                    buildAlarm(30, 7, AbbyAlarmKind.Signal, MdmAlarmStatus.ToBeSolved),

                    buildAlarm(31, 8, AbbyAlarmKind.NeverCommunicating, MdmAlarmStatus.ToBeSolved),

                    buildAlarm(32, 9, AbbyAlarmKind.BatteryLevel2, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(33, 9, AbbyAlarmKind.Signal, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(34, 9, AbbyAlarmKind.CommunicationError, MdmAlarmStatus.Solved),
                    buildAlarm(35, 9, AbbyAlarmKind.CommunicationProblem, MdmAlarmStatus.ToBeSolved),
                    buildAlarm(36, 9, AbbyAlarmKind.NeverCommunicating, MdmAlarmStatus.Solved),
                };
            }

            public List<DBConsumer> Consumers { get; private set; }
            public List<DBMeterInfo> Meters { get; private set; }
            public List<DBMeterAlarmInfo> Alarms { get; private set; }
        }

        */
    }
}