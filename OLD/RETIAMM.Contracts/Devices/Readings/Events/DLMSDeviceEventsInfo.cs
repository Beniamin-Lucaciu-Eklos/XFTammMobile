using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public class DLMSDeviceEventsInfo
    {
        public DLMSUniTSEventCodes DLMSUnitsEventCode { get; protected set; }
        public DeviceEventLevel EventLevel { get; protected set; }

        public DLMSDeviceEventsInfo(DLMSUniTSEventCodes dlmsunitsEventCode, DeviceEventLevel eventLevel)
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
                dicDLMSUniTSEventList.Add(1, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_1, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(2, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_2, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(3, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_3, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(4, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_4, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(5, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_5, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(6, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_6, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(7, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_7, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(8, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_8, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(9, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_9, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(10, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_10, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(11, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_11, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(12, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_12, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(13, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_13, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(14, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_14, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(15, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_15, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(16, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_16, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(17, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_17, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(18, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_18, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(19, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_19, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(20, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_20, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(21, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_21, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(22, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_22, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(23, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_23, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(24, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_24, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(25, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_25, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(26, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_26, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(27, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_27, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(28, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_28, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(29, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_29, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(30, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_30, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(31, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_31, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(32, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_32, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(33, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_33, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(34, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_34, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(35, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_35, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(36, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_36, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(37, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_37, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(38, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_38, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(39, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_39, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(40, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_40, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(41, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_41, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(42, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_42, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(43, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_43, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(44, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_44, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(45, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_45, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(46, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_46, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(47, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_47, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(48, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_48, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(49, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_49, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(50, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_50, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(51, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_51, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(52, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_52, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(53, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_53, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(54, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_54, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(55, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_55, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(56, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_56, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(57, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_57, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(58, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_58, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(59, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_59, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(60, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_60, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(61, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_61, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(62, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_62, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(63, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_63, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(64, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_64, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(65, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_65, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(66, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_66, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(67, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_67, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(68, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_68, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(69, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_69, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(70, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_70, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(71, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_71, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(72, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_72, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(73, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_73, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(74, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_74, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(75, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_75, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(76, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_76, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(77, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_77, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(78, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_78, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(79, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_79, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(80, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_80, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(81, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_81, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(82, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_82, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(83, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_83, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(84, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_84, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(85, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_85, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(86, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_86, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(87, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_87, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(88, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_88, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(89, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_89, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(90, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_90, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(91, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_91, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(92, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_92, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(93, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_93, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(94, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_94, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(95, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_95, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(96, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_96, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(97, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_97, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(98, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_98, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(99, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_99, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(100, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_100, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(101, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_101, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(102, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_102, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(103, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_103, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(104, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_104, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(105, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_105, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(106, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_106, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(107, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_107, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(108, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_108, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(109, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_109, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(110, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_110, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(111, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_111, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(112, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_112, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(113, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_113, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(114, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_114, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(115, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_115, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(116, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_116, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(117, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_117, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(118, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_118, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(119, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_119, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(120, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_120, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(121, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_121, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(122, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_122, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(123, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_123, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(124, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_124, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(125, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_125, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(126, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_126, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(127, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_127, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(128, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_128, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(129, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_129, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(130, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_130, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(131, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_131, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(132, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_132, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(133, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_133, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(134, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_134, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(135, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_135, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(136, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_136, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(137, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_137, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(138, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_138, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(139, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_139, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(140, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_140, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(141, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_141, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(142, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_142, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(144, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_144, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(145, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_145, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(146, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_146, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(147, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_147, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(148, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_148, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(149, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_149, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(150, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_150, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(151, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_151, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(152, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_152, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(153, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_153, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(154, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_154, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(155, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_155, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(156, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_156, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(157, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_157, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(158, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_158, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(159, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_159, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(160, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_160, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(161, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_161, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(162, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_162, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(163, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_163, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(164, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_164, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(165, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_165, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(166, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_166, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(167, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_167, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(168, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_168, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(169, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_169, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(170, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_170, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(171, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_171, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(172, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_172, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(173, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_173, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(174, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_174, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(175, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_175, DeviceEventLevel.LEVEL_ERROR));
                dicDLMSUniTSEventList.Add(176, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_176, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(177, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_177, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(178, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_178, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSEventList.Add(179, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_179, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(180, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_180, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSEventList.Add(181, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.EventCode_181, DeviceEventLevel.LEVEL_WARNING));

                return dicDLMSUniTSEventList;
            }

            private Dictionary<short, DLMSDeviceEventsInfo> GetDLMSUniTSSamgasDigicomEventList()
            {
                Dictionary<short, DLMSDeviceEventsInfo> dicDLMSUniTSSamgasDigicomEventList = new Dictionary<short, DLMSDeviceEventsInfo>();
                dicDLMSUniTSSamgasDigicomEventList.Add(200, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.DigicomEventCode_200, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSSamgasDigicomEventList.Add(201, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.DigicomEventCode_201, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSSamgasDigicomEventList.Add(202, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.DigicomEventCode_202, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSSamgasDigicomEventList.Add(203, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.DigicomEventCode_203, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSSamgasDigicomEventList.Add(204, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.DigicomEventCode_204, DeviceEventLevel.LEVEL_WARNING));
                dicDLMSUniTSSamgasDigicomEventList.Add(205, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.DigicomEventCode_205, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSSamgasDigicomEventList.Add(206, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.DigicomEventCode_206, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSSamgasDigicomEventList.Add(207, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.DigicomEventCode_207, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSSamgasDigicomEventList.Add(208, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.DigicomEventCode_208, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSSamgasDigicomEventList.Add(210, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.DigicomEventCode_210, DeviceEventLevel.LEVEL_INFO));
                dicDLMSUniTSSamgasDigicomEventList.Add(211, new DLMSDeviceEventsInfo(DLMSUniTSEventCodes.DigicomEventCode_211, DeviceEventLevel.LEVEL_INFO));

                return dicDLMSUniTSSamgasDigicomEventList;
            }
        }
    }
}
