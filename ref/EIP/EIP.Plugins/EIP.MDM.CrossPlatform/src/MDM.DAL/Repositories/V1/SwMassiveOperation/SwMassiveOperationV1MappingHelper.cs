using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOHP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation
{
    public static class SwMassiveOperationV1MappingHelper
    {
        public static string GetId(string userId, DateTime dt, ITrnContext context)
        {
            LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(userId, context.Encryptor);

            LGMOHKEY keyLgmoh = new LGMOHKEY()
            {
                IDH = keyLgn.IDH,
                KLGN = keyLgn.KLGN,
                DTC = dt
            };

            return keyLgmoh.GetId(context.Encryptor);
        }

        public static InternalSwMassiveOperationInfoV1 MapInternalSwMassiveOperationV1(LGMOH lgmoh, ITrnContext context)
        {
            SINFOKEY keySinfo = new SINFOKEY() { IDN = lgmoh.IDN };

            LGNKEY keyLgn = new LGNKEY()
            {
                IDH = lgmoh.IDH,
                KLGN = lgmoh.KLGN,
                KAUTH = lgmoh.KAUTH
            };

            OPEKEY keyOpe = new OPEKEY()
            {
                IDN = lgmoh.IDN,
                KOP = lgmoh.KOP
            };

            return new InternalSwMassiveOperationInfoV1()
            {
                Id = lgmoh.GetId(context.Encryptor),
                CompanyId = keySinfo.GetId(context.Encryptor),
                PluginCode = lgmoh.PLG,
                UserId = keyLgn.GetId(context.Encryptor),
                CreationDate = lgmoh.DTC,
                OperatorId = keyOpe.GetId(context.Encryptor),
                DataType = lgmoh.MODT,
                Kind = lgmoh.ACTT.Wrap(context),
                Target = lgmoh.TRGT.Wrap(context),
                Status = lgmoh.FSL.Wrap(context),
                Filters = lgmoh.FILTERS,
                Settings = lgmoh.SETTINGS,
                File = new TrnWebApiFileInfo { Name = lgmoh.NOM, Kind = lgmoh.FMT },
                ErrorCode = lgmoh.ERC,
                ErrorMessage = lgmoh.ERM,
                Elapsed = lgmoh.ELP != null ? new TimeSpan(0, 0, lgmoh.ELP.Value) : (TimeSpan?)null,
                //EML = item.Email,
                Service = lgmoh.KS,
                //LNG = item.Language,
                TotalNumberRow = lgmoh.NROW,
                ProcessedNumberRow = lgmoh.NROWE,
                LastUpdateDate = lgmoh.UPD,
                //UPS = item.UPS
            };
        }

        public static LGMOH MapInternalSwMassiveOperationV1(InternalSwMassiveOperationInfoV1 operation, ITrnContext context)
        {
            LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(operation.UserId, context.Encryptor);
            OPEKEY keyOpe = TrnModelKey.FromId<OPEKEY>(operation.OperatorId, context.Encryptor);

            return new LGMOH()
            {
                IDH = keyLgn.IDH,
                KLGN = keyLgn.KLGN,
                DTC = operation.CreationDate,
                KAUTH = keyLgn.KAUTH,
                IDN = keyOpe.IDN,
                KOP = keyOpe.KOP,
                ENV = null,
                PLG = operation.PluginCode,
                MODT = operation.DataType,
                ACTT = operation.Kind ?? TrnOperationKind.Export,
                TRGT = operation.Target ?? TrnOperationTarget.ReportForDownload,
                FSL = operation.Status ?? TrnOperationStatus.Waiting,
                FILTERS = operation.Filters,
                SETTINGS = operation.Settings,
                ENTITIES = operation.Entities,  
                NOM = operation.File?.Name,
                FMT = operation.File?.Kind ?? TrnWebApiFileKind.Excel,
                ERC = operation.ErrorCode,
                ERM = operation.ErrorMessage,
                ELP = operation.Elapsed != null ? (int?)operation.Elapsed.Value.TotalSeconds : null,
                NROW = operation.TotalNumberRow,
                NROWE = operation.ProcessedNumberRow,
                //EML = item.Email,
                KS = operation.Service,
                //LNG = item.Language,
                UPD = operation.LastUpdateDate,
                //UPS = item.UPS                
            };
        }

        public static SwMassiveOperationV1 MapSwMassiveOperationV1(LGMOH lgmoh, ITrnContext context)
        {
            var dataTypeDescription = lgmoh.MODT.GetOperationDataTypeResource(context.Resources, context.User.GetCultureInfo());

            return new SwMassiveOperationV1()
            {
                Id = lgmoh.GetId(context.Encryptor),
                Kind = lgmoh.ACTT.Wrap(context),
                Description = dataTypeDescription,
                RequestTimestamp = lgmoh.DTC,
                DataCode = lgmoh.MODT,
                Target = lgmoh.TRGT.Wrap(context),
                Status = lgmoh.FSL.Wrap(context),
                Elapsed = lgmoh.ELP != null ? new TimeSpan(0, 0, lgmoh.ELP.Value) : (TimeSpan?)null,
                Attachment = new TrnWebApiFileInfo { Name = lgmoh.NOM, Kind = lgmoh.FMT },
                ErrorCode = lgmoh.ERC,
                ErrorMessage = lgmoh.ERM,
                ProgressPercentage = lgmoh.NROWE.HasValue && lgmoh.NROW.HasValue && lgmoh.NROW.Value > 0 ? Convert.ToInt16((double)lgmoh.NROWE / (double)lgmoh.NROW * 100) : default(int?)
            };
        }

        public static InternalSwMassiveOperationInfoImportItemV1 MapInternalSwMassiveOperationInfoImportItemV1(LGMOHP lgmohp, ITrnContext context)
        {
            return new InternalSwMassiveOperationInfoImportItemV1()
            {
                Id = lgmohp.GetId(context.Encryptor),
                Data = lgmohp.ROW,
                CreationDate = lgmohp.DTC,
                Status = lgmohp.FSL,
                ErrorMessage = lgmohp.ERM,
                File = JsonConvert.DeserializeObject<List<KeyValuePair<string, string>>>(lgmohp.ROW)
            };
        }

        public static LGMOHP MapInternalSwMassiveOperationInfoImportItemV1(InternalSwMassiveOperationInfoImportItemV1 item, ITrnContext context)
        {
            LGMOHPKEY key = TrnModelKey.FromId<LGMOHPKEY>(item.Id, context.Encryptor);
            return new LGMOHP()
            {
                IDH = key.IDH,
                DTC = key.DTC,
                ERM = item.ErrorMessage,
                FSL = item.Status,
                IDR = key.IDR,
                KLGN = key.KLGN,
                ROW = item.Data,
                UPD = item.CreationDate,
                UPS = item.CreationOperator
            }; 
        }
    }
}