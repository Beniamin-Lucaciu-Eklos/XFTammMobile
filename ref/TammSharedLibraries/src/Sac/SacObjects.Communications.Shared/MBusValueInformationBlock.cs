using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public class MBusValueInformationBlock
    {
        public double Kfactor { get { return ValueCode.Multiplier; } }
        public OutType Out_Type { get { return ValueCode.Entity; } }
        public string Description { get { return ValueCode.Description; } }
        public MBusOutType Id { get { return ValueCode.Id; } }

        protected MBusValueCode ValueCode;

        public MBusValueInformationBlock(MBusDataRecord Datarecord, Dictionary<string, MBusValueCode> ManufacturerAsciiTable, Dictionary<int, MBusValueCode> ManufacturerCustomTableDiz)
        {
            if (Datarecord.Vif <= 0x7A)
            {
                //SourceTable = 10
                ValueCode = GetCustomValueCode(ManufacturerCustomTableDiz, Datarecord);
                if (ValueCode.Id == MBusOutType.Unknown)
                    ValueCode = GetValueCode(PrimaryTable, Datarecord.Vib);
            }
            else if (Datarecord.Vif == 0x7B)
            {
                //SourceTable = 14;
                ValueCode = GetValueCode(AlternateTable2, Datarecord.Vib);
            }
            else if (Datarecord.Vif == 0x7C)
            {
                ValueCode = GetAsciiCode(ManufacturerAsciiTable, Datarecord.AsciiVif);
            }
            else if (Datarecord.Vif == 0x7D)
            {
                //SourceTable = 12;
                ValueCode = GetCustomValueCode(ManufacturerCustomTableDiz, Datarecord);
                if (ValueCode.Id == MBusOutType.Unknown)
                    ValueCode = GetValueCode(AlternateTable1, Datarecord.Vib);
            }
            else if (Datarecord.Vif == 0x7E)
            {
                //Any VIF
                throw new ArgumentException("Come posso avere ricevuto questo codice?");
            }
            else if (Datarecord.Vif == 0x7F)
            {
                //ValueCode = GetValueCode(Datarecord.DataBlock, Datarecord.Vib.Skip(1)); Questo ritorna anche il valore non solo il tipo
                ValueCode = GetCustomValueCode(ManufacturerCustomTableDiz, Datarecord);
                if (ValueCode.Id == MBusOutType.Unknown)
                    ValueCode = GetCustomValueCode(CustomTable, Datarecord);
            }
        }

        protected static MBusValueCode GetAsciiCode(Dictionary<string, MBusValueCode> Table, string key)
        {
            MBusValueCode result;
            if (Table.TryGetValue(key, out result))
                return result;
            LoggerManager.Warn("Detected unknown custom VIF-ASCII sequence: " + key);
            return new MBusValueCode("Unknown", OutType.None, MBusOutType.Unknown, 1);
        }

        protected static MBusValueCode GetValueCode(Dictionary<int, MBusValueCode> Table, byte[] Vib)
        {
            //int key = 0;
            //for (int i = 0; i < Vib.Length; i++)
            //    key = (key << 8) + Vib[i];
            int key = Vib.Aggregate(0, (a, b) => (a << 8) + b);
            if (Table.TryGetValue(key, out MBusValueCode result))
                return result;
            return new MBusValueCode("Unknown", OutType.None, MBusOutType.Unknown, 1);
        }

        protected static MBusValueCode GetCustomValueCode(Dictionary<int, MBusValueCode> Table, MBusDataRecord mdr)
        {
            byte[] tmp = mdr.Dib.Concat(mdr.Vib).ToArray();
            int key = tmp.Aggregate(0, (a, b) => (a << 8) | b);
            if (Table.TryGetValue(key, out MBusValueCode result))
                return result;
            return new MBusValueCode("Unknown", OutType.None, MBusOutType.Unknown, 1);
        }

        //Basata su Table10 (+ eventuale ortogonale)
        static readonly Dictionary<int, MBusValueCode> PrimaryTable = new Dictionary<int, MBusValueCode>()
        {
            //Dictionary Initialization

            #region Energy Wh
            [0x05] = new MBusValueCode("Heat Energy E1", OutType.EHeat, 100.0),       // Mw 4 decimali --> W
            [0x06] = new MBusValueCode("Heat Energy E1", OutType.EHeat, 1000.0),      // Kw Nessun decimale --> W
            [0x07] = new MBusValueCode("Heat Energy E1", OutType.EHeat, 10000.0),     // Mw 2 Decimali  --> W
            #endregion

            #region Energy j
            #endregion

            #region Volume m3
            [0x10] = new MBusValueCode("Current reading", OutType.Tot_Vm, 0.000001),
            [0x11] = new MBusValueCode("Current reading", OutType.Tot_Vm, 0.00001),
            [0x12] = new MBusValueCode("Current reading", OutType.Tot_Vm, 0.0001),
            [0x13] = new MBusValueCode("Current reading", OutType.Tot_Vm, 0.001),
            [0x14] = new MBusValueCode("Current reading", OutType.Tot_Vm, 0.01),
            [0x15] = new MBusValueCode("Current reading", OutType.Tot_Vm, 0.1),
            [0x16] = new MBusValueCode("Current reading", OutType.Tot_Vm, 1.0),
            [0x17] = new MBusValueCode("Current reading", OutType.Tot_Vm, 10.0),
            #endregion

            #region Mass Kg
            #endregion

            #region On Time
            #endregion

            #region Operating Time
            [0x22] = new MBusValueCode("Operating Time Hours", OutType.None, 1), // Outtype
            #endregion

            #region Power W
            [0x2D] = new MBusValueCode("Power Actual", OutType.EHeat, 100.0), // Kw con 1 decimale
            #endregion

            #region Power j/h
            #endregion

            #region Volume flow m3/h => [m3/h]
            [0x38] = new MBusValueCode("Flow rate", OutType.Qm, 0.000001),
            [0x39] = new MBusValueCode("Flow rate", OutType.Qm, 0.00001),
            [0x3A] = new MBusValueCode("Flow rate", OutType.Qm, 0.0001),
            [0x3B] = new MBusValueCode("Flow rate", OutType.Qm, 0.001),
            [0x3C] = new MBusValueCode("Flow rate", OutType.Qm, 0.01),
            [0x3D] = new MBusValueCode("Flow rate", OutType.Qm, 0.1),
            [0x3E] = new MBusValueCode("Flow rate", OutType.Qm, 1.0),
            [0x3F] = new MBusValueCode("Flow rate", OutType.Qm, 10.0),
            #endregion

            #region Volume flow ext m3/min => [m3/h]
            [0x40] = new MBusValueCode("Flow rate", OutType.Qm, 0.0000001 / 60),
            [0x41] = new MBusValueCode("Flow rate", OutType.Qm, 0.000001 / 60),
            [0x42] = new MBusValueCode("Flow rate", OutType.Qm, 0.00001 / 60),
            [0x43] = new MBusValueCode("Flow rate", OutType.Qm, 0.0001 / 60),
            [0x44] = new MBusValueCode("Flow rate", OutType.Qm, 0.001 / 60),
            [0x45] = new MBusValueCode("Flow rate", OutType.Qm, 0.01 / 60),
            [0x46] = new MBusValueCode("Flow rate", OutType.Qm, 0.1 / 60),
            [0x47] = new MBusValueCode("Flow rate", OutType.Qm, 1.0 / 60),
            #endregion

            #region Volume flow ext m3/s => [m3/h]
            #endregion

            #region Max flow Kg/h
            #endregion

            #region Flow temperature °C
            #endregion

            #region Return Temperature °C
            [0x59] = new MBusValueCode("Actual T1", OutType.T_In, 0.001),
            [0x5D] = new MBusValueCode("Actual T2", OutType.T_Ou, 0.001),
            #endregion

            #region Temperature difference °K
            #endregion

            #region External Temperature °C
            #endregion

            #region Pressure bar
            #endregion

            #region Time
            [0x6C] = new MBusValueCode("Timestamp", OutType.Clock, 1),
            [0x6D] = new MBusValueCode("Timestamp", OutType.Clock, 1), // Type G (2byte), Type F (4byte), Type J (3byte), Type I (6byte), Type M (lvar)
            #endregion

            [0x6E] = new MBusValueCode("Units for HCA", OutType.None, 1),
            [0x6F] = new MBusValueCode("Reserved", OutType.None, 1),

            #region Averaging duration
            #endregion

            #region Actuality duration
            #endregion

            // ------
            [0x78] = new MBusValueCode("Fabrication Number", OutType.None, 1),
            [0x79] = new MBusValueCode("Identification", OutType.None, 1),
            [0x7A] = new MBusValueCode("Address", OutType.None, 1),

            #region Orthogonal
            //[0x101F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.000001),
            //[0x111F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.00001),
            //[0x121F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.0001),
            //[0x131F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.001),
            //[0x141F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.01),
            //[0x151F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.1),
            //[0x161F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 1.0),
            //[0x171F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 10.0),


            [0x901F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.000001),
            [0x911F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.00001),
            [0x921F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.0001),
            [0x931F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.001),
            [0x941F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.01),
            [0x951F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.1),
            [0x961F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 1.0),
            [0x971F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 10.0),


            //[0x103C] = new MBusValueCode("Backward flow", OutType.Vm_rev, 0.000001),
            //[0x113C] = new MBusValueCode("Backward flow", OutType.Vm_rev, 0.00001),
            //[0x123C] = new MBusValueCode("Backward flow", OutType.Vm_rev, 0.0001),
            //[0x133C] = new MBusValueCode("Backward flow", OutType.Vm_rev, 0.001),
            //[0x143C] = new MBusValueCode("Backward flow", OutType.Vm_rev, 0.01),
            //[0x153C] = new MBusValueCode("Backward flow", OutType.Vm_rev, 0.1),
            //[0x163C] = new MBusValueCode("Backward flow", OutType.Vm_rev, 1.0),
            //[0x173C] = new MBusValueCode("Backward flow", OutType.Vm_rev, 10.0),

            //Utilizzato un Vm_rev e poi modificato in _g o _m in base allo storage # nel metodo CustomizeOutType
            [0x903C] = new MBusValueCode("Backward flow", OutType.Tot_Vmr, 0.000001),
            [0x913C] = new MBusValueCode("Backward flow", OutType.Tot_Vmr, 0.00001),
            [0x923C] = new MBusValueCode("Backward flow", OutType.Tot_Vmr, 0.0001),
            [0x933C] = new MBusValueCode("Backward flow", OutType.Tot_Vmr, 0.001),
            [0x943C] = new MBusValueCode("Backward flow", OutType.Tot_Vmr, 0.01),
            [0x953C] = new MBusValueCode("Backward flow", OutType.Tot_Vmr, 0.1),
            [0x963C] = new MBusValueCode("Backward flow", OutType.Tot_Vmr, 1.0),
            [0x973C] = new MBusValueCode("Backward flow", OutType.Tot_Vmr, 10.0),

            [0xBB13] = new MBusValueCode("Maximum monthly flow rate Portata (-2, -3, 4)", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.001),
            #endregion

            #region Check

            //Perchè i bit più significativo è settato?
            [0x9313] = new MBusValueCode("Previous Day Totalizer", OutType.Tot_Vm, MBusOutType.CompactProfileInverse, 0.001),
            //[0x931F] = new MBusValueCode("Current reading", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.001),
            [0x933A] = new MBusValueCode("Current reading", OutType.Tot_Vm_h, 0.001),
            [0x93BA13] = new MBusValueCode("Previous Day Delta Volume", OutType.Tot_Vm_h, MBusOutType.CompactProfileInverse, 0.001),
            [0x93BC13] = new MBusValueCode("End of previous month Totalizer", OutType.Tot_Vm, MBusOutType.CompactProfile, 0.001),


            #endregion
        };

        //Basata su Table12 (+ eventuale ortogonale)
        static readonly Dictionary<int, MBusValueCode> AlternateTable1 = new Dictionary<int, MBusValueCode>()
        {
            #region Dictionary Initialization

            #region Credit of 10(nn-3) of nominal local currency
            //[0x00] = new MBusValueCode("Credit nominal local Curency Units", OutType.Credit, 0.001),
            //[0x01] = new MBusValueCode("Credit nominal local Curency Units", OutType.Credit, 0.01),
            //[0x02] = new MBusValueCode("Credit nominal local Curency Units", OutType.Credit, 0.1),
            //[0x03] = new MBusValueCode("Credit nominal local Curency Units", OutType.Credit, 1.0),
            //[0x04] = new MBusValueCode("Credit nominal local Curency Units", OutType.Credit, 10.0),
            //[0x05] = new MBusValueCode("Credit nominal local Curency Units", OutType.Credit, 100.0),
            //[0x06] = new MBusValueCode("Credit nominal local Curency Units", OutType.Credit, 1000.0),
            //[0x07] = new MBusValueCode("Credit nominal local Curency Units", OutType.Credit, 10000.0), 
            #endregion

            [0x08] = new MBusValueCode("Unique Message Identification", OutType.None, 1),
            [0x09] = new MBusValueCode("Device Type", OutType.None, 1),
            [0x0A] = new MBusValueCode("Manufacturer", OutType.None, 1),
            [0x0B] = new MBusValueCode("Parameter set Identification", OutType.None, 1),
            [0x0C] = new MBusValueCode("Model/Version", OutType.None, 1),
            [0x0D] = new MBusValueCode("Hardware version", OutType.None, 1),
            [0x0E] = new MBusValueCode("Metrology Firmware version", OutType.None, MBusOutType.MFW, 1),
            [0x0F] = new MBusValueCode("Other Software version", OutType.None, MBusOutType.NFW, 1),
            [0x10] = new MBusValueCode("Customer Location", OutType.None, 1),
            [0x11] = new MBusValueCode("Customer", OutType.None, MBusOutType.Customer, 1),        //Era 'Manufacturer number'

            [0x17] = new MBusValueCode("Diagnostica", OutType.None, MBusOutType.ErrorFlags, 1),

            #region profiles
            [0x22] = new MBusValueCode("Profile elements counter", OutType.None, MBusOutType.ProfileCounter, 1),
            [0x24] = new MBusValueCode("Profile elements period", OutType.None, MBusOutType.ProfilePeriod, 1),
            [0x25] = new MBusValueCode("Profile elements period", OutType.None, MBusOutType.ProfilePeriod, 60),
            [0x26] = new MBusValueCode("Profile elements period", OutType.None, MBusOutType.ProfilePeriod, 3600),
            [0x27] = new MBusValueCode("Profile elements period", OutType.None, MBusOutType.ProfilePeriod, 86400),
            [0x28] = new MBusValueCode("Profile elements period", OutType.None, MBusOutType.ProfilePeriod, -1), //mese
            #endregion

            [0x61] = new MBusValueCode("Totalizer", OutType.Tot_Vm, 0.001), //§§E questo da dove esce??????

            [0x71] = new MBusValueCode("RF level", OutType.None, 1),        //Era 'Last RSSI signal device received'

            [0x74] = new MBusValueCode("Battery life remain", OutType.None, MBusOutType.None, 1), // non si sa ancora come interpretarlo

            #endregion

            #region Check
            [0xFD08] = new MBusValueCode("Unique Message Identification", OutType.None, 1),
            [0xFD0F] = new MBusValueCode("Firmware version", OutType.None, MBusOutType.NFW, 1),
            [0xFD71] = new MBusValueCode("last rssi signal", OutType.None, MBusOutType.RSSISignal, 1),

            [0xFD11] = new MBusValueCode("Manufacturer", OutType.None, 1),
            [0xFD17] = new MBusValueCode("Diagnostica", OutType.Diagnostica, MBusOutType.ErrorFlags, 1),

            [0xFD09] = new MBusValueCode("LoRa Device Type", OutType.None, MBusOutType.None, 1),
            [0xFD1A] = new MBusValueCode("Output Valve State", OutType.StatoDispositivo, MBusOutType.None, 1),
            [0xFD1F] = new MBusValueCode("Control Valve State", OutType.StatoDispositivo, MBusOutType.None, 1),
            [0xFD74] = new MBusValueCode("Battery life remain", OutType.None, MBusOutType.BatteryRemain, 1),

            [0xFD61] = new MBusValueCode("Current Totalizer", OutType.Tot_Vm, MBusOutType.Volume, 0.001),
            [0xFD9713] = new MBusValueCode("Diagnostica Mensile", OutType.Diagnostica, MBusOutType.ErrorFlags, 1),
            [0xFD971D] = new MBusValueCode("Error Flag", OutType.Diagnostica, MBusOutType.ErrorFlags, 1),

            #endregion
        };

        static readonly Dictionary<int, MBusValueCode> AlternateTable2 = new Dictionary<int, MBusValueCode>()
        {

        };


        static readonly Dictionary<int, MBusValueCode> CustomTable = new Dictionary<int, MBusValueCode>()
        {
        };


        /***************************************************************/

        /*
        public MBusValueInformationBlock(byte VIF, byte[] VIFE, Dictionary<uint, Tuple<string, OutType>> ManufacturerSpecificTable)
        {
            VIF &= 0x7F;        //Resetto il bit più significativo perché è già stato usato per estrarre il VIFE
            UnitAndMultiplier = 1;
            try
            {
                if (VIF <= 0x7A)
                {
                    // Casi Speciali
                    Tuple<string, OutType, double> vifDescription;
                    Vifeprofile = (VifeProfileCode)(VIFE?[0] ?? 0);
                    vifDescription = (Vifeprofile == VifeProfileCode.CompactProfileNoReg || Vifeprofile == VifeProfileCode.CompactReverseNoReg)
                        ? SpecialVIFETableDiz[VIF]
                        : PrimaryVIFTableDiz[VIF]; // Tabella 10
                    LogMessage = vifDescription.Item1;
                    Out_Type = vifDescription.Item2;
                    UnitAndMultiplier = vifDescription.Item3;
                }
                else if (VIF == 0x7B)
                {
                    // first extension of Vif Codes
                }
                else if (VIF == 0x7C)
                {
                    // (7C/FC) plain text VIF ascii strinn with length = the first next byte
                }
                else if (VIF == 0x7D)
                {
                    // FD / FB see table 11 (the true vif is the next byte and the coding is taken from table 12 and table 14)
                    // --> Tbella 11
                    //VIF = (VIFE != null) ? VIFE[0] : VIF;              //Perché cambiare?
                    Tuple<string, double, OutType> mainVIFEDescription;
                    mainVIFEDescription = MainVIFECodeTableDiz[VIFE[0]]; // Tabella 12 & 14
                    LogMessage = mainVIFEDescription.Item1;
                    UnitAndMultiplier = mainVIFEDescription.Item2;
                    Out_Type = mainVIFEDescription.Item3;
                    Vifeprofile = (VifeProfileCode)(VIFE[0]);       //§§ come può essere? non è il VIF??
                }
                else if (VIF == 0x7E)
                {
                    // Special functions
                }
                else if (VIF == 0x7F)
                {
                    //Manufacturer specific
                    int x = VIFE?[0] ?? 0;
                    Tuple<string, OutType> result;
                    if (ManufacturerSpecificTable.TryGetValue((uint)x, out result))
                    {
                        Out_Type = result.Item2;
                        LogMessage = result.Item1;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Error on Get Unit and multiplier value, {ex.Message}");
                throw new ArgumentException("Can't create VIB", ex);
            }           
        }

        public static readonly Dictionary<byte, Tuple<string, OutType, double>> PrimaryVIFTableDiz = new Dictionary<byte, Tuple<string, OutType, double>>()
        {
            #region Dictionary Initialization
            // for manufacturer specific
            { 0x00, new Tuple<string, OutType, double>("Manufacturer specific", OutType.StatoDispositivo, 0) },

            #region Energy Wh
            #endregion

            #region Energy j
            #endregion

            #region Volume m3
            { 0x10, new Tuple<string, OutType, double>("Current reading", OutType.Tot_Vm, 0.000001) },
            { 0x11, new Tuple<string, OutType, double>("Current reading", OutType.Tot_Vm, 0.00001) },
            { 0x12, new Tuple<string, OutType, double>("Current reading", OutType.Tot_Vm, 0.0001) },
            { 0x13, new Tuple<string, OutType, double>("Current reading", OutType.Tot_Vm, 0.001) },
            { 0x14, new Tuple<string, OutType, double>("Current reading", OutType.Tot_Vm, 0.01) },
            { 0x15, new Tuple<string, OutType, double>("Current reading", OutType.Tot_Vm, 0.1) },
            { 0x16, new Tuple<string, OutType, double>("Current reading", OutType.Tot_Vm, 1.0) },
            { 0x17, new Tuple<string, OutType, double>("Current reading", OutType.Tot_Vm, 10.0) },
            #endregion

            #region Energy Kg
            #endregion
            
            #region On Time
            #endregion

            #region Operating Time
            #endregion

            #region Power W
            #endregion

            #region Power j/h
            #endregion

            #region Volume flow m3/h

            { 0x38, new Tuple<string, OutType, double>("Flow rate Current time", OutType.Qbc, 0.000001) },
            { 0x39, new Tuple<string, OutType, double>("Flow rate Current time", OutType.Qbc, 0.00001) },
            { 0x3A, new Tuple<string, OutType, double>("Flow rate Current time", OutType.Qbc, 0.0001) },
            { 0x3B, new Tuple<string, OutType, double>("Flow rate Current time", OutType.Qbc, 0.001) },
            { 0x3C, new Tuple<string, OutType, double>("Flow rate Current time", OutType.Qbc, 0.01) },
            { 0x3D, new Tuple<string, OutType, double>("Flow rate Current time", OutType.Qbc, 0.1) },
            { 0x3E, new Tuple<string, OutType, double>("Flow rate Current time", OutType.Qbc, 1.0) },
            { 0x3F, new Tuple<string, OutType, double>("Flow rate Current time", OutType.Qbc, 10.0) },

            #endregion

            #region Volume flow ext m3/min
            #endregion

            #region Volume flow ext m3/s
            #endregion

            #region Max flow Kg/h
            #endregion

            #region Flow temperature C
            #endregion

            #region Return Temperature C
            #endregion

            #region Temperature difference K
            #endregion

            #region External Temperature C
            #endregion

            #region Pressure bar
            #endregion

            // ------
            { 0x6C, new Tuple<string, OutType, double>("DateTime Associated With Storage/number", OutType.Clock, 1) },
            { 0x6D, new Tuple<string, OutType, double>("DateTime Associated With Storage/number", OutType.Clock, 1) }, // Type G (2byte), Type F (4byte), Type J (3byte), Type I (6byte), Type M (lvar)
            { 0x6E, new Tuple<string, OutType, double>("Units for HCA", OutType.None, 1) },
            { 0x6f, new Tuple<string, OutType, double>("Reserved", OutType.None, 1) },

            #region Averaging duration on time
            #endregion

            #region Averaging duration
            #endregion

            // ------
            { 0x78, new Tuple<string, OutType, double>("Fabrication Number", OutType.None, 1) },
            { 0x79, new Tuple<string, OutType, double>("Identification", OutType.None, 1) }, // Type G (2byte), Type F (4byte), Type J (3byte), Type I (6byte), Type M (lvar)
            { 0x7A, new Tuple<string, OutType, double>("Address", OutType.None, 1) },

            { 0x93, new Tuple<string, OutType, double>("Backward flow Current time", OutType.Vm_rev_g, 0.001) },

            #endregion
        };

        public static readonly Dictionary<byte, Tuple<string, double, OutType>> MainVIFECodeTableDiz = new Dictionary<byte, Tuple<string, double, OutType>>()
        {
            #region Dictionary Initialization

            // (k) binary data. should be interpreted as as data type A (Unsigned BCD) or data type C (unsigned interger) --> Annex A
            #region Credit of 10(nn-3) of nominal local currency

            { 0x00, new Tuple<string, double, OutType>("Credit nominal local Curency Units", 0.001, OutType.Tot_Vm) },      //§§ Currency or Volume??
            { 0x01, new Tuple<string, double, OutType>("Credit nominal local Curency Units", 0.01, OutType.Tot_Vm) },
            { 0x02, new Tuple<string, double, OutType>("Credit nominal local Curency Units", 0.1, OutType.Tot_Vm) },
            { 0x03, new Tuple<string, double, OutType>("Credit nominal local Curency Units", 1.0, OutType.Tot_Vm) },
            { 0x04, new Tuple<string, double, OutType>("Credit nominal local Curency Units", 10.0, OutType.Tot_Vm) },
            { 0x05, new Tuple<string, double, OutType>("Credit nominal local Curency Units", 100.0, OutType.Tot_Vm) },
            { 0x06, new Tuple<string, double, OutType>("Credit nominal local Curency Units", 1000.0, OutType.Tot_Vm) },
            { 0x07, new Tuple<string, double, OutType>("Credit nominal local Curency Units", 10000.0, OutType.Tot_Vm) }, 

            #endregion

            // ----
            { 0x08, new Tuple<string, double, OutType>("Unique Message Identification", 1, OutType.None) },
            { 0x09, new Tuple<string, double, OutType>("Device Type", 1, OutType.None) },
            { 0x0A, new Tuple<string, double, OutType>("Manufacturer", 1, OutType.None) },
            { 0x0B, new Tuple<string, double, OutType>("Parameter set Identification", 1, OutType.None) },
            { 0x0C, new Tuple<string, double, OutType>("Model / Version", 1, OutType.None) },
            { 0x0D, new Tuple<string, double, OutType>("Hardware version", 1, OutType.None) },

            { 0x11, new Tuple<string, double, OutType>("Manufacturer number", 1, OutType.None)},

            // Diagnostica                  
            { 0x17, new Tuple<string, double, OutType>("Diagnostica", 1, OutType.Diagnostica)},

            { 0x61, new Tuple<string, double, OutType>("Current Totalizer", 0.001, OutType.Tot_Vm)},
                                            
            // region of RSSI Signal        
            { 0x71, new Tuple<string, double, OutType>("Last RSSI signal device received", 1, OutType.None) },
                                            
            { 0x74, new Tuple<string, double, OutType>("Battery life remain", 1, OutType.None) },

            #endregion
        };

        public static readonly Dictionary<byte, Tuple<string, OutType, double>> SpecialVIFETableDiz = new Dictionary<byte, Tuple<string, OutType, double>>()
        {
            // ------
            { 0x93, new Tuple<string, OutType, double>("Historical Read ", OutType.Tot_Vm, 0.001) },
        };

        public enum VifeProfileCode
        {
            Null = 0x00,
            CompactReverseNoReg = 0x13,   // --> Compact Reverse without register
            CompactProfileNoReg = 0x1F,   // --> Compact Profile without register
        }

        //§§ Unused????
        public static readonly Dictionary<byte, string> VIFEProfileCodeDiz = new Dictionary<byte, string>()
        {
            { 0x13, "Compact reverse profile without register" },
            { 0x1F, "Compact Profile without Register" },
        };

        //§§ Unused????
        public static readonly Dictionary<uint, OutType> SpecialVIFTableDiz = new Dictionary<uint, OutType>() // gestiamo i casi sensa nn e senza Ext
        {
            // (k) binary data. should be interpreted as as data type A (Unsigned BCD) or data type C (unsigned interger) --> Annex A
            { 0x11111011, OutType.None }, // Unique message Identification
        };

        //§§ Unused????
        public static readonly Dictionary<byte, Tuple<string, OutType>> VIFCodeExtensionTableDiz = new Dictionary<byte, Tuple<string, OutType>>()
        {
            { 0x08, Tuple.Create("Unique Message Identification", OutType.None) },
        };

        */

        /***************************************************************/

    }
    public class MBusValueCode
    {
        public readonly OutType Entity;
        public readonly double Multiplier;
        public readonly string Description;
        public readonly MBusOutType Id;

        public MBusValueCode(string Description, OutType Entity, double Multiplier)
        {
            this.Description = Description;
            this.Entity = Entity;
            this.Multiplier = Multiplier;
            this.Id = MBusOutType.OutType;
        }

        public MBusValueCode(string Description, OutType Entity, MBusOutType Id, double Multiplier)
        {
            this.Description = Description;
            this.Entity = Entity;
            this.Multiplier = Multiplier;
            this.Id = Id;
        }
    }
    public enum MBusOutType
    {
        None,
        OutType,
        CustomUnstructured,
        Unknown,
        Volume,
        Flow,
        Currency,
        ProfileCounter,
        ProfilePeriod,
        CompactProfile,
        CompactProfileInverse,
        CompactProfileWithRegisters,
        BatteryRemain,
        Customer,
        ErrorFlags,
        MFW,
        NFW,
        RSSISignal,
        ControlState,
        OutputState,
        AccousticNoise,
        TempMedia,
        TempAmbiente
    }
}