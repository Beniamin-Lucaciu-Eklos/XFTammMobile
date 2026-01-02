using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public static class Triggers
        {
            public static List<M_TRIGH> GetArchiviatedTriggers(ITrnUnitOfWork uow, EventTriggerForCreationV1 trigger)
            {
                var additionalInfo = trigger.AdditionalInfo.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(uow.Context);

                if (additionalInfo.IsNullOrWhiteSpace())
                    throw new Exception($"AdditionalInfo is null");

                var keyMse = TrnModelKey.FromId<MSEKEY>(additionalInfo.WarehouseDeviceId, uow.Encryptor);

                var triggerType = trigger.Type;
                var triggerAction = trigger.Action;

                var qb = uow.CreateQueryBuilder();
                qb.Append(@$" 
                    select * from M_TRIGH 
                    where IDN='{keyMse.IDN}' and KSRC='{keyMse.KSE}' and TYPT='{triggerType}' and TACT='{triggerAction}' 
                ");

                var mtrighItems = qb.Search<M_TRIGH>();
                return mtrighItems;
            }

            public static List<M_TRIGH> GetHesProtocolCodesUpdateArchiviatedTriggers(ITrnUnitOfWork uow, EventTriggerForCreationV1 trigger)
            {
                var keyPlg = TrnModelKey.FromId<M_PLGKEY>(trigger.SourceId, uow.Encryptor);

                var triggerType = trigger.Type;
                var triggerAction = trigger.Action;

                var qb = uow.CreateQueryBuilder();
                qb.Append(@$" 
                    select * from M_TRIGH 
                    where IDN='{keyPlg.IDN}' and KSRC='{keyPlg.KPL}' and TYPT='{triggerType}' and TACT='{triggerAction}' 
                ");

                var mtrighItems = qb.Search<M_TRIGH>();
                return mtrighItems;
            }

            public static List<M_TRIG> GetTriggers(ITrnUnitOfWork uow, EventTriggerForCreationV1 trigger)
            {
                var additionalInfo = trigger.AdditionalInfo.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(uow.Context);

                if (additionalInfo.IsNullOrWhiteSpace())
                    throw new Exception($"AdditionalInfo is null");

                var keyMse = TrnModelKey.FromId<MSEKEY>(additionalInfo.WarehouseDeviceId, uow.Encryptor);

                var triggerType = trigger.Type;
                var triggerAction = trigger.Action;

                var qb = uow.CreateQueryBuilder();
                qb.Append(@$"
                    select * from M_TRIG 
                    where IDN='{keyMse.IDN}' and KSRC='{keyMse.KSE}' and TYPT='{triggerType}' and TACT='{triggerAction}' 
                ");

                var mtrigItems = qb.Search<M_TRIG>();
                return mtrigItems;
            }

            public static List<M_TRIG> GetTriggers(ITrnUnitOfWork uow, string pluginId, string triggerType, string triggerAction)
            {
                var internalTriggerType = triggerType;
                var internalTriggerAction = triggerAction;

                var keyPlg = TrnModelKey.FromId<M_PLGKEY>(pluginId, uow.Encryptor);

                var qb = uow.CreateQueryBuilder();
                qb.Append(@$"
                    select * from M_TRIG 
                    where IDN='{keyPlg.IDN}' and KSRC='{keyPlg.KPL}' and TYPT='{internalTriggerType}' and TACT='{internalTriggerAction}' 
                ");

                var mtrigItems = qb.Search<M_TRIG>();

                return mtrigItems;
            }

            public static List<M_TRIG> GetTriggers(ITrnUnitOfWork uow, string idn, string sourceKey)
            {
                var qb = uow.CreateQueryBuilder();
                qb.Append(@$"
                    select * from M_TRIG 
                    where IDN='{idn}' and KSRC='{sourceKey}'
                ");

                var mtrigItems = qb.Search<M_TRIG>();

                return mtrigItems;
            }

            public static void CheckExpectedTriggers(ITrnUnitOfWork uow, params KeyValuePair<string, string>[] expectedTriggers)
            {
                var qb = uow.CreateQueryBuilder();
                qb.Append($" select * from M_TRIG where IDN = '{SampleORM.SampleIDN}' ");

                var mtrig = qb.Search<M_TRIG>();

                if (expectedTriggers == null || expectedTriggers.Length == 0)
                {
                    Assert.True(mtrig == null || mtrig.Count == 0, "No triggers expected");
                }
                else
                {
                    Assert.True(mtrig != null && mtrig.Count > 0, $"{expectedTriggers.Length} triggers expected");

                    foreach (KeyValuePair<string, string> expectedTrigger in expectedTriggers)
                    {
                        Assert.Contains(mtrig,
                                p => p.TYPT == expectedTrigger.Key
                                && p.TACT == expectedTrigger.Value);
                    }
                }
            }

            public static void CheckTriggersSourceTables(ITrnUnitOfWork uow, string idn, params string[] expectedSourceTables)
            {
                var qb = uow.CreateQueryBuilder();
                qb.Append($" select * from M_TRIG where IDN = '{idn}' ");

                var mtrig = qb.Search<M_TRIG>();

                var expectedTables = new List<string>(expectedSourceTables);
                Assert.True(mtrig.TrueForAll(x => expectedTables.Contains(x.TSRC)));
            }
        }
    }
}
