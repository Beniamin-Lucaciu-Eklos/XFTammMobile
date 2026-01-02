using System;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Electric.SMPR.WorkForceActivities
{
    public partial class SMPRWorkForceActivityNoteDialog : Frame
    {
        public SMPRWorkForceActivityNoteDialog()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }

        private Color _oldColor;

        private void Editor_Focused(object sender, FocusEventArgs e)
        {
            if (!((Editor)sender).IsReadOnly)
            {
                _oldColor = EntryBorder.BorderColor;
                EntryBorder.BorderColor = Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Colors.Instance.AccentColor;
            }
        }

        private void Editor_Unfocused(object sender, FocusEventArgs e)
        {
            if (!((Editor)sender).IsReadOnly)
                EntryBorder.BorderColor = _oldColor;
        }
    }
}