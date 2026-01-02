using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HourlyLoadProfiles
{
    public static class TammMobileHourlyLoadProfileRawDataV1MappingHelper
    {
        private const int _loadProfileMaxLength = 25;

        public static M_ULPOT MapToM_ULPOT(InternalTammMobileHourlyLoadProfileRawDataV1 item, ITrnUnitOfWork uow)
        {
            var sinfokey = TrnModelKey.FromId<SINFOKEY>(item.CompanyId, uow.Encryptor);

            double?[] values = new double?[_loadProfileMaxLength];
            MdmLoadProfileValidityRawData?[] checks = new MdmLoadProfileValidityRawData?[_loadProfileMaxLength];

            Array.Copy(item.Values, values, item.Values.Length > _loadProfileMaxLength ? _loadProfileMaxLength : item.Values.Length);
            Array.Copy(item.Checks, checks, item.Checks.Length > _loadProfileMaxLength ? _loadProfileMaxLength : item.Checks.Length);

            return new M_ULPOT()
            {
                TDEST = MdmDeviceDataDestinationType.MDM2,
                DTS = DateTime.Now,
                KS = item.Service,
                IDN = sinfokey.IDN,
                CODMSE = item.DeviceSerialNumber,
                IDTLT = item.RemoteReadingId,
                CODUTE = item.SupplyPointCode,
                DTO = item.Timestamp.Value,
                TYPO = item.PhysicalQuantity.Value,
                H01 = values[0],
                H02 = values[1],
                H03 = values[2],
                H04 = values[3],
                H05 = values[4],
                H06 = values[5],
                H07 = values[6],
                H08 = values[7],
                H09 = values[8],
                H10 = values[9],
                H11 = values[10],
                H12 = values[11],
                H13 = values[12],
                H14 = values[13],
                H15 = values[14],
                H16 = values[15],
                H17 = values[16],
                H18 = values[17],
                H19 = values[18],
                H20 = values[19],
                H21 = values[20],
                H22 = values[21],
                H23 = values[22],
                H24 = values[23],
                H25 = values[24],
                C01 = checks[0],
                C02 = checks[1],
                C03 = checks[2],
                C04 = checks[3],
                C05 = checks[4],
                C06 = checks[5],
                C07 = checks[6],
                C08 = checks[7],
                C09 = checks[8],
                C10 = checks[9],
                C11 = checks[10],
                C12 = checks[11],
                C13 = checks[12],
                C14 = checks[13],
                C15 = checks[14],
                C16 = checks[15],
                C17 = checks[16],
                C18 = checks[17],
                C19 = checks[18],
                C20 = checks[19],
                C21 = checks[20],
                C22 = checks[21],
                C23 = checks[22],
                C24 = checks[23],
                C25 = checks[24],
                DTR = item.ReceivingDate,
                RSRC = item.Source,
                PTAG = null,
                UCD = DateTime.Now
            };
        }
    }
}
