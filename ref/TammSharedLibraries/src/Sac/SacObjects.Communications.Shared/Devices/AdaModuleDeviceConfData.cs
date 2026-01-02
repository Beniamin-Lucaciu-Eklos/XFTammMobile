using System.Linq;

namespace SACObjects.Communications.Devices
{
    public class AdaModuleDeviceConfData : DeviceBaseConfData
    {
        public string comPort { get; set; }
        public string discos { get; set; }       //Identifica il distributore (o lista di distributori) a cui è dedicato il modem
        public string builder { get; set; }

        public bool DecodeParams(string key, string value)
        {
            string[] valueStringArray = value.Split(';');
            if (valueStringArray.Any(s => string.IsNullOrEmpty(s)))
                return false;

            if (valueStringArray.Length == 2)
            {
                comPort = key;
                discos = valueStringArray[0];
                builder = valueStringArray[1];
                return true;
            }
            else if (valueStringArray.Length == 3 && valueStringArray[0] == "ADA_MODULE")
            {
                comPort = key;
                discos = valueStringArray[1];
                builder = valueStringArray[2];
                return true;
            }
            return false;
        }
    }
}