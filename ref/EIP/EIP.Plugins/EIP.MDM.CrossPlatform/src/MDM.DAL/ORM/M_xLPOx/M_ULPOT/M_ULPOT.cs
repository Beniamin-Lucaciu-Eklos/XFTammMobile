using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOT
{
    [ExcludeFromCodeCoverage]
    public class M_ULPOTKEY : TrnModelKey
    {
        public const string Code = "M_ULPOTKEY";

        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        public override bool IsValid()
        {
            return IsKeyValid(ID);
        }

        public override void MapKeys(string[] keys)
        {
            ID = ToLongKey(keys[0]);
        }

        protected override string GetCode()
        {
            return Code;
        }

        protected override string[] GetKeys()
        {
            return new string[]
           {
                KeyToString(ID)
           };
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_ULPOT : M_ULPOTKEY
    {
        /// <summary>
        /// Destination type
        /// </summary>
        public MdmDeviceDataDestinationType TDEST { get; set; }

        /// <summary>
        /// Start date (yyyyMMddHHmm): the record can be sent starting from this date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTS { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Serial
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// Telereading ID
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Reference date (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTO { get; set; }

        /// <summary>
        /// Type
        /// </summary>
        public MdmHourlyLoadProfilePhysicalQuantity TYPO { get; set; }

        /// <summary>
        /// Sample metrological hour 01. Gas (Italy): from 06:00 to 07:00, Electricity and Water: 00:00 to 01:00
        /// </summary>
        public double? H01 { get; set; }

        /// <summary>
        /// Sample metrological hour 02. Gas (Italy): from 07:00 to 08:00, Electricity and Water: 01:00 to 02:00
        /// </summary>
        public double? H02 { get; set; }

        /// <summary>
        /// Sample metrological hour 03. Gas (Italy): from 08:00 to 09:00, Electricity and Water: 02:00 to 03:00
        /// </summary>
        public double? H03 { get; set; }

        /// <summary>
        /// Sample metrological hour 04. Gas (Italy): from 09:00 to 10:00, Electricity and Water: 03:00 to 04:00
        /// </summary>
        public double? H04 { get; set; }

        /// <summary>
        /// Sample metrological hour 05. Gas (Italy): from 10:00 to 11:00, Electricity and Water: 04:00 to 05:00
        /// </summary>
        public double? H05 { get; set; }

        /// <summary>
        /// Sample metrological hour 06. Gas (Italy): from 11:00 to 12:00, Electricity and Water: 05:00 to 06:00
        /// </summary>
        public double? H06 { get; set; }

        /// <summary>
        /// Sample metrological hour 07. Gas (Italy): from 12:00 to 13:00, Electricity and Water: 06:00 to 07:00
        /// </summary>
        public double? H07 { get; set; }

        /// <summary>
        /// Sample metrological hour 08. Gas (Italy): from 13:00 to 14:00, Electricity and Water: 07:00 to 08:00
        /// </summary>
        public double? H08 { get; set; }

        /// <summary>
        /// Sample metrological hour 09. Gas (Italy): from 14:00 to 15:00, Electricity and Water: 08:00 to 09:00
        /// </summary>
        public double? H09 { get; set; }

        /// <summary>
        /// Sample metrological hour 10. Gas (Italy): from 15:00 to 16:00, Electricity and Water: 09:00 to 10:00
        /// </summary>
        public double? H10 { get; set; }

        /// <summary>
        /// Sample metrological hour 11. Gas (Italy): from 16:00 to 17:00, Electricity and Water: 10:00 to 11:00
        /// </summary>
        public double? H11 { get; set; }

        /// <summary>
        /// Sample metrological hour 12. Gas (Italy): from 17:00 to 18:00, Electricity and Water: 11:00 to 12:00
        /// </summary>
        public double? H12 { get; set; }

        /// <summary>
        /// Sample metrological hour 13. Gas (Italy): from 18:00 to 19:00, Electricity and Water: 12:00 to 13:00
        /// </summary>
        public double? H13 { get; set; }

        /// <summary>
        /// Sample metrological hour 14. Gas (Italy): from 19:00 to 20:00, Electricity and Water: 13:00 to 14:00
        /// </summary>
        public double? H14 { get; set; }

        /// <summary>
        /// Sample metrological hour 15. Gas (Italy): from 20:00 to 21:00, Electricity and Water: 14:00 to 15:00
        /// </summary>
        public double? H15 { get; set; }

        /// <summary>
        /// Sample metrological hour 16. Gas (Italy): from 21:00 to 22:00, Electricity and Water: 15:00 to 16:00
        /// </summary>
        public double? H16 { get; set; }

        /// <summary>
        /// Sample metrological hour 17. Gas (Italy): from 22:00 to 23:00, Electricity and Water: 16:00 to 17:00
        /// </summary>
        public double? H17 { get; set; }

        /// <summary>
        /// Sample metrological hour 18. Gas (Italy): from 23:00 to 00:00, Electricity and Water: 17:00 to 18:00
        /// </summary>
        public double? H18 { get; set; }

        /// <summary>
        /// Sample metrological hour 19. Gas (Italy): from 00:00 to 01:00, Electricity and Water: 18:00 to 19:00
        /// </summary>
        public double? H19 { get; set; }

        /// <summary>
        /// Sample metrological hour 20. Gas (Italy): from 01:00 to 02:00, Electricity and Water: 19:00 to 20:00
        /// </summary>
        public double? H20 { get; set; }

        /// <summary>
        /// Sample metrological hour 21. Gas (Italy): from 02:00 to 03:00, Electricity and Water: 20:00 to 21:00
        /// </summary>
        public double? H21 { get; set; }

        /// <summary>
        /// Sample metrological hour 22. Gas (Italy): from 03:00 to 04:00, Electricity and Water: 21:00 to 22:00
        /// </summary>
        public double? H22 { get; set; }

        /// <summary>
        /// Sample metrological hour 23. Gas (Italy): from 04:00 to 05:00, Electricity and Water: 22:00 to 23:00
        /// </summary>
        public double? H23 { get; set; }

        /// <summary>
        /// Sample metrological hour 24. Gas (Italy): from 05:00 to 06:00, Electricity and Water: 23:00 to 00:00
        /// </summary>
        public double? H24 { get; set; }

        /// <summary>
        /// Sample 25th hour
        /// </summary>
        public double? H25 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 01
        /// </summary>
        public MdmLoadProfileValidityRawData? C01 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 02
        /// </summary>
        public MdmLoadProfileValidityRawData? C02 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 03
        /// </summary>
        public MdmLoadProfileValidityRawData? C03 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 04
        /// </summary>
        public MdmLoadProfileValidityRawData? C04 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 05
        /// </summary>
        public MdmLoadProfileValidityRawData? C05 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 06
        /// </summary>
        public MdmLoadProfileValidityRawData? C06 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 07
        /// </summary>
        public MdmLoadProfileValidityRawData? C07 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 08
        /// </summary>
        public MdmLoadProfileValidityRawData? C08 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 09
        /// </summary>
        public MdmLoadProfileValidityRawData? C09 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 10
        /// </summary>
        public MdmLoadProfileValidityRawData? C10 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 11
        /// </summary>
        public MdmLoadProfileValidityRawData? C11 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 12
        /// </summary>
        public MdmLoadProfileValidityRawData? C12 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 13
        /// </summary>
        public MdmLoadProfileValidityRawData? C13 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 14
        /// </summary>
        public MdmLoadProfileValidityRawData? C14 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 15
        /// </summary>
        public MdmLoadProfileValidityRawData? C15 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 16
        /// </summary>
        public MdmLoadProfileValidityRawData? C16 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 17
        /// </summary>
        public MdmLoadProfileValidityRawData? C17 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 18
        /// </summary>
        public MdmLoadProfileValidityRawData? C18 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 19
        /// </summary>
        public MdmLoadProfileValidityRawData? C19 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 20
        /// </summary>
        public MdmLoadProfileValidityRawData? C20 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 21
        /// </summary>
        public MdmLoadProfileValidityRawData? C21 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 22
        /// </summary>
        public MdmLoadProfileValidityRawData? C22 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 23
        /// </summary>
        public MdmLoadProfileValidityRawData? C23 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 24
        /// </summary>
        public MdmLoadProfileValidityRawData? C24 { get; set; }

        /// <summary>
        /// Check of sample metrological hour 25
        /// </summary>
        public MdmLoadProfileValidityRawData? C25 { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTR { get; set; }

        /// <summary>
        /// Source
        /// </summary>
        public MdmExternalDataSource RSRC { get; set; }

        /// <summary>
        /// Processing tag (calculated as a date in yyMMddHHmmssfff format)
        /// </summary>
        public long? PTAG { get; set; }

        /// <summary>
        /// Creation date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }
    }
}
