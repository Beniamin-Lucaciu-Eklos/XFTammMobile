using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.JMS.EnelTwoBeat;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public static partial class EnelTwoBeatV1XmlMappingHelper
    {
        private static int _defaultTsen = 1; // TODO(Gabriele): fixed value for Edyna...to be mapped on a DataBase field!
        private static int _defaultKParameter = 100;
        private static int _defaultMeterReadingDay = 31;
        private static int _defaultMeterReadingMonth = 1;
        private static int _defaultMeterReadingRecurrence = 1;
        private static string _defaultReExecutionMask = "0111"; // TODO(Gabriele): fixed value for Edyna...to be mapped on a DataBase field!
        private static string _defaultTariffCode = TariffCode.EDYM3FM.ToString();

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower _fakeEngagedPower = new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
        {
            t1 = -1,
            t2 = -1,
            t3 = -1,
            t4 = -1,
            t5 = -1,
            t6 = -1
        };

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower _fakeAvailablePower = new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
        {
            t1 = -1,
            t2 = -1,
            t3 = -1,
            t4 = -1,
            t5 = -1,
            t6 = -1
        };

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower MapEnterCmoEngagedPowerForAtt(WorkOrderSupplyActivationElectricContentV1 att)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
            {
                t1 = att.EngagedPowerT1.ConvertWattTokWattOrDefault(),
                t2 = att.EngagedPowerT2.ConvertWattTokWattOrDefault(),
                t3 = att.EngagedPowerT3.ConvertWattTokWattOrDefault(),
                t4 = att.EngagedPowerT4.ConvertWattTokWattOrDefault(),
                t5 = att.EngagedPowerT5.ConvertWattTokWattOrDefault(),
                t6 = att.EngagedPowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower MapEnterCmoAvailablePowerForAtt(WorkOrderSupplyActivationElectricContentV1 att)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
            {
                t1 = att.AvailablePowerT1.ConvertWattTokWattOrDefault(),
                t2 = att.AvailablePowerT2.ConvertWattTokWattOrDefault(),
                t3 = att.AvailablePowerT3.ConvertWattTokWattOrDefault(),
                t4 = att.AvailablePowerT4.ConvertWattTokWattOrDefault(),
                t5 = att.AvailablePowerT5.ConvertWattTokWattOrDefault(),
                t6 = att.AvailablePowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static string GetEnterCMO_ATT_Request(InternalCommandHesV1 request, WorkOrderSupplyActivationElectricContentExtendedV1 att)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            enterCmoRequestList cmoAttReqList = new enterCmoRequestList()
            {
                company = att.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            cmoAttReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoAttReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.ATT.GetDbValue(),
                executionStartDateSpecified = true,
                executionStartDate = request.StartDate ?? DateTime.Now,
                executionNeedDate = request.DueDate,
                supplyPointId = request.SupplyPointCode,
                reExecutionMask = _defaultReExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = request.DeviceSerialNumber,
                    bidirectionalSupplyFlagSpecified = att.BidirectionalSupply.HasValue,
                    bidirectionalSupplyFlag = att.BidirectionalSupply ?? false
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(
                    att.DisconnectableSupply,
                    100,
                    att.TariffCode,
                    att.ReadingDay,
                    att.ReadingMonth,
                    att.ReadingRecurrence,
                    att.BidirectionalSupply,
                    MdmSupplyStatus.Activated,
                    att.MaximumProducedPower.ConvertWattTokWattOrDefault(),
                    MapEnterCmoEngagedPowerForAtt(att),
                    MapEnterCmoAvailablePowerForAtt(att),
                    att.PrimaryElementRatioTransformer,
                    att.SecondaryElementRatioTransformer)
            };

            cmoAttReqList.insertCmoRequest[0].requestedSupply.sampleFrequencySpecified = att.LoadProfileSamplingFrequency.HasValue;
            cmoAttReqList.insertCmoRequest[0].requestedSupply.sampleFrequency = (int?)att.LoadProfileSamplingFrequency ?? _defaultSampleFrequency;
            cmoAttReqList.insertCmoRequest[0].requestedSupply.tsenSpecified = true;
            cmoAttReqList.insertCmoRequest[0].requestedSupply.tsen = _defaultTsen;

            return cmoAttReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower MapEnterCmoEngagedPowerForDis(WorkOrderSupplyDisconnectionElectricContentV1 dis)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
            {
                t1 = dis.EngagedPowerT1.ConvertWattTokWattOrDefault(),
                t2 = dis.EngagedPowerT2.ConvertWattTokWattOrDefault(),
                t3 = dis.EngagedPowerT3.ConvertWattTokWattOrDefault(),
                t4 = dis.EngagedPowerT4.ConvertWattTokWattOrDefault(),
                t5 = dis.EngagedPowerT5.ConvertWattTokWattOrDefault(),
                t6 = dis.EngagedPowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower MapEnterCmoAvailablePowerForDis(WorkOrderSupplyDisconnectionElectricContentV1 dis)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
            {
                t1 = dis.AvailablePowerT1.ConvertWattTokWattOrDefault(),
                t2 = dis.AvailablePowerT2.ConvertWattTokWattOrDefault(),
                t3 = dis.AvailablePowerT3.ConvertWattTokWattOrDefault(),
                t4 = dis.AvailablePowerT4.ConvertWattTokWattOrDefault(),
                t5 = dis.AvailablePowerT5.ConvertWattTokWattOrDefault(),
                t6 = dis.AvailablePowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static string GetEnterCMO_DIS_Request(InternalWorkOrderV1 iwo, WorkOrderSupplyDisconnectionElectricContentExtendedV1 dis)
        {
            enterCmoRequestList cmoDisReqList = new enterCmoRequestList()
            {
                company = dis.CompanyCode,
                requestListIdentifier = iwo.RequestId,
            };

            cmoDisReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoDisReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = iwo.RequestId,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.DIS.GetDbValue(),
                executionNeedDate = iwo.DueDate.Value,
                supplyPointId = iwo.SupplyPointCode,
                reExecutionMask = _defaultReExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = iwo.DeviceSerialNumber,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(
                    dis.DisconnectableSupply,
                    0,
                    dis.TariffCode,
                    dis.ReadingDay,
                    dis.ReadingMonth,
                    dis.ReadingRecurrence,
                    dis.BidirectionalSupply,
                    MdmSupplyStatus.Disconnected,
                    dis.MaximumProducedPower.ConvertWattTokWattOrDefault(),
                    MapEnterCmoEngagedPowerForDis(dis),
                    MapEnterCmoAvailablePowerForDis(dis),
                    dis.PrimaryElementRatioTransformer,
                    dis.SecondaryElementRatioTransformer)
            };

            return cmoDisReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_DIS_Request(InternalCommandHesV1 request, WorkOrderSupplyDisconnectionElectricContentExtendedV1 dis)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            enterCmoRequestList cmoDisReqList = new enterCmoRequestList()
            {
                company = dis.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            cmoDisReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoDisReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.DIS.GetDbValue(),
                executionStartDateSpecified = true,
                executionStartDate = request.StartDate ?? DateTime.Now,
                executionNeedDate = request.DueDate,
                supplyPointId = request.SupplyPointCode,
                reExecutionMask = _defaultReExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = request.DeviceSerialNumber,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(
                    dis.DisconnectableSupply,
                    0,
                    dis.TariffCode,
                    dis.ReadingDay,
                    dis.ReadingMonth,
                    dis.ReadingRecurrence,
                    dis.BidirectionalSupply,
                    MdmSupplyStatus.Disconnected,
                    dis.MaximumProducedPower.ConvertWattTokWattOrDefault(),
                    MapEnterCmoEngagedPowerForDis(dis),
                    MapEnterCmoAvailablePowerForDis(dis),
                    dis.PrimaryElementRatioTransformer,
                    dis.SecondaryElementRatioTransformer)
            };

            return cmoDisReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower MapEnterCmoEngagedPowerForVdc(WorkOrderContractDataVariationsElectricContentV1 vdc)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
            {
                t1 = vdc.EngagedPowerT1.ConvertWattTokWattOrDefault(),
                t2 = vdc.EngagedPowerT2.ConvertWattTokWattOrDefault(),
                t3 = vdc.EngagedPowerT3.ConvertWattTokWattOrDefault(),
                t4 = vdc.EngagedPowerT4.ConvertWattTokWattOrDefault(),
                t5 = vdc.EngagedPowerT5.ConvertWattTokWattOrDefault(),
                t6 = vdc.EngagedPowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower MapEnterCmoAvailablePowerForVdc(WorkOrderContractDataVariationsElectricContentV1 vdc)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
            {
                t1 = vdc.AvailablePowerT1.ConvertWattTokWattOrDefault(),
                t2 = vdc.AvailablePowerT2.ConvertWattTokWattOrDefault(),
                t3 = vdc.AvailablePowerT3.ConvertWattTokWattOrDefault(),
                t4 = vdc.AvailablePowerT4.ConvertWattTokWattOrDefault(),
                t5 = vdc.AvailablePowerT5.ConvertWattTokWattOrDefault(),
                t6 = vdc.AvailablePowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static string GetEnterCMO_VDC_Request(InternalCommandHesV1 request, WorkOrderContractDataVariationsElectricContentExtendedV1 vdc)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            enterCmoRequestList cmoVdcReqList = new enterCmoRequestList()
            {
                company = vdc.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            cmoVdcReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoVdcReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.VDC.GetDbValue(),
                executionStartDateSpecified = true,
                executionStartDate = request.StartDate ?? DateTime.Now,
                executionNeedDate = request.DueDate,
                supplyPointId = request.SupplyPointCode,
                reExecutionMask = _defaultReExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = request.DeviceSerialNumber,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(
                    vdc.DisconnectableSupply,
                    vdc.ReductionFactor,
                    vdc.TariffCode,
                    vdc.ReadingDay,
                    vdc.ReadingMonth,
                    vdc.ReadingRecurrence,
                    vdc.BidirectionalSupply,
                    null,
                    vdc.MaximumProducedPower.ConvertWattTokWattOrDefault(),
                    MapEnterCmoEngagedPowerForVdc(vdc),
                    MapEnterCmoAvailablePowerForVdc(vdc),
                    vdc.PrimaryElementRatioTransformer,
                    vdc.SecondaryElementRatioTransformer)
            };

            cmoVdcReqList.insertCmoRequest[0].requestedSupply.sampleFrequencySpecified = true;
            cmoVdcReqList.insertCmoRequest[0].requestedSupply.sampleFrequency = (int?)vdc.LoadProfileSamplingFrequency ?? _defaultSampleFrequency;
            cmoVdcReqList.insertCmoRequest[0].requestedSupply.tsenSpecified = true;
            cmoVdcReqList.insertCmoRequest[0].requestedSupply.tsen = _defaultTsen;

            return cmoVdcReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower MapEnterCmoEngagedPowerForVol(WorkOrderAccountTransferElectricContentV1 vol)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
            {
                t1 = vol.EngagedPowerT1.ConvertWattTokWattOrDefault(),
                t2 = vol.EngagedPowerT2.ConvertWattTokWattOrDefault(),
                t3 = vol.EngagedPowerT3.ConvertWattTokWattOrDefault(),
                t4 = vol.EngagedPowerT4.ConvertWattTokWattOrDefault(),
                t5 = vol.EngagedPowerT5.ConvertWattTokWattOrDefault(),
                t6 = vol.EngagedPowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower MapEnterCmoAvailablePowerForVol(WorkOrderAccountTransferElectricContentV1 vol)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
            {
                t1 = vol.AvailablePowerT1.ConvertWattTokWattOrDefault(),
                t2 = vol.AvailablePowerT2.ConvertWattTokWattOrDefault(),
                t3 = vol.AvailablePowerT3.ConvertWattTokWattOrDefault(),
                t4 = vol.AvailablePowerT4.ConvertWattTokWattOrDefault(),
                t5 = vol.AvailablePowerT5.ConvertWattTokWattOrDefault(),
                t6 = vol.AvailablePowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static string GetEnterCMO_VOL_Request(InternalCommandHesV1 request, WorkOrderAccountTransferElectricContentExtendedV1 vol)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            enterCmoRequestList cmoVolReqList = new enterCmoRequestList()
            {
                company = vol.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            cmoVolReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoVolReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.VOL.GetDbValue(),
                executionStartDateSpecified = true,
                executionStartDate = request.StartDate ?? DateTime.Now,
                executionNeedDate = request.DueDate,
                supplyPointId = request.SupplyPointCode,
                reExecutionMask = _defaultReExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = request.DeviceSerialNumber,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(
                    vol.DisconnectableSupply,
                    null,
                    vol.TariffCode,
                    vol.ReadingDay,
                    vol.ReadingMonth,
                    vol.ReadingRecurrence,
                    vol.BidirectionalSupply,
                    null,
                    vol.MaximumProducedPower.ConvertWattTokWattOrDefault(),
                    MapEnterCmoEngagedPowerForVol(vol),
                    MapEnterCmoAvailablePowerForVol(vol),
                    vol.PrimaryElementRatioTransformer,
                    vol.SecondaryElementRatioTransformer)
            };

            return cmoVolReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower MapEnterCmoEngagedPowerForRip(DeviceReprogrammingElectricCommandContentV1 rip)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
            {
                t1 = rip.EngagedPowerT1.ConvertWattTokWattOrDefault(),
                t2 = rip.EngagedPowerT2.ConvertWattTokWattOrDefault(),
                t3 = rip.EngagedPowerT3.ConvertWattTokWattOrDefault(),
                t4 = rip.EngagedPowerT4.ConvertWattTokWattOrDefault(),
                t5 = rip.EngagedPowerT5.ConvertWattTokWattOrDefault(),
                t6 = rip.EngagedPowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower MapEnterCmoAvailablePowerForRip(DeviceReprogrammingElectricCommandContentV1 rip)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
            {
                t1 = rip.AvailablePowerT1.ConvertWattTokWattOrDefault(),
                t2 = rip.AvailablePowerT2.ConvertWattTokWattOrDefault(),
                t3 = rip.AvailablePowerT3.ConvertWattTokWattOrDefault(),
                t4 = rip.AvailablePowerT4.ConvertWattTokWattOrDefault(),
                t5 = rip.AvailablePowerT5.ConvertWattTokWattOrDefault(),
                t6 = rip.AvailablePowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static string GetEnterCMO_RIP_Request(InternalCommandHesV1 request, DeviceReprogrammingElectricCommandContentExtendedV1 rip)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            enterCmoRequestList cmoRipReqList = new enterCmoRequestList()
            {
                company = rip.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            cmoRipReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoRipReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.RIP.GetDbValue(),
                executionStartDate = request.StartDate ?? DateTime.Now,
                executionStartDateSpecified = true,
                executionNeedDate = request.DueDate,
                supplyPointId = request.SupplyPointCode,
                reExecutionMask = _defaultReExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = request.DeviceSerialNumber,
                    bidirectionalSupplyFlagSpecified = false,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(
                    rip.DisconnectableSupply,
                    rip.ReductionFactor,
                    rip.TariffCode,
                    rip.ReadingDay,
                    rip.ReadingMonth,
                    rip.ReadingRecurrence,
                    rip.BidirectionalSupply,
                    rip.SupplyStatus,
                    rip.MaximumProducedPower.ConvertWattTokWattOrDefault(),
                    MapEnterCmoEngagedPowerForRip(rip),
                    MapEnterCmoAvailablePowerForRip(rip),
                    rip.PrimaryElementRatioTransformer,
                    rip.SecondaryElementRatioTransformer)
            };

            cmoRipReqList.insertCmoRequest[0].requestedSupply.sampleFrequencySpecified = true;
            cmoRipReqList.insertCmoRequest[0].requestedSupply.sampleFrequency = 15;
            cmoRipReqList.insertCmoRequest[0].requestedSupply.tsenSpecified = true;
            cmoRipReqList.insertCmoRequest[0].requestedSupply.tsen = _defaultTsen;

            return cmoRipReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower MapEnterCmoEngagedPowerForRpm(WorkOrderSupplyReductionForArrearageElectricContentV1 rpm)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
            {
                t1 = rpm.EngagedPowerT1.ConvertWattTokWattOrDefault(),
                t2 = rpm.EngagedPowerT2.ConvertWattTokWattOrDefault(),
                t3 = rpm.EngagedPowerT3.ConvertWattTokWattOrDefault(),
                t4 = rpm.EngagedPowerT4.ConvertWattTokWattOrDefault(),
                t5 = rpm.EngagedPowerT5.ConvertWattTokWattOrDefault(),
                t6 = rpm.EngagedPowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower MapEnterCmoAvailablePowerForRpm(WorkOrderSupplyReductionForArrearageElectricContentV1 rpm)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
            {
                t1 = rpm.AvailablePowerT1.ConvertWattTokWattOrDefault(),
                t2 = rpm.AvailablePowerT2.ConvertWattTokWattOrDefault(),
                t3 = rpm.AvailablePowerT3.ConvertWattTokWattOrDefault(),
                t4 = rpm.AvailablePowerT4.ConvertWattTokWattOrDefault(),
                t5 = rpm.AvailablePowerT5.ConvertWattTokWattOrDefault(),
                t6 = rpm.AvailablePowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static string GetEnterCMO_RPM_Request(InternalCommandHesV1 request, WorkOrderSupplyReductionForArrearageElectricContentExtendedV1 rpm)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            enterCmoRequestList cmoRpmReqList = new enterCmoRequestList()
            {
                company = rpm.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            cmoRpmReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoRpmReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.RPM.GetDbValue(),
                executionStartDateSpecified = true,
                executionStartDate = request.StartDate ?? DateTime.Now,
                executionNeedDate = request.DueDate,
                supplyPointId = request.SupplyPointCode,
                reExecutionMask = _defaultReExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = request.DeviceSerialNumber,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(
                    rpm.DisconnectableSupply,
                    15,
                    rpm.TariffCode,
                    rpm.ReadingDay,
                    rpm.ReadingMonth,
                    rpm.ReadingRecurrence,
                    rpm.BidirectionalSupply,
                    MdmSupplyStatus.Activated,
                    rpm.MaximumProducedPower.ConvertWattTokWattOrDefault(),
                    MapEnterCmoEngagedPowerForRpm(rpm),
                    MapEnterCmoAvailablePowerForRpm(rpm),
                    rpm.PrimaryElementRatioTransformer,
                    rpm.SecondaryElementRatioTransformer)
            };

            return cmoRpmReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower MapEnterCmoEngagedPowerForRcl(DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1 rcl)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
            {
                t1 = rcl.EngagedPowerT1.ConvertWattTokWattOrDefault(),
                t2 = rcl.EngagedPowerT2.ConvertWattTokWattOrDefault(),
                t3 = rcl.EngagedPowerT3.ConvertWattTokWattOrDefault(),
                t4 = rcl.EngagedPowerT4.ConvertWattTokWattOrDefault(),
                t5 = rcl.EngagedPowerT5.ConvertWattTokWattOrDefault(),
                t6 = rcl.EngagedPowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower MapEnterCmoEngagedPowerForRcd(DeviceDisplayReprogrammingElectricCommandContentExtendedV1 rcd)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
            {
                t1 = rcd.EngagedPowerT1.ConvertWattTokWattOrDefault(),
                t2 = rcd.EngagedPowerT2.ConvertWattTokWattOrDefault(),
                t3 = rcd.EngagedPowerT3.ConvertWattTokWattOrDefault(),
                t4 = rcd.EngagedPowerT4.ConvertWattTokWattOrDefault(),
                t5 = rcd.EngagedPowerT5.ConvertWattTokWattOrDefault(),
                t6 = rcd.EngagedPowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower MapEnterCmoAvailablePowerForRcl(DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1 rcl)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
            {
                t1 = rcl.AvailablePowerT1.ConvertWattTokWattOrDefault(),
                t2 = rcl.AvailablePowerT2.ConvertWattTokWattOrDefault(),
                t3 = rcl.AvailablePowerT3.ConvertWattTokWattOrDefault(),
                t4 = rcl.AvailablePowerT4.ConvertWattTokWattOrDefault(),
                t5 = rcl.AvailablePowerT5.ConvertWattTokWattOrDefault(),
                t6 = rcl.AvailablePowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower MapEnterCmoAvailablePowerForRcd(DeviceDisplayReprogrammingElectricCommandContentExtendedV1 rcd)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
            {
                t1 = rcd.AvailablePowerT1.ConvertWattTokWattOrDefault(),
                t2 = rcd.AvailablePowerT2.ConvertWattTokWattOrDefault(),
                t3 = rcd.AvailablePowerT3.ConvertWattTokWattOrDefault(),
                t4 = rcd.AvailablePowerT4.ConvertWattTokWattOrDefault(),
                t5 = rcd.AvailablePowerT5.ConvertWattTokWattOrDefault(),
                t6 = rcd.AvailablePowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static string MapEnterCmoLanguageCode(MdmDeviceLanguage? language)
        {
            switch (language)
            {

                case MdmDeviceLanguage.es_ES:
                    return "es_ES";

                case MdmDeviceLanguage.en_UK:
                    return "en_UK";

                case MdmDeviceLanguage.de_DE:
                    return "de_DE";

                case MdmDeviceLanguage.ca_ES:
                    return "ca_ES";

                case MdmDeviceLanguage.it_IT:
                    return "it_IT";

                default:
                    throw new TrnNotSupportedException($"Mdm Device language {language} not mapped yet!");
            }
        }

        private static string GetEnterCMO_RCL_Request(InternalCommandHesV1 request, DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1 rcl)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            enterCmoRequestList cmoRclReqList = new enterCmoRequestList()
            {
                company = rcl.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            cmoRclReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoRclReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.RCL.GetDbValue(),
                executionStartDateSpecified = true,
                executionStartDate = request.StartDate ?? DateTime.Now,
                executionNeedDate = request.DueDate,
                supplyPointId = request.SupplyPointCode,
                languageCode = MapEnterCmoLanguageCode(rcl.DeviceDisplayLanguage.Value),
                reExecutionMask = _defaultReExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = request.DeviceSerialNumber,
                    bidirectionalSupplyFlagSpecified = false,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(
                    rcl.DisconnectableSupply,
                    rcl.ReductionFactor,
                    rcl.TariffCode,
                    rcl.ReadingDay,
                    rcl.ReadingMonth,
                    rcl.ReadingRecurrence,
                    rcl.BidirectionalSupply,
                    rcl.SupplyStatus,
                    rcl.MaximumProducedPower.ConvertWattTokWattOrDefault(),
                    MapEnterCmoEngagedPowerForRcl(rcl),
                    MapEnterCmoAvailablePowerForRcl(rcl),
                    rcl.PrimaryElementRatioTransformer,
                    rcl.SecondaryElementRatioTransformer)
            };

            cmoRclReqList.insertCmoRequest[0].requestedSupply.sampleFrequencySpecified = true;
            cmoRclReqList.insertCmoRequest[0].requestedSupply.sampleFrequency = 15;
            cmoRclReqList.insertCmoRequest[0].requestedSupply.tsenSpecified = true;
            cmoRclReqList.insertCmoRequest[0].requestedSupply.tsen = _defaultTsen;

            return cmoRclReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_RCD_Request(InternalCommandHesV1 request, DeviceDisplayReprogrammingElectricCommandContentExtendedV1 rcd)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            enterCmoRequestList cmoRcdReqList = new enterCmoRequestList()
            {
                company = rcd.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            cmoRcdReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoRcdReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.RCD.GetDbValue(),
                executionStartDateSpecified = true,
                executionStartDate = request.StartDate ?? DateTime.Now,
                executionNeedDate = request.DueDate,
                supplyPointId = request.SupplyPointCode,
                languageCode = MapEnterCmoLanguageCode(rcd.DeviceDisplayLanguage.GetValueOrDefault(_defaultDeviceLanguageForDeviceLanguageReprogramming)),
                reExecutionMask = _defaultReExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = request.DeviceSerialNumber,
                    bidirectionalSupplyFlagSpecified = false,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(
                    rcd.DisconnectableSupply,
                    rcd.ReductionFactor,
                    rcd.TariffCode,
                    rcd.ReadingDay,
                    rcd.ReadingMonth,
                    rcd.ReadingRecurrence,
                    rcd.BidirectionalSupply,
                    rcd.SupplyStatus,
                    rcd.MaximumProducedPower.ConvertWattTokWattOrDefault(),
                    MapEnterCmoEngagedPowerForRcd(rcd),
                    MapEnterCmoAvailablePowerForRcd(rcd),
                    rcd.PrimaryElementRatioTransformer,
                    rcd.SecondaryElementRatioTransformer)
            };

            cmoRcdReqList.insertCmoRequest[0].requestedSupply.sampleFrequencySpecified = true;
            cmoRcdReqList.insertCmoRequest[0].requestedSupply.sampleFrequency = 15;
            cmoRcdReqList.insertCmoRequest[0].requestedSupply.tsenSpecified = true;
            cmoRcdReqList.insertCmoRequest[0].requestedSupply.tsen = _defaultTsen;

            return cmoRcdReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower MapEnterCmoEngagedPowerForDpm(WorkOrderSupplyDisconnectionForArrearageElectricContentV1 dpm)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
            {
                t1 = dpm.EngagedPowerT1.ConvertWattTokWattOrDefault(),
                t2 = dpm.EngagedPowerT2.ConvertWattTokWattOrDefault(),
                t3 = dpm.EngagedPowerT3.ConvertWattTokWattOrDefault(),
                t4 = dpm.EngagedPowerT4.ConvertWattTokWattOrDefault(),
                t5 = dpm.EngagedPowerT5.ConvertWattTokWattOrDefault(),
                t6 = dpm.EngagedPowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower MapEnterCmoAvailablePowerForDpm(WorkOrderSupplyDisconnectionForArrearageElectricContentV1 dpm)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
            {
                t1 = dpm.AvailablePowerT1.ConvertWattTokWattOrDefault(),
                t2 = dpm.AvailablePowerT2.ConvertWattTokWattOrDefault(),
                t3 = dpm.AvailablePowerT3.ConvertWattTokWattOrDefault(),
                t4 = dpm.AvailablePowerT4.ConvertWattTokWattOrDefault(),
                t5 = dpm.AvailablePowerT5.ConvertWattTokWattOrDefault(),
                t6 = dpm.AvailablePowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static string GetEnterCMO_DPM_Request(InternalCommandHesV1 request, WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1 dpm)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            enterCmoRequestList cmoDpmReqList = new enterCmoRequestList()
            {
                company = dpm.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            cmoDpmReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoDpmReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.DPM.GetDbValue(),
                executionStartDateSpecified = true,
                executionStartDate = request.StartDate ?? DateTime.Now,
                executionNeedDate = request.DueDate,
                supplyPointId = request.SupplyPointCode,
                reExecutionMask = _defaultReExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = request.DeviceSerialNumber,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(
                    dpm.DisconnectableSupply,
                    0,
                    dpm.TariffCode,
                    dpm.ReadingDay,
                    dpm.ReadingMonth,
                    dpm.ReadingRecurrence,
                    dpm.BidirectionalSupply,
                    MdmSupplyStatus.Disconnected,
                    dpm.MaximumProducedPower.ConvertWattTokWattOrDefault(),
                    MapEnterCmoEngagedPowerForDpm(dpm),
                    MapEnterCmoAvailablePowerForDpm(dpm),
                    dpm.PrimaryElementRatioTransformer,
                    dpm.SecondaryElementRatioTransformer)
            };

            return cmoDpmReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower MapEnterCmoEngagedPowerForApm(WorkOrderSupplyActivationPostArrearageElectricContentV1 apm)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
            {
                t1 = apm.EngagedPowerT1.ConvertWattTokWattOrDefault(),
                t2 = apm.EngagedPowerT2.ConvertWattTokWattOrDefault(),
                t3 = apm.EngagedPowerT3.ConvertWattTokWattOrDefault(),
                t4 = apm.EngagedPowerT4.ConvertWattTokWattOrDefault(),
                t5 = apm.EngagedPowerT5.ConvertWattTokWattOrDefault(),
                t6 = apm.EngagedPowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower MapEnterCmoAvailablePowerForApm(WorkOrderSupplyActivationPostArrearageElectricContentV1 apm)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
            {
                t1 = apm.AvailablePowerT1.ConvertWattTokWattOrDefault(),
                t2 = apm.AvailablePowerT2.ConvertWattTokWattOrDefault(),
                t3 = apm.AvailablePowerT3.ConvertWattTokWattOrDefault(),
                t4 = apm.AvailablePowerT4.ConvertWattTokWattOrDefault(),
                t5 = apm.AvailablePowerT5.ConvertWattTokWattOrDefault(),
                t6 = apm.AvailablePowerT6.ConvertWattTokWattOrDefault(),
            };
        }

        private static string GetEnterCMO_APM_Request(InternalCommandHesV1 request, WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1 apm)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            enterCmoRequestList cmoDpmReqList = new enterCmoRequestList()
            {
                company = apm.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            cmoDpmReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoDpmReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.APM.GetDbValue(),
                executionStartDateSpecified = true,
                executionStartDate = request.StartDate ?? DateTime.Now,
                executionNeedDate = request.DueDate,
                supplyPointId = request.SupplyPointCode,
                reExecutionMask = _defaultReExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = request.DeviceSerialNumber,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(
                    apm.DisconnectableSupply,
                    100,
                    apm.TariffCode,
                    apm.ReadingDay,
                    apm.ReadingMonth,
                    apm.ReadingRecurrence,
                    apm.BidirectionalSupply,
                    MdmSupplyStatus.Activated,
                    apm.MaximumProducedPower.ConvertWattTokWattOrDefault(),
                    MapEnterCmoEngagedPowerForApm(apm),
                    MapEnterCmoAvailablePowerForApm(apm),
                    apm.PrimaryElementRatioTransformer,
                    apm.SecondaryElementRatioTransformer)
            };

            return cmoDpmReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupply GetEnterCmoRequestListInsertCmoRequestRequestedSupply(bool? iBoundFlag, uint? iKParameter, string iTariffCode, uint? iMeterReadingDay, uint? iMeterReadingMonth, uint? iMeterReadingRecurrence, bool? iBidirectionalFlag, MdmSupplyStatus? iSupplyStatus, double dMaxProducedPower, enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower oEngagedPower, enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower oAvailablePower, uint? primaryElementRatioTransformer, uint? secondaryElementRatioTransformer)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupply()
            {
                boundFlag = iBoundFlag ?? true,

                kParameterSpecified = true,
                kParameter = (int?)iKParameter ?? _defaultKParameter,

                tariffCode = iTariffCode ?? MapTariffCode(iBidirectionalFlag),

                meterReadingDay = (int?)iMeterReadingDay ?? _defaultMeterReadingDay,
                meterReadingMonth = (int?)iMeterReadingMonth ?? _defaultMeterReadingMonth,
                meterReadingRecurrence = (int?)iMeterReadingRecurrence ?? _defaultMeterReadingRecurrence,

                bidirectionalSupplyFlagSpecified = true,
                bidirectionalSupplyFlag = iBidirectionalFlag ?? false,

                maxProducedPowerSpecified = (iBidirectionalFlag ?? false) && dMaxProducedPower != EnelTwoBeatExtensions.WrongPower,
                maxProducedPower = dMaxProducedPower,

                supplyStatusSpecified = true,
                supplyStatus = MapSupplyStatus(iSupplyStatus),

                engagedPower = oEngagedPower ?? _fakeEngagedPower,
                availablePower = oAvailablePower ?? _fakeAvailablePower,

                primaryCTRatioSpecified = primaryElementRatioTransformer.HasValue,
                primaryCTRatio = (int?)primaryElementRatioTransformer ?? -1,

                secondaryCTRatioSpecified = secondaryElementRatioTransformer.HasValue,
                secondaryCTRatio = (int?)secondaryElementRatioTransformer ?? -1,
            };
        }

        private static string MapTariffCode(bool? bidirectionalSupplyFlag)
        {
            if (bidirectionalSupplyFlag.HasValue == false)
                return _defaultTariffCode;

            return bidirectionalSupplyFlag.Value == true ? TariffCode.EDYB3FM.ToString() : TariffCode.EDYM3FM.ToString();
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus MapSupplyStatus(MdmSupplyStatus? status)
        {
            if (status.HasValue == false)
                return enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.A;

            switch (status.Value)
            {
                case MdmSupplyStatus.Activated:
                    return enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.A;
                case MdmSupplyStatus.Disconnected:
                    return enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.D;
                default:
                    throw new TrnNotSupportedException($"MdmSupplyStatus {status.Value} not mapped yet!");
            }
        }

        public static List<InternalReadingRawDataV1> MapCmoBillingData(string deviceSerialNumber, DateTime samplingDate, publishCmoListPublishCmoBillingData cmoBillingData, bool isCommandForBillingReadings)
        {
            List<InternalReadingRawDataV1> items = new List<InternalReadingRawDataV1>();

            if (cmoBillingData.importedActive != null && (cmoBillingData.importedActive.t1Specified || cmoBillingData.importedActive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Wit,
                    ValueRate1 = cmoBillingData.importedActive.t1 * 1000,
                    ValueRate2 = cmoBillingData.importedActive.t2 * 1000,
                    ValueRate3 = cmoBillingData.importedActive.t3 * 1000,
                    ValueRate4 = cmoBillingData.importedActive.t4 * 1000,
                    ValueRate5 = cmoBillingData.importedActive.t5 * 1000,
                    ValueRate6 = cmoBillingData.importedActive.t6 * 1000,
                    Value = cmoBillingData.importedActive.total * 1000
                });
            };

            if (cmoBillingData.importedReactiveCapacitive != null && (cmoBillingData.importedReactiveCapacitive.t1Specified || cmoBillingData.importedReactiveCapacitive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_CapReactiveEn_Wit,
                    ValueRate1 = cmoBillingData.importedReactiveCapacitive.t1 * 1000,
                    ValueRate2 = cmoBillingData.importedReactiveCapacitive.t2 * 1000,
                    ValueRate3 = cmoBillingData.importedReactiveCapacitive.t3 * 1000,
                    ValueRate4 = cmoBillingData.importedReactiveCapacitive.t4 * 1000,
                    ValueRate5 = cmoBillingData.importedReactiveCapacitive.t5 * 1000,
                    ValueRate6 = cmoBillingData.importedReactiveCapacitive.t6 * 1000,
                    Value = cmoBillingData.importedReactiveCapacitive.total * 1000
                });
            };

            if (cmoBillingData.importedReactiveInductive != null && (cmoBillingData.importedReactiveInductive.t1Specified || cmoBillingData.importedReactiveInductive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
                    ValueRate1 = cmoBillingData.importedReactiveInductive.t1 * 1000,
                    ValueRate2 = cmoBillingData.importedReactiveInductive.t2 * 1000,
                    ValueRate3 = cmoBillingData.importedReactiveInductive.t3 * 1000,
                    ValueRate4 = cmoBillingData.importedReactiveInductive.t4 * 1000,
                    ValueRate5 = cmoBillingData.importedReactiveInductive.t5 * 1000,
                    ValueRate6 = cmoBillingData.importedReactiveInductive.t6 * 1000,
                    Value = cmoBillingData.importedReactiveInductive.total * 1000
                });
            };

            if (cmoBillingData.exportedActive != null && (cmoBillingData.exportedActive.t1Specified || cmoBillingData.exportedActive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Exc,
                    ValueRate1 = cmoBillingData.exportedActive.t1 * 1000,
                    ValueRate2 = cmoBillingData.exportedActive.t2 * 1000,
                    ValueRate3 = cmoBillingData.exportedActive.t3 * 1000,
                    ValueRate4 = cmoBillingData.exportedActive.t4 * 1000,
                    ValueRate5 = cmoBillingData.exportedActive.t5 * 1000,
                    ValueRate6 = cmoBillingData.exportedActive.t6 * 1000,
                    Value = cmoBillingData.exportedActive.total * 1000
                });
            };

            if (cmoBillingData.exportedReactiveCapacitive != null && (cmoBillingData.exportedReactiveCapacitive.t1Specified || cmoBillingData.exportedReactiveCapacitive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_CapReactiveEn_Exc,
                    ValueRate1 = cmoBillingData.exportedReactiveCapacitive.t1 * 1000,
                    ValueRate2 = cmoBillingData.exportedReactiveCapacitive.t2 * 1000,
                    ValueRate3 = cmoBillingData.exportedReactiveCapacitive.t3 * 1000,
                    ValueRate4 = cmoBillingData.exportedReactiveCapacitive.t4 * 1000,
                    ValueRate5 = cmoBillingData.exportedReactiveCapacitive.t5 * 1000,
                    ValueRate6 = cmoBillingData.exportedReactiveCapacitive.t6 * 1000,
                    Value = cmoBillingData.exportedReactiveCapacitive.total * 1000
                });
            };

            if (cmoBillingData.exportedReactiveInductive != null && (cmoBillingData.exportedReactiveInductive.t1Specified || cmoBillingData.exportedReactiveInductive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                    ValueRate1 = cmoBillingData.exportedReactiveInductive.t1 * 1000,
                    ValueRate2 = cmoBillingData.exportedReactiveInductive.t2 * 1000,
                    ValueRate3 = cmoBillingData.exportedReactiveInductive.t3 * 1000,
                    ValueRate4 = cmoBillingData.exportedReactiveInductive.t4 * 1000,
                    ValueRate5 = cmoBillingData.exportedReactiveInductive.t5 * 1000,
                    ValueRate6 = cmoBillingData.exportedReactiveInductive.t6 * 1000,
                    Value = cmoBillingData.exportedReactiveInductive.total * 1000
                });
            };

            if (cmoBillingData.importedMaxPower != null)
            {
                if (cmoBillingData.importedMaxPower.t1Specified || cmoBillingData.importedMaxPower.t2Specified || cmoBillingData.importedMaxPower.t3Specified || cmoBillingData.importedMaxPower.t4Specified || cmoBillingData.importedMaxPower.t5Specified || cmoBillingData.importedMaxPower.t6Specified || cmoBillingData.importedMaxPower.maxSpecified)
                {
                    var item = new InternalReadingRawDataV1()
                    {
                        PhysicalQuantity = MdmReadingMeasureType.PeakPower_Active_Wit,
                        ValueRate1 = cmoBillingData.importedMaxPower.t1 * 1000,
                        ValueRate2 = cmoBillingData.importedMaxPower.t2 * 1000,
                        ValueRate3 = cmoBillingData.importedMaxPower.t3 * 1000,
                        ValueRate4 = cmoBillingData.importedMaxPower.t4 * 1000,
                        ValueRate5 = cmoBillingData.importedMaxPower.t5 * 1000,
                        ValueRate6 = cmoBillingData.importedMaxPower.t6 * 1000,
                        Value = cmoBillingData.importedMaxPower.max * 1000,
                    };
                    if (item.Value == 0)
                        item.Value = ReadingsExtensions.ComputeMaxValue(item.ValueRate1, item.ValueRate2, item.ValueRate3, item.ValueRate4, item.ValueRate5, item.ValueRate6);

                    items.Add(item);
                }
            }

            if (cmoBillingData.exportedMaxPower != null)
            {
                if (cmoBillingData.exportedMaxPower.t1Specified || cmoBillingData.exportedMaxPower.t2Specified || cmoBillingData.exportedMaxPower.t3Specified || cmoBillingData.exportedMaxPower.t4Specified || cmoBillingData.exportedMaxPower.t5Specified || cmoBillingData.exportedMaxPower.t6Specified || cmoBillingData.exportedMaxPower.maxSpecified)
                {
                    var item = new InternalReadingRawDataV1()
                    {
                        PhysicalQuantity = MdmReadingMeasureType.PeakPower_Active_Exc,
                        ValueRate1 = cmoBillingData.exportedMaxPower.t1 * 1000,
                        ValueRate2 = cmoBillingData.exportedMaxPower.t2 * 1000,
                        ValueRate3 = cmoBillingData.exportedMaxPower.t3 * 1000,
                        ValueRate4 = cmoBillingData.exportedMaxPower.t4 * 1000,
                        ValueRate5 = cmoBillingData.exportedMaxPower.t5 * 1000,
                        ValueRate6 = cmoBillingData.exportedMaxPower.t6 * 1000,
                        Value = cmoBillingData.importedMaxPower.max * 1000,
                    };
                    if (item.Value == 0)
                        item.Value = ReadingsExtensions.ComputeMaxValue(item.ValueRate1, item.ValueRate2, item.ValueRate3, item.ValueRate4, item.ValueRate5, item.ValueRate6);

                    items.Add(item);
                }
            }

            var readingType = isCommandForBillingReadings ? MdmReadingType.BillingPeriod : MdmReadingType.Instantaneous;

            items.ForEach(i =>
            {
                i.DeviceSerialNumber = deviceSerialNumber;
                i.RemoteReadingId = MdmConstants.DefaultRemoteReadingId;
                i.Source = MdmExternalDataSource.Hes;
                i.ValidationStatus = MdmReadingValidity.Ok; // no validationData provided from BEAT
                i.ReadingType = readingType;
                i.Timestamp = cmoBillingData.billingDate;
            });

            return items;
        }

        public static InternalCommandV1 MapPublishCmoOutcome(publishCmoListPublishCmo publishCmoItem, string rawPublishCmoContent)
        {
            Guid tempHesTkt;

            InternalCommandV1 item = new InternalCommandV1()
            {
                HesTicket = Guid.TryParse(publishCmoItem.replyId, out tempHesTkt) ? Guid.Parse(publishCmoItem.replyId) : (Guid?)null,
                ExecutionDate = publishCmoItem.timestamp,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatPublishCMO,
                    Raw = rawPublishCmoContent,
                },
                Status = MapMdmCommandStatus(publishCmoItem.result, publishCmoItem.status)
            };

            if (!publishCmoItem.errorCode.IsNullOrWhiteSpace() || !publishCmoItem.errorReason.IsNullOrWhiteSpace())
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = new string[] { publishCmoItem.errorCode, publishCmoItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                };
            }

            return item;
        }

        private static MdmCommandStatus MapMdmCommandStatus(publishCmoListPublishCmoResult result, publishCmoListPublishCmoStatus status)
        {

            switch (status)
            {
                case publishCmoListPublishCmoStatus.EXE:
                    switch (result)
                    {
                        case publishCmoListPublishCmoResult.OK:
                            return MdmCommandStatus.Completed;
                        default:
                        case publishCmoListPublishCmoResult.FAILED:
                            return MdmCommandStatus.Failed;
                    }
                case publishCmoListPublishCmoStatus.CANC:
                    return MdmCommandStatus.Canceled;
                case publishCmoListPublishCmoStatus.ERR:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"MdmCommandStatus for PublishCmo with result {result} and status {status} not mapped yet!");
            }
        }
    }
}