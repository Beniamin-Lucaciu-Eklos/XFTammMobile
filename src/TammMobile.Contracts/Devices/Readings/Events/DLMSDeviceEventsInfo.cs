using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public class DLMSDeviceEventsInfo
    {
        public DLMSUniTSEventCode DLMSUnitsEventCode { get; protected set; }
        public DeviceEventLevel EventLevel { get; protected set; }

        public DLMSDeviceEventsInfo(DLMSUniTSEventCode dlmsunitsEventCode, DeviceEventLevel eventLevel)
        {
            DLMSUnitsEventCode = dlmsunitsEventCode;
            EventLevel = eventLevel;
        }

        public static DLMSDeviceEventsInfo GetDeviceEventsInfo(byte eventCode)
        {
            DLMSDeviceEventsInfo deviceEventsInfo = DLMSEventsInfoStore.Instance.GetDeviceEventsInfo(eventCode);
            return deviceEventsInfo;
        }

        private class DLMSEventsInfoStore
        {
            private static readonly Lazy<DLMSEventsInfoStore> _store = new Lazy<DLMSEventsInfoStore>(() => new DLMSEventsInfoStore());

            public static DLMSEventsInfoStore Instance { get { return _store.Value; } }

            private DLMSEventsInfoStore()
            {
                DLMSUniTSEventList = GetDLMSUniTSEventList();
                DLMSUniTSSamgasDigicomEventList = GetDLMSUniTSSamgasDigicomEventList();
            }

            private Dictionary<short, DLMSDeviceEventsInfo> DLMSUniTSEventList { get; set; }
            private Dictionary<short, DLMSDeviceEventsInfo> DLMSUniTSSamgasDigicomEventList { get; set; }

            public DLMSDeviceEventsInfo GetDeviceEventsInfo(byte eventCode)
            {
                DLMSDeviceEventsInfo deviceEventsInfo = null;
                DLMSUniTSEventList.TryGetValue(eventCode, out deviceEventsInfo);

                if (deviceEventsInfo == null)
                    DLMSUniTSSamgasDigicomEventList.TryGetValue(eventCode, out deviceEventsInfo);

                return deviceEventsInfo;
            }
            
            private Dictionary<short, DLMSDeviceEventsInfo> GetDLMSUniTSEventList()
            {
                Dictionary<short, DLMSDeviceEventsInfo> dicDLMSUniTSEventList = new Dictionary<short, DLMSDeviceEventsInfo>();
                dicDLMSUniTSEventList.Add(1, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode1, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(2, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode2, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(3, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode3, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(4, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode4, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(5, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode5, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(6, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode6, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(7, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode7, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(8, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode8, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(9, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode9, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(10, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode10, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(11, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode11, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(12, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode12, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(13, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode13, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(14, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode14, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(15, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode15, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(16, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode16, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(17, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode17, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(18, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode18, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(19, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode19, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(20, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode20, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(21, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode21, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(22, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode22, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(23, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode23, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(24, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode24, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(25, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode25, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(26, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode26, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(27, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode27, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(28, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode28, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(29, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode29, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(30, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode30, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(31, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode31, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(32, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode32, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(33, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode33, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(34, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode34, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(35, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode35, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(36, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode36, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(37, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode37, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(38, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode38, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(39, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode39, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(40, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode40, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(41, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode41, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(42, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode42, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(43, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode43, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(44, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode44, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(45, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode45, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(46, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode46, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(47, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode47, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(48, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode48, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(49, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode49, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(50, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode50, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(51, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode51, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(52, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode52, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(53, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode53, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(54, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode54, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(55, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode55, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(56, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode56, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(57, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode57, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(58, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode58, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(59, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode59, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(60, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode60, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(61, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode61, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(62, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode62, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(63, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode63, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(64, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode64, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(65, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode65, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(66, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode66, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(67, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode67, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(68, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode68, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(69, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode69, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(70, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode70, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(71, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode71, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(72, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode72, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(73, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode73, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(74, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode74, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(75, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode75, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(76, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode76, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(77, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode77, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(78, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode78, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(79, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode79, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(80, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode80, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(81, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode81, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(82, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode82, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(83, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode83, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(84, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode84, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(85, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode85, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(86, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode86, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(87, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode87, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(88, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode88, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(89, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode89, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(90, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode90, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(91, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode91, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(92, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode92, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(93, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode93, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(94, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode94, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(95, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode95, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(96, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode96, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(97, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode97, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(98, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode98, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(99, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode99, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(100, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode100, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(101, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode101, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(102, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode102, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(103, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode103, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(104, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode104, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(105, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode105, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(106, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode106, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(107, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode107, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(108, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode108, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(109, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode109, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(110, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode110, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(111, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode111, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(112, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode112, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(113, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode113, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(114, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode114, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(115, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode115, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(116, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode116, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(117, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode117, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(118, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode118, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(119, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode119, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(120, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode120, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(121, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode121, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(122, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode122, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(123, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode123, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(124, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode124, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(125, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode125, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(126, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode126, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(127, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode127, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(128, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode128, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(129, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode129, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(130, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode130, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(131, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode131, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(132, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode132, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(133, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode133, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(134, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode134, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(135, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode135, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(136, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode136, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(137, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode137, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(138, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode138, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(139, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode139, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(140, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode140, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(141, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode141, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(142, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode142, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(144, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode144, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(145, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode145, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(146, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode146, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(147, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode147, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(148, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode148, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(149, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode149, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(150, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode150, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(151, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode151, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(152, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode152, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(153, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode153, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(154, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode154, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(155, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode155, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(156, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode156, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(157, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode157, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(158, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode158, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(159, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode159, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(160, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode160, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(161, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode161, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(162, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode162, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(163, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode163, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(164, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode164, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(165, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode165, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(166, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode166, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(167, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode167, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(168, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode168, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(169, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode169, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(170, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode170, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(171, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode171, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(172, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode172, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(173, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode173, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(174, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode174, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(175, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode175, DeviceEventLevel.LevelError));
                dicDLMSUniTSEventList.Add(176, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode176, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(177, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode177, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(178, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode178, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSEventList.Add(179, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode179, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(180, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode180, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSEventList.Add(181, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.EventCode181, DeviceEventLevel.LevelWarning));

                return dicDLMSUniTSEventList;
            }

            private Dictionary<short, DLMSDeviceEventsInfo> GetDLMSUniTSSamgasDigicomEventList()
            {
                Dictionary<short, DLMSDeviceEventsInfo> dicDLMSUniTSSamgasDigicomEventList = new Dictionary<short, DLMSDeviceEventsInfo>();
                dicDLMSUniTSSamgasDigicomEventList.Add(200, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.DigicomEventCode200, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSSamgasDigicomEventList.Add(201, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.DigicomEventCode201, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSSamgasDigicomEventList.Add(202, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.DigicomEventCode202, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSSamgasDigicomEventList.Add(203, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.DigicomEventCode203, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSSamgasDigicomEventList.Add(204, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.DigicomEventCode204, DeviceEventLevel.LevelWarning));
                dicDLMSUniTSSamgasDigicomEventList.Add(205, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.DigicomEventCode205, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSSamgasDigicomEventList.Add(206, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.DigicomEventCode206, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSSamgasDigicomEventList.Add(207, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.DigicomEventCode207, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSSamgasDigicomEventList.Add(208, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.DigicomEventCode208, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSSamgasDigicomEventList.Add(210, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.DigicomEventCode210, DeviceEventLevel.LevelInfo));
                dicDLMSUniTSSamgasDigicomEventList.Add(211, new DLMSDeviceEventsInfo(DLMSUniTSEventCode.DigicomEventCode211, DeviceEventLevel.LevelInfo));

                return dicDLMSUniTSSamgasDigicomEventList;
            }
        }
    }
}
