using System;
using System.Globalization;
using System.Threading;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Modbus.Methods.FIO.MiniDL
{
    public abstract class MiniDLGasCompositionBaseMethod : ModbusFIOCommandWithResultBaseMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLGasCompositionBaseMethod(IDevice device)
            : base(341, ModbusSlave.Slave8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
    }

    public class MiniDLFlowComputerResetConfigurationToCurrentSettingsMethod : MiniDLGasCompositionBaseMethod
    {
        public MiniDLFlowComputerResetConfigurationToCurrentSettingsMethod(IDevice device)
            : base(device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLFlowComputerResetConfigurationToCurrentSettingsMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            const ushort resetAllParametersToCurrentSettingsCommandID = 3;
            SetValue(resetAllParametersToCurrentSettingsCommandID);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            int waitForDeviceAcknowledgmentMsec = 2000;
            Thread.Sleep(waitForDeviceAcknowledgmentMsec);
        }
    }

    public class MiniDLFlowComputerSetConfigurationMethod : MiniDLGasCompositionBaseMethod
    {
        private ITMDeviceData _valuesForReading;
        private ITMDeviceData _valuesForWriting;

        public MiniDLFlowComputerSetConfigurationMethod(IDevice device)
            : base(device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLFlowComputerSetConfigurationMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            const ushort setAllParametersCommandID = 4;
            SetValue(setAllParametersCommandID);
            _valuesForReading = valuesForReading;
            _valuesForWriting = valuesForWriting;
        }

        public override void CheckResult()
        {
            try
            {
                base.CheckResult();

                _valuesForReading.MiniDL.AnalysisData.TS.SetValue(_valuesForWriting.MiniDL.AnalysisData.TS.Value, _valuesForWriting.MiniDL.AnalysisData.TS.ValueException);
                _valuesForReading.MiniDL.AnalysisData.PS.SetValue(_valuesForWriting.MiniDL.AnalysisData.PS.Value, _valuesForWriting.MiniDL.AnalysisData.PS.ValueException);
                _valuesForReading.MiniDL.AnalysisData.THS.SetValue(_valuesForWriting.MiniDL.AnalysisData.THS.Value, _valuesForWriting.MiniDL.AnalysisData.THS.ValueException);
                _valuesForReading.MiniDL.AnalysisData.TGR.SetValue(_valuesForWriting.MiniDL.AnalysisData.TGR.Value, _valuesForWriting.MiniDL.AnalysisData.TGR.ValueException);
                _valuesForReading.MiniDL.AnalysisData.PGR.SetValue(_valuesForWriting.MiniDL.AnalysisData.PGR.Value, _valuesForWriting.MiniDL.AnalysisData.PGR.ValueException);
                _valuesForReading.MiniDL.AnalysisData.N2.SetValue(_valuesForWriting.MiniDL.AnalysisData.N2.Value, _valuesForWriting.MiniDL.AnalysisData.N2.ValueException);
                _valuesForReading.MiniDL.AnalysisData.CO.SetValue(_valuesForWriting.MiniDL.AnalysisData.CO.Value, _valuesForWriting.MiniDL.AnalysisData.CO.ValueException);
                _valuesForReading.MiniDL.AnalysisData.CO2.SetValue(_valuesForWriting.MiniDL.AnalysisData.CO2.Value, _valuesForWriting.MiniDL.AnalysisData.CO2.ValueException);
                _valuesForReading.MiniDL.AnalysisData.GRGR.SetValue(_valuesForWriting.MiniDL.AnalysisData.GRGR.Value, _valuesForWriting.MiniDL.AnalysisData.GRGR.ValueException);
                _valuesForReading.MiniDL.AnalysisData.H2.SetValue(_valuesForWriting.MiniDL.AnalysisData.H2.Value, _valuesForWriting.MiniDL.AnalysisData.H2.ValueException);
                _valuesForReading.MiniDL.AnalysisData.HV.SetValue(_valuesForWriting.MiniDL.AnalysisData.HV.Value, _valuesForWriting.MiniDL.AnalysisData.HV.ValueException);
                _valuesForReading.MiniDL.AnalysisData.PD.SetValue(_valuesForWriting.MiniDL.AnalysisData.PD.Value, _valuesForWriting.MiniDL.AnalysisData.PD.ValueException);
                _valuesForReading.MiniDL.AnalysisData.RHOS.SetValue(_valuesForWriting.MiniDL.AnalysisData.RHOS.Value, _valuesForWriting.MiniDL.AnalysisData.RHOS.ValueException);
                _valuesForReading.MiniDL.AnalysisData.TD.SetValue(_valuesForWriting.MiniDL.AnalysisData.TD.Value, _valuesForWriting.MiniDL.AnalysisData.TD.ValueException);
                _valuesForReading.MiniDL.AnalysisData.TH.SetValue(_valuesForWriting.MiniDL.AnalysisData.TH.Value, _valuesForWriting.MiniDL.AnalysisData.TH.ValueException);
                _valuesForReading.MiniDL.AnalysisData.ZFormula.SetValue(_valuesForWriting.MiniDL.AnalysisData.ZFormula.Value, _valuesForWriting.MiniDL.AnalysisData.ZFormula.ValueException);
                _valuesForReading.MiniDL.AnalysisData.ZSP.SetValue(_valuesForWriting.MiniDL.AnalysisData.ZSP.Value, _valuesForWriting.MiniDL.AnalysisData.ZSP.ValueException);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}