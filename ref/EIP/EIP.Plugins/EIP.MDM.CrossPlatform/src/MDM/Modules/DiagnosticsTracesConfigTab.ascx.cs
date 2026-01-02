using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class DiagnosticsTracesConfigTab : UserControlBase
    {
        public override void Inizialize()
        {
            try
            {
                LoadInternalCommunications();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        private void LoadInternalCommunications()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Model.Common.EIPEnvironment.IDNs[0]);

            pnlDiagnosticsTracesConfigLoadError.Visible = false;

            MdmTracesInternalCommunicationsSettings settings = null;
            
            using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
            {
                var tracesSettingsOutcome = uow.Framework.TryLoadTracesSettings();

                settings = tracesSettingsOutcome?.TracesSettings?.InternalCommunications;

                if (tracesSettingsOutcome.OutcomeIsFalseForGenericError || tracesSettingsOutcome.OutcomeIsFalseForDeserializeError)
                {
                    ShowErrorForDiagnosticTraceTab();
                }
            }

            SetDiagnosticsTracesConfigEnabledChecked(settings);

            SetExternalSystemItemsChecked(settings);

            SetTechnologyItemsChecked(settings);

            SetCommunicationTypeForQueueTechnologyItemsChecked(settings);

            SetDirectionItemsChecked(settings);

            SetCommunicationStatusItemsChecked(settings);

            SetContentTypeItemsChecked(settings);

            SetSelectAllChecked();

            ValidateForm();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

                CreateTracesSettings(context);

                var applyDelay = MdmCoreOperationsVirtualServiceConfiguration.DefaultReloadPluginConfigurationDelay;

                APS.MBox.ShowValid(PluginSettings.TAMMPluginCode, $"Data successfully saved. Changes will be active within {applyDelay} seconds if the MDM Core Virtual Service is enabled, otherwise you need to restart the plugin manually.");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
                ShowErrorForDiagnosticTraceTab(false);
            }
        }

        private void CreateTracesSettings(IMdmContext context)
        {
            using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
            {
                MdmTracesSettings settings = null;

                bool disableSavedConfiguration = !ckDiagnosticsTracesConfigEnabled.Checked;

                if (ckDiagnosticsTracesConfigEnabled.Checked)
                {
                    settings = new MdmTracesSettings();
                    settings.InternalCommunications.ExternalSystemSettings.AddRange(GetExternalSystemItemsChecked());
                    settings.InternalCommunications.TechnologySettings.AddRange(GetTechnologyItemsChecked());
                    settings.InternalCommunications.DirectionSettings.AddRange(GetDirectionItemsChecked());
                    settings.InternalCommunications.CommunicationStatusSettings.AddRange(GetCommunicationStatusItemsChecked());
                    settings.InternalCommunications.ContentTypeSettings.AddRange(GetContentTypeItemsChecked());
                    settings.InternalCommunications.CommunicationTypeForQueueTechnologySettings.AddRange(GetCommunicationTypeForQueueTechnologyItemsChecked());
                }

                uow.Framework.SaveTracesSettings(settings, MdmConstants.AllHostsId, disableSavedConfiguration);

                pnlDiagnosticsTracesConfigLoadError.Visible = false;
            }
        }

        protected void ckDiagnosticsTracesConfigEnabled_Click(object sender, EventArgs e)
        {
            try
            {
                SetPanelDiagnosticsTraceConfigVisible();

                ckSelectAll.Checked = false;
                SetAllUserControlItemsChecked(ckSelectAll.Checked);
                ValidateForm();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        protected void ckSelectAll_Click(object sender, EventArgs e)
        {
            try
            {
                SetAllUserControlItemsChecked(ckSelectAll.Checked);
                ValidateForm();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        protected void Checked_Changed(object sender, EventArgs e)
        {
            SetSelectAllChecked();
            ValidateForm();
        }

        protected void ckTechnologyQueue_Changed(object sender, EventArgs e)
        {
            try
            {
                SetCommunicationTypeForQueueTechnologyPanelVisible();
                Checked_Changed(sender, e);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        private void SetCommunicationTypeForQueueTechnologyPanelVisible()
        {
            pnlCommunicationTypeForQueueTechnology.Visible = ckTechnologyQueue.Checked;
        }

        private void SetAllUserControlItemsChecked(bool check)
        {
            /*ckExternalSystemReti.Checked = ckExternalSystemMDMW.Checked = ckExternalSystemMDMM.Checked = ckExternalSystemMCDM.Checked = */
            ckExternalSystemTerranovaHes.Checked = ckExternalSystemAtlanticaHes.Checked = ckExternalSystemEnelTwoBeatHes.Checked = ckExternalSystemZeccaHes.Checked =
                ckExternalSystemTerranovaTamm20.Checked = ckExternalSystemIBMHes.Checked = check;

            ckTechnologyQueue.Checked = /*ckTechnologyWebApi.Checked =*/ ckTechnologyWebService.Checked = check;

            SetCommunicationTypeForQueueTechnologyPanelVisible();
            ckCommTypeRequest.Checked = ckCommTypeResponse.Checked = ckCommTypePublish.Checked = check;

            ckDirectionIncoming.Checked = ckDirectionOutcoming.Checked = check;

            ckStatusOk.Checked = ckStatusFailed.Checked = check;

            ckContentTypeCommissioning.Checked = ckContentTypeLowVoltageNetworkInventory.Checked = ckContentTypeCustomerManagementOrder.Checked = ckContentTypeMasterfilesDevice.Checked = ckContentTypeMasterfilesSupplyPoint.Checked = ckContentTypeMastefilesSupplyPointDevice.Checked = ckContentTypeMasterfilesOperationalUnit.Checked = ckContentTypeMasterfilesOperator.Checked = ckContentTypeReading.Checked = ckContentTypeLoadProfile.Checked = ckContentTypeReadingOrder.Checked = ckContentTypeUnplannedWorkOrder.Checked = ckContentTypeVoltageInterruption.Checked = ckContentTypeVoltageVariation.Checked = ckContentTypeDeviceKey.Checked = /*ckContentTypeWorkForceOrderOutcome.Checked = ckContentTypeCommandOutcome.Checked =*/ ckContentTypeCommandRequest.Checked = ckContentTypeFirmwareAlignment.Checked = ckContentTypeHesProtocolsEnabled.Checked = ckContentTypeOther.Checked = ckContentTypeDeviceEvents.Checked = check;
        }

        private void SetSelectAllChecked()
        {
            bool selectAllChecked = /*ckExternalSystemReti.Checked && ckExternalSystemMDMW.Checked && ckExternalSystemMDMM.Checked && ckExternalSystemMCDM.Checked &&*/ ckExternalSystemTerranovaHes.Checked && ckExternalSystemAtlanticaHes.Checked && ckExternalSystemEnelTwoBeatHes.Checked && ckExternalSystemZeccaHes.Checked && ckExternalSystemTerranovaTamm20.Checked && ckExternalSystemIBMHes.Checked;

            selectAllChecked &= ckTechnologyQueue.Checked && /*ckTechnologyWebApi.Checked &&*/ ckTechnologyWebService.Checked;

            selectAllChecked &= ckCommTypeRequest.Checked && ckCommTypeResponse.Checked && ckCommTypePublish.Checked;

            selectAllChecked &= ckDirectionIncoming.Checked && ckDirectionOutcoming.Checked;

            selectAllChecked &= ckStatusOk.Checked && ckStatusFailed.Checked;

            selectAllChecked &= ckContentTypeCommissioning.Checked && ckContentTypeLowVoltageNetworkInventory.Checked && ckContentTypeCustomerManagementOrder.Checked && ckContentTypeMasterfilesDevice.Checked && ckContentTypeMasterfilesSupplyPoint.Checked && ckContentTypeMastefilesSupplyPointDevice.Checked && ckContentTypeMasterfilesOperationalUnit.Checked && ckContentTypeMasterfilesOperator.Checked && ckContentTypeReading.Checked && ckContentTypeLoadProfile.Checked && ckContentTypeReadingOrder.Checked && ckContentTypeUnplannedWorkOrder.Checked && ckContentTypeVoltageInterruption.Checked && ckContentTypeVoltageVariation.Checked && ckContentTypeDeviceKey.Checked && /*ckContentTypeWorkForceOrderOutcome.Checked && ckContentTypeCommandOutcome.Checked &&*/ ckContentTypeCommandRequest.Checked && ckContentTypeFirmwareAlignment.Checked && ckContentTypeHesProtocolsEnabled.Checked && ckContentTypeOther.Checked && ckContentTypeDeviceEvents.Checked;

            ckSelectAll.Checked = selectAllChecked;
        }

        private void SetDiagnosticsTracesConfigEnabledChecked(MdmTracesInternalCommunicationsSettings settings)
        {
            ckDiagnosticsTracesConfigEnabled.Checked = settings != null;

            SetPanelDiagnosticsTraceConfigVisible();
        }

        private void SetExternalSystemItemsChecked(MdmTracesInternalCommunicationsSettings settings)
        {
            if (settings?.ExternalSystemSettings != null)
            {
                //ckExternalSystemReti.Checked = settings.ExternalSystemSettings.Contains(MdmCommunicationsTraceExternalSystem.Reti);
                //ckExternalSystemMDMW.Checked = settings.ExternalSystemSettings.Contains(MdmCommunicationsTraceExternalSystem.MDMW);
                //ckExternalSystemMDMM.Checked = settings.ExternalSystemSettings.Contains(MdmCommunicationsTraceExternalSystem.MDMM);
                //ckExternalSystemMCDM.Checked = settings.ExternalSystemSettings.Contains(MdmCommunicationsTraceExternalSystem.MCDM);
                ckExternalSystemTerranovaHes.Checked = settings.ExternalSystemSettings.Contains(MdmCommunicationsTraceExternalSystem.TerranovaHes);
                ckExternalSystemAtlanticaHes.Checked = settings.ExternalSystemSettings.Contains(MdmCommunicationsTraceExternalSystem.AtlanticaHes);
                ckExternalSystemEnelTwoBeatHes.Checked = settings.ExternalSystemSettings.Contains(MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes);
                ckExternalSystemZeccaHes.Checked = settings.ExternalSystemSettings.Contains(MdmCommunicationsTraceExternalSystem.ZeccaHes);
                ckExternalSystemTerranovaTamm20.Checked = settings.ExternalSystemSettings.Contains(MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM);
                ckExternalSystemIBMHes.Checked = settings.ExternalSystemSettings.Contains(MdmCommunicationsTraceExternalSystem.IBMHes);
            }
        }

        private void SetTechnologyItemsChecked(MdmTracesInternalCommunicationsSettings settings)
        {
            ckTechnologyQueue.Checked = /*ckTechnologyWebApi.Checked =*/ ckTechnologyWebService.Checked = false;

            if (settings?.TechnologySettings != null)
            {
                ckTechnologyQueue.Checked = settings.TechnologySettings.Contains(MdmCommunicationsTraceTechnology.Queue);
                //ckTechnologyWebApi.Checked = settings.TechnologySettings.Contains(MdmCommunicationsTraceTechnology.WebApi);
                ckTechnologyWebService.Checked = settings.TechnologySettings.Contains(MdmCommunicationsTraceTechnology.WebService);
            }

            SetCommunicationTypeForQueueTechnologyPanelVisible();
        }

        private void SetCommunicationTypeForQueueTechnologyItemsChecked(MdmTracesInternalCommunicationsSettings settings)
        {
            if (settings?.CommunicationTypeForQueueTechnologySettings != null)
            {
                ckCommTypeRequest.Checked = settings.CommunicationTypeForQueueTechnologySettings.Contains(MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request);
                ckCommTypeResponse.Checked = settings.CommunicationTypeForQueueTechnologySettings.Contains(MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response);
                ckCommTypePublish.Checked = settings.CommunicationTypeForQueueTechnologySettings.Contains(MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish);
            }
        }

        private void SetDirectionItemsChecked(MdmTracesInternalCommunicationsSettings settings)
        {
            if (settings?.DirectionSettings != null)
            {
                ckDirectionIncoming.Checked = settings.DirectionSettings.Contains(MdmCommunicationsTraceDirection.Incoming);
                ckDirectionOutcoming.Checked = settings.DirectionSettings.Contains(MdmCommunicationsTraceDirection.Outcoming);
            }
        }

        private void SetCommunicationStatusItemsChecked(MdmTracesInternalCommunicationsSettings settings)
        {
            if (settings?.CommunicationStatusSettings != null)
            {
                ckStatusOk.Checked = settings.CommunicationStatusSettings.Contains(MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred);
                ckStatusFailed.Checked = settings.CommunicationStatusSettings.Contains(MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed);
            }
        }

        private void SetContentTypeItemsChecked(MdmTracesInternalCommunicationsSettings settings)
        {
            if (settings?.ContentTypeSettings != null)
            {
                ckContentTypeCommissioning.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.Commissioning);
                ckContentTypeLowVoltageNetworkInventory.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.LowVoltageNetwork);
                ckContentTypeCustomerManagementOrder.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.CustomerManagementOrder);
                ckContentTypeMasterfilesDevice.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.MasterfilesDevice);
                ckContentTypeMasterfilesSupplyPoint.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.MasterfilesSupplyPoint);
                ckContentTypeMastefilesSupplyPointDevice.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.MastefilesSupplyPointDevice);
                ckContentTypeMasterfilesOperationalUnit.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.MasterfilesOperationalUnit);
                ckContentTypeMasterfilesOperator.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.MasterfilesOperator);
                ckContentTypeReading.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.Reading);
                ckContentTypeLoadProfile.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.LoadProfile);
                ckContentTypeReadingOrder.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.ReadingOrder);
                ckContentTypeUnplannedWorkOrder.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.UnplannedWorkOrder);
                ckContentTypeVoltageInterruption.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.VoltageInterruption);
                ckContentTypeVoltageVariation.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.VoltageVariation);
                ckContentTypeDeviceKey.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.DeviceKey);
                //ckContentTypeWorkForceOrderOutcome.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.WorkForceOrderOutcome);
                //ckContentTypeCommandOutcome.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.CommandOutcome);
                ckContentTypeCommandRequest.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.CommandRequest);
                ckContentTypeFirmwareAlignment.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.FirmwareAlignment);
                ckContentTypeHesProtocolsEnabled.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.HesProtocolsEnabled);
                ckContentTypeDeviceEvents.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.DeviceEvents);
                ckContentTypeOther.Checked = settings.ContentTypeSettings.Contains(MdmCommunicationsTraceContentType.Other);

            }
        }

        private List<MdmCommunicationsTraceExternalSystem> GetExternalSystemItemsChecked()
        {
            var externalSystemItems = new List<MdmCommunicationsTraceExternalSystem>();
            //if (ckExternalSystemReti.Checked)
            //    externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.Reti);
            //if (ckExternalSystemMDMW.Checked)
            //    externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.MDMW);
            //if (ckExternalSystemMDMM.Checked)
            //    externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.MDMM);
            //if (ckExternalSystemMCDM.Checked)
            //    externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.MCDM);
            if (ckExternalSystemTerranovaHes.Checked)
                externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.TerranovaHes);
            if (ckExternalSystemAtlanticaHes.Checked)
                externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.AtlanticaHes);
            if (ckExternalSystemEnelTwoBeatHes.Checked)
                externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes);
            if (ckExternalSystemZeccaHes.Checked)
                externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.ZeccaHes);
            if (ckExternalSystemTerranovaTamm20.Checked)
                externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM);            
            if (ckExternalSystemIBMHes.Checked)
                externalSystemItems.Add(MdmCommunicationsTraceExternalSystem.IBMHes);
            return externalSystemItems;
        }

        private List<MdmCommunicationsTraceTechnology> GetTechnologyItemsChecked()
        {
            var technologyItems = new List<MdmCommunicationsTraceTechnology>();
            if (ckTechnologyQueue.Checked)
                technologyItems.Add(MdmCommunicationsTraceTechnology.Queue);
            //if (ckTechnologyWebApi.Checked)
            //    technologyItems.Add(MdmCommunicationsTraceTechnology.WebApi);
            if (ckTechnologyWebService.Checked)
                technologyItems.Add(MdmCommunicationsTraceTechnology.WebService);
            return technologyItems;
        }

        private List<MdmCommunicationsTraceCommunicationTypeForQueueTechnology> GetCommunicationTypeForQueueTechnologyItemsChecked()
        {
            var communicationTypeForQueueTechnologyItems = new List<MdmCommunicationsTraceCommunicationTypeForQueueTechnology>();
            if (pnlCommunicationTypeForQueueTechnology.Visible && ckCommTypeRequest.Checked)
                communicationTypeForQueueTechnologyItems.Add(MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request);
            if (pnlCommunicationTypeForQueueTechnology.Visible && ckCommTypeResponse.Checked)
                communicationTypeForQueueTechnologyItems.Add(MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response);
            if (pnlCommunicationTypeForQueueTechnology.Visible && ckCommTypePublish.Checked)
                communicationTypeForQueueTechnologyItems.Add(MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish);
            return communicationTypeForQueueTechnologyItems;
        }

        private List<MdmCommunicationsTraceDirection> GetDirectionItemsChecked()
        {
            var directionItems = new List<MdmCommunicationsTraceDirection>();
            if (ckDirectionIncoming.Checked)
                directionItems.Add(MdmCommunicationsTraceDirection.Incoming);
            if (ckDirectionOutcoming.Checked)
                directionItems.Add(MdmCommunicationsTraceDirection.Outcoming);
            return directionItems;
        }

        private List<MdmCommunicationsTraceCommunicationStatus> GetCommunicationStatusItemsChecked()
        {
            var communicationStatusItems = new List<MdmCommunicationsTraceCommunicationStatus>();
            if (ckStatusOk.Checked)
                communicationStatusItems.Add(MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred);
            if (ckStatusFailed.Checked)
                communicationStatusItems.Add(MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed);
            return communicationStatusItems;
        }

        private List<MdmCommunicationsTraceContentType> GetContentTypeItemsChecked()
        {
            var contentTypeItems = new List<MdmCommunicationsTraceContentType>();
            if (ckContentTypeCommissioning.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.Commissioning);
            if (ckContentTypeLowVoltageNetworkInventory.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.LowVoltageNetwork);
            if (ckContentTypeCustomerManagementOrder.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.CustomerManagementOrder);
            if (ckContentTypeMasterfilesDevice.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.MasterfilesDevice);
            if (ckContentTypeMasterfilesSupplyPoint.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.MasterfilesSupplyPoint);
            if (ckContentTypeMastefilesSupplyPointDevice.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.MastefilesSupplyPointDevice);
            if (ckContentTypeMasterfilesOperationalUnit.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.MasterfilesOperationalUnit);
            if (ckContentTypeMasterfilesOperator.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.MasterfilesOperator);
            if (ckContentTypeReading.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.Reading);
            if (ckContentTypeLoadProfile.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.LoadProfile);
            if (ckContentTypeReadingOrder.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.ReadingOrder);
            if (ckContentTypeUnplannedWorkOrder.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.UnplannedWorkOrder);
            if (ckContentTypeVoltageInterruption.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.VoltageInterruption);
            if (ckContentTypeVoltageVariation.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.VoltageVariation);
            if (ckContentTypeDeviceKey.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.DeviceKey);
            //if (ckContentTypeWorkForceOrderOutcome.Checked)
            //    contentTypeItems.Add(MdmCommunicationsTraceContentType.WorkForceOrderOutcome);
            //if (ckContentTypeCommandOutcome.Checked)
            //    contentTypeItems.Add(MdmCommunicationsTraceContentType.CommandOutcome);
            if (ckContentTypeCommandRequest.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.CommandRequest);
            if (ckContentTypeFirmwareAlignment.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.FirmwareAlignment);
            if (ckContentTypeHesProtocolsEnabled.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.HesProtocolsEnabled);
            if (ckContentTypeDeviceEvents.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.DeviceEvents);
            if (ckContentTypeOther.Checked)
                contentTypeItems.Add(MdmCommunicationsTraceContentType.Other);
            return contentTypeItems;
        }

        private void ValidateForm()
        {
            pnlDiagnosticsTracesConfigLoadError.Visible = false;

            pnlExternalSystemError.Visible = !(/*ckExternalSystemReti.Checked || ckExternalSystemMDMW.Checked || ckExternalSystemMDMM.Checked || ckExternalSystemMCDM.Checked ||*/ ckExternalSystemTerranovaHes.Checked || ckExternalSystemAtlanticaHes.Checked || ckExternalSystemEnelTwoBeatHes.Checked || ckExternalSystemZeccaHes.Checked || ckExternalSystemTerranovaTamm20.Checked || ckExternalSystemIBMHes.Checked);

            pnlExternalTechnologyError.Visible = !(ckTechnologyQueue.Checked || /*ckTechnologyWebApi.Checked ||*/ ckTechnologyWebService.Checked);

            pnlCommTypeError.Visible = !(ckCommTypeRequest.Checked || ckCommTypeResponse.Checked || ckCommTypePublish.Checked);

            pnlDirectionError.Visible = !(ckDirectionIncoming.Checked || ckDirectionOutcoming.Checked);

            pnlStatusError.Visible = !(ckStatusOk.Checked || ckStatusFailed.Checked);

            pnlContentTypeError.Visible = !(ckContentTypeCommissioning.Checked || ckContentTypeLowVoltageNetworkInventory.Checked || ckContentTypeCustomerManagementOrder.Checked || ckContentTypeMasterfilesDevice.Checked || ckContentTypeMasterfilesSupplyPoint.Checked || ckContentTypeMastefilesSupplyPointDevice.Checked || ckContentTypeMasterfilesOperationalUnit.Checked || ckContentTypeMasterfilesOperator.Checked || ckContentTypeReading.Checked || ckContentTypeLoadProfile.Checked || ckContentTypeReadingOrder.Checked || ckContentTypeUnplannedWorkOrder.Checked || ckContentTypeVoltageInterruption.Checked || ckContentTypeVoltageVariation.Checked || ckContentTypeDeviceKey.Checked || /*ckContentTypeWorkForceOrderOutcome.Checked || ckContentTypeCommandOutcome.Checked ||*/ ckContentTypeCommandRequest.Checked || ckContentTypeFirmwareAlignment.Checked || ckContentTypeHesProtocolsEnabled.Checked || ckContentTypeOther.Checked || ckContentTypeDeviceEvents.Checked);

            btnSave.Enabled = !(pnlExternalSystemError.Visible || pnlExternalTechnologyError.Visible || pnlCommTypeError.Visible || pnlDirectionError.Visible || pnlStatusError.Visible || pnlContentTypeError.Visible);
        }

        private void SetPanelDiagnosticsTraceConfigVisible()
        {
            pnlDiagnosticsTraceConfig.Visible = ckDiagnosticsTracesConfigEnabled.Checked;
        }

        private void ShowErrorForDiagnosticTraceTab(bool throwException = true)
        {
            pnlDiagnosticsTracesConfigLoadError.Visible = true;
            APS.MBox.ShowError(PluginSettings.TAMMPluginCode, $"Errore in tab \"Diagnostica - Trace\"");

            if (throwException)
                throw new OperationCanceledException();
        }
    }
}