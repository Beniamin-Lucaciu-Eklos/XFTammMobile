using Xamarin.Forms;

namespace TammMobile.Views.Devices.Gas.Firmware
{
    public partial class GasFirmwareOriginChooserDialog : Frame
    {
        private Grid _lastSelectedRowItemGrid;
        private Color _highlightedColor;

        public GasFirmwareOriginChooserDialog()
        {
            InitializeComponent();

            _highlightedColor = (Color)Application.Current.Resources["BlueAccentLightColor"];
        }

        private void RowItemGrid_Tapped(object sender, System.EventArgs e)
        {
            if (_lastSelectedRowItemGrid is not null)
                _lastSelectedRowItemGrid.BackgroundColor = Color.Transparent;

            var gridItemTemplate = (Grid)sender;
            if (gridItemTemplate is not null)
            {
                gridItemTemplate.BackgroundColor = _highlightedColor;
                _lastSelectedRowItemGrid = gridItemTemplate;
            }
        }
    }
}