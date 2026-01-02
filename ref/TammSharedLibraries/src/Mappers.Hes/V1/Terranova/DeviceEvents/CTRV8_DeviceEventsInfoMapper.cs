using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class CTRV8_DeviceEventsInfoMapper : CTR_DeviceEventsInfoMapper
    {
        private static readonly Lazy<CTRV8_DeviceEventsInfoMapper> _instance = new Lazy<CTRV8_DeviceEventsInfoMapper>(() => new CTRV8_DeviceEventsInfoMapper());
        public new static CTRV8_DeviceEventsInfoMapper Instance => _instance.Value;

        public CTRV8_DeviceEventsInfoMapper()
            : base()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)

            //Rispetto al CTRV2 devo togliere l'evento 0x45 che nel CTRV2 è presente ma nel CTRV8 è riservato
            Remove(0x45);

            //Aggiungo gli eventi che sono solo nel CTRV8. I loro codici vanno da 0x48 a 0x4D
            Add(0x49, new DeviceEventInfoV1 { RawCode = "73", RawDescription = "Cut-off di portata", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FlowCutOff, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8 });
            Add(0x4A, new DeviceEventInfoV1 { RawCode = "74", RawDescription = "Cut-off di pressione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.PressureCutOff, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8 });
            Add(0x4B, new DeviceEventInfoV1 { RawCode = "75", RawDescription = "Arresto del calcolo volumi alla condizioni termodinamiche di riferimento", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.StopCalculationVolumesUnderReferenceConditions, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8 });
            Add(0x4C, new DeviceEventInfoV1 { RawCode = "76", RawDescription = "Modifica di un parametro di sicurezza", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangeOfASecurityParameter, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8 });
            Add(0x4D, new DeviceEventInfoV1 { RawCode = "77", RawDescription = "Sostituzione batteria", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryReplacement, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8 });

            //Eventi di valvola
            Add(0x60, new DeviceEventInfoV1 { RawCode = "96", RawDescription = "Ricevuto comando valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveCommandReceived, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8 });
            Add(0x61, new DeviceEventInfoV1 { RawCode = "97", RawDescription = "Attuato comando valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveCommandExecuted, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8 });
            Add(0x62, new DeviceEventInfoV1 { RawCode = "98", RawDescription = "Diagnostica valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveDiagnostic, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8 });
            Add(0x63, new DeviceEventInfoV1 { RawCode = "99", RawDescription = "Bloccato codice di apertura", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpeningCodeBlocked, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8 });
        }
    }
}
