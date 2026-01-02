using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types.General
{
    public class SsmAquoSystemTitle
    {
        public virtual void SetValue(string ldn)
        {
            if (ldn is not null && ldn.Length == 16)
            {
                ManufacturerID = ldn.Substring(0, 3);
                Type = ldn.Substring(5, 1);
                Caliber = ldn.Substring(6, 1);
                RadioVersion = ldn.Substring(7, 1);
                SerialNumber = ldn.Substring(8, 8);
            }
            else
            {
                ManufacturerID = null;
                Type = null;
                Caliber = null;
                RadioVersion = null;
                SerialNumber = null;
            }
        }

        public string ManufacturerID { get; private set; }

        public string Type { get; private set; }

        public string Caliber { get; private set; }

        public string RadioVersion { get; private set; }

        public string SerialNumber { get; private set; }
    }
}
