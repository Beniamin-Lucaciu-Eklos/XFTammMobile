using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketTelereading169DataManager : MBusDataManager  // Clyde CS
    {
        private static readonly Dictionary<uint, Tuple<string, OutType>> TelereadingSpecificTableDiz = new Dictionary<uint, Tuple<string, OutType>>()
        {
            [0x10] = new Tuple<string, OutType>("Frame forced counter, Version FW and pulse error", OutType.None)
        };

        public PacketTelereading169DataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG)
        {
            ManufacturerSpecificTableDiz = TelereadingSpecificTableDiz;
        }

        protected override OutType CustomizeOutType(Drh item)
        {
            switch (item.DIB.FUNCTION_FIELD)
            {
                case FunctionField.Max:
                    return OutType.Qm_max_g;        //Modificato 26/01/22 con le nuove grandezze per il servizio idrico
                case FunctionField.Min:
                    return OutType.Qm_min_g;        //Modificato 26/01/22 con le nuove grandezze per il servizio idrico
                default:
                    if (item.DIB.STORAGE_NUMBER == 2)
                        return OutType.Vm_night_g;
                    else
                        return item.VIB.Out_Type;
            }
        }

        protected override void StoreCustomUnstructured(Drh datarecord, IStrategyResult sr)
        {
            LoggerManager.Warn("Unknown Manufactured Unstructured Data Record:" + datarecord.DIB.DATA_FIELD);
        }
    }
}