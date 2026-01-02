using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.SnamInfo;

namespace SACObjects.Communications.DataManagers
{
    public class SnamFiorentiniDataManager : SnamDataManager
    {
        public SnamFiorentiniDataManager(SnamDeviceType snamDeviceType, int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode, bool smartGridExtraction) : base(ofgc, remoteZoneCode, deviceZoneCode, smartGridExtraction)
        {
            this.mySnamDeviceType = snamDeviceType;
        }

        private static SnamTableEntry[] programmedDataTable_VolumetricCh1;
        private static SnamTableEntry[] computedDataTable_VolumetricCh1;
        private static MeterDiag?[] diagnosticWord_VolumetricCh1;


        #region Tabella dati programmati

        protected override SnamTableEntry[] GetProgrammedDataTable()
        {
            SnamTableEntry[] retVal = null;
            switch (mySnamDeviceType)
            {
                case SnamDeviceType.Floweb_VolumetricCh1:
                    if (programmedDataTable_VolumetricCh1 == null)
                        CreateProgrammedDataTable_VolumetricCh1();
                    retVal = programmedDataTable_VolumetricCh1;
                    break;

                default:
                    LoggerManager.Warn($"Programmed Data Table extraction for device {mySnamDeviceType} not implemeted yet");
                    break;
            }
            return retVal;
        }

        private void CreateProgrammedDataTable_VolumetricCh1()
        {
            programmedDataTable_VolumetricCh1 = new SnamTableEntry[]
            {
                new SnamTableEntry(SnamObjectCode.None, 3, 1),
                new SnamTableEntry(SnamObjectCode.OFG, 1, 1),
                new SnamTableEntry(SnamObjectCode.None, 1, 1),
                new SnamTableEntry(SnamObjectCode.PortataMin, 3, 1),
                new SnamTableEntry(SnamObjectCode.None, 1, 1),
                new SnamTableEntry(SnamObjectCode.PortataMax, 3, 1),
                new SnamTableEntry(SnamObjectCode.None, 4, 1),
                new SnamTableEntry(SnamObjectCode.None, 1, 1),
                new SnamTableEntry(SnamObjectCode.PortataMaxNom, 3, 1),
                new SnamTableEntry(SnamObjectCode.PressBaromBar, 4, 100000),
                new SnamTableEntry(SnamObjectCode.Press4mABar, 4, 100),
                new SnamTableEntry(SnamObjectCode.Press20mABar, 4, 100),
                new SnamTableEntry(SnamObjectCode.ZS, 4, 10000),
                new SnamTableEntry(SnamObjectCode.CostMolt, 4, 100000),
                new SnamTableEntry(SnamObjectCode.RhoS, 4, 100000),
                new SnamTableEntry(SnamObjectCode.CO2, 4, 100),
                new SnamTableEntry(SnamObjectCode.N2, 4, 100),
                new SnamTableEntry(SnamObjectCode.PC, 4, 1),

                new SnamTableEntry(SnamObjectCode.Ignoto1, 4, 1),
                new SnamTableEntry(SnamObjectCode.Ignoto2, 4, 1),
                new SnamTableEntry(SnamObjectCode.Ignoto3, 4, 1),
                new SnamTableEntry(SnamObjectCode.Ignoto4, 4, 1),

                new SnamTableEntry(SnamObjectCode.None, 3, 1),
                new SnamTableEntry(SnamObjectCode.None, 1, 1),
                new SnamTableEntry(SnamObjectCode.None, 2, 1),
                new SnamTableEntry(SnamObjectCode.None, 2, 1),
                new SnamTableEntry(SnamObjectCode.None, 1, 1),
                new SnamTableEntry(SnamObjectCode.None, 3, 1),
                new SnamTableEntry(SnamObjectCode.PImp, 3, 100),
                new SnamTableEntry(SnamObjectCode.None, 1, 1),
                new SnamTableEntry(SnamObjectCode.GiornoProg, 1, 1),
                new SnamTableEntry(SnamObjectCode.MeseProg, 1, 1),
                new SnamTableEntry(SnamObjectCode.AnnoProg, 1, 1),
                new SnamTableEntry(SnamObjectCode.GiornoStartDST, 1, 1),
                new SnamTableEntry(SnamObjectCode.MeseStartDST, 1, 1),
                new SnamTableEntry(SnamObjectCode.None, 1, 1),
                new SnamTableEntry(SnamObjectCode.GiornoEndDST, 1, 1),
                new SnamTableEntry(SnamObjectCode.MeseEndDST, 1, 1),
                new SnamTableEntry(SnamObjectCode.None, 1, 1),
                new SnamTableEntry(SnamObjectCode.OraProg, 1, 1),
                new SnamTableEntry(SnamObjectCode.MinutiProg, 1, 1),
            };
        }

