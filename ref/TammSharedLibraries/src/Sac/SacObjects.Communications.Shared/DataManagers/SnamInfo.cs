using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SACObjects.Communications.DataManagers
{
    public class SnamInfo
    {
        public enum SnamDeviceType : byte
        {
            //Fiorentini
            Floweb_EmulFiomec12 = 0x00,    // Floweb in emulazione FIOMEC 12 volumetrico (monocanale, se doppio stream risponde su adr.primo+1)
            Floweb_EmulFiomec22 = 0x03,    // Floweb in emulazione FIOMEC 22 venturimetrico (monocanale, doppio dP, se doppio stream risponde su adr.primo+1)
            Floweb_VolumetricCh1 = 0x0D,   // Floweb volumetrico monocanale
            Floweb_VolumetricCh2 = 0x0E,   // Floweb volumetrico bicanale
            Floweb_UltrasonicCh1 = 0x0F,   // Floweb ultrasonico (volumetrico speciale) monocanale
            Floweb_UltrasonicCh2 = 0x10,   // Floweb ultrasonico (volumetrico speciale) bicanale
            Floweb_VenturCh1 = 0x11,       // Floweb venturimetrico monocanale
            Floweb_VenturCh2 = 0x12,       // Floweb venturimetrico bicanale

            //IGS
            //Attenzione!! nella documentazione i codici sono 0x42... 0x45.
            //Ma comunicando con gli apparati si vede che sono decimali: 42...45
            Flowti702_VolumetricCh1 = 0x2A,    //FLOWTI 702-1 Volumetrico monocanale (42)
            Flowti702_VolumetricCh2 = 0x2B,    //FLOWTI 702-2 Volumetrico bicanale   (43)
            Flowti704_VenturCh1 = 0x2C,    //FLOWTI 704-1 Venturimetrico monocanale  (44)
            Flowti704_VenturCh2 = 0x2D,    //FLOWTI 704-2 Venturimetrico bicanale    (45)

            //D&D
            //Verificare che siano davvero dei D&D
            //non rispondono alle richieste di tipo 01 (Dati giornalieri mese corrente).
            DeD_IMP_8FC = 0xB5,
            DeD_IMP_FC2 = 0xB9,

            //ITI - INSTROMET
            ITI_702_Volumetric = 0xC8,

            None = 0xFF
        }

        public enum SnamObjectCode : ushort
        {
            None = 0x000,
            CodiceRemi = 0x0001,
            SysConfig = 0x0002,
            CallDateTime = 0x0003,
            //CallDate = 0x0004,
            //CallTime = 0x0005,
            PrintIntervall = 0x0006,
            CurrDiag = 0x0007,
            PressCons = 0x0008,
            PressMisura = 0x0009,
            TempMisura = 0x000A,
            Portata = 0x000B,

            //Tabella dati programmati (Floweb)
            OFG = 0x000C,
            PortataMin = 0x000D,
            PortataMax = 0x000E,
            PortataMaxNom = 0x000F,
            PressBaromBar = 0x0010,
            Press4mABar = 0x0011,
            Press20mABar = 0x0012,
            ZS = 0x0013,
            CostMolt = 0x0014,
            RhoS = 0x0015,
            CO2 = 0x0016,
            N2 = 0x0017,
            PC = 0x0018,
            Ignoto1 = 0x0019,
            Ignoto2 = 0x001A,
            Ignoto3 = 0x001B,
            Ignoto4 = 0x001C,
            PImp = 0x001D,
            GiornoProg = 0x001E,
            MeseProg = 0x001F,
            AnnoProg = 0x0020,
            GiornoStartDST = 0x0021,
            MeseStartDST = 0x0022,
            GiornoEndDST = 0x0023,
            MeseEndDST = 0x0024,
            OraProg = 0x0025,
            MinutiProg = 0x0026,

            //Tabella dati calcolati (Floweb)
            PortataIstantaneaSm3h,
            PressioneBar,
            TempKelvin,
            ZetaStandard,
            KTVO,

            //Tabella dati correnti per controllo (TestBox)
            TotalizzatoreCorretto,
            TotalizzatoreMisurato
        }

        public enum SnamDeviceFamily : byte
        {
            None = 0x00,
            Fiorentini = 0x01,
            Igs = 0x02,
            DeD = 0x03,
            Iti = 0x04,
        }

        public enum SnamMsgCode : byte
        {
            DailyCurrentMonth = 0x01,
            DailyLastMonth = 0x02,
            MontlyCurrentMonth = 0x03,
            MontlyLastMonth = 0x04,
            TraceQLastDay = 0x05,
            TraceQCurrentDay = 0x06,
            ComputedData = 0x07,
            ProgrammedData = 0x08,
            Traces = 0x0A,
            Daily = 0x0B,
            CurrentControl = 0x0C
        }

        //------------------------------------------------------------

        public class SnamTableEntry
        {
            public readonly SnamObjectCode snamObj; //Serve per riconoscere i valori da salvare nelle strutture
            public readonly byte length;
            public readonly uint kmolt;

            public SnamTableEntry(SnamObjectCode objCode, byte len, uint k)
            {
                snamObj = objCode;
                length = len;
                kmolt = k;
            }
        }

        public class SnamObjectDescriptor
        {
            public SnamObjectCode snamObjCode;
            public int valueLength; //Serve davvero?
            public GrdfMappingType valueType;  //Serve davvero?
            public int kmolt;

            public SnamObjectDescriptor(SnamObjectCode objcode, int length, GrdfMappingType type, int k)
            {
                snamObjCode = objcode;
                valueLength = length;
                valueType = type;
                kmolt = k;
            }
        }

        public static class SnamObjectInfo
        {
            static readonly Dictionary<OutType, SnamObjectCode> objsInfo;
            static List<SnamObjectDescriptor> snamObjectDescriptors;

            static SnamObjectInfo()
            {
                objsInfo = new Dictionary<OutType, SnamObjectCode>
            {
                { OutType.Qb_15, SnamObjectCode.Portata },
                { OutType.Pu_15, SnamObjectCode.PressCons },
                { OutType.Pu_max, SnamObjectCode.PressCons },
                { OutType.Pu_min, SnamObjectCode.PressCons },
                { OutType.P_15, SnamObjectCode.PressMisura },
                { OutType.P_max, SnamObjectCode.PressMisura },
                { OutType.P_min, SnamObjectCode.PressMisura },
                { OutType.T_15, SnamObjectCode.TempMisura }
                //{ OutType.T_max, SnamObjectCode.TempMisura }
                //{ OutType.T_min, SnamObjectCode.TempMisura }
            };
            }


            //Uso questo doppio passaggio (da outType a SnamObjectCode e da SnamObjectCode a descriptor) perchè
            //potrei avere più outtype che puntano allo stesso SnamObjectCode. Ad esempio P_15 e P_h verrebbero 
            //mappati su SnamObjectCode.PressMisura.
            public static SnamObjectDescriptor FindDescriptor(OutType outType)
            {
                try
                {
                    SnamObjectCode objCode = objsInfo[outType];
                    return FindDescriptor(objCode);
                }
                catch
                {
                    return null;
                }
            }

            public static SnamObjectDescriptor FindDescriptor(SnamObjectCode snamCode)
            {
                try
                {
                    if (snamObjectDescriptors == null)
                    {
                        snamObjectDescriptors = new List<SnamObjectDescriptor>
                    {
                        new SnamObjectDescriptor(SnamObjectCode.PressCons, 2, GrdfMappingType.TypeUshort, 100),
                        new SnamObjectDescriptor(SnamObjectCode.PressMisura, 2, GrdfMappingType.TypeUshort, 100),
                        new SnamObjectDescriptor(SnamObjectCode.TempMisura, 2, GrdfMappingType.TypeUshort, 100)
                    };
                    }
                    SnamObjectDescriptor retVal = snamObjectDescriptors.Single(desc => desc.snamObjCode == snamCode);
                    return retVal;
                }
                catch
                {
                    return null;
                }
            }

            //In pratica la famiglia identifica il DataManager
            public static SnamDeviceFamily GetDeviceFamily(SnamDeviceType devType)
            {
                if (!Enum.IsDefined(typeof(SnamDeviceType), devType))
                    return SnamDeviceFamily.None;

                if ((devType >= SnamDeviceType.Floweb_EmulFiomec12) && (devType <= SnamDeviceType.Floweb_VenturCh2))
                    return SnamDeviceFamily.Fiorentini;

                if ((devType >= SnamDeviceType.Flowti702_VolumetricCh1) && (devType <= SnamDeviceType.Flowti704_VenturCh2))
                    return SnamDeviceFamily.Igs;

                if ((devType >= SnamDeviceType.DeD_IMP_8FC) && (devType <= SnamDeviceType.DeD_IMP_FC2))
                    return SnamDeviceFamily.DeD;

                if (devType == SnamDeviceType.ITI_702_Volumetric)
                    return SnamDeviceFamily.Iti;

                return SnamDeviceFamily.None;
            }
        }

        public class SnamPacket
        {
            const byte begFrame = 0x0A;
            const byte endFrame = 0x0D;

            #region Campi del pacchetto 

            private readonly byte beginPacket = begFrame;

            private readonly byte len;
            public byte Length
            {
                get { return len; }
            }

            private readonly byte addrLev1 = 1;
            public byte AddressLevel1
            {
                get { return addrLev1; }
            }

            private readonly byte addrLev2 = 2;
            public byte AddressLevel2
            {
                get { return addrLev2; }
            }

            public byte addrLev3;
            public SnamMsgCode msgCode;

            public byte[] msgBody = null;

            private readonly byte xor;
            public byte XorCheck
            {
                get { return xor; }
            }
            private readonly byte endPacket = endFrame;

            #endregion

            // Costruttore per i pacchetti da inviare
            private SnamPacket(SnamMsgCode code, byte channel, byte[] body = null)
            {
                msgCode = code;
                addrLev3 = channel;
                int bodyLength = 0;
                if (body != null)
                {
                    bodyLength = body.Length;
                    msgBody = new byte[bodyLength];
                    Array.Copy(body, msgBody, msgBody.Length);
                }
                len = (byte)(8 + bodyLength);
                xor = XorCalculate();
            }

            // Costruttore per i pacchetti ricevuti
            public SnamPacket(byte[] byteArray)
            {
                beginPacket = byteArray[0];
                len = byteArray[1];
                addrLev1 = byteArray[2];
                addrLev2 = byteArray[3];
                addrLev3 = byteArray[4];
                msgCode = (SnamMsgCode)byteArray[5];
                if (byteArray.Length > 8)
                {
                    int bodyLen = byteArray.Length - 8;
                    msgBody = new byte[bodyLen];
                    Array.Copy(byteArray, 6, msgBody, 0, bodyLen);
                }
                xor = byteArray[byteArray.Length - 2];
                endPacket = byteArray[byteArray.Length - 1];
            }

            public static SnamPacket BuildPacketfor(SnamMsgCode code, byte channel, params byte[] parameters)
            {
                uint numbOfParams = ParamsNumberForMsgType(code);
                if (numbOfParams != parameters.Length)
                {
                    throw (new ArgumentOutOfRangeException($"Message type {code} needs {numbOfParams} arguments"));
                }

                return new SnamPacket(code, channel, parameters);
            }

            private static uint ParamsNumberForMsgType(SnamMsgCode code)
            {
                uint paramsNumber = 0;

                switch (code)
                {
                    case SnamMsgCode.DailyCurrentMonth:
                    case SnamMsgCode.DailyLastMonth:
                    case SnamMsgCode.TraceQLastDay:
                    case SnamMsgCode.TraceQCurrentDay:
                    case SnamMsgCode.Traces:
                        paramsNumber = 2;
                        break;

                    case SnamMsgCode.Daily:
                        paramsNumber = 4;
                        break;

                    default:
                        break;
                }

                return paramsNumber;
            }

            public byte[] StructToByteArray()
            {
                int bodySize = msgBody?.Length ?? 0;

                byte[] byteArray = new byte[bodySize + 8];

                byteArray[0] = beginPacket;
                byteArray[1] = len;
                byteArray[2] = addrLev1;
                byteArray[3] = addrLev2;
                byteArray[4] = addrLev3;
                byteArray[5] = (byte)msgCode;

                if (bodySize > 0)
                {
                    Array.Copy(msgBody, 0, byteArray, 6, bodySize);
                }
                byteArray[6 + bodySize] = xor;
                byteArray[7 + bodySize] = endPacket;
                return byteArray;
            }

            public byte XorCalculate()
            {
                byte[] byteArray = StructToByteArray();
                byte xorCheck = byteArray[1];
                for (int i = 2; i <= byteArray.Length - 3; i++)
                {
                    xorCheck = (byte)(xorCheck ^ byteArray[i]);
                }
                return xorCheck;
            }
        }
    }
}
