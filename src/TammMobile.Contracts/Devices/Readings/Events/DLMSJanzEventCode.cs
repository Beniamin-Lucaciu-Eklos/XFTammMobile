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
        EventCode1 = 1,
        [DBTags("Standard", "DisconnectControl", "PowerFailures", "Fraud", "DemandManagement", "Common")]
        EventCode2 = 2,
        [DBTags("Standard", "DisconnectControl", "PowerFailures", "DemandManagement", "Common")]
        EventCode3 = 3,
        [DBTags("Standard", "DisconnectControl", "PowerFailures", "DemandManagement", "Common")]
        EventCode4 = 4,
        [DBTags("Standard", "DisconnectControl", "PowerFailures", "Fraud", "Common")]
        EventCode5 = 5,
        [DBTags("Standard", "DisconnectControl", "PowerFailures", "Fraud", "Common")]
        EventCode6 = 6,
        [DBTags("Standard", "DisconnectControl", "PowerFailures")]
        EventCode7 = 7,
        [DBTags("Standard", "DisconnectControl", "PowerFailures")]
        EventCode8 = 8,
        [DBTags("Standard", "DisconnectControl", "PowerFailures")]
        EventCode9 = 9,
        [DBTags("Standard", "PowerFailures")]
        EventCode10 = 10,
        [DBTags("Standard", "PowerFailures", "DisconnectControl")]
        EventCode11 = 11,
        [DBTags("Standard", "PowerFailures", "DisconnectControl")]
        EventCode12 = 12,
        [DBTags("Standard", "DisconnectControl", "QualityOfService", "DemandManagement")]
        EventCode13 = 13,
        [DBTags("Standard", "DisconnectControl", "QualityOfService", "DemandManagement")]
        EventCode14 = 14,
        [DBTags("Standard", "DisconnectControl", "QualityOfService", "DemandManagement")]
        EventCode15 = 15,
        [DBTags("Standard", "DisconnectControl", "QualityOfService", "DemandManagement")]
        EventCode16 = 16,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode17 = 17,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode18 = 18,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode19 = 19,
        [DBTags("Standard", "QualityOfService")]
        EventCode20 = 20,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode21 = 21,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode22 = 22,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode23 = 23,
        [DBTags("Standard", "QualityOfService", "DemandManagement")]
        EventCode24 = 24,
        [DBTags("Standard", "DemandManagement")]
        EventCode25 = 25,
        [DBTags("Standard", "DemandManagement")]
        EventCode26 = 26,
        [DBTags("Standard", "DemandManagement")]
        EventCode27 = 27,
        [DBTags("Standard", "DemandManagement")]
        EventCode28 = 28,
        [DBTags("Standard", "DemandManagement")]
        EventCode29 = 29,
        [DBTags("Standard", "DemandManagement")]
        EventCode30 = 30,
        [DBTags("Standard", "DemandManagement")]
        EventCode31 = 31,
        [DBTags("Standard", "DemandManagement")]
        EventCode32 = 32,
        [DBTags("Standard", "DemandManagement")]
        EventCode33 = 33,
        [DBTags("Standard", "DemandManagement")]
        EventCode34 = 34,
        [DBTags("DemandManagement")]
        EventCode35 = 35,
        [DBTags("Standard", "DemandManagement")]
        EventCode36 = 36,
        [DBTags("DemandManagement")]
        EventCode37 = 37,
        [DBTags("Standard", "DemandManagement")]
        EventCode38 = 38,
        [DBTags("Standard", "DemandManagement")]
        EventCode39 = 39,
        [DBTags("Standard", "DemandManagement")]
        EventCode40 = 40,
        [DBTags("Standard", "DemandManagement")]
        EventCode41 = 41,
        [DBTags("DemandManagement")]
        EventCode42 = 42,
        [DBTags("DemandManagement")]
        EventCode43 = 43,
        [DBTags("Standard", "DemandManagement")]
        EventCode44 = 44,
        [DBTags("Standard", "DemandManagement")]
        EventCode45 = 45,
        [DBTags("DemandManagement")]
        EventCode46 = 46,
        [DBTags("Standard", "DemandManagement")]
        EventCode47 = 47,
        [DBTags("Standard", "DemandManagement")]
        EventCode48 = 48,
        [DBTags("Standard", "DemandManagement")]
        EventCode49 = 49,
        [DBTags("Standard", "DemandManagement")]
        EventCode50 = 50,
        [DBTags("Standard", "DemandManagement")]
        EventCode51 = 51,
        [DBTags("Standard", "DemandManagement")]
        EventCode52 = 52,
        [DBTags("Standard", "DemandManagement")]
        EventCode53 = 53,
        [DBTags("Standard", "DemandManagement")]
        EventCode54 = 54,
        [DBTags("Standard", "DemandManagement")]
        EventCode55 = 55,
        [DBTags("Standard", "DemandManagement")]
        EventCode56 = 56,
        [DBTags("Standard", "DemandManagement")]
        EventCode57 = 57,
        [DBTags("Standard", "DemandManagement")]
        EventCode58 = 58,
        [DBTags("DemandManagement")]
        EventCode59 = 59,
        [DBTags("DemandManagement")]
        EventCode60 = 60,
        [DBTags("DemandManagement")]
        EventCode61 = 61,
        [DBTags("DemandManagement")]
        EventCode62 = 62,
        [DBTags("DemandManagement")]
        EventCode63 = 63,
        [DBTags("DemandManagement")]
        EventCode64 = 64,
        [DBTags("DemandManagement")]
        EventCode65 = 65,
        [DBTags("DemandManagement")]
        EventCode66 = 66,
        [DBTags("DemandManagement")]
        EventCode67 = 67,
        [DBTags("DemandManagement")]
        EventCode68 = 68,
        [DBTags("DemandManagement")]
        EventCode69 = 69,
        [DBTags("DemandManagement")]
        EventCode70 = 70,
        [DBTags("DemandManagement")]
        EventCode71 = 71,
        [DBTags("DemandManagement")]
        EventCode72 = 72,
        [DBTags("DemandManagement")]
        EventCode73 = 73,
        [DBTags("DemandManagement")]
        EventCode74 = 74,
        [DBTags("DemandManagement")]
        EventCode75 = 75,
        [DBTags("DemandManagement")]
        EventCode76 = 76,
        [DBTags("DemandManagement")]
        EventCode77 = 77,
        [DBTags("DemandManagement")]
        EventCode78 = 78,
        [DBTags("DemandManagement")]
        EventCode79 = 79,
        [DBTags("DemandManagement")]
        EventCode80 = 80,
        [DBTags("DemandManagement")]
        EventCode81 = 81,
        [DBTags("DemandManagement")]
        EventCode82 = 82,
        [DBTags("DemandManagement")]
        EventCode83 = 83,
        [DBTags("DemandManagement")]
        EventCode84 = 84,
        [DBTags("DemandManagement")]
        EventCode85 = 85,
        [DBTags("DemandManagement")]
        EventCode86 = 86,
        [DBTags("DemandManagement")]
        EventCode87 = 87,
        [DBTags("DemandManagement")]
        EventCode88 = 88,
        [DBTags("DemandManagement")]
        EventCode89 = 89,
        [DBTags("Standard", "DemandManagement")]
        EventCode90 = 90,
        [DBTags("Standard", "DemandManagement")]
        EventCode91 = 91,
        [DBTags("Standard", "DemandManagement")]
        EventCode92 = 92,
        [DBTags("Standard", "DemandManagement")]
        EventCode93 = 93,
        [DBTags("Standard", "DemandManagement")]
        EventCode94 = 94,
        [DBTags("Standard", "DemandManagement")]
        EventCode95 = 95,
        [DBTags("PowerContract", "DemandManagement")]
        EventCode96 = 96,
        [DBTags("Firmware", "DemandManagement")]
        EventCode97 = 97,
        [DBTags("Synchronization", "DemandManagement")]
        EventCode98 = 98,
        [DBTags("Standard", "DemandManagement")]
        EventCode99 = 99,
        [DBTags("Standard", "DemandManagement")]
        EventCode100 = 100,
        [DBTags("Standard", "DemandManagement")]
        EventCode101 = 101,
        [DBTags("Standard", "DemandManagement")]
        EventCode102 = 102,
        [DBTags("DemandManagement")]
        EventCode103 = 103,
        [DBTags("Standard", "DemandManagement")]
        EventCode104 = 104,
        [DBTags("DemandManagement")]
        EventCode105 = 105,
        [DBTags("DemandManagement")]
        EventCode106 = 106,
        [DBTags("DemandManagement")]
        EventCode107 = 107,
        [DBTags("Standard", "DemandManagement")]
        EventCode108 = 108,
        [DBTags("Standard", "DemandManagement")]
        EventCode109 = 109,
        [DBTags("Standard", "DemandManagement")]
        EventCode110 = 110,
        [DBTags("Standard", "DemandManagement")]
        EventCode111 = 111,
        [DBTags("DemandManagement")]
        EventCode112 = 112,
        [DBTags("DemandManagement")]
        EventCode113 = 113,
        [DBTags("DemandManagement")]
        EventCode114 = 114,
        [DBTags("DemandManagement")]
        EventCode115 = 115,
        [DBTags("DemandManagement")]
        EventCode116 = 116,
        [DBTags("DemandManagement")]
        EventCode117 = 117,
        [DBTags("Configuration", "DemandManagement")]
        EventCode118 = 118,
        [DBTags("Firmware", "DemandManagement")]
        EventCode119 = 119,
        [DBTags("DemandManagement")]
        EventCode120 = 120,
        [DBTags("DemandManagement")]
        EventCode121 = 121,
        [DBTags("Configuration", "DemandManagement")]
        EventCode122 = 122,
        [DBTags("Configuration", "DemandManagement")]
        EventCode123 = 123,
        [DBTags("Configuration", "DemandManagement")]
        EventCode124 = 124,
        [DBTags("DemandManagement")]
        EventCode125 = 125,
        [DBTags("Configuration", "DemandManagement")]
        EventCode126 = 126,
        [DBTags("Configuration", "DemandManagement")]
        EventCode127 = 127,
        [DBTags("Configuration")]
        EventCode129 = 129,
        [DBTags("Configuration")]
        EventCode130 = 130,
        [DBTags("Configuration")]
        EventCode131 = 131,
        [DBTags("Configuration")]
        EventCode132 = 132,
        [DBTags("Configuration")]
        EventCode133 = 133,
        [DBTags("Configuration")]
        EventCode134 = 134,
        [DBTags("Standard", "PowerContract", "Firmware", "Synchronization", "Configuration", "DisconnectControl", "PowerFailures", "QualityOfService", "Fraud", "DemandManagement", "Common")]
        EventCode255 = 255,
    }
}