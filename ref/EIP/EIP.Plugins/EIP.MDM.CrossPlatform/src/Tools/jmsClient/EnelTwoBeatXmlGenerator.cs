using System;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;

namespace JmsClient
{
    public static class EnelTwoBeatXmlGenerator
    {
        private static string _companyName = "edyna";
        private static string _supplyPointId = "IT005E00057416";
        private static string _meterSerialNumberInstalled = "08T4E5A2414087959";
        private static string _meterSerialNumberWarehouseNotInstalled = "18B4E5MA800002352";
        private static string _reExecutionMask = "0111";
        private static int _tsen = 1;
        private static string _requestListId = Guid.NewGuid().ToString();
        private static string _responseListId = Guid.NewGuid().ToString();
        private static string _publishListId = Guid.NewGuid().ToString();
        private static string _requestId1 = Guid.NewGuid().ToString();
        private static string _requestId2 = Guid.NewGuid().ToString();
        private static string _requestId3 = Guid.NewGuid().ToString();

        public static string GetEnterCMO_ATT_Request()
        {
            enterCmoRequestList cmoAttReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoAttReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoAttReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.ATT.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberWarehouseNotInstalled,
                    bidirectionalSupplyFlagSpecified = false,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, 100, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.A)
            };

            cmoAttReqList.insertCmoRequest[0].requestedSupply.sampleFrequencySpecified = true;
            cmoAttReqList.insertCmoRequest[0].requestedSupply.sampleFrequency = 15;
            cmoAttReqList.insertCmoRequest[0].requestedSupply.tsenSpecified = true;
            cmoAttReqList.insertCmoRequest[0].requestedSupply.tsen = _tsen;
            cmoAttReqList.insertCmoRequest[0].requestedSupply.primaryCTRatioSpecified = true;
            cmoAttReqList.insertCmoRequest[0].requestedSupply.primaryCTRatio = 1; //TDB
            cmoAttReqList.insertCmoRequest[0].requestedSupply.secondaryCTRatioSpecified = true;
            cmoAttReqList.insertCmoRequest[0].requestedSupply.secondaryCTRatio = 1; //TDB

