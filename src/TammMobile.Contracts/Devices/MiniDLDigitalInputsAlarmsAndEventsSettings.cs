using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices
{
    public class MiniDLDigitalInputsAlarmsAndEventsSettings
    {
        public ushort Duration { get; set; }

        public bool DigitalInput1RaisesEvents { get; set; }
        public bool DigitalInput1RaisesAlarms { get; set; }

        public bool DigitalInput2RaisesEvents { get; set; }
        public bool DigitalInput2RaisesAlarms { get; set; }

        public MiniDLDigitalInputAlarmType DigitalInput1AlarmTypes
        {
            get { return GetDigitalInputAlarmTypes(() => DigitalInput1RaisesEvents, () => DigitalInput1RaisesAlarms); }
            set
            {
                bool digitalInputRaisesEvents;
                bool digitalInputRaisesAlarms;
                AlarmTypesToFlags(value, out digitalInputRaisesEvents, out digitalInputRaisesAlarms);
                DigitalInput1RaisesEvents = digitalInputRaisesEvents;
                DigitalInput1RaisesAlarms = digitalInputRaisesAlarms;
            }
        }

        public MiniDLDigitalInputAlarmType DigitalInput2AlarmTypes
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

        private MiniDLDigitalInputAlarmType GetDigitalInputAlarmTypes(Func<bool> getDigitalInputRaisesEvents, Func<bool> getDigitalInputRaisesAlarms)
        {
            if (getDigitalInputRaisesEvents() && getDigitalInputRaisesAlarms())
                return MiniDLDigitalInputAlarmType.AlarmEvent;
            else if (getDigitalInputRaisesAlarms())
                return MiniDLDigitalInputAlarmType.Alarm;
            else if (getDigitalInputRaisesEvents())
                return MiniDLDigitalInputAlarmType.Event;
            else
                return MiniDLDigitalInputAlarmType.Disable;
        }

        private static void AlarmTypesToFlags(MiniDLDigitalInputAlarmType alarmTypes, out bool digitalInputRaisesEvents, out bool digitalInputRaisesAlarms)
        {
            switch (alarmTypes)
            {
                case MiniDLDigitalInputAlarmType.AlarmEvent:
                    digitalInputRaisesAlarms = true;
                    digitalInputRaisesEvents = true;
                    break;
                case MiniDLDigitalInputAlarmType.Event:
                    digitalInputRaisesAlarms = false;
                    digitalInputRaisesEvents = true;
                    break;
                case MiniDLDigitalInputAlarmType.Alarm:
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