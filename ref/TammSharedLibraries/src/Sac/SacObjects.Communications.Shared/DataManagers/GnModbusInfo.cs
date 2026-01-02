using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.DataManagers
{
    public class GnModbusInfo
    {
        public enum Module
        {
            GlobalRegisters,
            LineA,
            LineB,
            LineC,
            LineD,
            LoggerA,
            LoggerB,
            LoggerC,
            LoggerD
        }

        public enum GNObjName
        {
            //GlobalObjects
            Sn_dev_1_1,              //Serial number device 1. 4 byte
            Sn_dev_1_2,              //Serial number device 1. 4 byte
            Sn_dev_1_3,              //Serial number device 1. 4 byte
            Sn_dev_1_4,              //Serial number device 1. 4 byte
            M_Sn_dev_1,              //Oggetto multiplo. Serial number device 1. Utile per chiedere i quattro campi Sn_dev_1_x in una sola query
            Sn_dev_2_1,              //Serial number device 2. 4 byte
            Sn_dev_2_2,              //Serial number device 2. 4 byte
            Sn_dev_2_3,              //Serial number device 2. 4 byte
            Sn_dev_2_4,              //Serial number device 2. 4 byte
            M_Sn_dev_2,              //Oggetto multiplo. Serial number device 2. Utile per chiedere i quattro campi Sn_dev_2_x in una sola query
            Sn_dev_3_1,              //Serial number device 3. 4 byte
            Sn_dev_3_2,              //Serial number device 3. 4 byte
            Sn_dev_3_3,              //Serial number device 3. 4 byte
            Sn_dev_3_4,              //Serial number device 3. 4 byte
            M_Sn_dev_3,              //Oggetto multiplo. Serial number device 3. Utile per chiedere i quattro campi Sn_dev_3_x in una sola query
            Sn_dev_4_1,              //Serial number device 4. 4 byte
            Sn_dev_4_2,              //Serial number device 4. 4 byte
            Sn_dev_4_3,              //Serial number device 4. 4 byte
            Sn_dev_4_4,              //Serial number device 4. 4 byte
            M_Sn_dev_4,              //Oggetto multiplo. Serial number device 4. Utile per chiedere i quattro campi Sn_dev_4_x in una sola query
            BaseAdd_LineA,           //Base address line A
            BaseAdd_LineB,           //Base address line B
            BaseAdd_LineC,           //Base address line C
            BaseAdd_LineD,           //Base address line D
            M_BaseAdd_Lines,         //Oggetto multiplo. Base line addresses. Utile per chiedere i quattro indirizzi base in una sola query
            BaseAdd_Logger_LineA,    //Base address line A
            BaseAdd_Logger_LineB,    //Base address line B
            BaseAdd_Logger_LineC,    //Base address line S
            BaseAdd_Logger_LineD,    //Base address line D
            M_BaseAdd_Loggers,       //Oggetto multiplo. Base line loggers addresses. Utile per chiedere i quattro indirizzi base in una sola query
            Status,                  //Global Device Status     uno status è presente anche nella linea e nel logger (PRESENTE ANCHE NELLA LINEA E NEL LOGGER)  



            //Linea
            Date,            //Current Date and time ............................................................... (PRESENTE ANCHE NEL LOGGER)  0
            Tot_Vm_INT,      //Uncorrected volume totalizer, without decimal part .................................. (PRESENTE ANCHE NEL LOGGER)  2
            M_Tot_V,         //Oggetto multiplo per leggere tutti i volumi correnti di una linea o di un logger .... (PRESENTE ANCHE NEL LOGGER)  2
            Tot_Vb_INT,      //Corrected volume totalizer, without decimal part .................................... (PRESENTE ANCHE NEL LOGGER)  4
            Tot_E_INT,       //Energy totalizer, without decimal part .............................................. (PRESENTE ANCHE NEL LOGGER)  6
            Tot_Vme_INT,     //Uncorrected volumen totalizer in an alarm condition, without decimal part
            Tot_Vm_DEC,      //Uncorrected volume totalizer, decimal part
            Tot_Vb_DEC,      //Corrected volume totalizer, decimal part
            Tot_E_DEC,       //Energy totalizer, decimal part
            Tot_Vme_DEC,     //Uncorrected volumen totalizer in an alarm condition, decimal part
            M_PandT,         //Oggetto multiplo per leggere pressione e temperatura
            P,               //Current Metrological Pressure (bar-A)
            T,               //Current Metrological Temperature (ºC)
            M_P_nm,          //Oggetto multiplo per leggere le pressioni non metrologiche
            P_nm,            //Current non Metrological Pressure (bar-g) 
            P_nm_max_h,      //Current non Metrological Pressure (bar-g) maximum in current hour
            P_nm_min_h,      //Current non Metrological Pressure (bar-g) minimum in current hour
            P_nm_avg_h,      //Current non Metrological Pressure (bar-g) average in current hour 
            Flow,            //Uncorrected Flow (current)
            Flow_b,          //Flow converted, at base conditions(current)
            Z,               //Compressibility factor at working conditions
            Cf,              //Conversion factor
                             //Status,          //status .............................................................................. (PRESENTE ANCHE NEL LOGGER)  14
            M_LastAlarm,     //Oggetto multiplo Last Alarm actived ................................................. (PRESENTE ANCHE NEL LOGGER)  16
            LastAlarm,       //Last Alarm actived .................................................................. (PRESENTE ANCHE NEL LOGGER)  16
            LastAlarmTime,   //Last Alarm timestamp ................................................................ (PRESENTE ANCHE NEL LOGGER)  18
            M_prev_hour,     //Oggetto multiplo per i dati relativi all'ora precedente
            Vm_prev_h,       //Uncorrected volume accumulated previous hour
            Vb_prev_h,       //Corrected volume accumulated previous hour
            E_prev_h,        //Energy accumulated previous hour
            P_avg_prev_h,    //Metrological average pressure (bar-A), previous hour when Uncorrected flow <> 0
            T_avg_prev_h,    //Metrological average Temperature (ºC) previous hour when uncorrected flow <> 0
            Ve_prev_h,       //Uncorrected volumen accumulated previous hour in an alarm condition 
            M_prev_day,      //oggetto multiplo per richiedere tutti i dati del giorno precedente 
            Vm_prev_d,       //Uncorrected volume accumulated previous day
            Vb_prev_d,       //Corrected volume accumulated previous day
            E_prev_d,        //Energy accumulated previous day
            P_avg_prev_d,    //Metrological average pressure (bar-A), previous day when Uncorrected flow <> 0
            T_avg_prev_d,    //Metrological average Temperature (ºC) previous day when uncorrected flow <> 0
            Ve_prev_d,       //Uncorrected volumen accumulated previous day in an alarm condition
            Vm_prev_m,       //Uncorrected volume accumulated previous month
            Vb_prev_m,       //Corrected volume accumulated previous month
            E_prev_m,        //Energy accumulated previous month
            Ve_prev_m,       //Uncorrected volumen accumulated previous month in an alarm condition 
            M_Gas_params,    //Oggetto multiplo per la lettura dei parametri del gas
            PesoImp_m3,      //Pulse input factor per cubic meter
            Tot_Vm_ff,       //Totalised uncorrected flow factor (display)
            Tot_Vb_ff,       //Totalised corrected flow factor (display)
            Tot_E_ff,        //Totalised energy factor (display)
            PCS,             //Superior Heating value (PCS),in kWh/Nm^3
            CO2,             //molar de CO2
            N2,              //molar de N2
            H2,              //molar de h2
            RELDENSITY,      //relative density
            Zequation,       //Compressibility equation (note 3)
            Sn_pt_1,         //Pressure trasmitter Serial number 4 byte
            Sn_pt_2,         //Pressure trasmitter Serial number 4 byte
            Sn_pt_3,         //Pressure trasmitter Serial number 4 byte
            Sn_pt_4,         //Pressure trasmitter Serial number 4 byte
            Sn_tt_1,         //Temperature trasmitter Serial number 4 byte
            Sn_tt_2,         //Temperature trasmitter Serial number 4 byte
            Sn_tt_3,         //Temperature trasmitter Serial number 4 byte
            Sn_tt_4,         //Temperature trasmitter Serial number 4 byte
            Sn_nm_pt_1,      //Non metrological Pressure trasmitter Serial number 4 byte
            Sn_nm_pt_2,      //Non metrological Pressure trasmitter Serial number 4 byte
            Sn_nm_pt_3,      //Non metrological Pressure trasmitter Serial number 4 byte
            Sn_nm_pt_4,      //Non metrological Pressure trasmitter Serial number 4 byte

            //Logger
            //M_Logger,        //Oggetto multiplo per leggere tutto il logger in un colpo solo
            //Logger
            //M_DayLoggerSample,       //Oggetto multiplo per leggere i dati di un giorno in un colpo solo
            //M_3LoggerSamples,        //Oggetto multiplo per leggere i in un solo pacchetto i dati relativi a 3 ore. Il massimo. 
            M_Logger,        //Oggetto multiplo per leggere tutto il logger in un colpo solo
            P_nm_max,        //Pressure non metrological maximum (8)
            P_nm_min,        //Pressure non metrological minimum (10)
            P_nm_avg,        //Pressure non metrological average (12)
            M_V_ACC_hd,      //Oggetto multiplo per la lettura dei volumi accumulati
            Vm_ACC_hd,       //Uncorrected volume accumulated during (hour/day) (20)
            Vb_ACC_hd,       //Corrected volume accumulated during (hour/day) (22)
            E_ACC_hd,        //Energy accumulated during (hour/day) (24)
            P_AVG_hd,        //Metrological average pressure (bar-A), during (hour/day) when Uncorrected flow <> 0 (26)
            T_AVG_hd,        //Metrological average Temperature (ºC) during (hour/day) when uncorrected flow <> 0  (28)
            Ve_ACC_hd,       //Uncorrected volumen accumulated during (hour/day) in an alarm condition (30)
            RegType,         //Value for this register: 0, if the previous registers are from hourly data  1, if the previous registers are from daily data   (32)
        }

        public enum GNModbusDataType
        {
            LongUnsigned,         //UNSIGNED32
            Float,                //FLOAT32
            Short                 //INTEGER16
        }

        public static bool IsLine(Module module)
        {
            ulong tmp = Convert.ToUInt64(module);
            return (Convert.ToUInt64(Module.LineA) <= tmp) && (tmp <= Convert.ToUInt64(Module.LineD));
        }
        public static bool IsLogger(Module module)
        {
            ulong tmp = Convert.ToUInt64(module);
            return (Convert.ToUInt64(Module.LoggerA) <= tmp) && (tmp <= Convert.ToUInt64(Module.LoggerD));
        }
        public static bool IsGlobal(Module module)
        {
            return module == Module.GlobalRegisters;
        }

        public static IReadOnlyCollection<GNModbusObjectDescriptor> GlobalObjects = new List<GNModbusObjectDescriptor>()
            {
                //M_sn_dev_1 è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere i quattro campi Sn_dev_1_x in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_Sn_dev_1, 100, GNModbusDataType.LongUnsigned, 16, new GNObjName[] { GNObjName.Sn_dev_1_1, GNObjName.Sn_dev_1_2, GNObjName.Sn_dev_1_3, GNObjName.Sn_dev_1_4 }),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_1_1, 100, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_1_2, 102, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_1_3, 104, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_1_4, 106, GNModbusDataType.LongUnsigned, 4, null),

                //M_sn_dev_2 è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere i quattro campi Sn_dev_2_x in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_Sn_dev_2, 108, GNModbusDataType.LongUnsigned, 16, new GNObjName[] { GNObjName.Sn_dev_2_1, GNObjName.Sn_dev_2_2, GNObjName.Sn_dev_2_3, GNObjName.Sn_dev_2_4 }),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_2_1, 108, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_2_2, 110, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_2_3, 112, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_2_4, 114, GNModbusDataType.LongUnsigned, 4, null),

                //M_sn_dev_3 è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere i quattro campi Sn_dev_3_x in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_Sn_dev_3, 116, GNModbusDataType.LongUnsigned, 16, new GNObjName[] { GNObjName.Sn_dev_3_1, GNObjName.Sn_dev_3_2, GNObjName.Sn_dev_3_3, GNObjName.Sn_dev_3_4 }),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_3_1, 116, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_3_2, 118, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_3_3, 120, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_3_4, 122, GNModbusDataType.LongUnsigned, 4, null),

                //M_sn_dev_4 è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere i quattro campi Sn_dev_4_x in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_Sn_dev_4, 124, GNModbusDataType.LongUnsigned, 16, new GNObjName[] { GNObjName.Sn_dev_4_1, GNObjName.Sn_dev_4_2, GNObjName.Sn_dev_4_3, GNObjName.Sn_dev_4_4 }),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_4_1, 124, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_4_2, 126, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_4_3, 128, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_dev_4_4, 130, GNModbusDataType.LongUnsigned, 4, null),

                //M_BaseAdd_Lines è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere i quattro campi BaseAdd_LineX in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_BaseAdd_Lines, 132, GNModbusDataType.LongUnsigned, 16, new GNObjName[] { GNObjName.BaseAdd_LineA, GNObjName.BaseAdd_LineB, GNObjName.BaseAdd_LineC, GNObjName.BaseAdd_LineD }),
                new GNModbusObjectDescriptor(GNObjName.BaseAdd_LineA, 132, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.BaseAdd_LineB, 134, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.BaseAdd_LineC, 136, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.BaseAdd_LineD, 138, GNModbusDataType.LongUnsigned, 4, null),

                //M_BaseAdd_Loggers è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere i quattro campi BaseAdd_Logger_LineX in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_BaseAdd_Loggers, 140, GNModbusDataType.LongUnsigned, 16, new GNObjName[] { GNObjName.BaseAdd_Logger_LineA, GNObjName.BaseAdd_Logger_LineB, GNObjName.BaseAdd_Logger_LineC, GNObjName.BaseAdd_Logger_LineD }),
                new GNModbusObjectDescriptor(GNObjName.BaseAdd_Logger_LineA, 140, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.BaseAdd_Logger_LineB, 142, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.BaseAdd_Logger_LineC, 144, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.BaseAdd_Logger_LineD, 146, GNModbusDataType.LongUnsigned, 4, null),

                new GNModbusObjectDescriptor(GNObjName.Status, 148, GNModbusDataType.LongUnsigned, 4, null)
            };
        public static IReadOnlyCollection<GNModbusObjectDescriptor> LineaObjects = new List<GNModbusObjectDescriptor>
            {
                new GNModbusObjectDescriptor(GNObjName.Date, 0, GNModbusDataType.LongUnsigned, 4, null),

                //M_Tot_Line_V è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere tutti i volumi correnti della linea in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_Tot_V, 2, GNModbusDataType.LongUnsigned, 32, new GNObjName[] {
                        GNObjName.Tot_Vm_INT,
                        GNObjName.Tot_Vb_INT,
                        GNObjName.Tot_E_INT,
                        GNObjName.Tot_Vme_INT,
                        GNObjName.Tot_Vm_DEC,
                        GNObjName.Tot_Vb_DEC,
                        GNObjName.Tot_E_DEC,
                        GNObjName.Tot_Vme_DEC }),
                new GNModbusObjectDescriptor(GNObjName.Tot_Vm_INT, 2, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Tot_Vb_INT, 4, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Tot_E_INT, 6, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Tot_Vme_INT, 8, GNModbusDataType.LongUnsigned, 4, null),

                new GNModbusObjectDescriptor(GNObjName.Tot_Vm_DEC, 10, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Tot_Vb_DEC, 12, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Tot_E_DEC, 14, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Tot_Vme_DEC, 16, GNModbusDataType.Float, 4, null),

                //M_Tot_Line_V è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere pressione e temperatura della linea in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_PandT, 18, GNModbusDataType.Float, 8, new GNObjName[] {
                        GNObjName.P,
                        GNObjName.T }),
                new GNModbusObjectDescriptor(GNObjName.P, 18, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.T, 20, GNModbusDataType.Float, 4, null),

                //M_P_nm è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere le pressioni nn metrologiche della linea in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_P_nm, 22, GNModbusDataType.Float, 16, new GNObjName[] {
                        GNObjName.P_nm,
                        GNObjName.P_nm_max_h,
                        GNObjName.P_nm_min_h,
                        GNObjName.P_nm_avg_h }),
                new GNModbusObjectDescriptor(GNObjName.P_nm, 22, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.P_nm_max_h, 24, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.P_nm_min_h, 26, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.P_nm_avg_h, 28, GNModbusDataType.Float, 4, null),

                new GNModbusObjectDescriptor(GNObjName.Flow, 30, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Flow_b, 32, GNModbusDataType.Float, 4, null),

                new GNModbusObjectDescriptor(GNObjName.Z, 34, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Cf, 36, GNModbusDataType.Float, 4, null),

                new GNModbusObjectDescriptor(GNObjName.Status, 38, GNModbusDataType.LongUnsigned, 4, null),
                //M_LastAlarm è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere l'allarme e la data in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_LastAlarm, 40, GNModbusDataType.LongUnsigned, 8, new GNObjName[] {
                        GNObjName.LastAlarm,
                        GNObjName.LastAlarmTime }),
                new GNModbusObjectDescriptor(GNObjName.LastAlarm, 40, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.LastAlarmTime, 42, GNModbusDataType.LongUnsigned, 4, null),

                //M_prev_hour è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere i dati relativi all'ora precedente in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_prev_hour, 44, GNModbusDataType.LongUnsigned, 24, new GNObjName[] {
                        GNObjName.Vm_prev_h,
                        GNObjName.Vb_prev_h,
                        GNObjName.E_prev_h,
                        GNObjName.P_avg_prev_h,
                        GNObjName.T_avg_prev_h,
                        GNObjName.Ve_prev_h }),
                new GNModbusObjectDescriptor(GNObjName.Vm_prev_h, 44, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Vb_prev_h, 46, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.E_prev_h, 48, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.P_avg_prev_h, 50, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.T_avg_prev_h, 52, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Ve_prev_h, 54, GNModbusDataType.LongUnsigned, 4, null),

                new GNModbusObjectDescriptor(GNObjName.M_prev_day, 56, GNModbusDataType.LongUnsigned, 24, new GNObjName[] {
                        GNObjName.Vm_prev_d,
                        GNObjName.Vb_prev_d,
                        GNObjName.E_prev_d,
                        GNObjName.P_avg_prev_d,
                        GNObjName.T_avg_prev_d,
                        GNObjName.Ve_prev_d }),
                new GNModbusObjectDescriptor(GNObjName.Vm_prev_d, 56, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Vb_prev_d, 58, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.E_prev_d, 60, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.P_avg_prev_d, 62, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.T_avg_prev_d, 64, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Ve_prev_d, 66, GNModbusDataType.LongUnsigned, 4, null),

                new GNModbusObjectDescriptor(GNObjName.Vm_prev_m, 68, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Vb_prev_m, 70, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.E_prev_m, 72, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Ve_prev_m, 74, GNModbusDataType.LongUnsigned, 4, null),

                new GNModbusObjectDescriptor(GNObjName.M_Gas_params, 76, GNModbusDataType.Float, 38, new GNObjName[] {
                        GNObjName.PesoImp_m3,
                        GNObjName.Tot_Vm_ff,
                        GNObjName.Tot_Vb_ff,
                        GNObjName.Tot_E_ff,
                        GNObjName.PCS,
                        GNObjName.CO2,
                        GNObjName.N2,
                        GNObjName.H2,
                        GNObjName.RELDENSITY,
                        GNObjName.Zequation}),
                new GNModbusObjectDescriptor(GNObjName.PesoImp_m3, 76, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Tot_Vm_ff, 78, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Tot_Vb_ff, 80, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Tot_E_ff, 82, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.PCS, 84, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.CO2, 86, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.N2, 88, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.H2, 90, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.RELDENSITY, 92, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Zequation, 94, GNModbusDataType.Short, 2, null),

                new GNModbusObjectDescriptor(GNObjName.Sn_pt_1, 95, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_pt_2, 97, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_pt_3, 99, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_pt_4, 101, GNModbusDataType.LongUnsigned, 4, null),

                new GNModbusObjectDescriptor(GNObjName.Sn_tt_1, 103, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_tt_2, 105, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_tt_3, 107, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_tt_4, 109, GNModbusDataType.LongUnsigned, 4, null),

                new GNModbusObjectDescriptor(GNObjName.Sn_nm_pt_1, 111, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_nm_pt_2, 113, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_nm_pt_3, 115, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Sn_nm_pt_4, 117, GNModbusDataType.LongUnsigned, 4, null)
            };
        public static IReadOnlyCollection<GNModbusObjectDescriptor> LoggerObjects = new List<GNModbusObjectDescriptor>
            {
                ////Leggo il campione relativo ad un'ora in una sola lettura
                //LoggerObjects.Add(new GNModbusObjectDescriptor(GNObjName.M_Logger, 0, GNModbusDataType.LongUnsigned, 66,
                //        new GNObjName[] { GNObjName.Date, GNObjName.M_Tot_V, 
                //                      GNObjName.M_P_nm, GNObjName.Status, GNObjName.M_LastAlarm, GNObjName.M_V_ACC_hd,
                //                      GNObjName.P_AVG_hd, GNObjName.T_AVG_hd, GNObjName.Ve_ACC_hd, GNObjName.RegType}));
                //LoggerObjects.Add(new GNModbusObjectDescriptor(GNObjName.Date, 0, GNModbusDataType.LongUnsigned, 4, null));

                //Leggo il campione relativo ad un'ora in una sola lettura
                new GNModbusObjectDescriptor(GNObjName.M_Logger, 0, GNModbusDataType.LongUnsigned, 66, new GNObjName[] {
                        GNObjName.Date,
                        GNObjName.Tot_Vm_INT,
                        GNObjName.Tot_Vb_INT,
                        GNObjName.Tot_E_INT,
                        GNObjName.P_nm_max,
                        GNObjName.P_nm_min,
                        GNObjName.P_nm_avg,
                        GNObjName.Status,
                        GNObjName.LastAlarm,
                        GNObjName.LastAlarmTime,
                        GNObjName.Vm_ACC_hd,
                        GNObjName.Vb_ACC_hd,
                        GNObjName.E_ACC_hd,
                        GNObjName.P_AVG_hd,
                        GNObjName.T_AVG_hd,
                        GNObjName.Ve_ACC_hd,
                        GNObjName.RegType}),

                new GNModbusObjectDescriptor(GNObjName.Date, 0, GNModbusDataType.LongUnsigned, 4, null),

                //M_Tot_Logger_V è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere tutti i volumi correnti del logger in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_Tot_V, 2, GNModbusDataType.LongUnsigned, 12, new GNObjName[] {
                        GNObjName.Tot_Vm_INT,
                        GNObjName.Tot_Vb_INT, GNObjName.Tot_E_INT }),

                new GNModbusObjectDescriptor(GNObjName.Tot_Vm_INT, 2, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Tot_Vb_INT, 4, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Tot_E_INT, 6, GNModbusDataType.LongUnsigned, 4, null),

                //M_P_nm è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere le pressioni nn metrologiche della linea in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_P_nm, 8, GNModbusDataType.Float, 12, new GNObjName[] {
                        GNObjName.P_nm_max,
                        GNObjName.P_nm_min,
                        GNObjName.P_nm_avg }),

                new GNModbusObjectDescriptor(GNObjName.P_nm_max, 8, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.P_nm_min, 10, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.P_nm_avg, 12, GNModbusDataType.Float, 4, null),

                new GNModbusObjectDescriptor(GNObjName.Status, 14, GNModbusDataType.LongUnsigned, 4, null),
                //M_LastAlarm è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere l'allarme e la data in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_LastAlarm, 16, GNModbusDataType.LongUnsigned, 8, new GNObjName[] {
                        GNObjName.LastAlarm,
                        GNObjName.LastAlarmTime }),

                new GNModbusObjectDescriptor(GNObjName.LastAlarm, 16, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.LastAlarmTime, 18, GNModbusDataType.LongUnsigned, 4, null),

                //M_V_ACC_hd è un oggetto multiplo globale. Per convenzione il nome di questi oggetti inizia per "M_" 
                //E' utile per chiedere i volumi accumulati in una sola query
                new GNModbusObjectDescriptor(GNObjName.M_V_ACC_hd, 20, GNModbusDataType.LongUnsigned, 12, new GNObjName[] {
                        GNObjName.Vm_ACC_hd,
                        GNObjName.Vb_ACC_hd,
                        GNObjName.E_ACC_hd }),

                new GNModbusObjectDescriptor(GNObjName.Vm_ACC_hd, 20, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.Vb_ACC_hd, 22, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.E_ACC_hd, 24, GNModbusDataType.LongUnsigned, 4, null),

                new GNModbusObjectDescriptor(GNObjName.P_AVG_hd, 26, GNModbusDataType.Float, 4, null),
                new GNModbusObjectDescriptor(GNObjName.T_AVG_hd, 28, GNModbusDataType.Float, 4, null),

                new GNModbusObjectDescriptor(GNObjName.Ve_ACC_hd, 30, GNModbusDataType.LongUnsigned, 4, null),
                new GNModbusObjectDescriptor(GNObjName.RegType, 32, GNModbusDataType.Short, 2, null)
            };

        public class GNModbusObjectDescriptor
        {
            public GNObjName objName;
            public ushort offsetAddress;
            public GNModbusDataType dataType;
            public uint size; //lunghezza in bytes
            public GNObjName[] linkedObjects;

            public GNModbusObjectDescriptor(GNObjName obj, ushort offset, GNModbusDataType type, uint s, GNObjName[] subObjects)
            {
                objName = obj;
                offsetAddress = offset;
                dataType = type;
                size = s;
                linkedObjects = subObjects;
            }
        }

        public class ModuleDescriptor
        {
            public Module module;
            public uint baseAddress;
            public uint moduleLen;

            public const uint GLOBAL_MODULE_LEN = 50;
            public const uint LINE_MODULE_LEN = 119;
            public const uint LOGGER_MODULE_LEN = 33;

            public ModuleDescriptor(Module m, uint address)
            {
                module = m;
                baseAddress = address;
                if (GnModbusInfo.IsGlobal(m))
                {
                    moduleLen = GLOBAL_MODULE_LEN;
                }
                else if (GnModbusInfo.IsLine(m))
                {
                    moduleLen = LINE_MODULE_LEN;
                }
                else if (GnModbusInfo.IsLogger(m))
                {
                    moduleLen = LOGGER_MODULE_LEN;
                }
            }
        }

    }
}
