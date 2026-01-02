using System;
using System.Linq;
using System.Net;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace PersistentStore
{
    //Classe di appoggio per decodificare i comandi che si presentano con la stessa sintassi per il DLMS ed il CTR... ed altro.
    public static class CommonCommandsDecoder
    {
        //region Autoconnect
        private static char[] admittedTypes = { 'f', 'F', 'r', 'R', 'd', 'D' };
        public static CallingWindow[] ExtractCallingWindowArray(string value)
        {
            if (string.IsNullOrEmpty(value) || !value.Contains(';'))
                return new CallingWindow[0];
            string[] windowsArray = value.Split('-');
            CallingWindow[] cwArray = new CallingWindow[windowsArray.Length];

            for (int i = 0; i < windowsArray.Length; i++)
            {
                string[] sValues = windowsArray[i].Split(';');
                cwArray[i] = new CallingWindow
                {
                    type = sValues[0][0]
                };

                if (!admittedTypes.Contains(cwArray[i].type))
                {
                    throw new Exception("Invalid value for Random/Fixed parameter");
                }

                cwArray[i].intervalInSeconds = int.Parse(sValues[1]);

                if (!ushort.TryParse(sValues[2], out cwArray[i].start_year))
                {
                    cwArray[i].start_year = 0xFFFF;
                }

                if (!byte.TryParse(sValues[3], out cwArray[i].start_month))
                {
                    cwArray[i].start_month = 0xFF;
                }
                else
                {
                    if ((cwArray[i].start_month < 1) || (cwArray[i].start_month > 12))
                    {
                        throw new Exception("Invalid value for start month");
                    }
                }

                if (!byte.TryParse(sValues[4], out cwArray[i].start_day))
                {
                    cwArray[i].start_day = 0xFF;
                }
                else
                {
                    if ((cwArray[i].start_day < 1) || (cwArray[i].start_day > 31))
                    {
                        throw new Exception("Invalid value for start day");
                    }
                }

                if (!byte.TryParse(sValues[5], out cwArray[i].start_weekDay))
                {
                    cwArray[i].start_weekDay = 0xFF;
                }
                else
                {
                    if (!Enum.IsDefined(typeof(DlmsDateTime.UniTSDayOfWeek), (int)cwArray[i].start_weekDay))
                    {
                        throw new ArgumentException("Invalid value for day of week");
                    }
                }

                cwArray[i].start_hour = byte.Parse(sValues[6]);
                if (cwArray[i].start_hour > 23)
                {
                    throw new ArgumentException("Invalid value for start hour");
                }

                cwArray[i].start_minute = byte.Parse(sValues[7]);
                if (cwArray[i].start_minute > 59)
                {
                    throw new ArgumentException("Invalid value for start minutes");
                }

                //Campo secondi opzionale: default = 0
                if (!byte.TryParse(sValues[8], out cwArray[i].start_second))
                {
                    cwArray[i].start_second = 0;
                }
                else
                {
                    if (cwArray[i].start_second > 59)
                    {
                        throw new ArgumentException("Invalid value for day of week");
                    }
                }

                //I parametri di fine non sono necessati per la modalità 'Fixed
                if (cwArray[i].type != 'F' && cwArray[i].type != 'f')
                {
                    cwArray[i].end_hour = byte.Parse(sValues[9]);
                    if (cwArray[i].end_hour > 23)
                    {
                        throw new ArgumentException("Invalid value for end hour");
                    }

                    cwArray[i].end_minute = byte.Parse(sValues[10]);
                    if (cwArray[i].end_minute > 59)
                    {
                        throw new ArgumentException("Invalid value for end minutes");
                    }

                    //Campo secondi opzionale: default = 0
                    if (!byte.TryParse(sValues[11], out cwArray[i].end_second))
                    {
                        cwArray[i].end_second = 0;
                    }
                    else
                    {
                        if (cwArray[i].end_second > 59)
                        {
                            throw new ArgumentException("Invalid value for end seconds");
                        }
                    }
                }
            }
            return cwArray;
        }

        //region Riftel

        public static bool CheckRiftel(string idtlt, string[] values)
        {
            string type = values[0].ToUpper();

            //Controllo sui possibili valori assumibili dalle stringhe
            if ((type != "GPRS") && (type != "SMS") && (type != "UDP"))
            {
                LoggerManager.Warn($"ID {idtlt} Invalid address type {type}");
                return false;
            }

            //Controllo sul numero di parametri di ogni stringa
            if ((type == "UDP" && values.Length != 3) || (type == "GPRS" && values.Length != 3) || (type == "SMS" && values.Length != 2))
            {
                LoggerManager.Warn($"ID {idtlt} Wrong number of arguments {values.Length} for address type {type}");
                return false;
            }

            return true;
        }

        public static RiftelParameters GetRiftelParams(string idtlt, MdmCommand commandCode, string[] values)
        {
            RiftelParameters retVal = null;

            string type = values[0].ToUpper();
            if (type == "GPRS" || type == "UDP")
            {
                retVal = new RiftelParameters();
                string strIPAddr = values[1];
                if (!IPAddress.TryParse(strIPAddr, out IPAddress ipAddress))
                {
                    LoggerManager.Warn($"ID {idtlt} Invalid IP address {strIPAddr}");
                    return null;
                }

                string strPort = values[2];
                if (!UInt16.TryParse(values[2], out ushort port))
                {
                    LoggerManager.Warn($"ID {idtlt} Invalid port {strPort}");
                    return null;
                }

                retVal.commandCode = commandCode;
                retVal.addressType = type;
                retVal.ipAddress = ipAddress;
                retVal.port = port;
                retVal.telNum = string.Empty;
            }
            else if (type == "SMS")
            {
                retVal = new RiftelParameters
                {
                    commandCode = commandCode,
                    addressType = type,
                    ipAddress = null,
                    port = 0,
                    telNum = values[1]
                };
            }
            else
            {
                LoggerManager.Warn($"ID {idtlt} Wrong address type {type.ToUpper()}");
            }

            return retVal;
        }


        //region APN
        public static bool CheckAPN(string idtlt, string[] values)
        {
            //Controllo sul numero di parametri di ogni stringa
            if (values.Length != 3)
            {
                LoggerManager.Warn($"ID {idtlt} Wrong number of arguments {values.Length} for APN command");
                return false;
            }

            return true;
        }
    }

    public class CallingWindow
    {
        public char type;
        public int intervalInSeconds;
        public ushort start_year;
        public byte start_month;
        public byte start_day;
        public byte start_weekDay;
        public byte start_hour;
        public byte start_minute;
        public byte start_second;
        public byte end_hour;
        public byte end_minute;
        public byte end_second;
    }

    public class RiftelParameters
    {
        public MdmCommand commandCode;
        public string addressType;
        public IPAddress ipAddress;
        public ushort port;
        public string telNum;
    }
}
