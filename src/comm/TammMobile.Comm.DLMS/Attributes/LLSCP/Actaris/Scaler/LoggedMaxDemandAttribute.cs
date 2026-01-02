using SACObjects.Communications;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using SACObjects.Abstractions.SharedHelpers;
using System;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Helper;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.General
{
    public class LoggedMaxDemandAttribute : DLMSAttribute<Tuple<ulong, ulong?>>
    {
        public LoggedMaxDemandAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
            byte[] normalizedObis = new byte[8];
            Array.Copy(obis, 0, normalizedObis, 2, 6);
            Array.Reverse(normalizedObis);
            obisMaxDemand = BitConverter.ToUInt64(normalizedObis, 0);
        }

        ulong obisMaxDemand;

        protected override void OnAcquireValue(object value)
        {
            DlmsData[] dlmsDataArray = (DlmsData[])value;

            DlmsReceivedData vector = DlmsConversions.CreateDlmsReceivedData(DlmsDataType.Array, dlmsDataArray);
            var oVector = vector.dlmsValueAndType.GetAllChildren();

            StrategyRegistryEnhanced anagrafica = new StrategyRegistryEnhanced();
            anagrafica.Registry.DTI = DateTime.MinValue;
            anagrafica.Registry.TMZ = (byte)TimeZoneHelper.Zone.West_Europe_Standard_Time;
            CommandsContainer commands = new CommandsContainer();

            DlmsGsmActarisStrategyTnv _strat = new DlmsGsmActarisStrategyTnv(null, anagrafica, commands);
            ulong? loggedMax = (ulong?)_strat.Extract(oVector);
            SetValue(new Tuple<ulong, ulong?>(obisMaxDemand, loggedMax));

            // SetValue(new DLMSScalerUnit(((DlmsInteger)items[0]).Value, DLMSUnit.None));
        }

        public override Tuple<ulong, ulong?> Value { get; protected set; }

    }
}
