using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public class MiniDLDigitalInputsAlarmsAndEventsSettings
    {
        public ushort Duration { get; set; }

        public bool DigitalInput1RaisesEvents { get; set; }
        public bool DigitalInput1RaisesAlarms { get; set; }

        public bool DigitalInput2RaisesEvents { get; set; }
        public bool DigitalInput2RaisesAlarms { get; set; }

        public MiniDLDigitalInputAlarmTypes DigitalInput1AlarmTypes
        {
            get { return GetDigitalInputAlarmTypes(() => DigitalInput1RaisesEvents, () => DigitalInput1RaisesAlarms); }
            set
            {
                bool digitalInputRaisesEvents;
                bool digitalInputRaisesAlarms;
                AlarmTypesToFlags(value, out digitalInputRaisesEvents, out digitalInputRaisesAlarms);
                DigitalInput1RaisesEvents = digitalInputRaisesEvents;
                DigitalInput1RaisesAlarms= digitalInputRaisesAlarms;
            }
        }

        public MiniDLDigitalInputAlarmTypes DigitalInput2AlarmTypes
        {
            get { return GetDigitalInputAlarmTypes(() => DigitalInput2RaisesEvents, () => DigitalInput2RaisesAlarms); }
            set
            {
                bool digitalInputRaisesEvents;
                bool digitalInputRaisesAlarms;
                AlarmTypesToFlags(value, out digitalInputRaisesEvents, out digitalInputRaisesAlarms);
                DigitalInput2RaisesEvents = digitalInputRaisesEvents;
                DigitalInput2RaisesAlarms = digitalInputRaisesAlarms;
            }
        }

        private MiniDLDigitalInputAlarmTypes GetDigitalInputAlarmTypes(Func<bool> getDigitalInputRaisesEvents, Func<bool> getDigitalInputRaisesAlarms)
        {
            if (getDigitalInputRaisesEvents() && getDigitalInputRaisesAlarms())
                return MiniDLDigitalInputAlarmTypes.AlarmEvent;
            else if (getDigitalInputRaisesAlarms())
                return MiniDLDigitalInputAlarmTypes.Alarm;
            else if (getDigitalInputRaisesEvents())
                return MiniDLDigitalInputAlarmTypes.Event;
            else
                return MiniDLDigitalInputAlarmTypes.Disable;
        }

        private static void AlarmTypesToFlags(MiniDLDigitalInputAlarmTypes alarmTypes, out bool digitalInputRaisesEvents, out bool digitalInputRaisesAlarms)
        {
            switch (alarmTypes)
            {
                case MiniDLDigitalInputAlarmTypes.AlarmEvent:
                    digitalInputRaisesAlarms = true;
                    digitalInputRaisesEvents = true;
                    break;
                case MiniDLDigitalInputAlarmTypes.Event:
                    digitalInputRaisesAlarms = false;
                    digitalInputRaisesEvents = true;
                    break;
                case MiniDLDigitalInputAlarmTypes.Alarm:
                    digitalInputRaisesAlarms = true;
                    digitalInputRaisesEvents = false;
                    break;
                default:
                    digitalInputRaisesAlarms = false;
                    digitalInputRaisesEvents = false;
                    break;
            }
        }
    }
}