using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.EIP
{
    public class CommunicationsTraceBufferSettingsTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> CommunicationsTraceBufferSettingsSaveAndLoadData()
        {
            yield return new object[] { false, true };
            yield return new object[] { false, false };
            yield return new object[] { true, false };
            yield return new object[] { true, false };
        }

        [Theory, MemberData(nameof(CommunicationsTraceBufferSettingsSaveAndLoadData))]
        public void CommunicationsTraceBufferSettingsSaveAndLoadTest(bool useRandomValue, bool allChecked)
        {
            var context = TestContext;
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(context))
            {
                uow.Transactional(inTransaction =>
                {
                    var random = new Random();

                    Func<bool> AddItem = () =>
                    {
                        var add = useRandomValue ? random.Next(2) == 1 : allChecked;
                        return add;
                    };

                    CleanUpDbTables(uow, "M_MDMCFG");

                    var externalSystemItems = new List<MdmCommunicationsTraceExternalSystem>();
                    //if (AddItem()) externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.Reti);
                    //if (AddItem()) externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.MDMW);
                    //if (AddItem()) externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.MDMM);
                    //if (AddItem()) externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.MCDM);
                    if (AddItem()) externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.TerranovaHes);
                    if (AddItem()) externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.AtlanticaHes);
                    if (AddItem()) externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes);
                    if (AddItem()) externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.ZeccaHes);
                    if (AddItem()) externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.IBMHes);

                    var technologyItems = new List<MdmCommunicationsTraceTechnology>();
                    if (AddItem()) technologyItems.Add(MdmCommunicationsTraceTechnology.Queue);
                    //if (AddItem()) technologyItems.Add(MdmCommunicationsTraceTechnology.WebApi);
                    if (AddItem()) technologyItems.Add(MdmCommunicationsTraceTechnology.WebService);

                    var directionItems = new List<MdmCommunicationsTraceDirection>();
                    if (AddItem()) directionItems.Add(MdmCommunicationsTraceDirection.Incoming);
                    if (AddItem()) directionItems.Add(MdmCommunicationsTraceDirection.Outcoming);

                    var communicationStatusItems = new List<MdmCommunicationsTraceCommunicationStatus>();
                    if (AddItem()) communicationStatusItems.Add(MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred);
                    if (AddItem()) communicationStatusItems.Add(MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed);

                    var contentTypeItems = new List<MdmCommunicationsTraceContentType>();
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.CommandRequest);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.Commissioning);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.CustomerManagementOrder);
                    //if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.CommandOutcome);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.FirmwareAlignment);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.DeviceKey);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.LoadProfile);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.LowVoltageNetwork);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.MasterfilesDevice);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.MasterfilesSupplyPoint);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.MasterfilesOperator);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.MasterfilesOperationalUnit);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.MastefilesSupplyPointDevice);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.HesProtocolsEnabled);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.Reading);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.ReadingOrder);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.UnplannedWorkOrder);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.VoltageInterruption);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.VoltageVariation);
                    //if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.WorkForceOrderOutcome);
                    if (AddItem()) contentTypeItems.Add(MdmCommunicationsTraceContentType.Other);

                    var communicationTypeForQueueTechnologyItems = new List<MdmCommunicationsTraceCommunicationTypeForQueueTechnology>();
                    if (AddItem()) communicationTypeForQueueTechnologyItems.Add(MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request);
                    if (AddItem()) communicationTypeForQueueTechnologyItems.Add(MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response);
                    if (AddItem()) communicationTypeForQueueTechnologyItems.Add(MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish);

                    var settings = new MdmTracesSettings();
                    var internalCommunicationsSettings = settings.InternalCommunications;

                    internalCommunicationsSettings.ExternalSystemSettings.AddRange(externalSystemItems);
                    internalCommunicationsSettings.TechnologySettings.AddRange(technologyItems);
                    internalCommunicationsSettings.DirectionSettings.AddRange(directionItems);
                    internalCommunicationsSettings.CommunicationStatusSettings.AddRange(communicationStatusItems);
                    internalCommunicationsSettings.ContentTypeSettings.AddRange(contentTypeItems);
                    internalCommunicationsSettings.CommunicationTypeForQueueTechnologySettings.AddRange(communicationTypeForQueueTechnologyItems);

                    uow.Framework.SaveTracesSettings(settings, MdmConstants.AllHostsId);

                    var loadedSettings = uow.Framework.TryLoadTracesSettings()?.TracesSettings;
                    var loadedInternalCommunicationsSettings = loadedSettings.InternalCommunications;

                    Assert.Equal(loadedInternalCommunicationsSettings.ExternalSystemSettings, internalCommunicationsSettings.ExternalSystemSettings);
                    Assert.Equal(loadedInternalCommunicationsSettings.TechnologySettings, internalCommunicationsSettings.TechnologySettings);
                    Assert.Equal(loadedInternalCommunicationsSettings.DirectionSettings, internalCommunicationsSettings.DirectionSettings);
                    Assert.Equal(loadedInternalCommunicationsSettings.CommunicationStatusSettings, internalCommunicationsSettings.CommunicationStatusSettings);
                    Assert.Equal(loadedInternalCommunicationsSettings.ContentTypeSettings, internalCommunicationsSettings.ContentTypeSettings);
                    Assert.Equal(loadedInternalCommunicationsSettings.CommunicationTypeForQueueTechnologySettings, internalCommunicationsSettings.CommunicationTypeForQueueTechnologySettings);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
