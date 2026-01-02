using System;
using System.Globalization;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.MVVM.Mvvm;
using Terranova.Tamm.Protocols.Abstractions.MeterBus.Water;
using Tsm.Oms;
using ClientResources = TammMobile.Resources.Client.Resources;

namespace TammMobile.ViewModels.Devices.Water.WalkBy
{
    public class OmsViewModel : BindableBase
    {
        private byte[] _clearFrame;
        private byte[] _rawFrame;
        private OmsData _omsData;
        private WaterMeterBusData _wmbd;

        public OmsViewModel(byte[] rawFrame, byte[] clearFrame, OmsData omsData, WaterMeterBusData wmbd)
        {
            RawFrame = rawFrame;
            ClearFrame = clearFrame;
            OmsData = omsData;
            Wmbd = wmbd;

            TotalizerAsString = Wmbd?.Totalizer.IfNotNull(totalizer =>
                                    ResourcesHelper.GetMaskResource(nameof(ClientResources.General_TotalizerUnitMask), Math.Round(totalizer.Value, 3).ToString()));

            TimestampAsString = Wmbd?.Timestamp is not null ? Wmbd?.Timestamp?.AsFormattedDateTimeString(CultureInfo.CurrentCulture.GetDateTimeWithoutSecondsFormat()) : null;
        }

        public byte[] ClearFrame { get => _clearFrame; private set => SetProperty(ref _clearFrame, value); }

        public byte[] RawFrame { get => _rawFrame; private set => SetProperty(ref _rawFrame, value); }

        public OmsData OmsData { get => _omsData; private set => SetProperty(ref _omsData, value); }

        public WaterMeterBusData Wmbd { get => _wmbd; private set => SetProperty(ref _wmbd, value); }

        public string TotalizerAsString { get; protected set; }

        public string TimestampAsString { get; protected set; }
    }
}
