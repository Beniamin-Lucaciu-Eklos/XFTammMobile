using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Comm;
using Tsm.Iec;

namespace TammMobile.Comm.IEC21.Helpers
{
    public static class IEC21Helper
    {
        public const char IECFieldsSeparator = '*';
        public const int MajorMetersitFirmwareVersion191 = 191;
        public const int MLtoMCConversionFactor = 6;
        public const int LtoMCConversionFactor = 3;
        public const string UmML = "ml";
        public const string UmL = "l";
        public const string MC = "m3";

        /// <summary>
        /// Mode E (DLMS) or Mode C (IEC) connection.
        /// </summary>
        public async static Task<IecChannel> ConnectIecAt300BaudAsync(
            IPhysicalLayer physicalLayer,
            TimeSpan responseTimeout,
            bool sendBreakOnDisconnect,
            CancellationToken cancellationToken)
        {
            try
            {
                await physicalLayer.ChangeUARTModeAsync(300, 7, Parity.Even, StopBits.One, false, cancellationToken).ConfigureAwait(false);

                IecChannel channel = await new IecBuilder()
                {
                    RxMaxPDUSize = uint.MaxValue,
                    ResponseTimeout = responseTimeout,
                    InterCharacterTimeout = TimeSpan.Zero,
                    SendBreakOnDisconnect = sendBreakOnDisconnect
                }.ConnectAsync(physicalLayer.LowerLayer, cancellationToken)
                 .ConfigureAwait(false);

                return channel;
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public async static Task<IecChannel> ConnectIecAt9600BaudAsync(
            IPhysicalLayer physicalLayer,
            TimeSpan responseTimeout,
            bool sendBreakOnDisconnect,
            CancellationToken cancellationToken)
        {
            try
            {
                await physicalLayer
                    .ChangeUARTModeAsync(baudRate: 9600, dataBits: 8, parity: Parity.None, stopBits: StopBits.One, isHardFlowControlMode: false, cancellationToken)
                    .ConfigureAwait(false);

                IecChannel Iec = await new IecBuilder()
                {
                    RxMaxPDUSize = uint.MaxValue,
                    ResponseTimeout = responseTimeout,
                    WakeupTimeout = responseTimeout,
                    InterCharacterTimeout = TimeSpan.Zero,
                    SendBreakOnDisconnect = sendBreakOnDisconnect,
                    ConnectPrologue = IecConnectPrologue.BreakCommand,
                    UseBreakCommandWithSTX = true
                }
                .ConnectAsync(physicalLayer.LowerLayer, cancellationToken)
                .ConfigureAwait(false);

                return Iec;
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public static int GetMajorFromMetersitFirmwareVersion(string firmwareVersion)
        {
            int major = firmwareVersion.SubstringSafe(1, 3)?.TryParseAsUshort(CultureInfo.InvariantCulture) ?? 0;
            return major;
        }

        public static void ApplyDeviceValueConversionIfNeeded(this IDeviceValue<double> value)
        {
            if (value is null || !value.IsValid)
                return;

            switch (value.UnitMeasure)
            {
                case UnitMeasure.kWh:
                    value.Value = value.Value / 10;
                    value.UnitMeasure = UnitMeasure.Wh;
                    break;

                case UnitMeasure.kVArh:
                    value.Value = value.Value / 10;
                    value.UnitMeasure = UnitMeasure.varh;
                    break;

                case UnitMeasure.kVAh:
                    value.Value = value.Value / 10;
                    value.UnitMeasure = UnitMeasure.VAh;
                    break;

                case UnitMeasure.VAr:
                    value.Value = value.Value / 1000;
                    value.UnitMeasure = UnitMeasure.kVAr;
                    break;

                case UnitMeasure.A:
                    value.Value = value.Value / 1000;
                    break;

                case UnitMeasure.V:
                    value.Value = value.Value / 1000;
                    break;

                case UnitMeasure.W:
                    value.Value = value.Value / 10;
                    break;

                case UnitMeasure.deg:
                    break;

                default:
                    break;
            }

            if (value.UnitMeasure == UnitMeasure.rad)
            {
                value.UnitMeasure = UnitMeasure.deg;
                double valueDegrees = value.Value * 180d / Math.PI;
                value.SetValue(valueDegrees);
            }
        }

        public static decimal ConvertToVolume(string value)
        {
            int conversionfactor = 0; //default Mc

            if (value.Contains(IECFieldsSeparator.ToString(CultureInfo.InvariantCulture)))
            {
                string[] values = value.Split(IECFieldsSeparator);

                value = values[0];

                string unit = values[1];

                if (UmML.Equals(unit, StringComparison.InvariantCultureIgnoreCase))
                    conversionfactor = MLtoMCConversionFactor;
                else if (UmL.Equals(unit, StringComparison.InvariantCultureIgnoreCase))
                    conversionfactor = LtoMCConversionFactor;
                else if (MC.Equals(unit, StringComparison.InvariantCultureIgnoreCase))
                    conversionfactor = 0;
            }

            double? scaledValue = value.TryParseAsDouble() * 1000;

            decimal volume;

            if (scaledValue is not null)
            {
                volume = Convert.ToDecimal(scaledValue.Value, CultureInfo.InvariantCulture);
                volume = Math.Round(volume, conversionfactor + 3);
            }
            else
                volume = 0M;

            return volume;
        }
    }
}
