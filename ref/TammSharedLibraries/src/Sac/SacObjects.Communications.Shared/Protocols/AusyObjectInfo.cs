using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SACObjects.Communications.Protocols
{
    public class AusyObjectInfo
    {
        //public const ushort HRBaseAddress = 40001;

        //Riservare questo per la ricezione dei pacchetti
        private static readonly AusyLogicalObject[] ausyObjects = new AusyLogicalObject[]
        {
            new AusyLogicalObject(AusyObjectID.Barcode, 5, 4),                          //40006
            new AusyLogicalObject(AusyObjectID.MachineStatusPacket, 0, 19),             //40001
            new AusyLogicalObject(AusyObjectID.MachineStatusTrigger, 62, 2),            //40063
            new AusyLogicalObject(AusyObjectID.ParametersPacket, 64, 31),               //40065
            new AusyLogicalObject(AusyObjectID.ParametersTrigger, 126, 2),              //40127
            new AusyLogicalObject(AusyObjectID.PressureStatisticChannel1, 641, 25),     //40642
            new AusyLogicalObject(AusyObjectID.PressureStatisticChannel2, 705, 25),     //40706
            new AusyLogicalObject(AusyObjectID.PressureStatisticTimestamp, 5799, 3),    //45800  //Nella ducumentazione è chiamato Trigger si dice che è lungo 7 invece è lungo 3 ed il Trigger arriva dopo 
            new AusyLogicalObject(AusyObjectID.PressureStatisticTrigger, 5802, 2),      //45803  //Il vero Trigger
            new AusyLogicalObject(AusyObjectID.Event, 1217, 3),                         //41218
            new AusyLogicalObject(AusyObjectID.EventValue, 1224, 2),                    //41225  //Qui c'è una inversione questo è il 225 ed il seguente è il 223
            new AusyLogicalObject(AusyObjectID.EventTrigger, 1222, 2),                  //41223  //Qui c'è una inversione questo è il 223 ed il precedente è il 225
            new AusyLogicalObject(AusyObjectID.Alarm, 1283, 4),                         //41284
            new AusyLogicalObject(AusyObjectID.AlarmTrigger, 1287, 2),                  //41288
            new AusyLogicalObject(AusyObjectID.LogHeader, 1899, 9),                     //41900
            new AusyLogicalObject(AusyObjectID.LogBlockMeasures, 1999, 96),             //42000
            new AusyLogicalObject(AusyObjectID.LogBlockMeasuresTimestamps, 2999, 96),   //43000
            new AusyLogicalObject(AusyObjectID.LogBlockNumber, 5821, 1),                //45822
            new AusyLogicalObject(AusyObjectID.LogBlockTrigger, 5819, 2),               //45820
            new AusyLogicalObject(AusyObjectID.CommandsWord, 4999, 8),                  //45000
            new AusyLogicalObject(AusyObjectID.UpdateClock, 5215, 2),                   //45216
            new AusyLogicalObject(AusyObjectID.MachineConfiguration, 5191, 32),         //45192
            new AusyLogicalObject(AusyObjectID.ChannelSetup, 320, 15),                  //40321
            new AusyLogicalObject(AusyObjectID.Thresholds, 384, 8),                     //40385
            new AusyLogicalObject(AusyObjectID.ConnectionDelay, 256, 10),               //40257
            new AusyLogicalObject(AusyObjectID.Isteresi, 448, 8),                       //40449
            new AusyLogicalObject(AusyObjectID.SetupEvents, 1348, 15),                  //41349 Primo pacchetto di richiesta mappa Setup Events
            new AusyLogicalObject(AusyObjectID.SetupEventsForDin, 1393, 66),            //41394 Secondo pacchetto di richiesta mappa Setup Events
            new AusyLogicalObject(AusyObjectID.GprsParametersSetup, 128, 42),           //40129
        };

        public static readonly ReadOnlyDictionary<CommandWordMask, byte[]> CommandMasks = new ReadOnlyDictionary<CommandWordMask, byte[]>(new Dictionary<CommandWordMask, byte[]>()
        {
            //abilitazione log                    = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x08, 0x00 },
            [CommandWordMask.RebootScheda] = new byte[] { 0x40, 0x00, 0x00, 0x00, 0x00, 0x00 },
            [CommandWordMask.AggiornaOra] = new byte[] { 0x00, 0x20, 0x00, 0x00, 0x00, 0x00 },
            [CommandWordMask.AggiornaConfigurazioneMacchina] = new byte[] { 0x00, 0x40, 0x00, 0x00, 0x00, 0x00 },
            [CommandWordMask.Configura_Pressione_1] = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x01 },
            [CommandWordMask.AggiornaConfigurazioneGprs] = new byte[] { 0x00, 0x08, 0x00, 0x00, 0x00, 0x00 },
            [CommandWordMask.Configura_Pressione_2] = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x02 },
        });

        public static AusyObjectID GetObjIdFromModbusAddress(ushort modbusAddress)
        {
            AusyLogicalObject ausyLogicalObject = ausyObjects.FirstOrDefault(alo => alo.fieldRegisterAddress == modbusAddress);
            if (ausyLogicalObject != null)
                return ausyLogicalObject.objectId;

            return AusyObjectID.None;
        }

        public static bool TryGetRegisterAddress(AusyObjectID ausyObjectID, out ushort registerAddress)
        {
            registerAddress = ushort.MaxValue;
            if (!TryGetLogicalObject(ausyObjectID, out AusyLogicalObject logicalObject))
                return false;

            registerAddress = logicalObject.fieldRegisterAddress;
            return true;
        }

        public static AusyLogicalObject GetLogicalObjectFromModbusAddress(ushort modbusAddress)
        {
            return ausyObjects.FirstOrDefault(alo => alo.fieldRegisterAddress == modbusAddress);
        }

        public static bool TryGetLogicalObject(AusyObjectID ausyObjectID, out AusyLogicalObject logicalObject)
        {
            logicalObject = ausyObjects.FirstOrDefault(alo => alo.objectId == ausyObjectID);
            return logicalObject != null;
        }

        private static readonly AusyLogicalField[] ausyFields = new AusyLogicalField[]
        {
            //Pacchetto Setup canali
            new AusyLogicalField(AusyFieldID.SetupHighFrequencyInput, 320, 1),              //40321  1 registro
            new AusyLogicalField(AusyFieldID.SetupLowFrequencyInput, 321, 1),               //40322  1 registro
            new AusyLogicalField(AusyFieldID.SetupDigitalOutput, 322, 1),                   //40323  1 registro
            new AusyLogicalField(AusyFieldID.SetupPressioniEPt1000, 323, 1),                //40324  1 registro       
            new AusyLogicalField(AusyFieldID.FondoscalaPressione1, 324, 1),                 //40325-40326  2 registri
            new AusyLogicalField(AusyFieldID.FondoscalaPressione2, 326, 1),                 //40327-40328  2 registri
            new AusyLogicalField(AusyFieldID.TempoDiOnDigitalOut1, 328, 1),                 //40329  1 registro
            new AusyLogicalField(AusyFieldID.TempoDiOnDigitalOut2, 329, 1),                 //40330  1 registro        
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePressione1RangeLL, 330, 1),     //40331  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePressione1RangeL, 331, 1),      //40332  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePressione1RangeN, 332, 1),      //40333  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePressione1RangeH, 333, 1),      //40334  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePressione1RangeHH, 334, 1),     //40335  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePressione2RangeLL, 335, 1),     //40336  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePressione2RangeL, 336, 1),      //40337  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePressione2RangeN, 337, 1),      //40338  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePressione2RangeH, 338, 1),      //40339  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePressione2RangeHH, 339, 1),     //40340  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePt1000RangeLL, 340, 1),         //40341  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePt1000RangeL, 341, 1),          //40342  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePt1000RangeN, 342, 1),          //40343  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePt1000RangeH, 343, 1),          //40344  1 registro
            new AusyLogicalField(AusyFieldID.DelayTra2MisurePt1000RangeHH, 344, 1),         //40345  1 registro

            //Pacchetto Setup soglie
            new AusyLogicalField(AusyFieldID.Soglia_LL_L_Pressione1, 384, 2),               //40385-40386  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_L_N_Pressione1, 386, 2),                //40387-40388  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_N_H_Pressione1, 388, 2),                //40389-40390  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_H_HH_Pressione1, 390, 2),               //40391-40392  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_LL_L_Pressione2, 392, 2),               //40393-40394  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_L_N_Pressione2, 394, 2),                //40395-40396  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_N_H_Pressione2, 396, 2),                //40397-40398  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_H_HH_Pressione2, 398, 2),               //40399-40400  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_LL_L_Pt1000, 400, 2),                   //40401-40402  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_L_N_Pt1000, 402, 2),                    //40403-40404  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_N_H_Pt1000, 404, 2),                    //40405-40406  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_H_HH_Pt1000, 406, 2),                   //40407-40408  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_LL_L_HF1, 408, 2),                      //40409-40410  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_L_N_HF1, 410, 2),                       //40411-40412  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_N_H_HF1, 412, 2),                       //40413-40414  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_H_HH_HF1, 414, 2),                      //40415-40416  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_LL_L_HF2, 416, 2),                      //40417-40418  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_L_N_HF2, 418, 2),                       //40419-40420  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_N_H_HF2, 420, 2),                       //40421-40422  2 registri
            new AusyLogicalField(AusyFieldID.Soglia_H_HH_HF2, 422, 2),                      //40423-40424  2 registri

            //Pacchetto "Connection delay"
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_LL_Pressione1, 256, 2),    //40257-40258  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_L_Pressione1, 258, 2),     //40259-40260  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_N_Pressione1, 260, 2),     //40261-40262  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_H_Pressione1, 262, 2),     //40263-40264  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_HH_Pressione1, 264, 2),    //40265-40266  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_LL_Pressione2, 266, 2),    //40267-40268  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_L_Pressione2, 268, 2),     //40269-40270  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_N_Pressione2, 270, 2),     //40271-40272  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_H_Pressione2, 272, 2),     //40273-40274  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_HH_Pressione2, 274, 2),    //40275-40276  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_LL_Pt1000, 276, 2),        //40277-40278  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_L_Pt1000, 278, 2),         //40279-40280  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_N_Pt1000, 280, 2),         //40281-40282  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_H_Pt1000, 282, 2),         //40283-40284  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_HH_Pt1000, 284, 2),        //40285-40286  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_LL_HighFrequency1, 286, 2),    //40287-40288  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_L_HighFrequency1, 288, 2),     //40289-40290  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_N_HighFrequency1, 290, 2),     //40291-40292  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_H_HighFrequency1, 292, 2),     //40293-40294  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_HH_HighFrequency1, 294, 2),    //40295-40296  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_LL_HighFrequency2, 296, 2),    //40297-40298  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_L_HighFrequency2, 298, 2),     //40299-40300  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_N_HighFrequency2, 300, 2),     //40301-40302  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_H_HighFrequency2, 302, 2),     //40303-40304  2 registri
            new AusyLogicalField(AusyFieldID.AttesaTra2ConnessioniRange_HH_HighFrequency2, 304, 2),    //40305-40306  2 registri

            //Pacchetto "Isteresi
            new AusyLogicalField(AusyFieldID.Isteresi_LL_L_Pressione1, 448, 2),    //40449-40450  2 registri
            new AusyLogicalField(AusyFieldID.Isteresi_L_N_Pressione1, 450, 2),     //40451-40452  2 registri
            new AusyLogicalField(AusyFieldID.Isteresi_N_H_Pressione1, 452, 2),     //40453-40454  2 registri
            new AusyLogicalField(AusyFieldID.Isteresi_H_HH_Pressione1, 454, 2),    //40455-40456  2 registri
            new AusyLogicalField(AusyFieldID.Isteresi_LL_L_Pressione2, 456, 2),    //40457-40458  2 registri
            new AusyLogicalField(AusyFieldID.Isteresi_L_N_Pressione2, 458, 2),     //40459-40460  2 registri
            new AusyLogicalField(AusyFieldID.Isteresi_N_H_Pressione2, 460, 2),     //40461-40462  2 registri
            new AusyLogicalField(AusyFieldID.Isteresi_H_HH_Pressione2, 462, 2),    //40463-40464  2 registri
            new AusyLogicalField(AusyFieldID.Isteresi_LL_L_Pt1000, 464, 2),        //40465-40466  2 registri
            new AusyLogicalField(AusyFieldID.Isteresi_L_N_Pt1000, 466, 2),         //40467-40468  2 registri
            new AusyLogicalField(AusyFieldID.Isteresi_N_H_Pt1000, 468, 2),         //40469-40470  2 registri
            new AusyLogicalField(AusyFieldID.Isteresi_H_HH_Pt1000, 470, 2),        //40471-40472  2 registri

            //Pacchetto "Setup eventi"
            new AusyLogicalField(AusyFieldID.Azione_Pressione1_Soglia_LL, 1348, 1),        //41349  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pressione1_Soglia_LL, 1349, 2),         //41350-41351  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pressione1_Soglia_L, 1351, 1),         //41352  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pressione1_Soglia_L, 1352, 2),          //41353-41354  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pressione1_Soglia_N, 1354, 1),         //41355  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pressione1_Soglia_N, 1355, 2),          //41356-41357  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pressione1_Soglia_H, 1357, 1),         //41358  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pressione1_Soglia_H, 1358, 2),          //41359-41360  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pressione1_Soglia_HH, 1360, 1),        //41361  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pressione1_Soglia_HH, 1361, 2),         //41362-41363  2 registri

            new AusyLogicalField(AusyFieldID.Azione_Pressione2_Soglia_LL, 1363, 1),        //41364  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pressione2_Soglia_LL, 1364, 2),         //41365-41366  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pressione2_Soglia_L, 1366, 1),         //41367  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pressione2_Soglia_L, 1367, 2),          //41368-41368  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pressione2_Soglia_N, 1369, 1),         //41370  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pressione2_Soglia_N, 1370, 2),          //41371-41372  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pressione2_Soglia_H, 1372, 1),         //41373  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pressione2_Soglia_H, 1373, 2),          //41374-41375  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pressione2_Soglia_HH, 1375, 1),        //41376  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pressione2_Soglia_HH, 1376, 2),         //41377-41378  2 registri

            new AusyLogicalField(AusyFieldID.Azione_Pt1000_Soglia_LL, 1378, 1),            //41379  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pt1000_Soglia_LL, 1379, 2),             //41380-41381  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pt1000_Soglia_L, 1381, 1),             //41382  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pt1000_Soglia_L, 1382, 2),              //41383-41384  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pt1000_Soglia_N, 1384, 1),             //41385  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pt1000_Soglia_N, 1385, 2),              //41386-41387  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pt1000_Soglia_H, 1387, 1),             //41388  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pt1000_Soglia_H, 1388, 2),              //41389-41390  2 registri
            new AusyLogicalField(AusyFieldID.Azione_Pt1000_Soglia_HH, 1390, 1),            //41391  1 registri
            new AusyLogicalField(AusyFieldID.Delay_Pt1000_Soglia_HH, 1391, 2),             //41392-41393  2 registri

            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF1_Soglia_LL, 1393, 1),          //41394  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF1_Soglia_LL, 1394, 2),           //41395-41396  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF1_Soglia_L, 1396, 1),           //41397  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF1_Soglia_L, 1397, 2),            //41398-41399  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF1_Soglia_N, 1399, 1),           //41400  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF1_Soglia_N, 1400, 2),            //41401-41402  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF1_Soglia_H, 1402, 1),           //41403  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF1_Soglia_H, 1403, 2),            //41404-41405  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF1_Soglia_HH, 1405, 1),          //41406  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF1_Soglia_HH, 1406, 2),           //41407-41408  2 registri

            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF2_Soglia_LL, 1408, 1),          //41409  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF2_Soglia_LL, 1409, 2),           //41410-41411  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF2_Soglia_L, 1411, 1),           //41412  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF2_Soglia_L, 1412, 2),            //41413-41414  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF2_Soglia_N, 1414, 1),           //41415  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF2_Soglia_N, 1415, 2),            //41416-41417  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF2_Soglia_H, 1417, 1),           //41418  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF2_Soglia_H, 1418, 2),            //41419-41420  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF2_Soglia_HH, 1420, 1),          //41421  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF2_Soglia_HH, 1421, 2),           //41422-41423  2 registri

            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF1_StatoNormale, 1423, 1),       //41424  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF1_StatoNormale, 1424, 2),        //41425-41426  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF1_StatoAttivo, 1426, 1),        //41427  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF1_StatoAttivo, 1427, 2),         //41428-41429  2 registri

            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF2_StatoNormale, 1429, 1),       //41430  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF2_StatoNormale, 1430, 2),        //41431-41432  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_HF2_StatoAttivo, 1432, 1),        //41433  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_HF2_StatoAttivo, 1433, 2),         //41434-41435  2 registri

            new AusyLogicalField(AusyFieldID.Azione_DIN_N1_StatoNormale, 1435, 1),          //41436  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_N1_StatoNormale, 1436, 2),           //41437-41438  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_N1_StatoAttivo, 1438, 1),           //41439  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_N1_StatoAttivo, 1439, 2),            //41440-41441  2 registri

            new AusyLogicalField(AusyFieldID.Azione_DIN_N2_StatoNormale, 1441, 1),          //41442  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_N2_StatoNormale, 1442, 2),           //41443-41444  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_N2_StatoAttivo, 1444, 1),           //41445  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_N2_StatoAttivo, 1445, 2),            //41446-41447  2 registri

            new AusyLogicalField(AusyFieldID.Azione_DIN_D_LF1_StatoNormale, 1447, 1),       //41448  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_LF1_StatoNormale, 1448, 2),        //41449-41450  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_LF1_StatoAttivo, 1450, 1),        //41451  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_LF1_StatoAttivo, 1451, 2),         //41452-41453  2 registri

            new AusyLogicalField(AusyFieldID.Azione_DIN_D_LF2_StatoNormale, 1453, 1),       //41454  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_LF2_StatoNormale, 1454, 2),        //41455-41456  2 registri
            new AusyLogicalField(AusyFieldID.Azione_DIN_D_LF2_StatoAttivo, 1456, 1),        //41457  1 registri
            new AusyLogicalField(AusyFieldID.Delay_DIN_D_LF2_StatoAttivo, 1457, 2),         //41458-41459  2 registri
        };

        public static AusyLogicalField GetLogicalField(AusyFieldID ausyFieldID)
        {
            return ausyFields.FirstOrDefault(afo => afo.fieldId == ausyFieldID);
        }

        public static bool TryGetLogicalField(AusyFieldID ausyFieldID, out AusyLogicalField logicalField)
        {
            logicalField = ausyFields.FirstOrDefault(afo => afo.fieldId == ausyFieldID);
            return logicalField != null;
        }
        
        public static bool TryGetRegisterAddress(AusyFieldID ausyFieldID, out ushort registerAddress)
        {
            registerAddress = ushort.MaxValue;
            if (!TryGetLogicalField(ausyFieldID, out AusyLogicalField logicalField))
                return false;

            registerAddress = logicalField.fieldRegisterAddress;
            return true;
        }
    }

    public class AusyLogicalObject
    {
        public readonly AusyObjectID objectId;
        public readonly ushort fieldRegisterAddress;  //Registro di indirizzo (Non byte)
        public readonly ushort fieldRegisterLength;   //Lunghezza in registry (Non bytes)
        //public ushort hrFieldRegisterAddress
        //{
        //    get { return (ushort)(fieldRegisterAddress + AusyObjectInfo.HRBaseAddress); }
        //}

        public AusyLogicalObject(AusyObjectID objectId, ushort fieldRegisterAddress, ushort fieldRegisterLength)
        {
            this.objectId = objectId;
            this.fieldRegisterAddress = fieldRegisterAddress;  //Registro di indirizzo (Non byte)
            this.fieldRegisterLength = fieldRegisterLength;
        }
    }

    //Riservare questo per la ricezione dei pacchetti
    public enum AusyObjectID
    {
        None,
        Barcode,
        MachineStatusPacket,
        MachineStatusTrigger,
        ParametersPacket,
        ParametersTrigger,
        PressureStatisticChannel1,
        PressureStatisticChannel2,
        PressureStatisticTimestamp,
        PressureStatisticTrigger,
        Event,
        EventValue,
        EventTrigger,
        Alarm,
        AlarmTrigger,
        LogHeader,
        LogBlockMeasures,
        LogBlockMeasuresTimestamps,
        LogBlockNumber,
        LogBlockTrigger,
        CommandsWord,
        UpdateClock,
        MachineConfiguration,
        Pressure1Configuration,
        ChannelSetup,
        Thresholds,
        ConnectionDelay,
        Isteresi,
        SetupEvents,
        SetupEventsForDin,
        GprsParametersSetup,
    }

    public enum CommandWordMask
    {
        None, //Aggiunto da me, da usare come valore di default o vuoto
        RebootScheda,
        Continuativa_PT1000_OnOff,
        Continuativa_Canale_P2_OnOff,
        Continuativa_Canale_P1_OnOff,
        AggiornaConfigurazioneMacchina,
        AggiornaOra,
        AggiornaConfigurazioneFtp,
        AggiornaConfigurazioneGprs,
        AggiornaFirmware,
        ConfiguraModbus,
        AbilitaLog,
        Configura_Digital_Out_2,
        Configura_Digital_Out_1,
        Configura_Digital_In_2,
        Configura_Digital_In_1,
        Configura_Low_Freq_2,
        Configura_Low_Freq_1,
        Configura_High_Freq_2,
        Configura_High_Freq_1,
        Configura_Pt1000,
        Configura_Pressione_2,
        Configura_Pressione_1,
    }

    public class AusyLogicalField
    {
        public readonly AusyFieldID fieldId;
        public readonly ushort fieldRegisterAddress;  //Registro di indirizzo (Non byte)
        public readonly ushort fieldRegisterLength;   //Lunghezza in registry (Non bytes)
        //public ushort hrFieldRegisterAddress
        //{
        //    get { return (ushort)(fieldRegisterAddress + AusyObjectInfo.HRBaseAddress); }
        //}

        public AusyLogicalField(AusyFieldID fieldId, ushort fieldRegisterAddress, ushort fieldRegisterLength)
        {
            this.fieldId = fieldId;
            this.fieldRegisterAddress = fieldRegisterAddress;  //Registro di indirizzo (Non byte)
            this.fieldRegisterLength = fieldRegisterLength;
        }
    }

    public enum AusyFieldID
    {
        //Pacchetto Setup canali
        SetupHighFrequencyInput,
        SetupLowFrequencyInput,
        SetupDigitalOutput,
        SetupPressioniEPt1000,
        FondoscalaPressione1,
        FondoscalaPressione2,
        TempoDiOnDigitalOut1,
        TempoDiOnDigitalOut2,
        DelayTra2MisurePressione1RangeLL,
        DelayTra2MisurePressione1RangeL,
        DelayTra2MisurePressione1RangeN,
        DelayTra2MisurePressione1RangeH,
        DelayTra2MisurePressione1RangeHH,
        DelayTra2MisurePressione2RangeLL,
        DelayTra2MisurePressione2RangeL,
        DelayTra2MisurePressione2RangeN,
        DelayTra2MisurePressione2RangeH,
        DelayTra2MisurePressione2RangeHH,
        DelayTra2MisurePt1000RangeLL,
        DelayTra2MisurePt1000RangeL,
        DelayTra2MisurePt1000RangeN,
        DelayTra2MisurePt1000RangeH,
        DelayTra2MisurePt1000RangeHH,

        //Pacchetto Setup soglie
        Soglia_LL_L_Pressione1,
        Soglia_L_N_Pressione1,
        Soglia_N_H_Pressione1,
        Soglia_H_HH_Pressione1,
        Soglia_LL_L_Pressione2,
        Soglia_L_N_Pressione2,
        Soglia_N_H_Pressione2,
        Soglia_H_HH_Pressione2,
        Soglia_LL_L_Pt1000,
        Soglia_L_N_Pt1000,
        Soglia_N_H_Pt1000,
        Soglia_H_HH_Pt1000,
        Soglia_LL_L_HF1,
        Soglia_L_N_HF1,
        Soglia_N_H_HF1,
        Soglia_H_HH_HF1,
        Soglia_LL_L_HF2,
        Soglia_L_N_HF2,
        Soglia_N_H_HF2,
        Soglia_H_HH_HF2,

        //Pacchetto "Connection delay"
        AttesaTra2ConnessioniRange_LL_Pressione1,
        AttesaTra2ConnessioniRange_L_Pressione1,
        AttesaTra2ConnessioniRange_N_Pressione1,
        AttesaTra2ConnessioniRange_H_Pressione1,
        AttesaTra2ConnessioniRange_HH_Pressione1,
        AttesaTra2ConnessioniRange_LL_Pressione2,
        AttesaTra2ConnessioniRange_L_Pressione2,
        AttesaTra2ConnessioniRange_N_Pressione2,
        AttesaTra2ConnessioniRange_H_Pressione2,
        AttesaTra2ConnessioniRange_HH_Pressione2,
        AttesaTra2ConnessioniRange_LL_Pt1000,
        AttesaTra2ConnessioniRange_L_Pt1000,
        AttesaTra2ConnessioniRange_N_Pt1000,
        AttesaTra2ConnessioniRange_H_Pt1000,
        AttesaTra2ConnessioniRange_HH_Pt1000,
        AttesaTra2ConnessioniRange_LL_HighFrequency1,
        AttesaTra2ConnessioniRange_L_HighFrequency1,
        AttesaTra2ConnessioniRange_N_HighFrequency1,
        AttesaTra2ConnessioniRange_H_HighFrequency1,
        AttesaTra2ConnessioniRange_HH_HighFrequency1,
        AttesaTra2ConnessioniRange_LL_HighFrequency2,
        AttesaTra2ConnessioniRange_L_HighFrequency2,
        AttesaTra2ConnessioniRange_N_HighFrequency2,
        AttesaTra2ConnessioniRange_H_HighFrequency2,
        AttesaTra2ConnessioniRange_HH_HighFrequency2,

        //Pacchetto "Isteresi"
        Isteresi_LL_L_Pressione1,
        Isteresi_L_N_Pressione1,
        Isteresi_N_H_Pressione1,
        Isteresi_H_HH_Pressione1,
        Isteresi_LL_L_Pressione2,
        Isteresi_L_N_Pressione2,
        Isteresi_N_H_Pressione2,
        Isteresi_H_HH_Pressione2,
        Isteresi_LL_L_Pt1000,
        Isteresi_L_N_Pt1000,
        Isteresi_N_H_Pt1000,
        Isteresi_H_HH_Pt1000,

        //Pacchetto "Setup eventi"
        Azione_Pressione1_Soglia_LL,
        Delay_Pressione1_Soglia_LL,
        Azione_Pressione1_Soglia_L,
        Delay_Pressione1_Soglia_L,
        Azione_Pressione1_Soglia_N,
        Delay_Pressione1_Soglia_N,
        Azione_Pressione1_Soglia_H,
        Delay_Pressione1_Soglia_H,
        Azione_Pressione1_Soglia_HH,
        Delay_Pressione1_Soglia_HH,

        Azione_Pressione2_Soglia_LL,
        Delay_Pressione2_Soglia_LL,
        Azione_Pressione2_Soglia_L,
        Delay_Pressione2_Soglia_L,
        Azione_Pressione2_Soglia_N,
        Delay_Pressione2_Soglia_N,
        Azione_Pressione2_Soglia_H,
        Delay_Pressione2_Soglia_H,
        Azione_Pressione2_Soglia_HH,
        Delay_Pressione2_Soglia_HH,

        Azione_Pt1000_Soglia_LL,
        Delay_Pt1000_Soglia_LL,
        Azione_Pt1000_Soglia_L,
        Delay_Pt1000_Soglia_L,
        Azione_Pt1000_Soglia_N,
        Delay_Pt1000_Soglia_N,
        Azione_Pt1000_Soglia_H,
        Delay_Pt1000_Soglia_H,
        Azione_Pt1000_Soglia_HH,
        Delay_Pt1000_Soglia_HH,

        Azione_DIN_D_HF1_Soglia_LL,
        Delay_DIN_D_HF1_Soglia_LL,
        Azione_DIN_D_HF1_Soglia_L,
        Delay_DIN_D_HF1_Soglia_L,
        Azione_DIN_D_HF1_Soglia_N,
        Delay_DIN_D_HF1_Soglia_N,
        Azione_DIN_D_HF1_Soglia_H,
        Delay_DIN_D_HF1_Soglia_H,
        Azione_DIN_D_HF1_Soglia_HH,
        Delay_DIN_D_HF1_Soglia_HH,

        Azione_DIN_D_HF2_Soglia_LL,
        Delay_DIN_D_HF2_Soglia_LL,
        Azione_DIN_D_HF2_Soglia_L,
        Delay_DIN_D_HF2_Soglia_L,
        Azione_DIN_D_HF2_Soglia_N,
        Delay_DIN_D_HF2_Soglia_N,
        Azione_DIN_D_HF2_Soglia_H,
        Delay_DIN_D_HF2_Soglia_H,
        Azione_DIN_D_HF2_Soglia_HH,
        Delay_DIN_D_HF2_Soglia_HH,

        Azione_DIN_D_HF1_StatoNormale,
        Delay_DIN_D_HF1_StatoNormale,
        Azione_DIN_D_HF1_StatoAttivo,
        Delay_DIN_D_HF1_StatoAttivo,

        Azione_DIN_D_HF2_StatoNormale,
        Delay_DIN_D_HF2_StatoNormale,
        Azione_DIN_D_HF2_StatoAttivo,
        Delay_DIN_D_HF2_StatoAttivo,

        Azione_DIN_N1_StatoNormale,
        Delay_DIN_N1_StatoNormale,
        Azione_DIN_N1_StatoAttivo,
        Delay_DIN_N1_StatoAttivo,

        Azione_DIN_N2_StatoNormale,
        Delay_DIN_N2_StatoNormale,
        Azione_DIN_N2_StatoAttivo,
        Delay_DIN_N2_StatoAttivo,

        Azione_DIN_D_LF1_StatoNormale,
        Delay_DIN_D_LF1_StatoNormale,
        Azione_DIN_D_LF1_StatoAttivo,
        Delay_DIN_D_LF1_StatoAttivo,

        Azione_DIN_D_LF2_StatoNormale,
        Delay_DIN_D_LF2_StatoNormale,
        Azione_DIN_D_LF2_StatoAttivo,
        Delay_DIN_D_LF2_StatoAttivo,
    }
}