        #endregion Tabella dati programmati

        #region Tabella dati calcolati

        protected override SnamTableEntry[] GetComputedDataTable()
        {
            SnamTableEntry[] retVal = null;
            switch (mySnamDeviceType)
            {
                case SnamDeviceType.Floweb_VolumetricCh1:
                    if (computedDataTable_VolumetricCh1 == null)
                        CreateComputedDataTable_VolumetricCh1();
                    retVal = computedDataTable_VolumetricCh1;
                    break;

                default:
                    LoggerManager.Warn($"Computed Data Table extraction for device {mySnamDeviceType} not implemeted yet");
                    break;
            }
            return retVal;
        }

        public void CreateComputedDataTable_VolumetricCh1()
        {
            /*
                CAMPO DESCRIZIONE BYTE FORMATO
                1 Portata istantanea Sm3/h 3 6,0
                2 Pressione misurata bar 2 2,2
                3 Temperatura misurata gradi Kelvin 2 3,2
                4 Zeta standard 3 1,4
                5 KTVO 3 3,4
            */

            computedDataTable_VolumetricCh1 = new SnamTableEntry[]
            {
                new SnamTableEntry(SnamObjectCode.PortataIstantaneaSm3h, 3, 1),
                new SnamTableEntry(SnamObjectCode.PressioneBar, 2, 100),
                new SnamTableEntry(SnamObjectCode.TempKelvin, 2, 100),
                new SnamTableEntry(SnamObjectCode.ZetaStandard, 3, 10000),
                new SnamTableEntry(SnamObjectCode.KTVO, 3, 10000)
            };
        }
        #endregion Tabella dati calcolati

        #region Diagnostic word

        //In realtà sembra che la diagnostica sia uguale per tutti i floweb. Rivedere.
        protected override MeterDiag?[] GetDiagnosticWord()
        {
            MeterDiag?[] retVal = null;
            switch (mySnamDeviceType)
            {
                case SnamDeviceType.Floweb_EmulFiomec12:
                case SnamDeviceType.Floweb_EmulFiomec22:
                case SnamDeviceType.Floweb_VolumetricCh1:
                case SnamDeviceType.Floweb_VolumetricCh2:
                case SnamDeviceType.Floweb_UltrasonicCh1:
                case SnamDeviceType.Floweb_UltrasonicCh2:
                case SnamDeviceType.Floweb_VenturCh1:
                case SnamDeviceType.Floweb_VenturCh2:
                    if (diagnosticWord_VolumetricCh1 == null)
                        CreateDiagnosticWord_VolumetricCh1();
                    retVal = diagnosticWord_VolumetricCh1;
                    break;

                default:
                    LoggerManager.Warn($"Diagnostic word extraction for device {mySnamDeviceType} not implemeted yet");
                    break;
            }
            return retVal;
        }


        public void CreateDiagnosticWord_VolumetricCh1()
        {
            diagnosticWord_VolumetricCh1 = new MeterDiag?[]
            {
                MeterDiag.Temperatura_fuori_range,
                null,
                MeterDiag.Pressione_fuori_range,
                null,
                null,
                MeterDiag.Pressione_fuori_range,
                MeterDiag.Temperatura_fuori_range,
                MeterDiag.Guasto_alimentazione,
                MeterDiag.Guasto_alimentazione,
                MeterDiag.Allarme_hardware,
                null,
                null,
                MeterDiag.Allarme_generico,
                null,
                null,
                null,
            };
        }

        #endregion Diagnostic word
    }
}
