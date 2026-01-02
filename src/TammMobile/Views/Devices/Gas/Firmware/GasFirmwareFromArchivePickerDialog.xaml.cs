using System;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Gas.Firmware
{
    public partial class GasFirmwareFromArchivePickerDialog : Frame
    {
        private Grid _lastSelectedFirmwareVersionGrid;
        private Color _highlightedColor;

        public GasFirmwareFromArchivePickerDialog()
        {
            InitializeComponent();

            _highlightedColor = (Color)Application.Current.Resources["BlueAccentLightColor"];
        }

        private void FirmwareVersionCell_Tapped(object sender, EventArgs e)
        {
            if (_lastSelectedFirmwareVersionGrid is not null)
                _lastSelectedFirmwareVersionGrid.BackgroundColor = Color.Transparent;

            var gridItemTemplate = (Grid)sender;
            if (gridItemTemplate is not null)
            {
                gridItemTemplate.BackgroundColor = _highlightedColor;
                _lastSelectedFirmwareVersionGrid = gridItemTemplate;
            }
        }
    }
}