            return cmoAttReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterCMO_DIS_Request()
        {
            enterCmoRequestList cmoDisReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoDisReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoDisReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.DIS.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberInstalled,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, 0, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.D)
            };

            return cmoDisReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterCMO_VDC_Request()
        {
            enterCmoRequestList cmoVdcReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoVdcReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoVdcReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.VDC.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberInstalled,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, 100, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.A)
            };

            cmoVdcReqList.insertCmoRequest[0].requestedSupply.sampleFrequencySpecified = true;
            cmoVdcReqList.insertCmoRequest[0].requestedSupply.sampleFrequency = 15;
            cmoVdcReqList.insertCmoRequest[0].requestedSupply.tsenSpecified = true;
            cmoVdcReqList.insertCmoRequest[0].requestedSupply.tsen = _tsen; //TBD

            return cmoVdcReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterCMO_VOL_Request()
        {
            enterCmoRequestList cmoVolReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoVolReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoVolReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.VOL.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberInstalled,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, 100, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.A)
            };

            return cmoVolReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterCMO_RIP_Request(int kParameterRequested, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus statusRequested)
        {
            enterCmoRequestList cmoRipReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoRipReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoRipReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.RIP.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberInstalled,
                    bidirectionalSupplyFlagSpecified = false,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, kParameterRequested, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, statusRequested)
            };

            cmoRipReqList.insertCmoRequest[0].requestedSupply.sampleFrequencySpecified = true;
            cmoRipReqList.insertCmoRequest[0].requestedSupply.sampleFrequency = 15;
            cmoRipReqList.insertCmoRequest[0].requestedSupply.tsenSpecified = true;
            cmoRipReqList.insertCmoRequest[0].requestedSupply.tsen = _tsen;
            cmoRipReqList.insertCmoRequest[0].requestedSupply.primaryCTRatioSpecified = true;
            cmoRipReqList.insertCmoRequest[0].requestedSupply.primaryCTRatio = 1; //TDB
            cmoRipReqList.insertCmoRequest[0].requestedSupply.secondaryCTRatioSpecified = true;
            cmoRipReqList.insertCmoRequest[0].requestedSupply.secondaryCTRatio = 1; //TDB

            return cmoRipReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterCMO_LXX_Request(WorkOrderType wot)
        {
            enterCmoRequestList cmoVolReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoVolReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoVolReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = wot.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberInstalled,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, 100, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.A)
            };

            return cmoVolReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterCMO_RPM_Request()
        {
            enterCmoRequestList cmoRpmReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoRpmReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoRpmReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.RPM.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberInstalled,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, 15, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.A)
            };

            return cmoRpmReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterCMO_DPM_Request()
        {
            enterCmoRequestList cmoDpmReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoDpmReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoDpmReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.DPM.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberInstalled,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, 0, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.D)
            };

            return cmoDpmReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterCMO_APM_Request()
        {
            enterCmoRequestList cmoDpmReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoDpmReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoDpmReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.APM.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberInstalled,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, 100, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.A)
            };

            return cmoDpmReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterCMO_INS_Request(enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus statusRequested)
        {
            enterCmoRequestList cmoInsReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoInsReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoInsReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.INS.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberWarehouseNotInstalled,
                    bidirectionalSupplyFlagSpecified = false,
                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, 100, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, statusRequested)
            };

            cmoInsReqList.insertCmoRequest[0].requestedSupply.sampleFrequencySpecified = true;
            cmoInsReqList.insertCmoRequest[0].requestedSupply.sampleFrequency = 15;
            cmoInsReqList.insertCmoRequest[0].requestedSupply.tsenSpecified = true;
            cmoInsReqList.insertCmoRequest[0].requestedSupply.tsen = _tsen;
            cmoInsReqList.insertCmoRequest[0].requestedSupply.primaryCTRatioSpecified = true;
            cmoInsReqList.insertCmoRequest[0].requestedSupply.primaryCTRatio = 1; //TDB
            cmoInsReqList.insertCmoRequest[0].requestedSupply.secondaryCTRatioSpecified = true;
            cmoInsReqList.insertCmoRequest[0].requestedSupply.secondaryCTRatio = 1; //TDB

            return cmoInsReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterCMO_RIM_Request()
        {
            enterCmoRequestList cmoRimReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoRimReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoRimReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.RIM.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberInstalled,

                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, 0, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.D)
            };

            return cmoRimReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterCMO_SPO_Request(int kParameterRequest)
        {
            enterCmoRequestList cmoSpoReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoSpoReqList.insertCmoRequest = new enterCmoRequestListInsertCmoRequest[1];

            cmoSpoReqList.insertCmoRequest[0] = new enterCmoRequestListInsertCmoRequest()
            {
                requestId = _requestId1,
                itemId = 0,
                workOrderTypeCode = WorkOrderType.SPO.GetDbValue(),
                executionNeedDate = DateTime.Now.AddHours(48),
                supplyPointId = _supplyPointId,
                reExecutionMask = _reExecutionMask,
                currentSupply = new enterCmoRequestListInsertCmoRequestCurrentSupply()
                {
                    meterSerialNumber = _meterSerialNumberInstalled,
                    bidirectionalSupplyFlagSpecified = false,

                },
                requestedSupply = GetEnterCmoRequestListInsertCmoRequestRequestedSupply(true, kParameterRequest, TariffCode.EDYB3FM.GetDbValue(), 31, 1, 1, false, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.A)
            };

            cmoSpoReqList.insertCmoRequest[0].requestedSupply.primaryCTRatioSpecified = true;
            cmoSpoReqList.insertCmoRequest[0].requestedSupply.primaryCTRatio = 1; //TDB
            cmoSpoReqList.insertCmoRequest[0].requestedSupply.secondaryCTRatioSpecified = true;
            cmoSpoReqList.insertCmoRequest[0].requestedSupply.secondaryCTRatio = 1; //TDB

            return cmoSpoReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string CancelEnterCMO_Request()
        {
            enterCmoRequestList cmoCancelReqList = new enterCmoRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
            };

            cmoCancelReqList.cancelCmoRequest = new enterCmoRequestListCancelCmoRequest[1];

            cmoCancelReqList.cancelCmoRequest[0] = new enterCmoRequestListCancelCmoRequest()
            {
                requestId = "8557a3e0-de14-407b-bae5-c1958f8af2cf",
                itemId = 1,
            };

            return cmoCancelReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterLoadProfileRequest()
        {
            enterLpRequestList lpReqList = new enterLpRequestList()
            {
                company = _companyName,
                requestListIdentifier = _requestListId,
                enterLpRequest = new enterLpRequestListEnterLpRequest[1]
            };

            lpReqList.enterLpRequest[0] = new enterLpRequestListEnterLpRequest()
            {
                itemId = 0,
                requestId = _requestId1,
                startDate = new DateTime(2019, 2, 5, 0, 0, 0),
                endDate = new DateTime(2019, 2, 8, 0, 0, 0),
                supplyPointId = _supplyPointId,
                energyType = new enterLpRequestListEnterLpRequestEnergyType[2] {
                    new enterLpRequestListEnterLpRequestEnergyType()
                    {
                        type = enterLpRequestListEnterLpRequestEnergyTypeType.A2
                    },
                    new enterLpRequestListEnterLpRequestEnergyType()
                    {
                        type = enterLpRequestListEnterLpRequestEnergyTypeType.R1
                    }
                }
            };

            return lpReqList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetEnterLoadProfileResponse()
        {
            enterLpResponseList lpResList = new enterLpResponseList()
            {
                company = _companyName,
                requestListIdentifier = _responseListId,
                responseStatus = enterLpResponseListResponseStatus.OK,
                informationAboutTheError = null,
                enterLpResponse = new enterLpResponseListEnterLpResponse[1]
            };

            lpResList.enterLpResponse[0] = new enterLpResponseListEnterLpResponse()
            {
                itemId = 0,
                replyId = _requestId1,
                result = enterLpResponseListEnterLpResponseResult.OK
            };

            return lpResList.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetPublishLoadProfile()
        {
            publishLpList lpPubList = new publishLpList()
            {
                company = _companyName,
                responseListIdentifier = _publishListId,
                currentDate = DateTime.Now.AddHours(-2),
                numberOfRecords = 2,
                publishLp = new publishLpListPublishLp[2]
            };

            lpPubList.publishLp[0] = new publishLpListPublishLp()
            {
                itemId = 0,
                energyType = publishLpListPublishLpEnergyType.A2,
                // TODO(Gabriele): add fields
            };

            lpPubList.publishLp[1] = new publishLpListPublishLp()
            {
                itemId = 1,
                energyType = publishLpListPublishLpEnergyType.R1,
                // TODO(Gabriele): add fields
            };

            return lpPubList.SerializeAsXml(Encoding.UTF8);
        }

        private static enterCmoRequestListInsertCmoRequestRequestedSupply GetEnterCmoRequestListInsertCmoRequestRequestedSupply(bool iBoundFlag, int iKParameter, string iTariffCode, int iMeterReadingDay, int iMeterReadingMonth, int iMeterReadingRecurrence, bool iBidirectionalFlag, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus iSupplyStatus)
        {
            return new enterCmoRequestListInsertCmoRequestRequestedSupply()
            {
                boundFlag = iBoundFlag,
                kParameterSpecified = true,
                kParameter = iKParameter,
                tariffCode = iTariffCode,
                meterReadingDay = iMeterReadingDay,
                meterReadingMonth = iMeterReadingMonth,
                meterReadingRecurrence = iMeterReadingRecurrence,
                bidirectionalSupplyFlagSpecified = true,
                bidirectionalSupplyFlag = iBidirectionalFlag,
                maxProducedPowerSpecified = iBidirectionalFlag,
                maxProducedPower = iBidirectionalFlag ? 0 : 9, //TBD
                supplyStatusSpecified = true,
                supplyStatus = iSupplyStatus,

                engagedPower = new enterCmoRequestListInsertCmoRequestRequestedSupplyEngagedPower()
                {
                    t1 = 3,
                    t2 = 3,
                    t3 = 3,
                    t4 = 3,
                    t5 = 3,
                    t6 = 3
                },
                availablePower = new enterCmoRequestListInsertCmoRequestRequestedSupplyAvailablePower()
                {
                    t1 = 3.5,
                    t2 = 3.5,
                    t3 = 3.5,
                    t4 = 3.5,
                    t5 = 3.5,
                    t6 = 3.5
                },
            };
        }
    }
}
