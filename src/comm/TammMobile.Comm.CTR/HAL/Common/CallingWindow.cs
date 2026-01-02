using System;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    //Classe di appoggio per decodificare i comandi che si presentano con la stessa sintassi per il DLMS ed il CTR
    public static class CommonCommandsDecoder
    {
        public static CallingWindow[] extractCallingWindowArray(string value)
        {
            string[] sValues = null;
            string[] windowsArray = value.Split('-');
            CallingWindow[] cwArray = new CallingWindow[windowsArray.Length];
            for (int i = 0; i < windowsArray.Length; i++)
            {
                sValues = windowsArray[i].Split(';');
                cwArray[i] = new CallingWindow();

                CallingWindow cw = new CallingWindow();

                cwArray[i].tipo = sValues[0][0];
                cwArray[i].durataSecondi = int.Parse(sValues[1]);

                if (!ushort.TryParse(sValues[2], out cwArray[i].anno_start))
                {
                    cwArray[i].anno_start = 0xFFFF;
                }

                if (!byte.TryParse(sValues[3], out cwArray[i].mese_start))
                {
                    cwArray[i].mese_start = 0xFF;
                }
                else
                {
                    if ((cwArray[i].mese_start < 1) || (cwArray[i].mese_start > 12))
                    {
                        throw new Exception("Invalid value for start month");
                    }
                }

                if (!byte.TryParse(sValues[4], out cwArray[i].giorno_start))
                {
                    cwArray[i].giorno_start = 0xFF;
                }
                else
                {
                    if ((cwArray[i].giorno_start < 1) || (cwArray[i].giorno_start > 31))
                    {
                        throw new Exception("Invalid value for start day");
                    }
                }

                if (!byte.TryParse(sValues[5], out cwArray[i].giornoSettimana_start))
                {
                    cwArray[i].giornoSettimana_start = 0xFF;
                }
                else
                {
                    if ((cwArray[i].giornoSettimana_start < 1) || (cwArray[i].giornoSettimana_start > 7))
                    {
                        throw new Exception("Invalid value for day of week");
                    }
                }

                cwArray[i].ora_start = byte.Parse(sValues[6]);
                if ((cwArray[i].ora_start < 0) || (cwArray[i].ora_start > 23))
                {
                    throw new Exception("Invalid value for start hour");
                }

                cwArray[i].minuti_start = byte.Parse(sValues[7]);
                if ((cwArray[i].minuti_start < 0) || (cwArray[i].minuti_start > 59))
                {
                    throw new Exception("Invalid value for start minutes");
                }

                cwArray[i].secondi_start = byte.Parse(sValues[8]);
                if ((cwArray[i].secondi_start < 0) || (cwArray[i].secondi_start > 59))
                {
                    throw new Exception("Invalid value for start seconds");
                }

                cwArray[i].ora_end = byte.Parse(sValues[9]);
                if ((cwArray[i].ora_end < 0) || (cwArray[i].ora_end > 23))
                {
                    throw new Exception("Invalid value for end hour");
                }

                cwArray[i].minuti_end = byte.Parse(sValues[10]);
                if ((cwArray[i].minuti_end < 0) || (cwArray[i].minuti_end > 59))
                {
                    throw new Exception("Invalid value for end minutes");
                }

                cwArray[i].secondi_end = byte.Parse(sValues[11]);
                if ((cwArray[i].secondi_end < 0) || (cwArray[i].secondi_end > 59))
                {
                    throw new Exception("Invalid value for end seconds");
                }
            }
            return cwArray;
        }
    }

    public class CallingWindow
    {
        public char tipo;
        public int durataSecondi;
        public ushort anno_start;
        public byte mese_start;
        public byte giorno_start;
        public byte giornoSettimana_start;
        public byte ora_start;
        public byte minuti_start;
        public byte secondi_start;
        public byte ora_end;
        public byte minuti_end;
        public byte secondi_end;
    }
}
