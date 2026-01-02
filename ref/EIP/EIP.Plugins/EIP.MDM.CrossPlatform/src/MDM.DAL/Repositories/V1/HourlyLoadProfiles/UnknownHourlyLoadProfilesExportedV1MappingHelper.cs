using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOTH;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HourlyLoadProfiles
{
    public static class UnknownHourlyLoadProfilesExportedV1MappingHelper
    {
        public static InternalUnknownHourlyLoadProfileExportedV1 MapInternalUnknownHourlyLoadProfilesExportedV1(M_ULPOT mulpot, ITrnContext context)
        {
            InternalUnknownHourlyLoadProfileExportedV1 result = new InternalUnknownHourlyLoadProfileExportedV1()
            {
                Id = mulpot.ID,
                DestinationType = mulpot.TDEST,
                StartSendingDate = mulpot.DTS,
                Service = mulpot.KS,
                InternalCompanyId = mulpot.IDN,
                DeviceSerialNumber = mulpot.CODMSE,
                RemoteReadingId = mulpot.IDTLT,
                SupplyPointCode = mulpot.CODUTE,
                Timestamp = mulpot.DTO,
                ReceivingDate = mulpot.DTR,
                Source = mulpot.RSRC,
                CreationDate = mulpot.UCD,
                PhysicalQuantity = mulpot.TYPO,
                Values = new double?[25]
                {
                    mulpot.H01, mulpot.H02, mulpot.H03, mulpot.H04, mulpot.H05, mulpot.H06,
                    mulpot.H07, mulpot.H08, mulpot.H09, mulpot.H10, mulpot.H11, mulpot.H12,
                    mulpot.H13, mulpot.H14, mulpot.H15, mulpot.H16, mulpot.H17, mulpot.H18,
                    mulpot.H19, mulpot.H20, mulpot.H21, mulpot.H22, mulpot.H23, mulpot.H24,
                    mulpot.H25
                },
                Checks = new MdmLoadProfileValidityRawData?[25]
                {                    
                    mulpot.C01, mulpot.C02, mulpot.C03, mulpot.C04, mulpot.C05, mulpot.C06,
                    mulpot.C07, mulpot.C08, mulpot.C09, mulpot.C10, mulpot.C11, mulpot.C12,
                    mulpot.C13, mulpot.C14, mulpot.C15, mulpot.C16, mulpot.C17, mulpot.C18,
                    mulpot.C19, mulpot.C20, mulpot.C21, mulpot.C22, mulpot.C23, mulpot.C24,
                    mulpot.C25
                },   
            };

            return result;
        }

        public static M_ULPOTH MapUnknownHourlyLoadProfilesExportedV1(M_ULPOT mulpot, DateTime processingExportedDate, ITrnContext context)
        {
            M_ULPOTH result = new M_ULPOTH()
            {
                DTP = processingExportedDate,
                TDEST = mulpot.TDEST,
                DTS = mulpot.DTS,
                KS = mulpot.KS,
                IDN = mulpot.IDN,
                CODMSE = mulpot.CODMSE,
                IDTLT = mulpot.IDTLT,
                CODUTE = mulpot.CODUTE,
                DTO = mulpot.DTO,
                TYPO = mulpot.TYPO,
                H01 = mulpot.H01,
                H02 = mulpot.H02,
                H03 = mulpot.H03,
                H04 = mulpot.H04,
                H05 = mulpot.H05,
                H06 = mulpot.H06,
                H07 = mulpot.H07,
                H08 = mulpot.H08,
                H09 = mulpot.H09,
                H10 = mulpot.H10,
                H11 = mulpot.H11,
                H12 = mulpot.H12,
                H13 = mulpot.H13,
                H14 = mulpot.H14,
                H15 = mulpot.H15,
                H16 = mulpot.H16,
                H17 = mulpot.H17,
                H18 = mulpot.H18,
                H19 = mulpot.H19,
                H20 = mulpot.H20,
                H21 = mulpot.H21,
                H22 = mulpot.H22,
                H23 = mulpot.H23,
                H24 = mulpot.H24,
                H25 = mulpot.H25,
                C01 = mulpot.C01,
                C02 = mulpot.C02,
                C03 = mulpot.C03,
                C04 = mulpot.C04,
                C05 = mulpot.C05,
                C06 = mulpot.C06,
                C07 = mulpot.C07,
                C08 = mulpot.C08,
                C09 = mulpot.C09,
                C10 = mulpot.C10,
                C11 = mulpot.C11,
                C12 = mulpot.C12,
                C13 = mulpot.C13,
                C14 = mulpot.C14,
                C15 = mulpot.C15,
                C16 = mulpot.C16,
                C17 = mulpot.C17,
                C18 = mulpot.C18,
                C19 = mulpot.C19,
                C20 = mulpot.C20,
                C21 = mulpot.C21,
                C22 = mulpot.C22,
                C23 = mulpot.C23,
                C24 = mulpot.C24,
                C25 = mulpot.C25,
                DTR = mulpot.DTR,
                RSRC = mulpot.RSRC,
            };

            return result;
        }
    }
}
