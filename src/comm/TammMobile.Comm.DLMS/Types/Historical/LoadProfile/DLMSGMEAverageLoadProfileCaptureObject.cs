using System;
using System.Collections.Generic;
using TammMobile.Core;
using TammMobile.Core.Devices.Types;
using TammMobile.Core.Devices;
using Tsm.Dlms;

namespace TammMobile.Comm.Dlms.Types.Historical.LoadProfile
{
    public class DLMSGMEAverageLoadProfileCaptureObject
    {
        protected object[] content;
        protected Dictionary<string, DlmsAttributeDescriptor> configuration;
        protected int? period;
        protected string clock;
        protected bool isValid;
        protected double? lastAverageDemandRegisterActiveEnergyImport;
        protected double? lastAverageDemandRegisterActiveEnergyExport;
        protected double? lastAverageDemandRegisterReactiveEnergyQI;
        protected double? lastAverageDemandRegisterReactiveEnergyQII;
        protected double? lastAverageDemandRegisterReactiveEnergyQIII;
        protected double? lastAverageDemandRegisterReactiveEnergyQIV;

        public DLMSGMEAverageLoadProfileCaptureObject(object[] content, Dictionary<string, DlmsAttributeDescriptor> configuration, int? period)
        {
            this.configuration = configuration;
            this.period = period is not null ? period : null;
            Initialize(content);
        }

        public EnergyTrace toEnergyTrace()
        {
            return null;
        }

        protected void Initialize(object[] content)
        {
            this.content = content;
        }

        public int? getPeriod()
        {
            return period is not null ? period : 900;
        }

        public string getClock()
        {
            return clock;
        }

        public void setClock(string clock)
        {
            this.clock = clock;
        }

        public Object[] getContent()
        {
            return content;
        }

        public Dictionary<String, DlmsAttributeDescriptor> getConfiguration()
        {
            return configuration;
        }

        public bool getIsValid()
        {
            return isValid;
        }

        public double? getLastAverageDemandRegisterActiveEnergyImport()
        {
            return lastAverageDemandRegisterActiveEnergyImport;
        }

        public double? getLastAverageDemandRegisterActiveEnergyExport()
        {
            return lastAverageDemandRegisterActiveEnergyExport;
        }

        public double? getLastAverageDemandRegisterReactiveEnergyQI()
        {
            return lastAverageDemandRegisterReactiveEnergyQI;
        }

        public double? getLastAverageDemandRegisterReactiveEnergyQII()
        {
            return lastAverageDemandRegisterReactiveEnergyQII;
        }

        public double? getLastAverageDemandRegisterReactiveEnergyQIII()
        {
            return lastAverageDemandRegisterReactiveEnergyQIII;
        }

        public double? getLastAverageDemandRegisterReactiveEnergyQIV()
        {
            return lastAverageDemandRegisterReactiveEnergyQIV;
        }

        public GeneralDeviceReading toGeneralDeviceReading(TammDeviceFieldModelParam type)
        {
            double? val = null;

            string valueType = TMMeasureConstant.VALUE_TYPE_QHOUR;

            int? period = getPeriod();

            if (period == 900)
                valueType = TMMeasureConstant.VALUE_TYPE_QHOUR;
            if (period == 3600)
                valueType = TMMeasureConstant.VALUE_TYPE_HOUR;
            if (period == 86400)
                valueType = TMMeasureConstant.VALUE_TYPE_DAILY;
            else
                valueType = TMMeasureConstant.VALUE_TYPE_INSTANT;

            if (type == TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER)
                val = lastAverageDemandRegisterActiveEnergyImport is not null ? lastAverageDemandRegisterActiveEnergyImport : null;
            else if (type == TammDeviceFieldModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER)
                val = lastAverageDemandRegisterActiveEnergyExport is not null ? lastAverageDemandRegisterActiveEnergyExport : null;
            else if (type == TammDeviceFieldModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY)
                val = lastAverageDemandRegisterReactiveEnergyQI is not null ? lastAverageDemandRegisterReactiveEnergyQI : null;
            else if (type == TammDeviceFieldModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY)
                val = lastAverageDemandRegisterReactiveEnergyQII is not null ? lastAverageDemandRegisterReactiveEnergyQII : null;
            else if (type == TammDeviceFieldModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY)
                val = lastAverageDemandRegisterReactiveEnergyQIII is not null ? lastAverageDemandRegisterReactiveEnergyQIII : null;
            else if (type == TammDeviceFieldModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY)
                val = lastAverageDemandRegisterReactiveEnergyQIV is not null ? lastAverageDemandRegisterReactiveEnergyQIV : null;

            return new GeneralDeviceReading(valueType, clock, val);
        }
    }
}
