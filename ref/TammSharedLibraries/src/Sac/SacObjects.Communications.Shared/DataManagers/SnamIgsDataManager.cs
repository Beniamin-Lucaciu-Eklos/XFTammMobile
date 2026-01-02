using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.SnamInfo;

namespace SACObjects.Communications.DataManagers
{
    public class SnamIgsDataManager : SnamDataManager
    {
        public SnamIgsDataManager(SnamDeviceType snamDeviceType, int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode, bool smartGridExtraction) : base(ofgc, remoteZoneCode, deviceZoneCode, smartGridExtraction)
        {
            this.mySnamDeviceType = snamDeviceType;
        }

        private static MeterDiag?[] diagnosticWord_Flowti702_Volumetric;


        #region Tabella dati programmati
        #endregion Tabella dati programmati

        #region Tabella dati calcolati
        #endregion Tabella dati calcolati

        #region Diagnostic word

        //Dalla documentazione sembrerebbe che la diagnostica sua uguale per tutti gli IGS
        //Temo però che sia un errore nella documentazione e che IGS preveda due codifiche della 
        //diagnostica: una valida per i 702  el'altra per i 704.
        protected override MeterDiag?[] GetDiagnosticWord()
        {
            MeterDiag?[] retVal = null;
            switch (mySnamDeviceType)
            {
                case SnamDeviceType.Flowti702_VolumetricCh1:
                case SnamDeviceType.Flowti702_VolumetricCh2:
                case SnamDeviceType.Flowti704_VenturCh1:
                case SnamDeviceType.Flowti704_VenturCh2:
                    if (diagnosticWord_Flowti702_Volumetric == null)
                        CreateDiagnosticWord_Flowti702_Volumetric();
                    retVal = diagnosticWord_Flowti702_Volumetric;
                    break;

                default:
                    LoggerManager.Warn($"Diagnostic word extraction for device {mySnamDeviceType} not implemeted yet");
                    break;
            }
            return retVal;
        }

        public void CreateDiagnosticWord_Flowti702_Volumetric()
        {
            diagnosticWord_Flowti702_Volumetric = new MeterDiag?[]
            {
                MeterDiag.Errore_comunicazione,
                MeterDiag.Low_battery,
                MeterDiag.Registro_eventi_90,
                MeterDiag.Allarme_generico,
                MeterDiag.Registro_eventi_pieno,
                MeterDiag.Disallineamento_clock,
                MeterDiag.No_connessione_convertitore,
                MeterDiag.Temperatura_fuori_range, //Qui sarebbe "fuori limite"
                MeterDiag.Pressione_fuori_range,   //Qui sarebbe "fuori limite"
                MeterDiag.Portata_contatore_fuori_limite,
                MeterDiag.Temperatura_fuori_range,
                MeterDiag.Pressione_fuori_range,
                MeterDiag.Allarme_hardware,
            };
        }

        #endregion Diagnostic word

    }
}
