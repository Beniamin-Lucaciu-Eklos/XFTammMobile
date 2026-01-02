using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.TammMobile
{
    public partial class TammMobileOutcomeV1Builder
    {
        public TammMobileOutcomeV1Builder(TrnDtoSettings dtoSettings)
        {
            DtoSettings = dtoSettings;
            Value = new List<TammMobileActivityOutcomeV1>();
        }

        public List<TammMobileActivityOutcomeV1> Value { get; }

        public TrnDtoSettings DtoSettings { get; }

        public static implicit operator List<TammMobileActivityOutcomeV1>(TammMobileOutcomeV1Builder builder) => builder.Value;

        public TammMobileOutcomeV1Builder BuildOutcomeForEnelSecondGenerationDevice(
            string activityCode,
            TammMobileActivityResult result,
            DateTime? currentReadingsTimestamp = null,
            DateTime? lastBillingReadingsTimestamp = null,
            string deviceSerialNumber = null,
            string supplyPointCode = SampleStorage.TammMobileOutcome.SampleSupplyPointCode,
            string deviceId = SampleStorage.TammMobileOutcome.SampleEnelDeviceId,
            string swVersion = SampleStorage.TammMobileOutcome.SampleEnelSwVersion,
            string hwVersion = SampleStorage.TammMobileOutcome.SampleEnelHwVersion,
            string swFixedVersion = SampleStorage.TammMobileOutcome.SampleEnelSwFixedVersion,
            string swVersion2 = SampleStorage.TammMobileOutcome.SampleEnelApp2SwVersion)
        {
            DateTime dtNow = DateTime.Now;

            var activityOutcome = new TammMobileActivityOutcomeV1();
            activityOutcome.ActivityCode = activityCode;
            activityOutcome.ExecutionTimestamp = dtNow;
            activityOutcome.Result = (int)result;

            TammMobileDeviceCurrentReadingsV1 currentReadings = null;
            if (currentReadingsTimestamp.HasValue)
            {
                currentReadings = new TammMobileDeviceCurrentReadingsV1
                {
                    Timestamp = currentReadingsTimestamp.Value,
                    ActiveEnergy = 1,
                    ActiveEnergyOutput = 2,
                    ActiveEnergyOutputT1 = 3,
                    ActiveEnergyOutputT2 = 4,
                    ActiveEnergyOutputT3 = 5,
                    ActiveEnergyOutputT4 = 6,
                    ActiveEnergyOutputT5 = 7,
                    ActiveEnergyOutputT6 = 8,
                    ActiveEnergyT1 = 9,
                    ActiveEnergyT2 = 10,
                    ActiveEnergyT3 = 11,
                    ActiveEnergyT4 = 12,
                    ActiveEnergyT5 = 13,
                    ActiveEnergyT6 = 14,
                    ActivePeakPower = 15,
                    ActivePeakPowerOutput = 16,
                    ActivePeakPowerOutputT1 = 17,
                    ActivePeakPowerOutputT2 = 18,
                    ActivePeakPowerOutputT1Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT2Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT3 = 19,
                    ActivePeakPowerOutputT3Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT4 = 20,
                    ActivePeakPowerOutputT4Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT5 = 21,
                    ActivePeakPowerOutputT5Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT6 = 22,
                    ActivePeakPowerOutputT6Timestamp = DateTime.Now,
                    ActivePeakPowerOutputTimestamp = DateTime.Now,
                    ActivePeakPowerT1 = 23,
                    ActivePeakPowerT1Timestamp = DateTime.Now,
                    ActivePeakPowerT2 = 24,
                    ActivePeakPowerT2Timestamp = DateTime.Now,
                    ActivePeakPowerT3 = 25,
                    ActivePeakPowerT3Timestamp = DateTime.Now,
                    ActivePeakPowerT4 = 26,
                    ActivePeakPowerT4Timestamp = DateTime.Now,
                    ActivePeakPowerT5 = 27,
                    ActivePeakPowerT5Timestamp = DateTime.Now,
                    ActivePeakPowerT6 = 28,
                    ActivePeakPowerT6Timestamp = DateTime.Now,
                    ActivePeakPowerTimestamp = DateTime.Now,
                    ReactiveEnergy = 29,
                    ReactiveEnergyOutput = 30,
                    ReactiveEnergyOutputT1 = 31,
                    ReactiveEnergyOutputT2 = 32,
                    ReactiveEnergyOutputT3 = 33,
                    ReactiveEnergyOutputT4 = 34,
                    ReactiveEnergyOutputT5 = 35,
                    ReactiveEnergyOutputT6 = 36,
                    ReactiveEnergyT1 = 37,
                    ReactiveEnergyT2 = 38,
                    ReactiveEnergyT3 = 39,
                    ReactiveEnergyT4 = 40,
                    ReactiveEnergyT5 = 41,
                    ReactiveEnergyT6 = 42,
                };
            }

            TammMobileDeviceBillingReadingsV1 lastBillingReadings = null;
            if (lastBillingReadingsTimestamp.HasValue)
            {
                lastBillingReadings = new TammMobileDeviceBillingReadingsV1
                {
                    Timestamp = lastBillingReadingsTimestamp.Value,
                    ActiveEnergy = 11,
                    ActiveEnergyOutput = 12,
                    ActiveEnergyOutputT1 = 13,
                    ActiveEnergyOutputT2 = 14,
                    ActiveEnergyOutputT3 = 15,
                    ActiveEnergyOutputT4 = 16,
                    ActiveEnergyOutputT5 = 17,
                    ActiveEnergyOutputT6 = 18,
                    ActiveEnergyT1 = 19,
                    ActiveEnergyT2 = 110,
                    ActiveEnergyT3 = 111,
                    ActiveEnergyT4 = 112,
                    ActiveEnergyT5 = 113,
                    ActiveEnergyT6 = 114,
                    ActivePeakPower = 115,
                    ActivePeakPowerOutput = 116,
                    ActivePeakPowerOutputT1 = 117,
                    ActivePeakPowerOutputT2 = 118,
                    ActivePeakPowerOutputT1Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT2Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT3 = 119,
                    ActivePeakPowerOutputT3Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT4 = 120,
                    ActivePeakPowerOutputT4Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT5 = 121,
                    ActivePeakPowerOutputT5Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT6 = 122,
                    ActivePeakPowerOutputT6Timestamp = DateTime.Now,
                    ActivePeakPowerOutputTimestamp = DateTime.Now,
                    ActivePeakPowerT1 = 123,
                    ActivePeakPowerT1Timestamp = DateTime.Now,
                    ActivePeakPowerT2 = 124,
                    ActivePeakPowerT2Timestamp = DateTime.Now,
                    ActivePeakPowerT3 = 125,
                    ActivePeakPowerT3Timestamp = DateTime.Now,
                    ActivePeakPowerT4 = 126,
                    ActivePeakPowerT4Timestamp = DateTime.Now,
                    ActivePeakPowerT5 = 127,
                    ActivePeakPowerT5Timestamp = DateTime.Now,
                    ActivePeakPowerT6 = 128,
                    ActivePeakPowerT6Timestamp = DateTime.Now,
                    ActivePeakPowerTimestamp = DateTime.Now,
                    ReactiveEnergy = 129,
                    ReactiveEnergyOutput = 130,
                    ReactiveEnergyOutputT1 = 131,
                    ReactiveEnergyOutputT2 = 132,
                    ReactiveEnergyOutputT3 = 133,
                    ReactiveEnergyOutputT4 = 134,
                    ReactiveEnergyOutputT5 = 135,
                    ReactiveEnergyOutputT6 = 136,
                    ReactiveEnergyT1 = 137,
                    ReactiveEnergyT2 = 138,
                    ReactiveEnergyT3 = 139,
                    ReactiveEnergyT4 = 140,
                    ReactiveEnergyT5 = 141,
                    ReactiveEnergyT6 = 142,
                };
            }

            activityOutcome.DeviceData = new TammMobileActivityDeviceDataV1();
            activityOutcome.DeviceData.Data = new TammMobileDeviceDataV1
            {
                CurrentReadings = currentReadings,
                LastBillingReadings = lastBillingReadings,
            };

            activityOutcome.DeviceData.Parameters = new TammMobileDeviceParametersV1();

            activityOutcome.DeviceData.Parameters.ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
            {
                Format = TammMobileStatusWordStringRawContentFormat.Enel,
                Value = "0000000000000000",
            };
            activityOutcome.DeviceData.Parameters.ExtendedStatusWord2 = new TammMobileStatusWordStringRawContentV1()
            {
                Format = TammMobileStatusWordStringRawContentFormat.Enel,
                Value = "1000000000000000",
            };
            activityOutcome.DeviceData.Parameters.ExtendedStatusWord3 = new TammMobileStatusWordStringRawContentV1()
            {
                Format = TammMobileStatusWordStringRawContentFormat.Enel,
                Value = "0000000000000001",
            };
            activityOutcome.DeviceData.Parameters.StatusWord = new TammMobileStatusWordStringRawContentV1()
            {
                Format = TammMobileStatusWordStringRawContentFormat.Enel,
                Value = "000000000",
            };
            activityOutcome.DeviceData.Parameters.DeviceId = deviceId;
            activityOutcome.DeviceData.Parameters.SwVersion = swVersion;
            activityOutcome.DeviceData.Parameters.HwVersion = hwVersion;
            activityOutcome.DeviceData.Parameters.SwVersion2 = swVersion2;
            activityOutcome.DeviceData.Parameters.FixedSwVersion = swFixedVersion;
            activityOutcome.DeviceData.Parameters.SerialNumber = deviceSerialNumber;
            activityOutcome.DeviceData.Parameters.SupplyPointCode = supplyPointCode;

            var tammMobileDeviceCommunications = new List<TammMobileDeviceCommunicationV1>();
            tammMobileDeviceCommunications.Add(new TammMobileDeviceCommunicationV1()
            {
                RequestRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                {
                    Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                    Value = "Bundle[{K2_BUNDLE=Bundle[{FIELD_K2=MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==}], JWT_TOKEN=eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTg4NDE1MDA1LCJpYXQiOjE1ODQwOTUwMDV9.Q09bucnivqQBnr-kVuqj-a1gVsf9E0RjbJrAdKjjQegfF3bbkqLBBWhKYl-VMhD4U9q_eKtdC8WesQ-0fzW1glp-npSyTGNNcKa4Hi-GwAIzSiB4ItCo48gt5-fEtGW0F9UOWPxptMjVy9kpUBlBbrGlmBQaWysn4lxsoNbvjvufmZHTjo3sAYb6dKS_Bsyg9wHhWOaanBKlu09Rjpvi_lbmWeDKRnMwSjSP3542w27ZFKxtIrWK8xOe_WvJs0yBzO5WjHlh1mGn_McEman_yuCBav3MMxcm-8Djk7XGERHlNtQCL1B1ZkuXdDJDg7iQeWmrLGqahqtf_yUl9Rp8HLvogsK0vuB49UucmhjfVBw9B8E-sOV8lPcIFVX4U5JsSTEfdNyxxG07hVxBvfTM1tFSkl_9TMwZEnpkvh_ulocjwe1RdhELDxbANMeRr38-IcOomq1A6WGLRMThmIgQJOhTDZVja1P-eUBp0M504S2cvJD4ymR2ie7MHys1UGYdlaIuPtgBab2CUi_rvw525b2n78YZA5KwgT_A9GCM94dLrlhEQ_MdLPCNSMxMak2sxV4UdXEiTloSIA5iwrRh1tUKLJV5I-OWewVsfrxLf4SDj6SNcxDtiPF5rfIhipEP8-stE89o4BK5xTV1zEfWkUclWhx_aOn4dWpv0olQqnA, COMMAND=RIM, METER_EXT=Bundle[{METER_SERIAL_NUMBER=14091854, METER_CODE=08T4E5A24}], SEND_DATA_TO=eu.terranovasoftware.tammmobile.enel.smpr.receiver}]",
                },
                ResponseRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                {
                    Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                    Value = "Bundle[mParcelledData.dataSize=532]",
                }
            });
            activityOutcome.DeviceCommunicationSession = new TammMobileDeviceCommunicationSessionV1()
            {
                Protocol = TammMobileDeviceProtocolKind.EnelSmpr,
                DeviceCommunications = tammMobileDeviceCommunications,
            };

            Value.Add(activityOutcome);

            return this;
        }
    }
}
