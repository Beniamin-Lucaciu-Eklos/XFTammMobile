using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRCAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDROP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;


namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceDataReadingOrders
{
    internal static class WorkForceDataReadingOrdersV1MappingHelper
    {
        public static void FillMassiveWorkForceOrderV1(WebMassiveWorkForceDataReadingOrderExtendedV1 wmfo, M_WFDRCAMEx wfdr, ITrnContext context)
        {
            SINFOKEY sinfoKey = new() { IDN = wfdr.IDN };

            OPEKEY opeKeyForKOPR = new() { IDN = wfdr.IDN, KOP = wfdr.KOPR };

            OPEKEY opeKeyForKOPW = new() { IDN = wfdr.IDN, KOP = wfdr.KOPW };

            wmfo.Id = wfdr.GetId(context.Encryptor);
            wmfo.Service = wfdr.KS.Wrap(context);

            wmfo.Company ??= new CompanyMainInfoV1();
            wmfo.Company.Id = sinfoKey.GetId(context.Encryptor);
            wmfo.Company.Description = wfdr.SINFO_DNE1;

            wmfo.WorkForceOperator ??= new OperatorMainInfoV1();
            wmfo.WorkForceOperator.Id = opeKeyForKOPW.IsValid() ? opeKeyForKOPW.GetId(context.Encryptor) : null;
            wmfo.WorkForceOperator.Description = wfdr.W_OPE_DOP;

            wmfo.RequestOperator ??= new OperatorMainInfoV1();
            wmfo.RequestOperator.Id = opeKeyForKOPR.IsValid() ? opeKeyForKOPR.GetId(context.Encryptor) : null;
            wmfo.RequestOperator.Description = wfdr.R_OPE_DOP;

            wmfo.CreationDate = wfdr.UCD;
            wmfo.Status = wfdr.FST.Wrap(context);
            wmfo.OperatorAssignmentDate = wfdr.DTA;
            wmfo.HandheldDownloadDate = wfdr.DTDE;

            wmfo.ReceivingDate = wfdr.DTF;
            wmfo.DueDate = wfdr.DTE;
            wmfo.WorkForceOperatorNote = wfdr.NTEW;
            wmfo.RequestOperatorNote = wfdr.NTER;
            wmfo.ExecutionMode = wfdr.EXMD.Wrap(context);
            wmfo.ErpDescription = wfdr.SRC.ToErpDescription(context);
            wmfo.ErpCode = wfdr.SRC;
            wmfo.ExternalCode = wfdr.EXTCODE;
            wmfo.ExternalId = wfdr.EXTID;

            wmfo.Logs = ComputeLogs(wfdr, context);

            wmfo.MeasurementPointsInvolvedCount = (uint)wfdr.NPI;
            wmfo.MeasurementPointsAcquiredWithSuccesCount = (uint)wfdr.NFSTO;
            wmfo.MeasurementPointsAcquiredWithErrorCount = (uint)wfdr.NFSTK;
            wmfo.MeasurementPointsAcquiredWithSuccessPercentage = wfdr.NPI > 0 ? (float)wfdr.NFSTO / (float)wfdr.NPI * 100: 0;
            wmfo.MeasurementPointsAcquiredWithErrorPercentage = wfdr.NPI > 0 ? (float)wfdr.NFSTK / (float)wfdr.NPI * 100 : 0;
        }

        public static void FillMassiveWorkForceOrderV1(WebMassiveWorkForceDataReadingOrderRequestV1 wmfo, M_WFDRCAM wfdr, ITrnContext context)
        {
            M_WFDRCAMKEY wfdrKey = new() { IDN = wfdr.IDN, KWFDR = wfdr.KWFDR };

            OPEKEY opeKeyForKOPR = new() { IDN = wfdr.IDN, KOP = wfdr.KOPR };

            OPEKEY opeKeyForKOPW = new() { IDN = wfdr.IDN, KOP = wfdr.KOPW };

            wmfo.Id = wfdrKey.GetId(context.Encryptor);
            wmfo.RequestOperatorId = opeKeyForKOPR.GetId(context.Encryptor);
            wmfo.WorkForceOperatorId = opeKeyForKOPW.GetId(context.Encryptor);
            wmfo.Service = wfdr.KS.Wrap();
            wmfo.ExternalCode = wfdr.EXTCODE;
            wmfo.ExecutionMode = wfdr.EXMD.Wrap();
            wmfo.ErpCode = wfdr.SRC;
            wmfo.DueDate = wfdr.DTE;
            wmfo.RequestOperatorNote = wfdr.NTER;
        }

        public static WebMassiveWorkForceDataReadingOrderExtendedV1 MapMassiveWorkForceOrderV1(M_WFDRCAMEx wfdr, ITrnContext context)
        {
            var iwfo = new WebMassiveWorkForceDataReadingOrderExtendedV1();

            FillMassiveWorkForceOrderV1(iwfo, wfdr, context);

            return iwfo;
        }

        public static M_WFDRCAMEx MapMassiveWorkForceOrderV1(WebMassiveWorkForceDataReadingOrderExtendedV1 wmwfe, ITrnContext context)
        {
            var wfdr = new M_WFDRCAMEx();

            FillMassiveWorkForceOrderV1(wmwfe, wfdr, context);

            return wfdr;
        }

        public static M_WFDRO MapRowfileToDataReadingOrderTable(List<KeyValuePair<string, string>> file, M_WFDRCAMKEY keyWfdr, IMdmUnitOfWork uow)
        {
            var dat = new WorkForceDataReadingOrderRequestV1
            {
                DeviceSecurityKey = file[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.DeviceSecurityKey].Value.ToString(),
                DeviceSerialNumber = file[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.DeviceSerialNumber].Value.ToString(),
                PositionAddress = file[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.PositionAddress].Value.ToString(),
                PositionMunicipality = file[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.PositionMunicipality].Value.ToString(),
                SupplyPointCode = file[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.SupplyPointCode].Value.ToString()
            };

            return new M_WFDRO
            {
                IDN = keyWfdr.IDN,
                KWFDR = keyWfdr.KWFDR,
                CODMSE = dat.DeviceSerialNumber,
                CODUTE = dat.SupplyPointCode,
                FST = MdmWorkForceDataReadingOrderStatus.New,
                DAT = dat.SerializeAsJson(uow.Context),
            };
        }

        public static M_WFDROP MapRowfileToDataReadingOrderProcessingTable(List<KeyValuePair<string, string>> file, M_WFDRCAMKEY keyWfdr, string KWFDRO, IMdmUnitOfWork uow)
        {
            var dat = new WorkForceDataReadingOrderRequestV1
            {
                DeviceSecurityKey = file[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.DeviceSecurityKey].Value.ToString(),
                DeviceSerialNumber = file[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.DeviceSerialNumber].Value.ToString(),
                PositionAddress = file[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.PositionAddress].Value.ToString(),
                PositionMunicipality = file[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.PositionMunicipality].Value.ToString(),
                SupplyPointCode = file[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.SupplyPointCode].Value.ToString()
            };

            return new M_WFDROP
            {
                IDN = keyWfdr.IDN,
                KWFDRO = KWFDRO,
                KWFDR = keyWfdr.KWFDR,
                CODMSE = dat.DeviceSerialNumber,
                CODUTE = dat.SupplyPointCode,
                FST = MdmWorkForceDataReadingOrderStatusProcessing.New,
                DAT = dat.SerializeAsJson(uow.Context),
            };
        }

        public static WorkForceDataReadingOrderRequestV1 MapReadingOrderTableToRequest(M_WFDRO wfdro, ITrnContext context)
        {
            var dto = new WorkForceDataReadingOrderRequestV1();

            if (wfdro.DAT != null)
                dto = wfdro.DAT.DeserializeJson<WorkForceDataReadingOrderRequestV1>(context);

            return dto;
        }

        public static List<WorkForceDataReadingOrderOutcomeV1> MapValidReadingOrderTableToOutcome(List<M_WFDRO> wfdros, ITrnContext context)
        {
            var outcome = new List<WorkForceDataReadingOrderOutcomeV1>();
            
            foreach (var wfdro in wfdros)
            {
                if (wfdro.FST != MdmWorkForceDataReadingOrderStatus.Completed) { continue; }

                var deserializedDator = wfdro.DATOR.DeserializeJson<WfmWorkForceDataReadingOrderOutcomeV1>(context) ?? new WfmWorkForceDataReadingOrderOutcomeV1();

                if (deserializedDator.Reading == null || 
                    deserializedDator.Reading?.Timestamp == null) { continue; }

                var item = new WorkForceDataReadingOrderOutcomeV1();

                var deserializedDat = wfdro.DAT.DeserializeJson<WorkForceDataReadingOrderRequestV1>(context) ?? new WorkForceDataReadingOrderRequestV1();

                item.DeviceSerialNumber = deserializedDat.DeviceSerialNumber;
                item.Origin = deserializedDator.Reading.Origin.Wrap(context);
                item.PhysicalQuantity = deserializedDator.Reading.PhysicalQuantity.Wrap(context);     
                item.PositionAddress = deserializedDat.PositionAddress;
                item.PositionMunicipality = deserializedDat.PositionMunicipality;        
                item.ReadingType = wfdro.TLE.Wrap(context);
                item.ReceivingDate = wfdro.DTO;             
                item.Source = MdmExternalDataSource.Mobile.Wrap(context);
                item.SupplyPointCode = deserializedDat.SupplyPointCode;      
                item.Timestamp = deserializedDator.Reading.Timestamp.Value;              
                item.UnitOfMeasurement = deserializedDator.Reading.PhysicalQuantity != null ? ReadingsExtensions.MapMdmUnitOfMeasurement(deserializedDator.Reading.PhysicalQuantity.Value).Wrap(context) : null;          
                item.Value = deserializedDator.Reading.Value;   
                item.ValueRate1 = deserializedDator.Reading.ValueRate1;
                item.ValueRate2 = deserializedDator.Reading.ValueRate2;
                item.ValueRate3 = deserializedDator.Reading.ValueRate3;
                item.ValueRate4 = deserializedDator.Reading.ValueRate4;
                item.ValueRate5 = deserializedDator.Reading.ValueRate5;
                item.ValueRate6 = deserializedDator.Reading.ValueRate6;

                outcome.Add(item);  
            }

            return outcome;
        }

        public static List<InternalTammMobileReadingRawDataV1> MapProcessingDataReading(List<M_WFDROP> wfdrops, MdmServiceKind serviceKind, ITrnContext context)
        {
            List<InternalTammMobileReadingRawDataV1> outcome = new();

            foreach (var wfdrop in wfdrops)
            {
                var deserializedDator = wfdrop.DATOR.DeserializeJson<WfmWorkForceDataReadingOrderOutcomeV1>(context);

                if (deserializedDator?.Reading?.Timestamp == null)
                {
                    continue;
                }

                var deserializedDat = wfdrop.DAT.DeserializeJson<WorkForceDataReadingOrderRequestV1>(context) ?? new WorkForceDataReadingOrderRequestV1();

                InternalTammMobileReadingRawDataV1 item = new()
                {
                    DeviceSerialNumber = deserializedDat.DeviceSerialNumber,
                    RemoteReadingId = deserializedDator.Reading.RemoteReadingId,
                    ValidationStatus = deserializedDator.Reading.ValidationStatus,
                    ValidationDetail = deserializedDator.Reading.ValidationDetail,
                    Timestamp = deserializedDator.Reading.Timestamp,
                    PhysicalQuantity = deserializedDator.Reading.PhysicalQuantity.Wrap(context),
                    ReadingType = wfdrop.TLE.Wrap(context),
                    Origin = deserializedDator.Reading.Origin.Wrap(context),
                    Value = deserializedDator.Reading.Value,
                    ValueRate1 = deserializedDator.Reading.ValueRate1,
                    ValueRate2 = deserializedDator.Reading.ValueRate2,
                    ValueRate3 = deserializedDator.Reading.ValueRate3,
                    ValueRate4 = deserializedDator.Reading.ValueRate4,
                    ValueRate5 = deserializedDator.Reading.ValueRate5,
                    ValueRate6 = deserializedDator.Reading.ValueRate6,
                    Source = MdmExternalDataSource.Mobile.Wrap(context),
                    CompanyId = wfdrop.IDN,
                    Service = serviceKind,
                    SupplyPointCode = deserializedDat.SupplyPointCode,
                    ReceivingDate = wfdrop.DTO ?? DateTime.Now
                };
                outcome.Add(item);
            }

            return outcome;
        }

        public static WebMassiveWorkForceDataReadingOrderRequestV1 MapMassiveWorkForceOrderRequestV1(M_WFDRCAM wfdr, ITrnContext context)
        {
            var iwfo = new WebMassiveWorkForceDataReadingOrderRequestV1();

            FillMassiveWorkForceOrderV1(iwfo, wfdr, context);

            return iwfo;
        }

        public static M_WFDRCAMEx MapMassiveWorkForceOrderV1(WebMassiveWorkForceDataReadingOrderRequestV1 dto, ITrnContext context)
        {
            SINFOKEY sinfoKey = TrnModelKey.FromId<SINFOKEY>(dto.CompanyId, context.Encryptor);

            M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(dto.Id, context.Encryptor);

            OPEKEY opeKeyForKOPR = TrnModelKey.FromId<OPEKEY>(dto.RequestOperatorId, context.Encryptor);

            OPEKEY opeKeyForKOPW = TrnModelKey.FromId<OPEKEY>(dto.WorkForceOperatorId, context.Encryptor);

            return new M_WFDRCAMEx()
            {
                IDN = sinfoKey.IDN,
                KWFDR = keyWfdr.KWFDR,
                KS = dto.Service.Value,
                EXTCODE = dto.ExternalCode,
                EXMD = dto.ExecutionMode.Value,
                SRC = dto.ErpCode ?? "M",
                KOPR = opeKeyForKOPR.KOP,
                KOPW = opeKeyForKOPW.KOP,
                DTE = dto.DueDate,
                NTER = dto.RequestOperatorNote,
                DAT = dto.SerializeAsJson(context), 
            };
        }

        public static List<WorkForceOrderLogV1> ComputeLogs(M_WFDRCAMEx wfdr, ITrnContext context)
        {
            const string Prefix = "MdmMassiveWorkForceDataReadingOrderStatus";

            Func<string, string> getLocalizedDescription = (resourceKey) =>
            {
                string resource = context.Resources.GetConstantResource(Prefix, resourceKey, context.User.GetCultureInfo());
                return resource;
            };

            var logs = new List<WorkForceOrderLogV1>();

            switch (wfdr.FST)
            {
                case MdmMassiveWorkForceDataReadingOrderStatus.Partial:
                    logs.Add(new WorkForceOrderLogV1
                    {
                        Timestamp = wfdr.DTF.Value,
                        Result = false,
                        PhaseKind = MdmWorkForceOrderPhaseKind.WorkForceExecution.Wrap(context),
                        Description = getLocalizedDescription("Partial"),
                        FailureInfo = new FailureInfoV1
                        {
                            Code = MdmMassiveWorkForceDataReadingOrderStatus.Partial.ToString(),
                            Message = wfdr.NTEW
                        }
                    });
                    break;

                case MdmMassiveWorkForceDataReadingOrderStatus.Failed:
                    logs.Add(new WorkForceOrderLogV1
                    {
                        Timestamp = wfdr.DTF.Value,
                        Result = false,
                        PhaseKind = MdmWorkForceOrderPhaseKind.WorkForceExecution.Wrap(context),
                        Description = getLocalizedDescription("Failed"),
                        FailureInfo = new FailureInfoV1
                        {
                            Code = MdmMassiveWorkForceDataReadingOrderStatus.Failed.ToString(),
                            Message = wfdr.NTEW
                        }
                    });
                    break;

                case MdmMassiveWorkForceDataReadingOrderStatus.Completed:
                    logs.Add(new WorkForceOrderLogV1
                    {
                        Timestamp = wfdr.DTF.Value,
                        Result = true,
                        PhaseKind = MdmWorkForceOrderPhaseKind.WorkForceExecution.Wrap(context),
                        Description = getLocalizedDescription("Completed"),
                    });
                    break;

                case MdmMassiveWorkForceDataReadingOrderStatus.Canceled:
                    logs.Add(new WorkForceOrderLogV1
                    {
                        Timestamp = wfdr.DTF.Value,
                        Result = false,
                        PhaseKind = MdmWorkForceOrderPhaseKind.WorkForceExecution.Wrap(context),
                        Description = getLocalizedDescription("Canceled"),
                        FailureInfo = new FailureInfoV1
                        {
                            Code = MdmMassiveWorkForceDataReadingOrderStatus.Canceled.ToString(),
                            Message = wfdr.NTEW
                        }
                    });
                    break;

                default:
                    break;
            }

            if (wfdr.DTDE.HasValue)
            {
                logs.Add(new WorkForceOrderLogV1
                {
                    Timestamp = wfdr.DTDE.Value,
                    Result = true,
                    PhaseKind = MdmWorkForceOrderPhaseKind.HandheldDownload.Wrap(context),
                    Description = getLocalizedDescription("DownloadedOnHandheld"),
                });
            }

            if (wfdr.DTA.HasValue)
            {
                logs.Add(new WorkForceOrderLogV1
                {
                    Timestamp = wfdr.DTA.Value,
                    Result = true,
                    PhaseKind = MdmWorkForceOrderPhaseKind.Assignment.Wrap(context),
                    Description = getLocalizedDescription("Assigned"),
                });
            }

            logs.Add(new WorkForceOrderLogV1
            {
                Timestamp = wfdr.UCD,
                Result = true,
                PhaseKind = MdmWorkForceOrderPhaseKind.Configuration.Wrap(context),
                Description = getLocalizedDescription("New"),
            });

            return logs;
        }

        public static WfmMassiveWorkForceDataReadingOrderV1 MapWfmMassiveWorkForceDataReadingOrderV1(M_WFDRCAMEx wfdr, ITrnContext context)
        {
            SINFOKEY sinfoKey = new SINFOKEY() { IDN = wfdr.IDN };

            OPEKEY opeKeyForKOPR = new OPEKEY() { IDN = wfdr.IDN, KOP = wfdr.KOPR };

            var iwfo = new WfmMassiveWorkForceDataReadingOrderV1();
          
            iwfo.Id = wfdr.GetId(context.Encryptor);
            iwfo.Company ??= new CompanyMainInfoV1();
            iwfo.Company.Id = sinfoKey.GetId(context.Encryptor);
            iwfo.Company.Description = wfdr.SINFO_DNE1;
            iwfo.DueDate = wfdr.DTE;
            iwfo.ExecutionMode = wfdr.EXMD;
            iwfo.ExternalCode = wfdr.EXTCODE;
            iwfo.ExternalId = wfdr.EXTID;
            iwfo.MeasurementPointsInvolvedCount = Convert.ToUInt16(wfdr.NPI);
            iwfo.PercentageCompletionThreshold = wfdr.TSHD;
            iwfo.RequestOperatorNote = wfdr.NTER;
            iwfo.Service = wfdr.KS;
            iwfo.Status = wfdr.FST.Wrap(context);

            iwfo.WorkForceOperator = new OperatorMainInfoV1() 
            { 
                Id = opeKeyForKOPR.GetId(context.Encryptor), 
                UserName = wfdr.W_OPE_USN, Description = wfdr.W_OPE_DOP 
            };

            return iwfo;
        }

        public static WfmWorkForceDataReadingOrderV1 MapWfmWorkForceDataReadingOrderV1(M_WFDROP wfdro, ITrnContext context)
        {
            var request = wfdro.DAT.DeserializeJson<WorkForceDataReadingOrderRequestV1>(context);
            M_WFDRCAMKEY camKey = new M_WFDRCAMKEY() { IDN = wfdro.IDN, KWFDR = wfdro.KWFDR };

            var result = new WfmWorkForceDataReadingOrderV1();
            result.DeviceSecurityKey = request.DeviceSecurityKey;

            result.DeviceSerialNumber = wfdro.CODMSE;
            result.Id = wfdro.GetId(context.Encryptor);
            result.MassiveWorkForceDataReadingOrderId = camKey.GetId(context.Encryptor);
            result.PositionAddress = request.PositionAddress;
            result.PositionMunicipality = request.PositionMunicipality;
            result.SupplyPointCode = wfdro.CODUTE;

            return result;
        }

        public static WfmWorkForceDataReadingOrderV1 MapWfmWorkForceDataReadingOrderV1(M_WFDRO wfdr, ITrnContext context)
        {
            var request = wfdr.DAT.DeserializeJson<WorkForceDataReadingOrderRequestV1>(context);
            M_WFDRCAMKEY camKey = new M_WFDRCAMKEY() { IDN = wfdr.IDN, KWFDR = wfdr.KWFDR };

            var result = new WfmWorkForceDataReadingOrderV1();
            result.DeviceSecurityKey = request.DeviceSecurityKey;

            result.DeviceSerialNumber = wfdr.CODMSE;
            result.Id = wfdr.GetId(context.Encryptor);
            result.MassiveWorkForceDataReadingOrderId = camKey.GetId(context.Encryptor);
            result.PositionAddress = request.PositionAddress;
            result.PositionMunicipality = request.PositionMunicipality;
            result.SupplyPointCode = wfdr.CODUTE;

            return result;
        }

        public static M_WFDROP_Finalize MapmWorkForceDataReadingOrderForFinalize(WfmWorkForceDataReadingOrderOutcomeV1 wfdr, ITrnContext context)
        {
            M_WFDROKEY key = TrnModelKey.FromId<M_WFDROKEY>(wfdr.Id, context.Encryptor);

            var result = new M_WFDROP_Finalize();

            result.IDN = key.IDN;
            result.KWFDRO = key.KWFDRO;
            result.DTCL = wfdr.Reading?.Timestamp;
            result.TYPL = wfdr.Reading?.PhysicalQuantity;
            result.TLE = wfdr.Reading?.ReadingType;
            result.VTOT = wfdr.Reading?.Value;
            result.TSRC = wfdr.Reading?.Origin;
            result.DATOR = wfdr.SerializeAsJson(context);

            return result;
        }

        public static MassiveWorkForceDataReadingOrderEntities RetrieveMassiveDataReadingOrderEntities(string massiveOperationId, IMdmUnitOfWork uow) 
        {
            LGMOHKEY keyLgmoh = TrnModelKey.FromId<LGMOHKEY>(massiveOperationId, uow.Encryptor);

            var lgmoh = LGMOHDB.Load(keyLgmoh, uow);

            var entities = lgmoh.ENTITIES.DeserializeJson<MassiveWorkForceDataReadingOrderEntities>(uow.Context);

            return entities;
        }
        private static string ToErpDescription(this string erpCode, ITrnContext context)
        {
            return MdmWorkOrderSoftwareCodeExtensions.GetWorkOrderSoftwareCodeResource(erpCode, context.Resources, context.User.GetCultureInfo());
        }
    }
}