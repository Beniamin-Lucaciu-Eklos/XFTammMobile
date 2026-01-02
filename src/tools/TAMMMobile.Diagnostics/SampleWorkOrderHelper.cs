using Android.OS;
using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TAMMMobile.Diagnostics
{
    public static class SampleWorkOrderHelper
    {
        public static Bundle BuildSampleDirectOutcomingBundle(string activityCode, string workOrderCode, string serialNumber = "16T9M5C2416614888")
        {
            const string WFMCode = "fewew34rf34f3434c4crt3cf34cfc34cf34!2132133z21?==818w2110";
            TammMobileWorkOrderV1 workOrder;
            //string supplyPointCode = "IT001E74438053";
            string supplyPointCode = null;
            string userNameFromWFA = "gblasini";
            string passwordFromWFA = "Terranova89!";
            string externalCompanyCode = "0025";
            uint? allowancePowerFromWFA = null;
            serialNumber = "08T4E5A2414091854";

            //userName = "e.granata";
            //password = "Terranova!1";

            allowancePowerFromWFA = 655000;
            externalCompanyCode = "0025";
            //string json = "{'ActivityCodes':null,'Device':{'SecurityKeys':{'Token':'eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTc1ODc5ODY3LCJpYXQiOjE1NzUwMTU4Njd9.gNnULpzLQgKSOFgn5VdNFgdHhL6Z3YBO3lgxwmA11nYqGvgLetRlLQNGLb0d-A9hrC0mbsqhkMEjZWOMYC0PLKfkb8pkSZT-SZQ7OkFc_yhK9DM4EdVQ39OiCqnUjrKB2_k7AOoLDQiHJN7OoQGX0Jz18YdXppNmqM_t-tApp_clMYXsMaLeXLSjGss2ZcB0W9wJjtxNVdPxONd5tWD9vxA7cG83YujExKSeBnEyT47UtmOKZ7d8dVfBFwAFsWkYkB52Iv8ZhlEyz0-WAFVUbF9fPyr03BA3i1RRI8CIQGAJcLHKuSasTJbYhOuT2u-l8XpwEUkEnsFWWJItFAHl_CAf7HvkpbOqHRZBP6JLnfVnXQ_ZyEIS1JhVRA9cnyS5jQXG6qnDMnKdV_eyetwi3DWq_RdLhqujheBq-kckDM9p9nhWGomqA0HZswvcw-cmPcaULAgIacjMaNAEnK3R_-TeAyEDsi0mBlN3VlgUDRKn90HK3MwO4s-t4e87SQV4qfkeETwfIj3KOwRn66mDVF_Ar8LQx98XuPMd_MnuIJqqspkiAnkUZFm0bPQEUvOFjUeeUIsN8nwWsRC3erJlmV1gEsro3TC86KIacxEMDZ3wC25k29-46QeHbU8sMRDyFc9KHFdYxcsuMtQenxa0Bc4qvBB593tnUjSdLVWF-2o','InstallerKey':'MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==','ManagementKey':null,'Password':null},'Service':0,'ModelCode':null,'SerialNumber':'16T9M5C2416614888','HesProtocolCode':'','RemoteReadingId':''},'ExecutionData':null,'AdditionalDevice':{'SecurityKeys':{'Token':'eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTc1ODc5ODY3LCJpYXQiOjE1NzUwMTU4Njd9.gNnULpzLQgKSOFgn5VdNFgdHhL6Z3YBO3lgxwmA11nYqGvgLetRlLQNGLb0d-A9hrC0mbsqhkMEjZWOMYC0PLKfkb8pkSZT-SZQ7OkFc_yhK9DM4EdVQ39OiCqnUjrKB2_k7AOoLDQiHJN7OoQGX0Jz18YdXppNmqM_t-tApp_clMYXsMaLeXLSjGss2ZcB0W9wJjtxNVdPxONd5tWD9vxA7cG83YujExKSeBnEyT47UtmOKZ7d8dVfBFwAFsWkYkB52Iv8ZhlEyz0-WAFVUbF9fPyr03BA3i1RRI8CIQGAJcLHKuSasTJbYhOuT2u-l8XpwEUkEnsFWWJItFAHl_CAf7HvkpbOqHRZBP6JLnfVnXQ_ZyEIS1JhVRA9cnyS5jQXG6qnDMnKdV_eyetwi3DWq_RdLhqujheBq-kckDM9p9nhWGomqA0HZswvcw-cmPcaULAgIacjMaNAEnK3R_-TeAyEDsi0mBlN3VlgUDRKn90HK3MwO4s-t4e87SQV4qfkeETwfIj3KOwRn66mDVF_Ar8LQx98XuPMd_MnuIJqqspkiAnkUZFm0bPQEUvOFjUeeUIsN8nwWsRC3erJlmV1gEsro3TC86KIacxEMDZ3wC25k29-46QeHbU8sMRDyFc9KHFdYxcsuMtQenxa0Bc4qvBB593tnUjSdLVWF-2o','InstallerKey':null,'ManagementKey':null,'Password':null},'Service':0,'ModelCode':null,'SerialNumber':null,'HesProtocolCode':null,'RemoteReadingId':null},'AdditionalExecutionData':{'ProgrammingParameters':{'SupplyPointCode':'IT250E04047084','PrimaryElementRatioTransformer':125,'SecondaryElementRatioTransformer':5,'EngagedPowerT1':100000,'EngagedPowerT2':100000,'EngagedPowerT3':100000,'EngagedPowerT4':100000,'EngagedPowerT5':100000,'EngagedPowerT6':100000,'AvailablePowerT1':100000,'AvailablePowerT2':100000,'AvailablePowerT3':100000,'AvailablePowerT4':100000,'AvailablePowerT5':100000,'AvailablePowerT6':100000,'AllowancePower':null,'DisconnectableSupply':false,'BidirectionalSupply':false,'ReductionFactor':100,'SupplyStatus':null,'TariffCode':'EDYM3FM','MaximumProducedPower':null},'ReadingParameters':null},'Id':'fUkAQUFdTXZULiEdIRQ1KwI6DzA0','CompanyId':'fUkAQRE-MAkqICkkNQ','ExternalCompanyCode':'0025','ExternalId':'LA19033892','ExternalActivityCode':'EV1-MC1-C - EL Modifica Fornitura-Lavoro Complesso','Code':'Substitution','SupplyPointCode':'IT250E04047084','Service':0}";
            //workOrder = json.DeserializeJson<TammMobileWorkOrderV1>(TrnDtoSettings.Default);

            workOrder = BuildSampleWorkOrder(activityCode, workOrderCode, externalCompanyCode, supplyPointCode, serialNumber, false);

            string protocolCode;

            if (workOrder.Device != null)
            {
                protocolCode = workOrder.Device.HesProtocolCode;
                //allowancePower = workOrder.ExecutionData?.ProgrammingParameters?.AllowancePower;
            }
            else if (workOrder.AdditionalDevice != null)
            {
                protocolCode = workOrder.AdditionalDevice.HesProtocolCode;
                //allowancePower = workOrder.AdditionalExecutionData?.ProgrammingParameters?.AllowancePower;
            }
            else
            {
                protocolCode = null;
                //allowancePower = null;
            }

            var incomingData = new AppToAppIncomingData(WorkForceActivityOrigin.AppToApp)
            {
                WFMCode = WFMCode,
                UserName = userNameFromWFA,
                Password = passwordFromWFA,
                ExternalCompanyId = externalCompanyCode,
                RawContent = Encoding.UTF8.GetBytes(workOrder.SerializeAsJson(TrnJsonSettings.Default)),
                SerialNumber = serialNumber,
                HesProtocolCode = protocolCode,
                AllowancePower = allowancePowerFromWFA,
                ActivityCode = activityCode,
                WorkOrder = workOrder,
            };

            Bundle incomingBundle = BuildIncomingApp2AppBundle(incomingData);
            return incomingBundle;
        }

        private static TammMobileWorkOrderV1 BuildSampleWorkOrder(string activityCode, string workOrderCode, string externalCompanyCode, string supplyPointCode, string serialNumber, bool isSemiDirect)
        {
            //json = "{'Id':null,'CompanyId':null,'ExternalCompanyCode':'0025','ExternalId':'ODL - 163123 - E','ExternalActivityCode':'MIS001','Code':'Installation','SupplyPointCode':'IT001E74438053','Service':0,'Device':{'ModelCode':null,'SerialNumber':'"+ $"{serialNumber}" +"','ProtocolCode':null,'RemoteReadingId':null,'SecurityKeys':{'Token':'KAAOHQ8qGi4jBigyOTEsSAMQDQYkAytyDywrVyUgFSEbOg5MQwgADRYLNSgFBA88PjApQAUPLhIFIAsrORE9N30wLQIENyEvGyYIDhQFMR5_ND4kFSMDHl4jISscEj0oJDYuMFwjLRZYIiY0XwUPI3RXIEZUVBIUDl0hA1ogDU0AKx4dOjhKAQk3AxBaLFIOKQsQQTIFMiMzJwoMXCAfPQgaAEYLBgMRJxYSWQAMSEsdDBwdLzsLHicuKkxUZg1LGRB1O1svPjEPPTsvPhM2OC4mN0YnXT0rAiFaO11mAwgpDXJAWQERGANbUwcgAFwpPjQvNwsmAQo0WggKWHkjPD1ONjc1ND0iOUJbCSosEhJ0KyAtDh8TNCINNg8leQ4IDzMTHVw6VB0iFgwlBRogAxsNcBMfXDEKHwA1GSIuIwEKOwwjXBsLMScqVVBfMisbGRA-TVwiTn8JBzYvKBgjSQo8ICVAKiYGBAAwIwooUy0ZCgw4QBk8HRQsNyIPHAJJPTA-J1QlKQM9V1IyFS8RNmArEEEaFDdyCDobGDkhBiwsCD4FJgEdFzQ5GwszCgBUEjV3IC4aMygHKi8mGx4iFnpAFjBAJi5_ORUAUDUKKgEqKAkGIz4NKz87ITs0AwQxLB8-HAIVFTZdLFMkIQAXTQVJPD4pIksIPzdRJgAjMjJ9NxIgXAUSBjomLw8IEyAzIyYGJx5dIy8qH1cwBnJdFic2FhEjBTMKKl89EgcAAQgvTnMlHB82EV4jDwcKLRAfdUB0OVoZDSomKjMpL34AHg9OPSwUISl_DVw9VloCCxZ5Pi06PwNAKTg3Dgw2IhYuYDJzQAoENR0LDSALCHsKMy8RfRJUAgkvBDAMDTkyPEAFPQJYODpUHx4AUAMvDwQ_NCh1EzsdHxMCDDoROSksDCgQdD8DCC4RGxg4BzUpKEkMIQMDKzsQJDtcVA8eIyAxIzw8GV0 - FTAhHgpZIQ8TGjcgHh4oNBcLDSchPlQKDBwkSzMDPQsOMQMYCS9eCDASBS4rBiobNyE6A08zXycTFzxJABZALDARKAg4CSU','InstallerKey':null,'ManagementKey':null,'Password':null}},'ExecutionData':{'ProgrammingParameters':{'SupplyPointCode':'IT001E74438053','PrimaryElementRatioTransformer':'3000','SecondaryElementRatioTransformer':'3500','EngagedPowerT1':3000,'EngagedPowerT2':null,'EngagedPowerT3':null,'EngagedPowerT4':null,'EngagedPowerT5':null,'EngagedPowerT6':null,'AvailablePowerT1':3300,'AvailablePowerT2':null,'AvailablePowerT3':null,'AvailablePowerT4':null,'AvailablePowerT5':null,'AvailablePowerT6':null,'AllowancePower':null,'SupplyId':'000000000','DisconnectableSupply':true,'BidirectionalSupply':false,'ReductionFactor':100,'SupplyStatus':null},'ReadingParameters':null},'AdditionalDevice':{'ModelCode':null,'SerialNumber':null,'ProtocolCode':null,'RemoteReadingId':null,'SecurityKeys':{'Token':null,'InstallerKey':null,'ManagementKey':null,'Password':null}},'AdditionalExecutionData':null}";

            var workOrder = BuildWorkOrderWithHeaders(workOrderCode, externalCompanyCode, supplyPointCode);

            var deviceSecurityKeys = BuildDeviceSecurityKeys(true);

            //var activityParameters = incoming.GetActivityParameters();

            if (workOrderCode == MdmWorkOrderCode.Substitution
                || workOrderCode == MdmWorkOrderCode.SubstitutionWithoutReprogramming
                || workOrderCode == MdmWorkOrderCode.Shifting)
            {
                if (activityCode == MdmWorkOrderCode.Installation)
                {
                    workOrder.AdditionalDevice = BuildWorkOrderDevice(serialNumber, deviceSecurityKeys);
                    workOrder.AdditionalExecutionData = new TammMobileWorkOrderExecutionDataV1
                    {
                        ProgrammingParameters = BuildWorkOrderParameters(supplyPointCode, isSemiDirect),
                        ReadingParameters = null,
                    };
                }
                else
                {
                    workOrder.Device = BuildWorkOrderDevice(serialNumber, deviceSecurityKeys);
                    workOrder.ExecutionData = new TammMobileWorkOrderExecutionDataV1
                    {
                        ProgrammingParameters = BuildWorkOrderParameters(supplyPointCode, isSemiDirect),
                        ReadingParameters = null,
                    };
                }
            }
            else if (workOrderCode == MdmWorkOrderCode.Installation || workOrderCode == MdmWorkOrderCode.EmergencySubstitution)
            {
                workOrder.AdditionalDevice = BuildWorkOrderDevice(serialNumber, deviceSecurityKeys);
                workOrder.AdditionalExecutionData = new TammMobileWorkOrderExecutionDataV1
                {
                    ProgrammingParameters = BuildWorkOrderParameters(supplyPointCode, isSemiDirect),
                    ReadingParameters = null,
                };
            }
            else
            {
                workOrder.Device = BuildWorkOrderDevice(serialNumber, deviceSecurityKeys);
                workOrder.ExecutionData = new TammMobileWorkOrderExecutionDataV1
                {
                    ProgrammingParameters = BuildWorkOrderParameters(supplyPointCode, isSemiDirect),
                    ReadingParameters = null,
                };
            }

            return workOrder;
        }

        private static TammMobileWorkOrderV1 BuildWorkOrderWithHeaders(string code, string externalCompanyCode, string supplyPointCode)
        {
            var workOrder = new TammMobileWorkOrderV1
            {
                Id = null,
                CompanyId = null,
                ExternalCompanyCode = externalCompanyCode,
                ExternalId = "ODL - 163123 - E",
                ExternalActivityCode = "MIS001",
                Code = code,
                SupplyPointCode = supplyPointCode,
                Service = Terranova.EIP.Plugin.MDM.Abstractions.MdmServiceKind.Electric,
            };

            return workOrder;
        }

        private static TammMobileDeviceSecurityKeysV1 BuildDeviceSecurityKeys(bool withInstallerKey)
        {
            var deviceSecurityKeys = new TammMobileDeviceSecurityKeysV1
            {
                Token = "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTg4NDE1MDA1LCJpYXQiOjE1ODQwOTUwMDV9.Q09bucnivqQBnr-kVuqj-a1gVsf9E0RjbJrAdKjjQegfF3bbkqLBBWhKYl-VMhD4U9q_eKtdC8WesQ-0fzW1glp-npSyTGNNcKa4Hi-GwAIzSiB4ItCo48gt5-fEtGW0F9UOWPxptMjVy9kpUBlBbrGlmBQaWysn4lxsoNbvjvufmZHTjo3sAYb6dKS_Bsyg9wHhWOaanBKlu09Rjpvi_lbmWeDKRnMwSjSP3542w27ZFKxtIrWK8xOe_WvJs0yBzO5WjHlh1mGn_McEman_yuCBav3MMxcm-8Djk7XGERHlNtQCL1B1ZkuXdDJDg7iQeWmrLGqahqtf_yUl9Rp8HLvogsK0vuB49UucmhjfVBw9B8E-sOV8lPcIFVX4U5JsSTEfdNyxxG07hVxBvfTM1tFSkl_9TMwZEnpkvh_ulocjwe1RdhELDxbANMeRr38-IcOomq1A6WGLRMThmIgQJOhTDZVja1P-eUBp0M504S2cvJD4ymR2ie7MHys1UGYdlaIuPtgBab2CUi_rvw525b2n78YZA5KwgT_A9GCM94dLrlhEQ_MdLPCNSMxMak2sxV4UdXEiTloSIA5iwrRh1tUKLJV5I-OWewVsfrxLf4SDj6SNcxDtiPF5rfIhipEP8-stE89o4BK5xTV1zEfWkUclWhx_aOn4dWpv0olQqnA",
                InstallerKey = withInstallerKey ? "MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==" : null,
                ManagementKey = null,
                Password = null,
            };

            return deviceSecurityKeys;
        }

        private static TammMobileWorkOrderProgrammingParametersV1 BuildWorkOrderParameters(string supplyPointCode, bool isSemiDirect)
        {
            uint? engagedPowerStartValue = (uint?)(isSemiDirect ? 33001 : 3001);
            uint? availablePowerStartValue = (uint?)(isSemiDirect ? 3301 : 3301);

            var programmingParameters = new TammMobileWorkOrderProgrammingParametersV1
            {
                SupplyPointCode = supplyPointCode,
                PrimaryElementRatioTransformer = 126,
                SecondaryElementRatioTransformer = 6,
                EngagedPowerT1 = engagedPowerStartValue,
                EngagedPowerT2 = engagedPowerStartValue++,
                EngagedPowerT3 = engagedPowerStartValue++,
                EngagedPowerT4 = engagedPowerStartValue++,
                EngagedPowerT5 = engagedPowerStartValue++,
                EngagedPowerT6 = engagedPowerStartValue++,
                AvailablePowerT1 = 3301,
                AvailablePowerT2 = 3302,
                AvailablePowerT3 = 3303,
                AvailablePowerT4 = 3304,
                AvailablePowerT5 = 3305,
                AvailablePowerT6 = 3306,
                AllowancePower = null,
                DisconnectableSupply = true,
                BidirectionalSupply = true,
                ReductionFactor = 100,
                SupplyStatus = null,
                TariffCode = "EDYB3FM",
                DeviceDisplayCustomMessages = new List<string>(new string[] { "message 1", "message 2", "message 3", "message 4", "message 5" }),
                Tsen = 255
            };

            return programmingParameters;
        }

        private static TammMobileWorkOrderDeviceV1 BuildWorkOrderDevice(string serialNumber, TammMobileDeviceSecurityKeysV1 deviceSecurityKeys)
        {
            var device = new TammMobileWorkOrderDeviceV1
            {
                ModelCode = null,
                SerialNumber = serialNumber,
                HesProtocolCode = null,
                RemoteReadingId = null,
                SecurityKeys = deviceSecurityKeys,
            };

            return device;
        }

        private static Bundle BuildIncomingApp2AppBundle(AppToAppIncomingData incomingData)
        {
            Bundle app2AppIncomingDataBundle = new Bundle();

            if (incomingData == null)
                return null;

            Bundle bundleSecurity = new Bundle();
            bundleSecurity.PutString("WFM_CODE", incomingData.WFMCode);
            bundleSecurity.PutString("USERNAME", incomingData.UserName);
            bundleSecurity.PutString("PASSWORD", incomingData.Password);
            bundleSecurity.PutString("EXTERNAL_COMPANY_CODE", incomingData.ExternalCompanyId);
            app2AppIncomingDataBundle.PutBundle("SECURITY", bundleSecurity);

            Bundle bundleWorkOrder = new Bundle();
            bundleWorkOrder.PutByteArray("RAW_CONTENT", incomingData.RawContent);
            bundleWorkOrder.PutString("ACTIVITY_CODE", incomingData.ActivityCode);
            app2AppIncomingDataBundle.PutBundle("WORK_ORDER", bundleWorkOrder);

            Bundle bundleDevice = new Bundle();
            bundleDevice.PutString("SERIAL_NUMBER", incomingData.SerialNumber);
            bundleDevice.PutString("HES_PROTOCOL_CODE", incomingData.HesProtocolCode);
            app2AppIncomingDataBundle.PutBundle("DEVICE", bundleDevice);

            Bundle bundleProgrammingParameters = new Bundle();
            bundleProgrammingParameters.PutInt("ALLOWANCE_POWER", Convert.ToInt32(incomingData.AllowancePower));
            app2AppIncomingDataBundle.PutBundle("PROGRAMMING_PARAMETERS", bundleProgrammingParameters);

            return app2AppIncomingDataBundle;
        }
    }
}