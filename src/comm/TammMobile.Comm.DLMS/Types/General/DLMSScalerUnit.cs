namespace TammMobile.Comm.Dlms.Types.General
{
    public class DLMSScalerUnit
    {
        public DLMSScalerUnit()
        {
            Scaler = 1;
            Unit = DLMSUnit.None;
        }

        public DLMSScalerUnit(sbyte scaler, DLMSUnit unit)
        {
            Scaler = scaler;
            Unit = unit;
        }

        public sbyte Scaler { get; set; }

        public DLMSUnit Unit { get; set; }

        public override string ToString()
        {
            return string.Format("Scaler:{0}, Unit:{1}", this.Scaler, this.Unit);
        }
    }
}
