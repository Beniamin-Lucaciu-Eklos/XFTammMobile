using TammMobile.Comm.Enigma.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Tsm.TShield;
using Terranova.CrossPlatform.Core.Abstractions;
using TammMobile.Core.Extensions;

namespace TammMobile.Comm.Enigma.Types.DroneKompact
{
    public class SettingsModeAndPowerModeStructure : IEnigmaStructure<SettingsModeAndPowerModeStructure>
    {
        public class InnerValues : QualifiedFieldValue<InnerValues>
        {
            public InnerValues(Stream src)
                : base(src, 3)
            {
            }

            public byte DeviceWorkingMode;
            public byte DevicePowerSupplyMode;
            public byte DeviceExternalPowerSupplyTipology;

            protected override void ReadInnerValues(Stream src)
            {
                throw new NotImplementedException();
            }

            protected override void WriteInnerValues(Stream dst)
            {
                throw new NotImplementedException();
            }

            public override bool Equals(InnerValues other)
            {
                throw new NotImplementedException();
            }
        }

        public readonly QualifiedField<InnerValues> QInnerValues = new QualifiedField<InnerValues>(s => new InnerValues(s), (s, v) => v.WriteTo(s));

        //EX999DK Actually not implemented for DK
        //public void ReadFrom(DatagramStream src)
        //{
        //    QDeviceWorkingMode.ReadFrom(src);
        //    QDevicePowerSupplyMode.ReadFrom(src);
        //    QDeviceExternalPowerSupplyTipology.ReadFrom(src);
        //}

        //EX999DK Actually not implemented for DK
        //public void WriteTo(DatagramStream dst)
        //{
        //    QDeviceWorkingMode.WriteTo(dst);
        //    QDevicePowerSupplyMode.WriteTo(dst);
        //    QDeviceExternalPowerSupplyTipology.WriteTo(dst);
        //}

        public void GetValuesFrom(SettingsModeAndPowerModeStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(SettingsModeAndPowerModeStructure other, bool modifiedOnly)
        {
            //EX999DK Actually not implemented for DK
            //QDeviceWorkingMode.GetValuesFrom(other.QDeviceWorkingMode, modifiedOnly);
            //QDevicePowerSupplyMode.GetValuesFrom(other.QDevicePowerSupplyMode, modifiedOnly);
            //QDeviceExternalPowerSupplyTipology.GetValuesFrom(other.QDeviceExternalPowerSupplyTipology, modifiedOnly);
        }

        public void ReadFrom(Stream src)
        {
            //EX999DK Actually not implemented for DK
            throw new NotImplementedException();
        }

        public void WriteTo(Stream dst)
        {
            //EX999DK Actually not implemented for DK
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            try
            {
                InnerValues innerValues = QInnerValues.With(x => x.Value);
                return string.Format(@"DeviceWorkingMode = {0}, DevicePowerSupplyMode = {1}, DeviceExternalPowerSupplyTipology = {2}",
                   innerValues.With(x => x.DeviceWorkingMode.ValueToString()),
                   innerValues.With(x => x.DevicePowerSupplyMode.ValueToString()),
                   innerValues.With(x => x.DeviceExternalPowerSupplyTipology.ValueToString()));
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return base.ToString();
            }
        }
    }
}