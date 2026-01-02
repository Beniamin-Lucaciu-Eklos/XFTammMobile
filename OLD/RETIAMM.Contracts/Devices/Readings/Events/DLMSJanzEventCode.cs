using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public enum DLMSJanzEventCode
    {
        [DBTags("Standard", "DisconnectControl", "PowerFailures", "Fraud", "Common")]
        EventCode_1 = 1,
        [DBTags("Standard", "DisconnectControl", "PowerFailures", "Fraud", "DemandManagement", "Common")]
        EventCode_2 = 2,
        [DBTags("Standard", "DisconnectControl", "PowerFailures", "DemandManagement", "Common")]
        EventCode_3 = 3,
        [DBTags("Standard", "DisconnectControl", "PowerFailures", "DemandManagement", "Common")]
        EventCode_4 = 4,
        [DBTags("Standard", "DisconnectControl", "PowerFailures", "Fraud", "Common")]
        EventCode_5 = 5,
        [DBTags("Standard", "DisconnectControl", "PowerFailures", "Fraud", "Common")]
        EventCode_6 = 6,
        [DBTags("Standard", "DisconnectControl", "PowerFailures")]
        EventCode_7 = 7,
        [DBTags("Standard", "DisconnectControl", "PowerFailures")]
        EventCode_8 = 8,
        [DBTags("Standard", "DisconnectControl", "PowerFailures")]
        EventCode_9 = 9,
        [DBTags("Standard", "PowerFailures")]
        EventCode_10 = 10,
        [DBTags("Standard", "PowerFailures", "DisconnectControl")]
        EventCode_11 = 11,
        [DBTags("Standard", "PowerFailures", "DisconnectControl")]
        EventCode_12 = 12,
        [DBTags("Standard", "DisconnectControl", "QualityOfService", "DemandManagement")]
        EventCode_13 = 13,
        [DBTags("Standard", "DisconnectControl", "QualityOfService", "DemandManagement")]
        EventCode_14 = 14,
        [DBTags("Standard", "DisconnectControl", "QualityOfService", "DemandManagement")]
        EventCode_15 = 15,
        [DBTags("Standard", "DisconnectControl", "QualityOfService", "DemandManagement")]
        EventCode_16 = 16,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode_17 = 17,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode_18 = 18,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode_19 = 19,
        [DBTags("Standard", "QualityOfService")]
        EventCode_20 = 20,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode_21 = 21,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode_22 = 22,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode_23 = 23,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode_24 = 24,
        [DBTags("Standard", "DemandManagement")]
        EventCode_25 = 25,
        [DBTags("Standard", "DemandManagement")]
        EventCode_26 = 26,
        [DBTags("Standard", "DemandManagement")]
        EventCode_27 = 27,
        [DBTags("Standard", "DemandManagement")]
        EventCode_28 = 28,
        [DBTags("Standard", "DemandManagement")]
        EventCode_29 = 29,
        [DBTags("Standard", "DemandManagement")]
        EventCode_30 = 30,
        [DBTags("Standard", "DemandManagement")]
        EventCode_31 = 31,
        [DBTags("Standard", "DemandManagement")]
        EventCode_32 = 32,
        [DBTags("Standard", "DemandManagement")]
        EventCode_33 = 33,
        [DBTags("Standard", "DemandManagement")]
        EventCode_34 = 34,
        [DBTags("DemandManagement")]
        EventCode_35 = 35,
        [DBTags("Standard", "DemandManagement")]
        EventCode_36 = 36,
        [DBTags("DemandManagement")]
        EventCode_37 = 37,
        [DBTags("Standard", "DemandManagement")]
        EventCode_38 = 38,
        [DBTags("Standard", "DemandManagement")]
        EventCode_39 = 39,
        [DBTags("Standard", "DemandManagement")]
        EventCode_40 = 40,
        [DBTags("Standard", "DemandManagement")]
        EventCode_41 = 41,
        [DBTags("DemandManagement")]
        EventCode_42 = 42,
        [DBTags("DemandManagement")]
        EventCode_43 = 43,
        [DBTags("Standard", "DemandManagement")]
        EventCode_44 = 44,
        [DBTags("Standard", "DemandManagement")]
        EventCode_45 = 45,
        [DBTags("DemandManagement")]
        EventCode_46 = 46,
        [DBTags("Standard", "DemandManagement")]
        EventCode_47 = 47,
        [DBTags("Standard", "DemandManagement")]
        EventCode_48 = 48,
        [DBTags("Standard", "DemandManagement")]
        EventCode_49 = 49,
        [DBTags("Standard", "DemandManagement")]
        EventCode_50 = 50,
        [DBTags("Standard", "DemandManagement")]
        EventCode_51 = 51,
        [DBTags("Standard", "DemandManagement")]
        EventCode_52 = 52,
        [DBTags("Standard", "DemandManagement")]
        EventCode_53 = 53,
        [DBTags("Standard", "DemandManagement")]
        EventCode_54 = 54,
        [DBTags("Standard", "DemandManagement")]
        EventCode_55 = 55,
        [DBTags("Standard", "DemandManagement")]
        EventCode_56 = 56,
        [DBTags("Standard", "DemandManagement")]
        EventCode_57 = 57,
        [DBTags("Standard", "DemandManagement")]
        EventCode_58 = 58,
        [DBTags("DemandManagement")]
        EventCode_59 = 59,
        [DBTags("DemandManagement")]
        EventCode_60 = 60,
        [DBTags("DemandManagement")]
        EventCode_61 = 61,
        [DBTags("DemandManagement")]
        EventCode_62 = 62,
        [DBTags("DemandManagement")]
        EventCode_63 = 63,
        [DBTags("DemandManagement")]
        EventCode_64 = 64,
        [DBTags("DemandManagement")]
        EventCode_65 = 65,
        [DBTags("DemandManagement")]
        EventCode_66 = 66,
        [DBTags("DemandManagement")]
        EventCode_67 = 67,
        [DBTags("DemandManagement")]
        EventCode_68 = 68,
        [DBTags("DemandManagement")]
        EventCode_69 = 69,
        [DBTags("DemandManagement")]
        EventCode_70 = 70,
        [DBTags("DemandManagement")]
        EventCode_71 = 71,
        [DBTags("DemandManagement")]
        EventCode_72 = 72,
        [DBTags("DemandManagement")]
        EventCode_73 = 73,
        [DBTags("DemandManagement")]
        EventCode_74 = 74,
        [DBTags("DemandManagement")]
        EventCode_75 = 75,
        [DBTags("DemandManagement")]
        EventCode_76 = 76,
        [DBTags("DemandManagement")]
        EventCode_77 = 77,
        [DBTags("DemandManagement")]
        EventCode_78 = 78,
        [DBTags("DemandManagement")]
        EventCode_79 = 79,
        [DBTags("DemandManagement")]
        EventCode_80 = 80,
        [DBTags("DemandManagement")]
        EventCode_81 = 81,
        [DBTags("DemandManagement")]
        EventCode_82 = 82,
        [DBTags("DemandManagement")]
        EventCode_83 = 83,
        [DBTags("DemandManagement")]
        EventCode_84 = 84,
        [DBTags("DemandManagement")]
        EventCode_85 = 85,
        [DBTags("DemandManagement")]
        EventCode_86 = 86,
        [DBTags("DemandManagement")]
        EventCode_87 = 87,
        [DBTags("DemandManagement")]
        EventCode_88 = 88,
        [DBTags("DemandManagement")]
        EventCode_89 = 89,
        [DBTags("Standard", "DemandManagement")]
        EventCode_90 = 90,
        [DBTags("Standard", "DemandManagement")]
        EventCode_91 = 91,
        [DBTags("Standard", "DemandManagement")]
        EventCode_92 = 92,
        [DBTags("Standard", "DemandManagement")]
        EventCode_93 = 93,
        [DBTags("Standard", "DemandManagement")]
        EventCode_94 = 94,
        [DBTags("Standard", "DemandManagement")]
        EventCode_95 = 95,
        [DBTags("PowerContract", "DemandManagement")]
        EventCode_96 = 96,
        [DBTags("Firmware", "DemandManagement")]
        EventCode_97 = 97,
        [DBTags("Synchronization", "DemandManagement")]
        EventCode_98 = 98,
        [DBTags("Standard", "DemandManagement")]
        EventCode_99 = 99,
        [DBTags("Standard", "DemandManagement")]
        EventCode_100 = 100,
        [DBTags("Standard", "DemandManagement")]
        EventCode_101 = 101,
        [DBTags("Standard", "DemandManagement")]
        EventCode_102 = 102,
        [DBTags("DemandManagement")]
        EventCode_103 = 103,
        [DBTags("Standard", "DemandManagement")]
        EventCode_104 = 104,
        [DBTags("DemandManagement")]
        EventCode_105 = 105,
        [DBTags("DemandManagement")]
        EventCode_106 = 106,
        [DBTags("DemandManagement")]
        EventCode_107 = 107,
        [DBTags("Standard", "DemandManagement")]
        EventCode_108 = 108,
        [DBTags("Standard", "DemandManagement")]
        EventCode_109 = 109,
        [DBTags("Standard", "DemandManagement")]
        EventCode_110 = 110,
        [DBTags("Standard", "DemandManagement")]
        EventCode_111 = 111,
        [DBTags("DemandManagement")]
        EventCode_112 = 112,
        [DBTags("DemandManagement")]
        EventCode_113 = 113,
        [DBTags("DemandManagement")]
        EventCode_114 = 114,
        [DBTags("DemandManagement")]
        EventCode_115 = 115,
        [DBTags("DemandManagement")]
        EventCode_116 = 116,
        [DBTags("DemandManagement")]
        EventCode_117 = 117,
        [DBTags("Configuration", "DemandManagement")]
        EventCode_118 = 118,
        [DBTags("Firmware", "DemandManagement")]
        EventCode_119 = 119,
        [DBTags("DemandManagement")]
        EventCode_120 = 120,
        [DBTags("DemandManagement")]
        EventCode_121 = 121,
        [DBTags("Configuration", "DemandManagement")]
        EventCode_122 = 122,
        [DBTags("Configuration", "DemandManagement")]
        EventCode_123 = 123,
        [DBTags("Configuration", "DemandManagement")]
        EventCode_124 = 124,
        [DBTags("DemandManagement")]
        EventCode_125 = 125,
        [DBTags("Configuration", "DemandManagement")]
        EventCode_126 = 126,
        [DBTags("Configuration", "DemandManagement")]
        EventCode_127 = 127,
        [DBTags("Configuration")]
        EventCode_129 = 129,
        [DBTags("Configuration")]
        EventCode_130 = 130,
        [DBTags("Configuration")]
        EventCode_131 = 131,
        [DBTags("Configuration")]
        EventCode_132 = 132,
        [DBTags("Configuration")]
        EventCode_133 = 133,
        [DBTags("Configuration")]
        EventCode_134 = 134,
        [DBTags("Standard", "PowerContract", "Firmware", "Synchronization", "Configuration", "DisconnectControl", "PowerFailures", "QualityOfService", "Fraud", "DemandManagement", "Common")]
        EventCode_255 = 255,
    }
}