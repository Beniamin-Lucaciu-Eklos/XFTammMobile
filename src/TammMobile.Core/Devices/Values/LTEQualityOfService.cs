using System;

namespace TammMobile.Core.Devices
{
    public class LTEQualityOfService
    {
        public LTEQualityOfService()
            : this(null, Format.Undefined)
        {
        }

        public enum Format
        {
            Undefined,
            BlueBook12,
            BlueBook13,
            BlueBook14,
            BlueBook15,
        }

        public LTEQualityOfService(object[] content, Enum format)
        {
            Content = content;

            if (Content is not null)
                Initialize(format);
        }

        private void Initialize(Enum format)
        {
            Rsrq = null;
            Rsrp = null;

            switch (format)
            {
                case Format.BlueBook14:
                case Format.BlueBook15:
                    {
                        int rsrqRaw = ((Tsm.Dlms.Type.DlmsInteger)Content[0]).Value;
                        int rsrpRaw = ((Tsm.Dlms.Type.DlmsInteger)Content[1]).Value;

                        if (rsrqRaw >= 0 && rsrqRaw <= 32)
                        {
                            if (rsrqRaw == 0)
                                Rsrq = -19.5;
                            else if (rsrqRaw == 1)
                                Rsrq = -19;
                            else if (rsrqRaw >= 2 && rsrqRaw <= 31)
                                Rsrq = -19.5 + (rsrqRaw * 0.5);
                            else if (rsrqRaw == 32)
                                Rsrq = -3.5;
                            else if (rsrqRaw == 33 || rsrqRaw == 34)
                                Rsrq = -3;
                            else if (rsrqRaw == 35)
                                Rsrq = -2.5;
                            else if (rsrqRaw == 36)
                                Rsrq = -2;
                            else if (rsrqRaw >= 37 && rsrqRaw <= 45)
                                Rsrq = -1.5;
                            else if (rsrqRaw == 46)
                                Rsrq = 2.5;
                            else if (rsrqRaw >= -28 && rsrqRaw <= -1)
                                Rsrq = -19 + (rsrqRaw * 0.5);
                            else if (rsrqRaw == -29)
                                Rsrq = -33.5;
                            else if (rsrqRaw == -30)
                                Rsrq = -34;
                        }

                        if (rsrpRaw >= 0 && rsrpRaw <= 96)
                            Rsrp = -140 + rsrpRaw;
                        else if (rsrpRaw == 97)
                            Rsrp = -44;
                        else if (rsrpRaw >= -15 && rsrpRaw <= -1)
                            Rsrp = -139 + rsrpRaw;
                        else if (rsrpRaw == -16)
                            Rsrp = -155;
                        else if (rsrpRaw == -17)
                            Rsrp = -156;
                    }
                    break;

                case Format.BlueBook12:
                case Format.BlueBook13:
                default:
                    {
                        byte rsrqRaw = ((Tsm.Dlms.Type.DlmsUnsigned)Content[2]).Value;
                        byte rsrpRaw = ((Tsm.Dlms.Type.DlmsUnsigned)Content[3]).Value;

                        if (rsrqRaw >= 0 && rsrqRaw <= 32)
                        {
                            if (rsrqRaw == 0)
                                Rsrq = -19.5;
                            else if (rsrqRaw == 1)
                                Rsrq = -19;
                            else if (rsrqRaw >= 2 && rsrqRaw <= 31)
                                Rsrq = -19.5 + (rsrqRaw * 0.5);
                            else if (rsrqRaw == 32)
                                Rsrq = -3;
                        }

                        if (rsrpRaw >= 0 && rsrpRaw <= 96)
                        {
                            this.Rsrp = (double)(-140 + rsrpRaw);
                        }
                    }
                    break;
            }

        }

        public object[] Content { get; protected set; }

        public double? Rsrq { get; protected set; }

        public double? Rsrp { get; protected set; }
    }
}
