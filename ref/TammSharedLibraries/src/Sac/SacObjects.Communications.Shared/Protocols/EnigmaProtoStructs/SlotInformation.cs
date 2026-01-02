using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Protocols
{

    public class SlotInformation
    {
        private readonly EnigmaDeviceType DevType;


        private readonly byte? Channel;

        //valore minimo registrato nell’intervallo
        private double? Min;

        //Valore medio registrato nell’intervallo
        private double? Med;

        //Valore massimo registrato nell’intervallo
        private double? Max;

        //Deviazione standard di tutti i campioni registrati 
        private double? Dev;

        //Numero secondi da inizio report in cui si è verificato il picco MASSIMO 
        private uint? TimeMax;

        //Numero secondi da inizio report in cui si è verificato il picco MINIMO 
        private uint? TimeMin;

        //Intervallo di campionamento in secondi 
        private uint? TimeSample;

        //Numero totale di campioni registrati 
        private uint? NumberSample;

        //Numero di allarmi sotto la soglia minima 
        private uint? AlarmUnderThLow;

        //Numero di allarmi sopra la portata massima
        private uint? AlarmBelowThHigh;

        //Numero di secondi fuori limite sotto la soglia minima 
        private uint? TimeUnderThLow;

        //Numero di secondi fuori limite sopra la portata massima
        private uint? TimeBelowThHigh;

        public SlotInformation(byte chan, byte[] slot)
        {
            if (slot.Length == 20)
                DevType = EnigmaDeviceType.NXT;
            else if (slot.Length == 25)
                DevType = EnigmaDeviceType.DK;
            else throw new ArgumentOutOfRangeException("slot", $"Invalid slot length {slot.Length}");

            // Lo stream mi ha restituito i byte in ordine inverso, per comodità li rimetto come sono sul manuale
            Array.Reverse(slot);
            Channel = chan;

            if (DevType == EnigmaDeviceType.DK)
                CreateSlotForDK(slot);

            if (DevType == EnigmaDeviceType.NXT)
                CreateSlotForNext(slot);
        }

        private void CreateSlotForDK(byte[] slot)
        {
            Single x;
            x = MinifloatHelper.HalfToSinglePrecision(slot[24], slot[23]);
            if (!Single.IsNaN(x))
            {
                Min = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(slot[22], slot[21]);
            if (!Single.IsNaN(x))
            {
                Med = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(slot[20], slot[19]);
            if (!Single.IsNaN(x))
            {
                Max = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(slot[18], slot[17]);
            if (!Single.IsNaN(x))
            {
                Dev = x;
            }

            TimeBelowThHigh = ExtractUint(slot[2], slot[1], slot[0], 0);
            TimeUnderThLow = ExtractUint(slot[4], slot[3], slot[2], 1);
            AlarmBelowThHigh = ExtractUint(slot[6], slot[5], slot[4], 2);
            AlarmUnderThLow = ExtractUint(slot[8], slot[7], slot[6], 3);
            NumberSample = ExtractUint(slot[10], slot[9], slot[8], 4);
            TimeSample = ExtractUint(0, slot[11], slot[10], 5);
            TimeMin = ExtractUint(slot[14], slot[13], slot[12], 0);
            TimeMax = ExtractUint(slot[16], slot[15], slot[14], 1);
        }

        private void CreateSlotForNext(byte[] slot)
        {
            Single x;
            x = MinifloatHelper.HalfToSinglePrecision(slot[19], slot[18]);
            if (!Single.IsNaN(x))
            {
                Min = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(slot[17], slot[16]);
            if (!Single.IsNaN(x))
            {
                Med = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(slot[15], slot[14]);
            if (!Single.IsNaN(x))
            {
                Max = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(slot[13], slot[12]);
            if (!Single.IsNaN(x))
            {
                Dev = x;
            }

            TimeBelowThHigh = ExtractUint(slot[2], slot[1], slot[0], 0);
            TimeUnderThLow = ExtractUint(slot[4], slot[3], slot[2], 1);
            AlarmBelowThHigh = ExtractUint(slot[6], slot[5], slot[4], 2);
            AlarmUnderThLow = ExtractUint(slot[8], slot[7], slot[6], 3);
            NumberSample = ExtractUint(slot[10], slot[9], slot[8], 4);
            TimeSample = ExtractUint(0, slot[11], slot[10], 5);
        }

        public CathodicRecord CreateCathodicMeasure(string idtlt, DateTime dtv)
        {
            OutType ot = OutType.None;
            switch (Channel)
            {
                case 1:
                    ot = OutType.Canale1;
                    break;

                case 2:
                    ot = OutType.Canale2;
                    break;

                case 3:
                    ot = OutType.Canale3;
                    break;

                case 4:
                    ot = OutType.Canale4;
                    break;

                case 5:
                    ot = OutType.Canale5;
                    break;

                case 6:
                    ot = OutType.Canale6;
                    break;

                case 7:
                    ot = OutType.Canale7;
                    break;

                case 8:
                    ot = OutType.Canale8;
                    break;

                case 9:
                    ot = OutType.Canale9;
                    break;

                case 10:
                    ot = OutType.Canale10;
                    break;

                case 11:
                    ot = OutType.Canale11;
                    break;

                case 12:
                    ot = OutType.Canale12;
                    break;
            }

            if (ot == OutType.None)
                return null;

            CathodicRecord cr = new CathodicRecord()
            {
                IDTLT = idtlt,
                DTV = dtv,
                DTLV = DateTime.Now,
                TYPV = ot,
                VMED = Med,
                VMIN = Min,
                VMAX = Max,
                VVAR = Dev,
                VNAL = AlarmUnderThLow,
                VNAH = AlarmBelowThHigh,
                VTFL = TimeUnderThLow,
                VTFH = TimeBelowThHigh
            };
            return cr;
        }

        private uint ExtractUint(byte b2, byte b1, byte b0, int index)
        {
            int result = (((b2 * 256 + b1) * 256 + b0) >> index) & 0x1FFFF;
            return (uint)result;
        }
    }
}
