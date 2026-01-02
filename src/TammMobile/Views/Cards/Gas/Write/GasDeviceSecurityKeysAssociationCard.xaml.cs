using System.Linq;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasDeviceSecurityKeysAssociationCard : TrnCard
    {
        public GasDeviceSecurityKeysAssociationCard()
            : this(null)
        {
        }

        public GasDeviceSecurityKeysAssociationCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            content.SetBinding(StackLayout.BindingContextProperty, "DeviceSecurityKeysAssociation");

            AddImportDeviceKeysFileView();

            var installerKeyEntry = new TrnValidatedEntry
            {
                Header = "InstallerKey".GetClientResource(),
                ValidationPath = "InstallerKey"
            };
            installerKeyEntry.SetBinding(TrnValidatedEntry.TextProperty, "InstallerKey");
            content.Children.Add(installerKeyEntry);

            var managementKeyEntry = new TrnValidatedEntry
            {
                Header = "ManagementKey".GetClientResource(),
                ValidationPath = "ManagementKey"
            };
            managementKeyEntry.SetBinding(TrnValidatedEntry.TextProperty, "ManagementKey");
            content.Children.Add(managementKeyEntry);
        }

        private void AddImportDeviceKeysFileView()
        {
            var gridContent = new Grid { };
            gridContent.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            gridContent.RowDefinitions.Add(new RowDefinition());

            var selectFileCaption = new Label { Text = "General_File".GetClientResource() };
            selectFileCaption.SetDynamicResource(Label.StyleProperty, Styles.FormLabelStyleKey);
            gridContent.Children.Add(selectFileCaption);

            var frameWithLabelContent = new Frame
            {
                CornerRadius = 4,
                Padding = new Thickness(4, 6),
                BorderColor = Colors.Instance.BorderColor,
            };
            Grid.SetRow(frameWithLabelContent, 1);
            var selectFileFrameContent = new Label
            {
                Margin = new Thickness(4),
                BackgroundColor = Color.White,
                Text = "ImportFromFile".GetClientResource(),
            };
            var selectImportFileRecognizer = new TapGestureRecognizer();
            selectImportFileRecognizer.SetBinding(TapGestureRecognizer.CommandProperty, "ImportDeviceSecurityKeysFromFileCommand");
            selectFileFrameContent.GestureRecognizers.Add(selectImportFileRecognizer);
            frameWithLabelContent.Content = selectFileFrameContent;

            gridContent.Children.Add(frameWithLabelContent);
            content.Children.Add(gridContent);

            var fileNameEntry = new TrnEntry { IsHeaderVisible = false, IsReadOnly = true };
            fileNameEntry.SetBinding(TrnEntry.TextProperty, "DeviceSecurityKeysFilePath");
            content.Children.Add(fileNameEntry);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsDeviceSecurityKeysChangeSupported(model);
        }
    }
}