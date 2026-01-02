using System.Net;

namespace SACObjects.Abstractions
{
    public static class ParseHelper
    {
        // Handles IPv4 and IPv6 notation.
        public static bool TryParse(string endPoint, out IPEndPoint ipep)
        {
            if (string.IsNullOrEmpty(endPoint))
            {
                //throw new FormatException("Invalid endpoint format");
                ipep = null;
                return false;
            }
            string[] ep = endPoint.Split(':');
            if (ep.Length < 2)
            {
                //throw new FormatException("Invalid endpoint format");
                ipep = null;
                return false;
            }
            IPAddress ip;
            if (ep.Length > 2)
            {
                if (!IPAddress.TryParse(string.Join(":", ep, 0, ep.Length - 1), out ip))
                {
                    //throw new FormatException("Invalid ip-adress");
                    ipep = null;
                    return false;
                }
            }
            else
            {
                if (ep[0] == "0.0.0.0")
                {
                    ip = IPAddress.Any;
                }
                else
                {
                    if (!IPAddress.TryParse(ep[0], out ip))
                    {
                        //throw new FormatException("Invalid ip-adress");
                        ipep = null;
                        return false;
                    }
                }
            }
            if (!int.TryParse(ep[ep.Length - 1], out int port))
            {
                //throw new FormatException("Invalid port");
                ipep = null;
                return false;
            }
            ipep = new IPEndPoint(ip, port);
            return true;
        }

        //bool: se lo standard fallisce fa un tentativo sullo 0/1 dell'XML
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out bool result)
        {
            if (bool.TryParse(s, out result))
                return true;
            if (int.TryParse(s, out int baseValue))
            {
                result = (baseValue != 0);
                return true;
            }
            result = false;
            return false;
        }
    }
}
