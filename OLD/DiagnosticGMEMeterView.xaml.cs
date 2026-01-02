using System;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Views.Cards.Read;
using Terranova.CrossPlatform.Core.Abstractions.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.Views.Devices
{
    public partial class DiagnosticGMEMeterView : TrnContentView
    {
        public DiagnosticGMEMeterView()
        {
        }

        protected override void OnInitializeComponent()
        {
            InitializeComponent();

            //TMBL!!!! Events Subscribe Page
            TrnMessagingCenter.Subscribe<TrnBindingContextChangeMessage>(this, TrnBindingContextChangeMessage.Code, source =>
            {
                UnitOfWork?.Logger?.LogNavigation(Navigation);
                OnClearControls();
                OnCreateControls();
            });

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

            if (context == null)
                return;

            try
            {
                IDeviceModel model = context.WorkOrder.Device.Model;

                if (GeneralInformationsCard.Supports(model))
                    content.Items.Add(new GeneralInformationsCard(context));

                if (FirmwareForMeterCard.Supports(model))
                    content.Items.Add(new FirmwareForMeterCard(context));

                if (ClockCard.Supports(model))
                    content.Items.Add(new ClockCard(context));

                if (BillingCard.Supports(model))
                    content.Items.Add(new BillingCard(context));

                if (ReadingsCard.Supports(model))
                    content.Items.Add(new ReadingsCard(context));

                if (ValveCard.Supports(model))
                    content.Items.Add(new ValveCard(context));
                //content.Items.Add(new Views.Cards.Read.Supply());     

                if (BatteriesCard.Supports(model))
                    content.Items.Add(new BatteriesCard(context));

                if (CommunicationCard.Supports(model))
                    content.Items.Add(new CommunicationCard(context));

                if (NetworkStatusCard.Supports(model))
                    content.Items.Add(new NetworkStatusCard(context));

                if (StatusCard.Supports(model))
                    content.Items.Add(new StatusCard(context));

            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                throw;
            }
        }
    }
}