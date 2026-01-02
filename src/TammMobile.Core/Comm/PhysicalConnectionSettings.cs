using System;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Comm;

namespace TammMobile.Core.Comm
{
    public class PhysicalConnectionSettings : ITrnAcquireService<PhysicalConnectionSettings>
    {
        public const uint DefaultBaudRate = 9600;
        public static readonly TimeSpan DefaultBeforeBaudRateSwitchDelay = TimeSpan.Zero;
        public const bool DefaultMustSwitchBaudRate = true;
        public const StopBits DefaultStopBits = StopBits.One;
        public const byte DefaultDataBits = 8;
        public const Parity DefaultParity = Parity.None;
        public const bool DefaultHardFlowControlMode = false;

        public static readonly TimeSpan DefaultOpenTimeout = TimeSpan.FromMilliseconds(8000);
        public static readonly TimeSpan DefaultCloseTimeout = TimeSpan.FromMilliseconds(8000);
        public const int DefaultRetries = 3;

        public void Initialize(string serializedCommDevice, IDeviceModel model, uint baudRate)
        {
            SerializedCommDevice = serializedCommDevice;
            Model = model;
            BaudRate = baudRate;
            MustSwitchBaudRate = DefaultMustSwitchBaudRate;
            StopBits = DefaultStopBits;
            DataBits = DefaultDataBits;
            Parity = DefaultParity;
            HardFlowControlMode = DefaultHardFlowControlMode;
            OpenTimeout = DefaultOpenTimeout;
            CloseTimeout = DefaultCloseTimeout;
            KeepConnectionOpened = false;
        }

        public PhysicalConnectionSettings Acquire(PhysicalConnectionSettings other)
        {
            if (other is not null && other != this)
            {
                Model = other.Model;
                BaudRate = other.BaudRate;
                MustSwitchBaudRate = other.MustSwitchBaudRate;
                StopBits = other.StopBits;
                DataBits = other.DataBits;
                Parity = other.Parity;
                HardFlowControlMode = other.HardFlowControlMode;
                OpenTimeout = other.OpenTimeout;
                CloseTimeout = other.CloseTimeout;
                KeepConnectionOpened = other.KeepConnectionOpened;
            }

            return this;
        }

        public string SerializedCommDevice { get; set; }

        public uint BaudRate { get; set; }

        public bool MustSwitchBaudRate { get; set; }

        public StopBits StopBits { get; set; }

        public byte DataBits { get; set; }

        public Parity Parity { get; set; }

        public bool HardFlowControlMode { get; set; }

        public TimeSpan OpenTimeout { get; set; }

        public TimeSpan CloseTimeout { get; set; }

        public bool KeepConnectionOpened { get; set; }

        public IDeviceModel Model { get; set; }
    }
}