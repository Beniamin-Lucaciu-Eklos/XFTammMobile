using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpp4_HPMeter_Strategy : Dlms_UNITSpp4_Strategy
    {
        public Dlms_UNITSpp4_HPMeter_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUnitsPP4HPMeterItaliaDataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            ForceAskStatusValve = true;
        }

        //Parametri di configurazione da leggere ogni PUPP giorni con le periodiche (lunghe)
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            base.SetCustomEntitiesForPeriodicConfigurationRead(EntitiesToRead);
            EntitiesToRead.Remove((DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.AutoConnect, DlmsAttributeId.Attr5));
            //EntityToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
        }
        //Nella mail di 717921621 <717921621@qq.com> (ingegnere amico di Shao) di venerdì 01/06/2018 18:14 ci
        //chiedono esplicitamente di leggere la dimensione del blocco da trasferire direttamente dal meter
        //quindi si utilizza il metodo standard della classe padre
        //GetImageBlockSize() -- 

    }
}
