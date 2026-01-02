using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles
{
    public static class QuarterHourLoadProfileRawDataV1MappingHelper
    {
        private const int LoadProfileMaxLength = 100;

        public static InternalQuarterHourLoadProfileRawDataV1 MapInternalQuarterHourLoadProfileRawDataV1(M_ELPQ melpq, ITrnContext context)
        {
            double?[] values = new double?[LoadProfileMaxLength];

            MdmLoadProfileValidityRawData?[] checks = new MdmLoadProfileValidityRawData?[LoadProfileMaxLength];

            values[0] = melpq.H0015;
            values[1] = melpq.H0030;
            values[2] = melpq.H0045;
            values[3] = melpq.H0100;
            values[4] = melpq.H0115;
            values[5] = melpq.H0130;
            values[6] = melpq.H0145;
            values[7] = melpq.H0200;
            values[8] = melpq.H0215;
            values[9] = melpq.H0230;
            values[10] = melpq.H0245;
            values[11] = melpq.H0300;
            values[12] = melpq.H0315;
            values[13] = melpq.H0330;
            values[14] = melpq.H0345;
            values[15] = melpq.H0400;
            values[16] = melpq.H0415;
            values[17] = melpq.H0430;
            values[18] = melpq.H0445;
            values[19] = melpq.H0500;
            values[20] = melpq.H0515;
            values[21] = melpq.H0530;
            values[22] = melpq.H0545;
            values[23] = melpq.H0600;
            values[24] = melpq.H0615;
            values[25] = melpq.H0630;
            values[26] = melpq.H0645;
            values[27] = melpq.H0700;
            values[28] = melpq.H0715;
            values[29] = melpq.H0730;
            values[30] = melpq.H0745;
            values[31] = melpq.H0800;
            values[32] = melpq.H0815;
            values[33] = melpq.H0830;
            values[34] = melpq.H0845;
            values[35] = melpq.H0900;
            values[36] = melpq.H0915;
            values[37] = melpq.H0930;
            values[38] = melpq.H0945;
            values[39] = melpq.H1000;
            values[40] = melpq.H1015;
            values[41] = melpq.H1030;
            values[42] = melpq.H1045;
            values[43] = melpq.H1100;
            values[44] = melpq.H1115;
            values[45] = melpq.H1130;
            values[46] = melpq.H1145;
            values[47] = melpq.H1200;
            values[48] = melpq.H1215;
            values[49] = melpq.H1230;
            values[50] = melpq.H1245;
            values[51] = melpq.H1300;
            values[52] = melpq.H1315;
            values[53] = melpq.H1330;
            values[54] = melpq.H1345;
            values[55] = melpq.H1400;
            values[56] = melpq.H1415;
            values[57] = melpq.H1430;
            values[58] = melpq.H1445;
            values[59] = melpq.H1500;
            values[60] = melpq.H1515;
            values[61] = melpq.H1530;
            values[62] = melpq.H1545;
            values[63] = melpq.H1600;
            values[64] = melpq.H1615;
            values[65] = melpq.H1630;
            values[66] = melpq.H1645;
            values[67] = melpq.H1700;
            values[68] = melpq.H1715;
            values[69] = melpq.H1730;
            values[70] = melpq.H1745;
            values[71] = melpq.H1800;
            values[72] = melpq.H1815;
            values[73] = melpq.H1830;
            values[74] = melpq.H1845;
            values[75] = melpq.H1900;
            values[76] = melpq.H1915;
            values[77] = melpq.H1930;
            values[78] = melpq.H1945;
            values[79] = melpq.H2000;
            values[80] = melpq.H2015;
            values[81] = melpq.H2030;
            values[82] = melpq.H2045;
            values[83] = melpq.H2100;
            values[84] = melpq.H2115;
            values[85] = melpq.H2130;
            values[86] = melpq.H2145;
            values[87] = melpq.H2200;
            values[88] = melpq.H2215;
            values[89] = melpq.H2230;
            values[90] = melpq.H2245;
            values[91] = melpq.H2300;
            values[92] = melpq.H2315;
            values[93] = melpq.H2330;
            values[94] = melpq.H2345;
            values[95] = melpq.H2400;
            values[96] = melpq.H2415;
            values[97] = melpq.H2430;
            values[98] = melpq.H2445;
            values[99] = melpq.H2500;

            checks[0] = melpq.C0015;
            checks[1] = melpq.C0030;
            checks[2] = melpq.C0045;
            checks[3] = melpq.C0100;
            checks[4] = melpq.C0115;
            checks[5] = melpq.C0130;
            checks[6] = melpq.C0145;
            checks[7] = melpq.C0200;
            checks[8] = melpq.C0215;
            checks[9] = melpq.C0230;
            checks[10] = melpq.C0245;
            checks[11] = melpq.C0300;
            checks[12] = melpq.C0315;
            checks[13] = melpq.C0330;
            checks[14] = melpq.C0345;
            checks[15] = melpq.C0400;
            checks[16] = melpq.C0415;
            checks[17] = melpq.C0430;
            checks[18] = melpq.C0445;
            checks[19] = melpq.C0500;
            checks[20] = melpq.C0515;
            checks[21] = melpq.C0530;
            checks[22] = melpq.C0545;
            checks[23] = melpq.C0600;
            checks[24] = melpq.C0615;
            checks[25] = melpq.C0630;
            checks[26] = melpq.C0645;
            checks[27] = melpq.C0700;
            checks[28] = melpq.C0715;
            checks[29] = melpq.C0730;
            checks[30] = melpq.C0745;
            checks[31] = melpq.C0800;
            checks[32] = melpq.C0815;
            checks[33] = melpq.C0830;
            checks[34] = melpq.C0845;
            checks[35] = melpq.C0900;
            checks[36] = melpq.C0915;
            checks[37] = melpq.C0930;
            checks[38] = melpq.C0945;
            checks[39] = melpq.C1000;
            checks[40] = melpq.C1015;
            checks[41] = melpq.C1030;
            checks[42] = melpq.C1045;
            checks[43] = melpq.C1100;
            checks[44] = melpq.C1115;
            checks[45] = melpq.C1130;
            checks[46] = melpq.C1145;
            checks[47] = melpq.C1200;
            checks[48] = melpq.C1215;
            checks[49] = melpq.C1230;
            checks[50] = melpq.C1245;
            checks[51] = melpq.C1300;
            checks[52] = melpq.C1315;
            checks[53] = melpq.C1330;
            checks[54] = melpq.C1345;
            checks[55] = melpq.C1400;
            checks[56] = melpq.C1415;
            checks[57] = melpq.C1430;
            checks[58] = melpq.C1445;
            checks[59] = melpq.C1500;
            checks[60] = melpq.C1515;
            checks[61] = melpq.C1530;
            checks[62] = melpq.C1545;
            checks[63] = melpq.C1600;
            checks[64] = melpq.C1615;
            checks[65] = melpq.C1630;
            checks[66] = melpq.C1645;
            checks[67] = melpq.C1700;
            checks[68] = melpq.C1715;
            checks[69] = melpq.C1730;
            checks[70] = melpq.C1745;
            checks[71] = melpq.C1800;
            checks[72] = melpq.C1815;
            checks[73] = melpq.C1830;
            checks[74] = melpq.C1845;
            checks[75] = melpq.C1900;
            checks[76] = melpq.C1915;
            checks[77] = melpq.C1930;
            checks[78] = melpq.C1945;
            checks[79] = melpq.C2000;
            checks[80] = melpq.C2015;
            checks[81] = melpq.C2030;
            checks[82] = melpq.C2045;
            checks[83] = melpq.C2100;
            checks[84] = melpq.C2115;
            checks[85] = melpq.C2130;
            checks[86] = melpq.C2145;
            checks[87] = melpq.C2200;
            checks[88] = melpq.C2215;
            checks[89] = melpq.C2230;
            checks[90] = melpq.C2245;
            checks[91] = melpq.C2300;
            checks[92] = melpq.C2315;
            checks[93] = melpq.C2330;
            checks[94] = melpq.C2345;
            checks[95] = melpq.C2400;
            checks[96] = melpq.C2415;
            checks[97] = melpq.C2430;
            checks[98] = melpq.C2445;
            checks[99] = melpq.C2500;

            return new InternalQuarterHourLoadProfileRawDataV1()
            {
                DeviceSerialNumber = melpq.CODMSE,
                RemoteReadingId = melpq.IDTLT,
                Source = melpq.RSRC.Wrap(context),
                PhysicalQuantity = melpq.TYPQ.Wrap(context),
                Timestamp = melpq.DTQ,
                Values = values,
                Checks = checks,
            };
        }

        public static M_ELPQ MapInternalQuarterHourLoadProfileRawDataV1(InternalQuarterHourLoadProfileRawDataV1 loadProfile, ITrnContext context)
        {
            var timeZoneInfo = TrnDateTimeHelper.GetTimeZoneInfo(loadProfile.TimeZone);
            
            double?[] values = new double?[LoadProfileMaxLength];

            MdmLoadProfileValidityRawData?[] checks = new MdmLoadProfileValidityRawData?[LoadProfileMaxLength];

            Array.Copy(loadProfile.Values, 0, values, 0, loadProfile.Values.Length > LoadProfileMaxLength ? LoadProfileMaxLength : loadProfile.Values.Length);
            Array.Copy(loadProfile.Checks, 0, checks, 0, loadProfile.Checks.Length > LoadProfileMaxLength ? LoadProfileMaxLength : loadProfile.Checks.Length);
            DateTime receivingDate = loadProfile.ReceivingDate;

            if (receivingDate.Equals(DateTime.MinValue))
            {
                receivingDate = DateTime.Now;
            }
            M_ELPQ elpq = new M_ELPQ()
            {
                CODMSE = loadProfile.DeviceSerialNumber,
                IDTLT = loadProfile.RemoteReadingId,
                DTQ = loadProfile.Timestamp.Value,
                TYPQ = loadProfile.PhysicalQuantity.Value,
                DTE = receivingDate,
                RSRC = loadProfile.Source.Value,
                TMZ = TrnDateTimeHelper.GetTrnTimeZone(timeZoneInfo),
                H0015 = values[0],
                H0030 = values[1],
                H0045 = values[2],
                H0100 = values[3],
                H0115 = values[4],
                H0130 = values[5],
                H0145 = values[6],
                H0200 = values[7],
                H0215 = values[8],
                H0230 = values[9],
                H0245 = values[10],
                H0300 = values[11],
                H0315 = values[12],
                H0330 = values[13],
                H0345 = values[14],
                H0400 = values[15],
                H0415 = values[16],
                H0430 = values[17],
                H0445 = values[18],
                H0500 = values[19],
                H0515 = values[20],
                H0530 = values[21],
                H0545 = values[22],
                H0600 = values[23],
                H0615 = values[24],
                H0630 = values[25],
                H0645 = values[26],
                H0700 = values[27],
                H0715 = values[28],
                H0730 = values[29],
                H0745 = values[30],
                H0800 = values[31],
                H0815 = values[32],
                H0830 = values[33],
                H0845 = values[34],
                H0900 = values[35],
                H0915 = values[36],
                H0930 = values[37],
                H0945 = values[38],
                H1000 = values[39],
                H1015 = values[40],
                H1030 = values[41],
                H1045 = values[42],
                H1100 = values[43],
                H1115 = values[44],
                H1130 = values[45],
                H1145 = values[46],
                H1200 = values[47],
                H1215 = values[48],
                H1230 = values[49],
                H1245 = values[50],
                H1300 = values[51],
                H1315 = values[52],
                H1330 = values[53],
                H1345 = values[54],
                H1400 = values[55],
                H1415 = values[56],
                H1430 = values[57],
                H1445 = values[58],
                H1500 = values[59],
                H1515 = values[60],
                H1530 = values[61],
                H1545 = values[62],
                H1600 = values[63],
                H1615 = values[64],
                H1630 = values[65],
                H1645 = values[66],
                H1700 = values[67],
                H1715 = values[68],
                H1730 = values[69],
                H1745 = values[70],
                H1800 = values[71],
                H1815 = values[72],
                H1830 = values[73],
                H1845 = values[74],
                H1900 = values[75],
                H1915 = values[76],
                H1930 = values[77],
                H1945 = values[78],
                H2000 = values[79],
                H2015 = values[80],
                H2030 = values[81],
                H2045 = values[82],
                H2100 = values[83],
                H2115 = values[84],
                H2130 = values[85],
                H2145 = values[86],
                H2200 = values[87],
                H2215 = values[88],
                H2230 = values[89],
                H2245 = values[90],
                H2300 = values[91],
                H2315 = values[92],
                H2330 = values[93],
                H2345 = values[94],
                H2400 = values[95],
                H2415 = values[96],
                H2430 = values[97],
                H2445 = values[98],
                H2500 = values[99],
                C0015 = checks[0],
                C0030 = checks[1],
                C0045 = checks[2],
                C0100 = checks[3],
                C0115 = checks[4],
                C0130 = checks[5],
                C0145 = checks[6],
                C0200 = checks[7],
                C0215 = checks[8],
                C0230 = checks[9],
                C0245 = checks[10],
                C0300 = checks[11],
                C0315 = checks[12],
                C0330 = checks[13],
                C0345 = checks[14],
                C0400 = checks[15],
                C0415 = checks[16],
                C0430 = checks[17],
                C0445 = checks[18],
                C0500 = checks[19],
                C0515 = checks[20],
                C0530 = checks[21],
                C0545 = checks[22],
                C0600 = checks[23],
                C0615 = checks[24],
                C0630 = checks[25],
                C0645 = checks[26],
                C0700 = checks[27],
                C0715 = checks[28],
                C0730 = checks[29],
                C0745 = checks[30],
                C0800 = checks[31],
                C0815 = checks[32],
                C0830 = checks[33],
                C0845 = checks[34],
                C0900 = checks[35],
                C0915 = checks[36],
                C0930 = checks[37],
                C0945 = checks[38],
                C1000 = checks[39],
                C1015 = checks[40],
                C1030 = checks[41],
                C1045 = checks[42],
                C1100 = checks[43],
                C1115 = checks[44],
                C1130 = checks[45],
                C1145 = checks[46],
                C1200 = checks[47],
                C1215 = checks[48],
                C1230 = checks[49],
                C1245 = checks[50],
                C1300 = checks[51],
                C1315 = checks[52],
                C1330 = checks[53],
                C1345 = checks[54],
                C1400 = checks[55],
                C1415 = checks[56],
                C1430 = checks[57],
                C1445 = checks[58],
                C1500 = checks[59],
                C1515 = checks[60],
                C1530 = checks[61],
                C1545 = checks[62],
                C1600 = checks[63],
                C1615 = checks[64],
                C1630 = checks[65],
                C1645 = checks[66],
                C1700 = checks[67],
                C1715 = checks[68],
                C1730 = checks[69],
                C1745 = checks[70],
                C1800 = checks[71],
                C1815 = checks[72],
                C1830 = checks[73],
                C1845 = checks[74],
                C1900 = checks[75],
                C1915 = checks[76],
                C1930 = checks[77],
                C1945 = checks[78],
                C2000 = checks[79],
                C2015 = checks[80],
                C2030 = checks[81],
                C2045 = checks[82],
                C2100 = checks[83],
                C2115 = checks[84],
                C2130 = checks[85],
                C2145 = checks[86],
                C2200 = checks[87],
                C2215 = checks[88],
                C2230 = checks[89],
                C2245 = checks[90],
                C2300 = checks[91],
                C2315 = checks[92],
                C2330 = checks[93],
                C2345 = checks[94],
                C2400 = checks[95],
                C2415 = checks[96],
                C2430 = checks[97],
                C2445 = checks[98],
                C2500 = checks[99],
            };

            elpq.SetDefaultValues();

            return elpq;
        }

        public static M_ILPQP MapInternalQuarterHourLoadProfileRawDataV1(M_ELPQRaw rawLoadProfile, ITrnContext context)
        {
            var timeZoneInfo = TrnDateTimeHelper.GetTimeZoneInfo(rawLoadProfile.TMZ);

            MdmLoadProfileValidityRawData?[] checks = new MdmLoadProfileValidityRawData?[] {
                rawLoadProfile.C0015,rawLoadProfile.C0030,rawLoadProfile.C0045,rawLoadProfile.C0100,rawLoadProfile.C0115,rawLoadProfile.C0130,rawLoadProfile.C0145,rawLoadProfile.C0200,rawLoadProfile.C0215,rawLoadProfile.C0230,rawLoadProfile.C0245,rawLoadProfile.C0300,rawLoadProfile.C0315,rawLoadProfile.C0330,rawLoadProfile.C0345,rawLoadProfile.C0400,rawLoadProfile.C0415,rawLoadProfile.C0430,rawLoadProfile.C0445,rawLoadProfile.C0500,rawLoadProfile.C0515,rawLoadProfile.C0530,rawLoadProfile.C0545,rawLoadProfile.C0600,rawLoadProfile.C0615,rawLoadProfile.C0630,rawLoadProfile.C0645,rawLoadProfile.C0700,rawLoadProfile.C0715,rawLoadProfile.C0730,rawLoadProfile.C0745,rawLoadProfile.C0800,rawLoadProfile.C0815,
                rawLoadProfile.C0830,rawLoadProfile.C0845,rawLoadProfile.C0900,rawLoadProfile.C0915,rawLoadProfile.C0930,rawLoadProfile.C0945,rawLoadProfile.C1000,rawLoadProfile.C1015,rawLoadProfile.C1030,rawLoadProfile.C1045,rawLoadProfile.C1100,rawLoadProfile.C1115,rawLoadProfile.C1130,rawLoadProfile.C1145,rawLoadProfile.C1200,rawLoadProfile.C1215,rawLoadProfile.C1230,rawLoadProfile.C1245,rawLoadProfile.C1300,rawLoadProfile.C1315,rawLoadProfile.C1330,rawLoadProfile.C1345,rawLoadProfile.C1400,
                rawLoadProfile.C1415,rawLoadProfile.C1430,rawLoadProfile.C1445,rawLoadProfile.C1500,rawLoadProfile.C1515,rawLoadProfile.C1530,rawLoadProfile.C1545,rawLoadProfile.C1600,rawLoadProfile.C1615,rawLoadProfile.C1630,rawLoadProfile.C1645,rawLoadProfile.C1700,rawLoadProfile.C1715,rawLoadProfile.C1730,rawLoadProfile.C1745,rawLoadProfile.C1800,rawLoadProfile.C1815,rawLoadProfile.C1830,rawLoadProfile.C1845,rawLoadProfile.C1900,rawLoadProfile.C1915,rawLoadProfile.C1930,rawLoadProfile.C1945,rawLoadProfile.C2000,rawLoadProfile.C2015,rawLoadProfile.C2030,rawLoadProfile.C2045,rawLoadProfile.C2100,rawLoadProfile.C2115,rawLoadProfile.C2130,rawLoadProfile.C2145,rawLoadProfile.C2200,rawLoadProfile.C2215,
                rawLoadProfile.C2230,rawLoadProfile.C2245,rawLoadProfile.C2300,rawLoadProfile.C2315,rawLoadProfile.C2330,rawLoadProfile.C2345,rawLoadProfile.C2400,rawLoadProfile.C2415,rawLoadProfile.C2430,rawLoadProfile.C2445,rawLoadProfile.C2500
            };

            double?[] values = new double?[] {
                rawLoadProfile.H0015,rawLoadProfile.H0030,rawLoadProfile.H0045,rawLoadProfile.H0100,rawLoadProfile.H0115,rawLoadProfile.H0130,rawLoadProfile.H0145,rawLoadProfile.H0200,rawLoadProfile.H0215,rawLoadProfile.H0230,rawLoadProfile.H0245,rawLoadProfile.H0300,rawLoadProfile.H0315,rawLoadProfile.H0330,rawLoadProfile.H0345,rawLoadProfile.H0400,rawLoadProfile.H0415,rawLoadProfile.H0430,rawLoadProfile.H0445,rawLoadProfile.H0500,rawLoadProfile.H0515,rawLoadProfile.H0530,rawLoadProfile.H0545,rawLoadProfile.H0600,rawLoadProfile.H0615,rawLoadProfile.H0630,rawLoadProfile.H0645,rawLoadProfile.H0700,rawLoadProfile.H0715,rawLoadProfile.H0730,rawLoadProfile.H0745,rawLoadProfile.H0800,rawLoadProfile.H0815,
                rawLoadProfile.H0830,rawLoadProfile.H0845,rawLoadProfile.H0900,rawLoadProfile.H0915,rawLoadProfile.H0930,rawLoadProfile.H0945,rawLoadProfile.H1000,rawLoadProfile.H1015,rawLoadProfile.H1030,rawLoadProfile.H1045,rawLoadProfile.H1100,rawLoadProfile.H1115,rawLoadProfile.H1130,rawLoadProfile.H1145,rawLoadProfile.H1200,rawLoadProfile.H1215,rawLoadProfile.H1230,rawLoadProfile.H1245,rawLoadProfile.H1300,rawLoadProfile.H1315,rawLoadProfile.H1330,rawLoadProfile.H1345,rawLoadProfile.H1400,
                rawLoadProfile.H1415,rawLoadProfile.H1430,rawLoadProfile.H1445,rawLoadProfile.H1500,rawLoadProfile.H1515,rawLoadProfile.H1530,rawLoadProfile.H1545,rawLoadProfile.H1600,rawLoadProfile.H1615,rawLoadProfile.H1630,rawLoadProfile.H1645,rawLoadProfile.H1700,rawLoadProfile.H1715,rawLoadProfile.H1730,rawLoadProfile.H1745,rawLoadProfile.H1800,rawLoadProfile.H1815,rawLoadProfile.H1830,rawLoadProfile.H1845,rawLoadProfile.H1900,rawLoadProfile.H1915,rawLoadProfile.H1930,rawLoadProfile.H1945,rawLoadProfile.H2000,rawLoadProfile.H2015,rawLoadProfile.H2030,rawLoadProfile.H2045,rawLoadProfile.H2100,rawLoadProfile.H2115,rawLoadProfile.H2130,rawLoadProfile.H2145,rawLoadProfile.H2200,rawLoadProfile.H2215,
                rawLoadProfile.H2230,rawLoadProfile.H2245,rawLoadProfile.H2300,rawLoadProfile.H2315,rawLoadProfile.H2330,rawLoadProfile.H2345,rawLoadProfile.H2400,rawLoadProfile.H2415,rawLoadProfile.H2430,rawLoadProfile.H2445,rawLoadProfile.H2500
            };

            M_ILPQP elpq = new M_ILPQP()
            {
                IDN = rawLoadProfile.IDN,
                DTPV = null,
                FST = MdmLoadProfileStatus.New,
                KSE = rawLoadProfile.KSE,
                FSTPV = null,
                UCD = DateTime.Now,

                DTQ = rawLoadProfile.DTQ,
                TYPQ = rawLoadProfile.TYPQ,
                DTE = rawLoadProfile.DTE,
                RSRC = rawLoadProfile.RSRC,
                NCO = GetNumberOfSamplesOk(checks),
                NCG = GetNumberOfOutage(checks),
                NCK = GetNumberOfSamplesKo(checks),
                NCE = GetNumberOfSamplesNullOrEmpty(rawLoadProfile.DTQ, checks, timeZoneInfo),
                AVOL = GetAggregatedVolume(rawLoadProfile.DTQ, timeZoneInfo, values, checks),
                H0015 = rawLoadProfile.H0015,
                H0030 = rawLoadProfile.H0030,
                H0045 = rawLoadProfile.H0045,
                H0100 = rawLoadProfile.H0100,
                H0115 = rawLoadProfile.H0115,
                H0130 = rawLoadProfile.H0130,
                H0145 = rawLoadProfile.H0145,
                H0200 = rawLoadProfile.H0200,
                H0215 = rawLoadProfile.H0215,
                H0230 = rawLoadProfile.H0230,
                H0245 = rawLoadProfile.H0245,
                H0300 = rawLoadProfile.H0300,
                H0315 = rawLoadProfile.H0315,
                H0330 = rawLoadProfile.H0330,
                H0345 = rawLoadProfile.H0345,
                H0400 = rawLoadProfile.H0400,
                H0415 = rawLoadProfile.H0415,
                H0430 = rawLoadProfile.H0430,
                H0445 = rawLoadProfile.H0445,
                H0500 = rawLoadProfile.H0500,
                H0515 = rawLoadProfile.H0515,
                H0530 = rawLoadProfile.H0530,
                H0545 = rawLoadProfile.H0545,
                H0600 = rawLoadProfile.H0600,
                H0615 = rawLoadProfile.H0615,
                H0630 = rawLoadProfile.H0630,
                H0645 = rawLoadProfile.H0645,
                H0700 = rawLoadProfile.H0700,
                H0715 = rawLoadProfile.H0715,
                H0730 = rawLoadProfile.H0730,
                H0745 = rawLoadProfile.H0745,
                H0800 = rawLoadProfile.H0800,
                H0815 = rawLoadProfile.H0815,
                H0830 = rawLoadProfile.H0830,
                H0845 = rawLoadProfile.H0845,
                H0900 = rawLoadProfile.H0900,
                H0915 = rawLoadProfile.H0915,
                H0930 = rawLoadProfile.H0930,
                H0945 = rawLoadProfile.H0945,
                H1000 = rawLoadProfile.H1000,
                H1015 = rawLoadProfile.H1015,
                H1030 = rawLoadProfile.H1030,
                H1045 = rawLoadProfile.H1045,
                H1100 = rawLoadProfile.H1100,
                H1115 = rawLoadProfile.H1115,
                H1130 = rawLoadProfile.H1130,
                H1145 = rawLoadProfile.H1145,
                H1200 = rawLoadProfile.H1200,
                H1215 = rawLoadProfile.H1215,
                H1230 = rawLoadProfile.H1230,
                H1245 = rawLoadProfile.H1245,
                H1300 = rawLoadProfile.H1300,
                H1315 = rawLoadProfile.H1315,
                H1330 = rawLoadProfile.H1330,
                H1345 = rawLoadProfile.H1345,
                H1400 = rawLoadProfile.H1400,
                H1415 = rawLoadProfile.H1415,
                H1430 = rawLoadProfile.H1430,
                H1445 = rawLoadProfile.H1445,
                H1500 = rawLoadProfile.H1500,
                H1515 = rawLoadProfile.H1515,
                H1530 = rawLoadProfile.H1530,
                H1545 = rawLoadProfile.H1545,
                H1600 = rawLoadProfile.H1600,
                H1615 = rawLoadProfile.H1615,
                H1630 = rawLoadProfile.H1630,
                H1645 = rawLoadProfile.H1645,
                H1700 = rawLoadProfile.H1700,
                H1715 = rawLoadProfile.H1715,
                H1730 = rawLoadProfile.H1730,
                H1745 = rawLoadProfile.H1745,
                H1800 = rawLoadProfile.H1800,
                H1815 = rawLoadProfile.H1815,
                H1830 = rawLoadProfile.H1830,
                H1845 = rawLoadProfile.H1845,
                H1900 = rawLoadProfile.H1900,
                H1915 = rawLoadProfile.H1915,
                H1930 = rawLoadProfile.H1930,
                H1945 = rawLoadProfile.H1945,
                H2000 = rawLoadProfile.H2000,
                H2015 = rawLoadProfile.H2015,
                H2030 = rawLoadProfile.H2030,
                H2045 = rawLoadProfile.H2045,
                H2100 = rawLoadProfile.H2100,
                H2115 = rawLoadProfile.H2115,
                H2130 = rawLoadProfile.H2130,
                H2145 = rawLoadProfile.H2145,
                H2200 = rawLoadProfile.H2200,
                H2215 = rawLoadProfile.H2215,
                H2230 = rawLoadProfile.H2230,
                H2245 = rawLoadProfile.H2245,
                H2300 = rawLoadProfile.H2300,
                H2315 = rawLoadProfile.H2315,
                H2330 = rawLoadProfile.H2330,
                H2345 = rawLoadProfile.H2345,
                H2400 = rawLoadProfile.H2400,
                H2415 = rawLoadProfile.H2415,
                H2430 = rawLoadProfile.H2430,
                H2445 = rawLoadProfile.H2445,
                H2500 = rawLoadProfile.H2500,
                C0015 = rawLoadProfile.C0015,
                C0030 = rawLoadProfile.C0030,
                C0045 = rawLoadProfile.C0045,
                C0100 = rawLoadProfile.C0100,
                C0115 = rawLoadProfile.C0115,
                C0130 = rawLoadProfile.C0130,
                C0145 = rawLoadProfile.C0145,
                C0200 = rawLoadProfile.C0200,
                C0215 = rawLoadProfile.C0215,
                C0230 = rawLoadProfile.C0230,
                C0245 = rawLoadProfile.C0245,
                C0300 = rawLoadProfile.C0300,
                C0315 = rawLoadProfile.C0315,
                C0330 = rawLoadProfile.C0330,
                C0345 = rawLoadProfile.C0345,
                C0400 = rawLoadProfile.C0400,
                C0415 = rawLoadProfile.C0415,
                C0430 = rawLoadProfile.C0430,
                C0445 = rawLoadProfile.C0445,
                C0500 = rawLoadProfile.C0500,
                C0515 = rawLoadProfile.C0515,
                C0530 = rawLoadProfile.C0530,
                C0545 = rawLoadProfile.C0545,
                C0600 = rawLoadProfile.C0600,
                C0615 = rawLoadProfile.C0615,
                C0630 = rawLoadProfile.C0630,
                C0645 = rawLoadProfile.C0645,
                C0700 = rawLoadProfile.C0700,
                C0715 = rawLoadProfile.C0715,
                C0730 = rawLoadProfile.C0730,
                C0745 = rawLoadProfile.C0745,
                C0800 = rawLoadProfile.C0800,
                C0815 = rawLoadProfile.C0815,
                C0830 = rawLoadProfile.C0830,
                C0845 = rawLoadProfile.C0845,
                C0900 = rawLoadProfile.C0900,
                C0915 = rawLoadProfile.C0915,
                C0930 = rawLoadProfile.C0930,
                C0945 = rawLoadProfile.C0945,
                C1000 = rawLoadProfile.C1000,
                C1015 = rawLoadProfile.C1015,
                C1030 = rawLoadProfile.C1030,
                C1045 = rawLoadProfile.C1045,
                C1100 = rawLoadProfile.C1100,
                C1115 = rawLoadProfile.C1115,
                C1130 = rawLoadProfile.C1130,
                C1145 = rawLoadProfile.C1145,
                C1200 = rawLoadProfile.C1200,
                C1215 = rawLoadProfile.C1215,
                C1230 = rawLoadProfile.C1230,
                C1245 = rawLoadProfile.C1245,
                C1300 = rawLoadProfile.C1300,
                C1315 = rawLoadProfile.C1315,
                C1330 = rawLoadProfile.C1330,
                C1345 = rawLoadProfile.C1345,
                C1400 = rawLoadProfile.C1400,
                C1415 = rawLoadProfile.C1415,
                C1430 = rawLoadProfile.C1430,
                C1445 = rawLoadProfile.C1445,
                C1500 = rawLoadProfile.C1500,
                C1515 = rawLoadProfile.C1515,
                C1530 = rawLoadProfile.C1530,
                C1545 = rawLoadProfile.C1545,
                C1600 = rawLoadProfile.C1600,
                C1615 = rawLoadProfile.C1615,
                C1630 = rawLoadProfile.C1630,
                C1645 = rawLoadProfile.C1645,
                C1700 = rawLoadProfile.C1700,
                C1715 = rawLoadProfile.C1715,
                C1730 = rawLoadProfile.C1730,
                C1745 = rawLoadProfile.C1745,
                C1800 = rawLoadProfile.C1800,
                C1815 = rawLoadProfile.C1815,
                C1830 = rawLoadProfile.C1830,
                C1845 = rawLoadProfile.C1845,
                C1900 = rawLoadProfile.C1900,
                C1915 = rawLoadProfile.C1915,
                C1930 = rawLoadProfile.C1930,
                C1945 = rawLoadProfile.C1945,
                C2000 = rawLoadProfile.C2000,
                C2015 = rawLoadProfile.C2015,
                C2030 = rawLoadProfile.C2030,
                C2045 = rawLoadProfile.C2045,
                C2100 = rawLoadProfile.C2100,
                C2115 = rawLoadProfile.C2115,
                C2130 = rawLoadProfile.C2130,
                C2145 = rawLoadProfile.C2145,
                C2200 = rawLoadProfile.C2200,
                C2215 = rawLoadProfile.C2215,
                C2230 = rawLoadProfile.C2230,
                C2245 = rawLoadProfile.C2245,
                C2300 = rawLoadProfile.C2300,
                C2315 = rawLoadProfile.C2315,
                C2330 = rawLoadProfile.C2330,
                C2345 = rawLoadProfile.C2345,
                C2400 = rawLoadProfile.C2400,
                C2415 = rawLoadProfile.C2415,
                C2430 = rawLoadProfile.C2430,
                C2445 = rawLoadProfile.C2445,
                C2500 = rawLoadProfile.C2500,
            };

            return elpq;
        }
        public static M_ELPQRBase MapInternalRejectedQuarterHourLoadProfileRawDataV1(M_ELPQRaw rawLoadProfile, ITrnContext context)
        {
            M_ELPQRBase rlpq = new M_ELPQRBase()
            {
                CODMSE = rawLoadProfile.CODMSE,
                IDTLT = rawLoadProfile.IDTLT,
                UCD = DateTime.Now,
                DTQ = rawLoadProfile.DTQ,
                TYPQ = rawLoadProfile.TYPQ,
                DTE = rawLoadProfile.DTE,
                RSRC = rawLoadProfile.RSRC,
                TMZ = rawLoadProfile.TMZ,
                H0015 = rawLoadProfile.H0015,
                H0030 = rawLoadProfile.H0030,
                H0045 = rawLoadProfile.H0045,
                H0100 = rawLoadProfile.H0100,
                H0115 = rawLoadProfile.H0115,
                H0130 = rawLoadProfile.H0130,
                H0145 = rawLoadProfile.H0145,
                H0200 = rawLoadProfile.H0200,
                H0215 = rawLoadProfile.H0215,
                H0230 = rawLoadProfile.H0230,
                H0245 = rawLoadProfile.H0245,
                H0300 = rawLoadProfile.H0300,
                H0315 = rawLoadProfile.H0315,
                H0330 = rawLoadProfile.H0330,
                H0345 = rawLoadProfile.H0345,
                H0400 = rawLoadProfile.H0400,
                H0415 = rawLoadProfile.H0415,
                H0430 = rawLoadProfile.H0430,
                H0445 = rawLoadProfile.H0445,
                H0500 = rawLoadProfile.H0500,
                H0515 = rawLoadProfile.H0515,
                H0530 = rawLoadProfile.H0530,
                H0545 = rawLoadProfile.H0545,
                H0600 = rawLoadProfile.H0600,
                H0615 = rawLoadProfile.H0615,
                H0630 = rawLoadProfile.H0630,
                H0645 = rawLoadProfile.H0645,
                H0700 = rawLoadProfile.H0700,
                H0715 = rawLoadProfile.H0715,
                H0730 = rawLoadProfile.H0730,
                H0745 = rawLoadProfile.H0745,
                H0800 = rawLoadProfile.H0800,
                H0815 = rawLoadProfile.H0815,
                H0830 = rawLoadProfile.H0830,
                H0845 = rawLoadProfile.H0845,
                H0900 = rawLoadProfile.H0900,
                H0915 = rawLoadProfile.H0915,
                H0930 = rawLoadProfile.H0930,
                H0945 = rawLoadProfile.H0945,
                H1000 = rawLoadProfile.H1000,
                H1015 = rawLoadProfile.H1015,
                H1030 = rawLoadProfile.H1030,
                H1045 = rawLoadProfile.H1045,
                H1100 = rawLoadProfile.H1100,
                H1115 = rawLoadProfile.H1115,
                H1130 = rawLoadProfile.H1130,
                H1145 = rawLoadProfile.H1145,
                H1200 = rawLoadProfile.H1200,
                H1215 = rawLoadProfile.H1215,
                H1230 = rawLoadProfile.H1230,
                H1245 = rawLoadProfile.H1245,
                H1300 = rawLoadProfile.H1300,
                H1315 = rawLoadProfile.H1315,
                H1330 = rawLoadProfile.H1330,
                H1345 = rawLoadProfile.H1345,
                H1400 = rawLoadProfile.H1400,
                H1415 = rawLoadProfile.H1415,
                H1430 = rawLoadProfile.H1430,
                H1445 = rawLoadProfile.H1445,
                H1500 = rawLoadProfile.H1500,
                H1515 = rawLoadProfile.H1515,
                H1530 = rawLoadProfile.H1530,
                H1545 = rawLoadProfile.H1545,
                H1600 = rawLoadProfile.H1600,
                H1615 = rawLoadProfile.H1615,
                H1630 = rawLoadProfile.H1630,
                H1645 = rawLoadProfile.H1645,
                H1700 = rawLoadProfile.H1700,
                H1715 = rawLoadProfile.H1715,
                H1730 = rawLoadProfile.H1730,
                H1745 = rawLoadProfile.H1745,
                H1800 = rawLoadProfile.H1800,
                H1815 = rawLoadProfile.H1815,
                H1830 = rawLoadProfile.H1830,
                H1845 = rawLoadProfile.H1845,
                H1900 = rawLoadProfile.H1900,
                H1915 = rawLoadProfile.H1915,
                H1930 = rawLoadProfile.H1930,
                H1945 = rawLoadProfile.H1945,
                H2000 = rawLoadProfile.H2000,
                H2015 = rawLoadProfile.H2015,
                H2030 = rawLoadProfile.H2030,
                H2045 = rawLoadProfile.H2045,
                H2100 = rawLoadProfile.H2100,
                H2115 = rawLoadProfile.H2115,
                H2130 = rawLoadProfile.H2130,
                H2145 = rawLoadProfile.H2145,
                H2200 = rawLoadProfile.H2200,
                H2215 = rawLoadProfile.H2215,
                H2230 = rawLoadProfile.H2230,
                H2245 = rawLoadProfile.H2245,
                H2300 = rawLoadProfile.H2300,
                H2315 = rawLoadProfile.H2315,
                H2330 = rawLoadProfile.H2330,
                H2345 = rawLoadProfile.H2345,
                H2400 = rawLoadProfile.H2400,
                H2415 = rawLoadProfile.H2415,
                H2430 = rawLoadProfile.H2430,
                H2445 = rawLoadProfile.H2445,
                H2500 = rawLoadProfile.H2500,
                C0015 = rawLoadProfile.C0015,
                C0030 = rawLoadProfile.C0030,
                C0045 = rawLoadProfile.C0045,
                C0100 = rawLoadProfile.C0100,
                C0115 = rawLoadProfile.C0115,
                C0130 = rawLoadProfile.C0130,
                C0145 = rawLoadProfile.C0145,
                C0200 = rawLoadProfile.C0200,
                C0215 = rawLoadProfile.C0215,
                C0230 = rawLoadProfile.C0230,
                C0245 = rawLoadProfile.C0245,
                C0300 = rawLoadProfile.C0300,
                C0315 = rawLoadProfile.C0315,
                C0330 = rawLoadProfile.C0330,
                C0345 = rawLoadProfile.C0345,
                C0400 = rawLoadProfile.C0400,
                C0415 = rawLoadProfile.C0415,
                C0430 = rawLoadProfile.C0430,
                C0445 = rawLoadProfile.C0445,
                C0500 = rawLoadProfile.C0500,
                C0515 = rawLoadProfile.C0515,
                C0530 = rawLoadProfile.C0530,
                C0545 = rawLoadProfile.C0545,
                C0600 = rawLoadProfile.C0600,
                C0615 = rawLoadProfile.C0615,
                C0630 = rawLoadProfile.C0630,
                C0645 = rawLoadProfile.C0645,
                C0700 = rawLoadProfile.C0700,
                C0715 = rawLoadProfile.C0715,
                C0730 = rawLoadProfile.C0730,
                C0745 = rawLoadProfile.C0745,
                C0800 = rawLoadProfile.C0800,
                C0815 = rawLoadProfile.C0815,
                C0830 = rawLoadProfile.C0830,
                C0845 = rawLoadProfile.C0845,
                C0900 = rawLoadProfile.C0900,
                C0915 = rawLoadProfile.C0915,
                C0930 = rawLoadProfile.C0930,
                C0945 = rawLoadProfile.C0945,
                C1000 = rawLoadProfile.C1000,
                C1015 = rawLoadProfile.C1015,
                C1030 = rawLoadProfile.C1030,
                C1045 = rawLoadProfile.C1045,
                C1100 = rawLoadProfile.C1100,
                C1115 = rawLoadProfile.C1115,
                C1130 = rawLoadProfile.C1130,
                C1145 = rawLoadProfile.C1145,
                C1200 = rawLoadProfile.C1200,
                C1215 = rawLoadProfile.C1215,
                C1230 = rawLoadProfile.C1230,
                C1245 = rawLoadProfile.C1245,
                C1300 = rawLoadProfile.C1300,
                C1315 = rawLoadProfile.C1315,
                C1330 = rawLoadProfile.C1330,
                C1345 = rawLoadProfile.C1345,
                C1400 = rawLoadProfile.C1400,
                C1415 = rawLoadProfile.C1415,
                C1430 = rawLoadProfile.C1430,
                C1445 = rawLoadProfile.C1445,
                C1500 = rawLoadProfile.C1500,
                C1515 = rawLoadProfile.C1515,
                C1530 = rawLoadProfile.C1530,
                C1545 = rawLoadProfile.C1545,
                C1600 = rawLoadProfile.C1600,
                C1615 = rawLoadProfile.C1615,
                C1630 = rawLoadProfile.C1630,
                C1645 = rawLoadProfile.C1645,
                C1700 = rawLoadProfile.C1700,
                C1715 = rawLoadProfile.C1715,
                C1730 = rawLoadProfile.C1730,
                C1745 = rawLoadProfile.C1745,
                C1800 = rawLoadProfile.C1800,
                C1815 = rawLoadProfile.C1815,
                C1830 = rawLoadProfile.C1830,
                C1845 = rawLoadProfile.C1845,
                C1900 = rawLoadProfile.C1900,
                C1915 = rawLoadProfile.C1915,
                C1930 = rawLoadProfile.C1930,
                C1945 = rawLoadProfile.C1945,
                C2000 = rawLoadProfile.C2000,
                C2015 = rawLoadProfile.C2015,
                C2030 = rawLoadProfile.C2030,
                C2045 = rawLoadProfile.C2045,
                C2100 = rawLoadProfile.C2100,
                C2115 = rawLoadProfile.C2115,
                C2130 = rawLoadProfile.C2130,
                C2145 = rawLoadProfile.C2145,
                C2200 = rawLoadProfile.C2200,
                C2215 = rawLoadProfile.C2215,
                C2230 = rawLoadProfile.C2230,
                C2245 = rawLoadProfile.C2245,
                C2300 = rawLoadProfile.C2300,
                C2315 = rawLoadProfile.C2315,
                C2330 = rawLoadProfile.C2330,
                C2345 = rawLoadProfile.C2345,
                C2400 = rawLoadProfile.C2400,
                C2415 = rawLoadProfile.C2415,
                C2430 = rawLoadProfile.C2430,
                C2445 = rawLoadProfile.C2445,
                C2500 = rawLoadProfile.C2500,
            };

            return rlpq;
        }
        public static int GetNumberOfSamplesOk(MdmLoadProfileValidityRawData?[] checks)
        {
            int numberOfSamplesOk = 0;

            if (checks != null && checks.Length > 0)
            {
                numberOfSamplesOk = checks.ToList().Where(c => c.HasValue && (c.Value == MdmLoadProfileValidityRawData.Ok)).Count();
            }

            return numberOfSamplesOk;
        }
        public static int GetNumberOfOutage(MdmLoadProfileValidityRawData?[] checks)
        {
            int numberOfOutage = 0;

            if (checks != null && checks.Length > 0)
            {
                numberOfOutage = checks.ToList().Where(c => c.HasValue && (c.Value == MdmLoadProfileValidityRawData.OutageOfLessThan1Minute || c.Value == MdmLoadProfileValidityRawData.OutageLongerThan1Minute)).Count();
            }

            return numberOfOutage;
        }
        public static int GetNumberOfSamplesNullOrEmpty(DateTime samplesTimestamp, MdmLoadProfileValidityRawData?[] checks, TimeZoneInfo timeZoneInfo)
        {
            bool isDaylightSavingsTransitionEndDay = samplesTimestamp.IsDaylightSavingsTransitionEndDay(timeZoneInfo);
            bool isDaylightSavingsTransitionStartDay = samplesTimestamp.IsDaylightSavingsTransitionStartDay(timeZoneInfo);

            int numberOfSamplesNullOrEmpty = 0;

            if (checks != null && checks.Length > 0)
            {
                // on daylight savings transition end day I have the 25th hour, i.e. 100 samples instead of 96
                int numberOfSamplesToCheck = isDaylightSavingsTransitionEndDay ? 100 : 96;

                // if I receive an array of lower length (es. 90), I'm sure at least I will have e.g. 6 null samples
                if (checks.Length < numberOfSamplesToCheck)
                {
                    numberOfSamplesNullOrEmpty = numberOfSamplesToCheck - checks.Length;
                    numberOfSamplesToCheck = checks.Length;
                }

                for (int i = 0; i < numberOfSamplesToCheck; i++)
                {
                    if (checks[i] == null || checks[i].HasValue == false || checks[i].Value == MdmLoadProfileValidityRawData.Null)
                        numberOfSamplesNullOrEmpty++;
                }

                if (isDaylightSavingsTransitionStartDay && numberOfSamplesNullOrEmpty >= 4)
                {
                    numberOfSamplesNullOrEmpty = numberOfSamplesNullOrEmpty - 4;
                }
            }

            return numberOfSamplesNullOrEmpty;
        }

        public static int GetNumberOfSamplesKo(MdmLoadProfileValidityRawData?[] checks)
        {
            int numberOfSamplesKo = 0;

            if (checks != null && checks.Length > 0)
            {
                numberOfSamplesKo = checks.ToList().Where(c => c.HasValue && (c.Value == MdmLoadProfileValidityRawData.Invalid || c.Value == MdmLoadProfileValidityRawData.OutOfRange)).Count();
            }

            return numberOfSamplesKo;
        }

        public static double GetAggregatedVolume(DateTime samplesTimestamp, TimeZoneInfo timeZoneInfo, double?[] values, MdmLoadProfileValidityRawData?[] checks)
        {
            bool isDaylightSavingsTransitionEndDay = samplesTimestamp.IsDaylightSavingsTransitionEndDay(timeZoneInfo);

            double aggregatedVolume = 0;

            if (values != null && values.Length > 0 && checks != null && checks.Length > 0)
            {
                if (values.Length != checks.Length)
                {
                    // what to do if values length differs from checks length ? I can: 
                    // 1) return 0 
                    // 2) count the first Min(values.length, checks.lenght) items
                    // make faster choice, returning 0
                    return 0;
                }

                // on daylight savings transition end day I have the 25th hour, i.e. 100 samples instead of 96                
                int numberOfSamplesToCheck = isDaylightSavingsTransitionEndDay ? 100 : 96;

                for (int i = 0; i < numberOfSamplesToCheck; i++)
                {
                    if (checks[i] != null && checks[i].HasValue && checks[i].Value != MdmLoadProfileValidityRawData.Null && values[i] != null && values[i].HasValue)
                        aggregatedVolume += values[i].Value;
                }
            }

            return aggregatedVolume;
        }

        private static void SetDefaultValues(this M_ELPQ elpq)
        {
            if (elpq.CODMSE.IsNullOrEmpty())
                elpq.CODMSE = "#";

            if (elpq.IDTLT.IsNullOrEmpty())
                elpq.IDTLT = "#";
        }

        public static InternalQuarterHourLoadProfileRawDataExtendedV1 MapInternalQuarterHourLoadProfileRawDataExtendedV1(M_ILPQEx milpqEx, ITrnContext context)
        {
            double?[] values = new double?[LoadProfileMaxLength];

            MdmLoadProfileValidityRawData?[] checks = new MdmLoadProfileValidityRawData?[LoadProfileMaxLength];

            values[0] = milpqEx.H0015;
            values[1] = milpqEx.H0030;
            values[2] = milpqEx.H0045;
            values[3] = milpqEx.H0100;
            values[4] = milpqEx.H0115;
            values[5] = milpqEx.H0130;
            values[6] = milpqEx.H0145;
            values[7] = milpqEx.H0200;
            values[8] = milpqEx.H0215;
            values[9] = milpqEx.H0230;
            values[10] = milpqEx.H0245;
            values[11] = milpqEx.H0300;
            values[12] = milpqEx.H0315;
            values[13] = milpqEx.H0330;
            values[14] = milpqEx.H0345;
            values[15] = milpqEx.H0400;
            values[16] = milpqEx.H0415;
            values[17] = milpqEx.H0430;
            values[18] = milpqEx.H0445;
            values[19] = milpqEx.H0500;
            values[20] = milpqEx.H0515;
            values[21] = milpqEx.H0530;
            values[22] = milpqEx.H0545;
            values[23] = milpqEx.H0600;
            values[24] = milpqEx.H0615;
            values[25] = milpqEx.H0630;
            values[26] = milpqEx.H0645;
            values[27] = milpqEx.H0700;
            values[28] = milpqEx.H0715;
            values[29] = milpqEx.H0730;
            values[30] = milpqEx.H0745;
            values[31] = milpqEx.H0800;
            values[32] = milpqEx.H0815;
            values[33] = milpqEx.H0830;
            values[34] = milpqEx.H0845;
            values[35] = milpqEx.H0900;
            values[36] = milpqEx.H0915;
            values[37] = milpqEx.H0930;
            values[38] = milpqEx.H0945;
            values[39] = milpqEx.H1000;
            values[40] = milpqEx.H1015;
            values[41] = milpqEx.H1030;
            values[42] = milpqEx.H1045;
            values[43] = milpqEx.H1100;
            values[44] = milpqEx.H1115;
            values[45] = milpqEx.H1130;
            values[46] = milpqEx.H1145;
            values[47] = milpqEx.H1200;
            values[48] = milpqEx.H1215;
            values[49] = milpqEx.H1230;
            values[50] = milpqEx.H1245;
            values[51] = milpqEx.H1300;
            values[52] = milpqEx.H1315;
            values[53] = milpqEx.H1330;
            values[54] = milpqEx.H1345;
            values[55] = milpqEx.H1400;
            values[56] = milpqEx.H1415;
            values[57] = milpqEx.H1430;
            values[58] = milpqEx.H1445;
            values[59] = milpqEx.H1500;
            values[60] = milpqEx.H1515;
            values[61] = milpqEx.H1530;
            values[62] = milpqEx.H1545;
            values[63] = milpqEx.H1600;
            values[64] = milpqEx.H1615;
            values[65] = milpqEx.H1630;
            values[66] = milpqEx.H1645;
            values[67] = milpqEx.H1700;
            values[68] = milpqEx.H1715;
            values[69] = milpqEx.H1730;
            values[70] = milpqEx.H1745;
            values[71] = milpqEx.H1800;
            values[72] = milpqEx.H1815;
            values[73] = milpqEx.H1830;
            values[74] = milpqEx.H1845;
            values[75] = milpqEx.H1900;
            values[76] = milpqEx.H1915;
            values[77] = milpqEx.H1930;
            values[78] = milpqEx.H1945;
            values[79] = milpqEx.H2000;
            values[80] = milpqEx.H2015;
            values[81] = milpqEx.H2030;
            values[82] = milpqEx.H2045;
            values[83] = milpqEx.H2100;
            values[84] = milpqEx.H2115;
            values[85] = milpqEx.H2130;
            values[86] = milpqEx.H2145;
            values[87] = milpqEx.H2200;
            values[88] = milpqEx.H2215;
            values[89] = milpqEx.H2230;
            values[90] = milpqEx.H2245;
            values[91] = milpqEx.H2300;
            values[92] = milpqEx.H2315;
            values[93] = milpqEx.H2330;
            values[94] = milpqEx.H2345;
            values[95] = milpqEx.H2400;
            values[96] = milpqEx.H2415;
            values[97] = milpqEx.H2430;
            values[98] = milpqEx.H2445;
            values[99] = milpqEx.H2500;

            checks[0] = milpqEx.C0015;
            checks[1] = milpqEx.C0030;
            checks[2] = milpqEx.C0045;
            checks[3] = milpqEx.C0100;
            checks[4] = milpqEx.C0115;
            checks[5] = milpqEx.C0130;
            checks[6] = milpqEx.C0145;
            checks[7] = milpqEx.C0200;
            checks[8] = milpqEx.C0215;
            checks[9] = milpqEx.C0230;
            checks[10] = milpqEx.C0245;
            checks[11] = milpqEx.C0300;
            checks[12] = milpqEx.C0315;
            checks[13] = milpqEx.C0330;
            checks[14] = milpqEx.C0345;
            checks[15] = milpqEx.C0400;
            checks[16] = milpqEx.C0415;
            checks[17] = milpqEx.C0430;
            checks[18] = milpqEx.C0445;
            checks[19] = milpqEx.C0500;
            checks[20] = milpqEx.C0515;
            checks[21] = milpqEx.C0530;
            checks[22] = milpqEx.C0545;
            checks[23] = milpqEx.C0600;
            checks[24] = milpqEx.C0615;
            checks[25] = milpqEx.C0630;
            checks[26] = milpqEx.C0645;
            checks[27] = milpqEx.C0700;
            checks[28] = milpqEx.C0715;
            checks[29] = milpqEx.C0730;
            checks[30] = milpqEx.C0745;
            checks[31] = milpqEx.C0800;
            checks[32] = milpqEx.C0815;
            checks[33] = milpqEx.C0830;
            checks[34] = milpqEx.C0845;
            checks[35] = milpqEx.C0900;
            checks[36] = milpqEx.C0915;
            checks[37] = milpqEx.C0930;
            checks[38] = milpqEx.C0945;
            checks[39] = milpqEx.C1000;
            checks[40] = milpqEx.C1015;
            checks[41] = milpqEx.C1030;
            checks[42] = milpqEx.C1045;
            checks[43] = milpqEx.C1100;
            checks[44] = milpqEx.C1115;
            checks[45] = milpqEx.C1130;
            checks[46] = milpqEx.C1145;
            checks[47] = milpqEx.C1200;
            checks[48] = milpqEx.C1215;
            checks[49] = milpqEx.C1230;
            checks[50] = milpqEx.C1245;
            checks[51] = milpqEx.C1300;
            checks[52] = milpqEx.C1315;
            checks[53] = milpqEx.C1330;
            checks[54] = milpqEx.C1345;
            checks[55] = milpqEx.C1400;
            checks[56] = milpqEx.C1415;
            checks[57] = milpqEx.C1430;
            checks[58] = milpqEx.C1445;
            checks[59] = milpqEx.C1500;
            checks[60] = milpqEx.C1515;
            checks[61] = milpqEx.C1530;
            checks[62] = milpqEx.C1545;
            checks[63] = milpqEx.C1600;
            checks[64] = milpqEx.C1615;
            checks[65] = milpqEx.C1630;
            checks[66] = milpqEx.C1645;
            checks[67] = milpqEx.C1700;
            checks[68] = milpqEx.C1715;
            checks[69] = milpqEx.C1730;
            checks[70] = milpqEx.C1745;
            checks[71] = milpqEx.C1800;
            checks[72] = milpqEx.C1815;
            checks[73] = milpqEx.C1830;
            checks[74] = milpqEx.C1845;
            checks[75] = milpqEx.C1900;
            checks[76] = milpqEx.C1915;
            checks[77] = milpqEx.C1930;
            checks[78] = milpqEx.C1945;
            checks[79] = milpqEx.C2000;
            checks[80] = milpqEx.C2015;
            checks[81] = milpqEx.C2030;
            checks[82] = milpqEx.C2045;
            checks[83] = milpqEx.C2100;
            checks[84] = milpqEx.C2115;
            checks[85] = milpqEx.C2130;
            checks[86] = milpqEx.C2145;
            checks[87] = milpqEx.C2200;
            checks[88] = milpqEx.C2215;
            checks[89] = milpqEx.C2230;
            checks[90] = milpqEx.C2245;
            checks[91] = milpqEx.C2300;
            checks[92] = milpqEx.C2315;
            checks[93] = milpqEx.C2330;
            checks[94] = milpqEx.C2345;
            checks[95] = milpqEx.C2400;
            checks[96] = milpqEx.C2415;
            checks[97] = milpqEx.C2430;
            checks[98] = milpqEx.C2445;
            checks[99] = milpqEx.C2500;

            return new InternalQuarterHourLoadProfileRawDataExtendedV1()
            {
                CompanyId = new SINFOKEY() { IDN = milpqEx.IDN }.GetId(context.Encryptor),
                Source = milpqEx.RSRC.Wrap(context),
                PhysicalQuantity = milpqEx.TYPQ.Wrap(context),
                Timestamp = milpqEx.DTQ,
                Values = values,
                Checks = checks,
                DeviceInternalKey = milpqEx.KSE,
                Code = milpqEx.CODUTE,
                PrimaryElementRatioTransformer = milpqEx.KAPI,
                SecondaryElementRatioTransformer = milpqEx.KASI,
            };
        }
    }
}