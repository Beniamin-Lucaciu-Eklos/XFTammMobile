using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using TammMobile.Views.Cards.Electric.GME;
using TammMobile.Views.Cards.Electric.GME.Read;
using Terranova.CrossPlatform.Core.Abstractions.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TammMobile.Views.Devices.Electric.GME
{
    public partial class GMEDiagnosticView : TrnContentView
    {
        public GMEDiagnosticView()
        {
        }

        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (UnitOfWork is not null)
            {
                OnClearControls();
                OnCreateControls();
            }
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();

            content.Items.Clear();
        }

        protected override void OnCreateControls()
        {
            base.OnCreateControls();

            ITMContext context = UnitOfWork?.Context as ITMContext;

            if (context is null)
                return;

            try
            {
                IDeviceModel model = context.Stage.Device.Model;

                if (UIDeviceRules.IsWarningConnectionTimeoutActarisSL7000Supported(model))
                {
                    GMEUIMessageReadCard uIWarningConnectionTimeoutMessage = new GMEUIMessageReadCard();
                    uIWarningConnectionTimeoutMessage.SetDynamicResource(GMEUIMessageReadCard.ContentBackgroundColorProperty, "PinkColor");
                    uIWarningConnectionTimeoutMessage.Message = "ActarisSl7000WarningWaitingConnectionTimeout".GetClientResource();
                    content.Items.Add(uIWarningConnectionTimeoutMessage);
                }

                if (GMEReadGeneralInformationsCard.Supports(model))
                    content.Items.Add(new GMEReadGeneralInformationsCard(context));

                if (GMEFirmwareForMeterCard.Supports(model))
                    content.Items.Add(new GMEFirmwareForMeterCard(context));

                if (GMEClockCard.Supports(model))
                    content.Items.Add(new GMEClockCard(context));

                if (GMETotalizersCard.Supports(model))
                    content.Items.Add(new GMETotalizersCard(context));

                if (GMEMeasuresCard.Supports(model))
                    content.Items.Add(new GMEMeasuresCard(context));

                if (GMECommunicationCard.Supports(model))
                    content.Items.Add(new GMECommunicationCard(context));

            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                throw;
            }
        }
    }
}