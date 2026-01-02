using System;

namespace TammMobile.Views.Devices.Electric.SMPR.WorkForceActivities
{
    public partial class SMPRWorkForceActivitiesPage : TMContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        //TMBL !!!
        private void Label_SizeChanged(object sender, EventArgs e)
        {
            //Debug.WriteLine($"Height: {((Label)sender).Height}");
        }
    }
}
