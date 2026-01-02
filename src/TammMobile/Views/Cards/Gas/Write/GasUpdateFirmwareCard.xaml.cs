using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasUpdateFirmwareCard : TrnCard
    {
        public GasUpdateFirmwareCard()
            : this(null)
        {
        }

        public GasUpdateFirmwareCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //FirmwareImageFileNameWriteUserControl
            if (UIDeviceRules.IsFirmwareImageFileNameSupported(model))
            {
                var imageFileNameValidationView = new GasValidatedFileNameView
                {
                    Header = "FirmwareUriHeader".GetClientResource(),
                    ValidationPath = "ImageFileName"
                };
                imageFileNameValidationView.SetBinding(GasValidatedFileNameView.BrowseFileCommandProperty, "ImagePickerCommand");
                imageFileNameValidationView.SetBinding(GasValidatedFileNameView.FileNameProperty, "ImageFileName");
                content.Children.Add(imageFileNameValidationView);

                if (UIDeviceRules.IsFWUpdateVersionDescriptionSupported(model))
                {
                    var firmwareVersionRead = new TrnValidatedEntry
                    {
                        Header = "VersioneFWSelezionata".GetClientResource(),
                        ValidationPath = "FirmwareVersion",
                        IsEditable = false
                    };
                    firmwareVersionRead.SetBinding(TrnValidatedEntry.TextProperty, "FirmwareVersion");
                    content.Children.Add(firmwareVersionRead);
                }
            }

            //FirmwareVersionWriteUserControl
            if (UIDeviceRules.IsFWUpdateVersionSupported(model))
            {
                var firmwareVersion = new TrnValidatedEntry
                {
                    Header = "FirmwareVersion".GetClientResource(),
                    ValidationPath = "FirmwareVersion"
                };
                firmwareVersion.SetBinding(TrnValidatedEntry.TextProperty, "FirmwareVersion");
                content.Children.Add(firmwareVersion);
            }

            //FirmwareUpdateDLMSUniTSModeWriteUserControl
            if (UIDeviceRules.IsFirmwareUpdateUniTSManagementSupported(model)
                || UIDeviceRules.IsFirmwareUpdateUniTSInstallerMaintainerForSsmIcon250LteSupported(model))
            {
                var firmwareUpdateDLMSUniTSMode = new TrnValidatedPicker
                {
                    Header = "Modality".GetClientResource(),
                    ValidationPath = "SelectedModality",
                };
                firmwareUpdateDLMSUniTSMode.SetBinding(TrnValidatedPicker.IsVisibleProperty, "IsUpgradeModalityEnabled");
                firmwareUpdateDLMSUniTSMode.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "Modalities");
                firmwareUpdateDLMSUniTSMode.SetBinding(TrnValidatedPicker.SelectedItemProperty, "SelectedModality");
                content.Children.Add(firmwareUpdateDLMSUniTSMode);
            }

            //FirmwareUpdateKDLWriteUserControl
            if (UIDeviceRules.IsFirmwareUpdateKDLSupported(model))
            {
                var firmwareUpdateKDL = new TrnValidatedEntry
                {
                    Header = "KDLResourceKey".GetClientResource(),
                    ValidationPath = "KDL"
                };
                firmwareUpdateKDL.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsManagementSelectedModality");
                firmwareUpdateKDL.SetBinding(TrnValidatedEntry.TextProperty, "KDL");
                firmwareUpdateKDL.SetBinding(TrnValidatedEntry.IsEditableProperty, "IsKDLEnabled");
                firmwareUpdateKDL.SetBinding(TrnValidatedEntry.MaxLengthProperty, "KDLMaxLength");
                content.Children.Add(firmwareUpdateKDL);
            }

            //FirmwareUpdateKDLWriteUserForSsmIcon250LteControl
            if (UIDeviceRules.IsFirmwareUpdateKDLForSsmIcon250LteSupported(model))
            {
                var firmwareUpdateKDL = new TrnValidatedEntry
                {
                    Header = "KDLResourceKey".GetClientResource(),
                    ValidationPath = "KDL"
                };
                firmwareUpdateKDL.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsInstallerMaintainerSelectedModality");
                firmwareUpdateKDL.SetBinding(TrnValidatedEntry.TextProperty, "KDL");
                firmwareUpdateKDL.SetBinding(TrnValidatedEntry.IsEditableProperty, "IsKDLEnabled");
                firmwareUpdateKDL.SetBinding(TrnValidatedEntry.MaxLengthProperty, "KDLMaxLength");
                content.Children.Add(firmwareUpdateKDL);
            }

            //FirmwareUpdateHashTagWriteUserControl
            if (UIDeviceRules.IsFirmwareUpdateHashTagSupported(model))
            {
                var firmwareUpdateHashTag = new TrnValidatedEntry
                {
                    Header = "HashTagResourceKey".GetClientResource(),
                    ValidationPath = "HashTag"
                };
                firmwareUpdateHashTag.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsManagementSelectedModality");
                firmwareUpdateHashTag.SetBinding(TrnValidatedEntry.TextProperty, "HashTag");
                firmwareUpdateHashTag.SetBinding(TrnValidatedEntry.IsEditableProperty, "IsHashTagEnabled");
                firmwareUpdateHashTag.SetBinding(TrnValidatedEntry.MaxLengthProperty, "HashTagMaxLength");
                content.Children.Add(firmwareUpdateHashTag);
            }

            //FirmwareUpdateHashTagWriteUserForSsmIcon250LteControl
            if (UIDeviceRules.IsFirmwareUpdateHashTagForSsmIcon250LteSupported(model))
            {
                var firmwareUpdateHashTag = new TrnValidatedEntry
                {
                    Header = "HashTagResourceKey".GetClientResource(),
                    ValidationPath = "HashTag"
                };
                firmwareUpdateHashTag.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsInstallerMaintainerSelectedModality");
                firmwareUpdateHashTag.SetBinding(TrnValidatedEntry.TextProperty, "HashTag");
                firmwareUpdateHashTag.SetBinding(TrnValidatedEntry.IsEditableProperty, "IsHashTagEnabled");
                firmwareUpdateHashTag.SetBinding(TrnValidatedEntry.MaxLengthProperty, "HashTagMaxLength");
                content.Children.Add(firmwareUpdateHashTag);
            }

            //FirmwareUpdateKeyCWriteUserControl
            if (UIDeviceRules.IsKeyCSupported(model) 
                || UIDeviceRules.IsFirmwareUpdateUniTSManagementSupported(model))
            {
                //Download KeyC textBox
                var firmwareUpdateKeyC = new TrnValidatedEntry
                {
                    Header = "KeyC".GetClientResource(),
                    ValidationPath = "KeyC"
                };
                firmwareUpdateKeyC.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsManagementSelectedModality");
                firmwareUpdateKeyC.SetBinding(TrnValidatedEntry.TextProperty, "KeyC");
                firmwareUpdateKeyC.SetBinding(TrnValidatedEntry.IsEditableProperty, "IsKeyCEnabled");
                firmwareUpdateKeyC.SetBinding(TrnValidatedEntry.MaxLengthProperty, "KeyCMaxLength");
                content.Children.Add(firmwareUpdateKeyC);

                //Download KeyC Button
                Button btnDownloadKeyC = new Button
                {
                    Text = "DownloadKeyC".GetClientResource(),
                    Style = (Style)Application.Current.Resources["DownloadKeyCButtonStyle"]
                };
                btnDownloadKeyC.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsManagementSelectedModality");
                btnDownloadKeyC.SetBinding(Button.CommandProperty, "DownloadKeyCCommand");
                btnDownloadKeyC.SetBinding(Button.IsEnabledProperty, "IsDownloadKeyCEnabled");
                content.Children.Add(btnDownloadKeyC);
            }

            //FirmwareUpdateKeyTWriteUserForSsmIcon250LteControl
            if (UIDeviceRules.IsFirmwareUpdateUniTSInstallerMaintainerForSsmIcon250LteSupported(model))
            {
                //Show KeyT textBox
                var firmwareUpdateKeyT = new TrnValidatedEntry
                {
                    Header = "KeyT".GetClientResource(),
                    ValidationPath = "KeyT"
                };
                firmwareUpdateKeyT.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsInstallerMaintainerSelectedModality");
                firmwareUpdateKeyT.SetBinding(TrnValidatedEntry.TextProperty, "KeyT");
                firmwareUpdateKeyT.SetBinding(TrnValidatedEntry.IsEditableProperty, "IsKeyTEnabled");
                firmwareUpdateKeyT.SetBinding(TrnValidatedEntry.MaxLengthProperty, "KeyTMaxLength");
                content.Children.Add(firmwareUpdateKeyT);
            }

            // Transfer image
            if (UIDeviceRules.IsFirmwareUpdateTransferModeSupported(model))
            {
                // TODO [Remira]: creare elemento UI
                // Quali elementi in picker?
                var transferModePicker = new TrnValidatedPicker
                {
                    Header = "FirmwareTransferMode".GetClientResource(),
                    ValidationPath = "SelectedModality", 
                };
                transferModePicker.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsManagementSelectedModality"); // TODO [Remira]: binding property?
                //transferModePicker.SetBinding(TrnValidatedPicker.IsVisibleProperty, "IsUpgradeModalityEnabled");
                //transferModePicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "Modalities");
                //transferModePicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "SelectedModality");
                content.Children.Add(transferModePicker);

                Button btnImageTransfer = new Button
                {
                    Text = "ImportaImmagine".GetClientResource(),
                    Style = (Style)Application.Current.Resources["DownloadKeyCButtonStyle"] //TODO [Remira]: risorsa specifica?
                };
                btnImageTransfer.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsManagementSelectedModality"); // TODO [Remira]: binding property?
                //btnImageTransfer.SetBinding(Button.CommandProperty, "DownloadKeyCCommand"); // TODO [Remira]: comando da utilizzare?
                //btnImageTransfer.SetBinding(Button.IsEnabledProperty, "IsDownloadKeyCEnabled"); // TODO [Remira]: utilizzare prop specifica?
                content.Children.Add(btnImageTransfer);

                var verifyImageLabel1 = new TrnLabel
                {
                    Header = "VerifyImageTitle".GetClientResource(),
                    IsHeaderVisible = true,
                    Text = "VerifyImageStep1".GetClientResource(),
                };
                verifyImageLabel1.SetBinding(TrnLabel.IsVisibleProperty, "IsManagementSelectedModality");
                content.Children.Add(verifyImageLabel1);

                Button btnVerifyImage = new Button
                {
                    Text = "DeviceOperationKind_FVI_A".GetClientResource(),
                    Style = (Style)Application.Current.Resources["DownloadKeyCButtonStyle"] //TODO [Remira]: risorsa specifica?
                };
                btnVerifyImage.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsManagementSelectedModality");
                content.Children.Add(btnVerifyImage);

                var verifyImageLabel2 = new TrnLabel
                {
                    IsHeaderVisible = false,
                    Text = "VerifyImageStep2".GetClientResource(),
                };
                verifyImageLabel2.SetBinding(TrnLabel.IsVisibleProperty, "IsManagementSelectedModality");
                content.Children.Add(verifyImageLabel2);

                Button btnActivateImage = new Button
                {
                    Text = "DeviceOperationKind_FAI_A".GetClientResource(),
                    Style = (Style)Application.Current.Resources["DownloadKeyCButtonStyle"] //TODO [Remira]: risorsa specifica?
                };
                btnActivateImage.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsManagementSelectedModality");
                content.Children.Add(btnActivateImage);
            }

            // Transfer image for SSM Icon 250 LTE
            //if (UIDeviceRules.IsFirmwareUpdateTransferModeForSsmIcon250LteSupported(model))
            //{
            //    var transferModePicker = new TrnValidatedPicker
            //    {
            //        Header = "FirmwareTransferMode".GetClientResource(),
            //        ValidationPath = "SelectedModality",
            //    };
            //    transferModePicker.SetBinding(TrnValidatedEntry.IsVisibleProperty, "IsManagementSelectedModality");
            //    //transferModePicker.SetBinding(TrnValidatedPicker.IsVisibleProperty, "IsUpgradeModalityEnabled");
            //    //transferModePicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "Modalities");
            //    //transferModePicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "SelectedModality");
            //    content.Children.Add(transferModePicker);
            //}

            //TODO: to be added FirmwareUpdatePreProtectedMessageWriteUserControl
            // FirmwareUpdatePreProtectedMessageWriteUserControl
            if (UIDeviceRules.IsFirmwareUpdateUniTSInstallerMaintainerSupported(model))
            {
                var preProtectedMessage = new TrnValidatedEntry
                {
                    IsEditable = false,
                    Header = "SecuredMessages".GetClientResource(),
                    ValidationPath = "PreProtectedStatus"
                };
                preProtectedMessage.SetBinding(TrnValidatedEntry.TextProperty, "PreProtectedStatus");

                var stFirmwareUpdatePreProtectedMessage = new StackLayout();
                stFirmwareUpdatePreProtectedMessage.Children.Add(preProtectedMessage);

                Button btnDownloadPreProtected = new Button
                {
                    Text = "DownloadPreProtected".GetClientResource(),
                    Style = (Style)Application.Current.Resources["DownloadPreProtectedButtonStyle"]
                };
                btnDownloadPreProtected.SetBinding(Button.CommandProperty, "DownloadPreProtectedCommand");
                btnDownloadPreProtected.SetBinding(Button.IsEnabledProperty, "IsDownloadPreProtectedEnabled");
                stFirmwareUpdatePreProtectedMessage.Children.Add(btnDownloadPreProtected);
                stFirmwareUpdatePreProtectedMessage.SetBinding(StackLayout.IsVisibleProperty, "IsInstallerMaintainerSelectedModality");

                content.Children.Add(stFirmwareUpdatePreProtectedMessage);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsFirmwareImageFileNameSupported(model)
                || UIDeviceRules.IsFWUpdateVersionSupported(model)
                || UIDeviceRules.IsFirmwareUpdateUniTSManagementSupported(model)
                || UIDeviceRules.IsFirmwareUpdateKDLSupported(model)
                || UIDeviceRules.IsFirmwareUpdateKDLForSsmIcon250LteSupported(model)
                || UIDeviceRules.IsFirmwareUpdateHashTagSupported(model)
                || UIDeviceRules.IsFirmwareUpdateHashTagForSsmIcon250LteSupported(model)
                || UIDeviceRules.IsFirmwareUpdateTransferModeSupported(model)
                || UIDeviceRules.IsKeyCSupported(model)
                || UIDeviceRules.IsFirmwareUpdateUniTSInstallerMaintainerSupported(model)
                || UIDeviceRules.IsFirmwareUpdateUniTSInstallerMaintainerForSsmIcon250LteSupported(model);
        }
    }
}