using SACObjects.Communications.Devices;
using System;
using System.IO;
using System.Linq;
using static SACObjects.Communications.DataManagers.CtzInfo;

namespace SACObjects.Communications.Protocols
{
    public class ContazNBIoTRev01Protocol : ContazNBIoTProtocol
    {
        public ContazNBIoTRev01Protocol(IBaseDevice device) 
            : base(device)
        {
        }

        #region override dei metodi per costruzione pacchetti 

        public override byte[] buildConnectionParamsPacketPayload(CtzConnectionParameters connParameters)
        {
            byte[] baseBa = base.buildConnectionParamsPacketPayload(connParameters);

            MemoryStream ms = new MemoryStream();
            ms.WriteByte(connParameters.RAIMode);
            ms.Write(connParameters.RATTimer, 0, connParameters.RATTimer.Length);
            ms.Write(connParameters.TAUTimer, 0, connParameters.TAUTimer.Length);
            ms.Write(connParameters.eDRX, 0, connParameters.eDRX.Length);
            ms.Write(connParameters.bands, 0, connParameters.bands.Length);
            byte[] tail = ms.ToArray();

            byte[] payload = baseBa.Concat(tail).ToArray();
            return payload;
        }

        protected override void writeActivationByte(MemoryStream ms, byte? manualTries)
        {
            //Attivazione
            ms.WriteByte(1);

            //Massimo numero di connessioni manuali giornaliere. 
            //Il valore 0 vuol dire che non si dà la possibilità di fare connessioni manuali.
            //Il valore 255 vuol dire che si possono fare infinite connessioni manuali.
            //Metto 3, in modo che un eventuale operatore in campo possa fare qualche chiamata di test.
            //Spero che non si chieda di parametrizzarlo.
            //No. Ripristino il valore precedentemente letto. Metto 3 solo se non ho il vecchio valore.
            ms.WriteByte(manualTries ?? 3);
        }

        protected override byte[] getEmptyDataLoggerReadingDataBytes()
        {
            return new DataLoggerReadingDataRev01().GetBytes();
        }

        #endregion override dei metodi per costruzione pacchetti 

        #region strutture che compongono i pacchetti

        public class Start
        {
            public byte intervalByte; //Intervallo di campionamento in minuti
            public byte interval
            {
                //get { return intervalByte; }
                set { intervalByte = value; }
            }

            protected byte readTypeByte;
            public byte readType
            {
                //get { return readTypeByte; }
                set { readTypeByte = value; }
            }

            protected byte[] mStruct;
            public void setMstruct(byte[] mstruct)
            {
                mStruct = mstruct;
            }

            public Start()
            {
                intervalByte = 0;
                readTypeByte = 0;
                //FIX_DISABLED_MSTRUCT modificato mettendo il valore 61 nel campo minuti      
                mStruct = new byte[] { 0x3d, 0x00, 0x00, 0x00, 0x00 };
            }

            public byte[] getBytes()
            {
                if (mStruct == null)
                    return null;

                byte[] retVal = new byte[mStruct.Length + 2];
                retVal[0] = intervalByte;
                retVal[1] = readTypeByte;
                Array.Copy(mStruct, 0, retVal, 2, mStruct.Length);
                return retVal;
            }
        }

        public class Stop : Rdm
        {
        }

        public class DataLoggerReadingDataRev01 : DataLoggerReadingDataBase
        {
            //public byte active; presente nella classe base
            protected Start[] startStructArray;

            //Secondo la documentazione "Reading objects description"   Written by: Javier Santacruz Date: 24/Apr/2020
            //la struttura di stop contiene il mode e una struttura M per indicare l'istante di fine campagna.
            //è identica alla Rdm, Tra le strutture Rdm e Stop cambia solo il significato del byte "mode"
            protected Stop[] stopStructArray;
            //public byte[][] serialNumbers;  presente nella classe base


            public DataLoggerReadingDataRev01()
            {
                Active = 0;

                startStructArray = new Start[MAX_READ];
                stopStructArray = new Stop[MAX_READ];
                for (int i = 0; i < MAX_READ; i++)
                {
                    startStructArray[i] = new Start();
                    stopStructArray[i] = new Stop();
                }
                serialNumbers = new byte[MAX_READ][];

                for (int i = 0; i < MAX_READ; i++)
                {
                    serialNumbers[i] = new byte[8];
                }
            }

            public void setStartStruct(int index, Start startStruct)
            {
                startStructArray[index] = startStruct;
            }

            public void setStopStruct(int index, Stop stopStruct)
            {
                stopStructArray[index] = stopStruct;
            }

            public override byte[] GetBytes()
            {
                MemoryStream ms = new MemoryStream();
                ms.WriteByte(Active);

                byte[] buffer;
                for (int i = 0; i < MAX_READ; i++)
                {
                    buffer = startStructArray[i].getBytes();
                    ms.Write(buffer, 0, buffer.Length);
                }


                for (int i = 0; i < MAX_READ; i++)
                {
                    buffer = stopStructArray[i].GetBytes();
                    ms.Write(buffer, 0, buffer.Length);
                }

                for (int i = 0; i < MAX_READ; i++)
                {
                    ms.Write(serialNumbers[i], 0, serialNumbers[i].Length);
                }

                return ms.ToArray();
            }
        }

        #endregion strutture che compongono i pacchetti
    }
}
