using SharedDataStore;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SACObjects.Communications.DataManagers
{
    public class EventDescriptors
    {
        /// <summary> 
        /// Tutti i meter DLMS tranne i casi sotto
        /// Tutti i concentrator
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> StandardUniTs_EventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
           new Dictionary<int, EgId.EInfoBase>()
           {
               [1] = new EgId.EInfo("Reset apparato", EventStartEnd.NonDefinito, EgId.ResetApparato),
               [2] = new EgId.EInfo("Reset registro eventi metrologici", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici),
               [3] = new EgId.EInfo("Reset registro eventi non metrologici", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiNonMetrologici),
               [4] = new EgId.EInfo("Input ausiliario #N attivo", EventStartEnd.Inizio, EgId.InputAusiliarioNAttivo),                                                                 //Inserito 8/1/2015
               [5] = new EgId.EInfo("Input ausiliario #N attivo", EventStartEnd.Fine, EgId.InputAusiliarioNAttivo),                                                                   //Inserito 8/1/2015
               [6] = new EgId.EInfo("Input ausiliario rilevazione continuità cavi #N ON", EventStartEnd.Inizio, EgId.InputAusiliarioRilevazioneContinuitàCaviON),                                                 //Inserito 8/1/2015
               [7] = new EgId.EInfo("Input ausiliario rilevazione continuità cavi #N ON", EventStartEnd.Fine, EgId.InputAusiliarioRilevazioneContinuitàCaviON),                                                   //Inserito 8/1/2015
               [8] = new EgId.EInfo("Attivazione nuovo piano tariffario", EventStartEnd.NonDefinito, EgId.AttivazPianoTariffario),
               [9] = new EgId.EInfo("Programmazione nuovo piano tariffario", EventStartEnd.NonDefinito, EgId.ProgPianoTariffario),
               [10] = new EgId.EInfo("Sincronizzazione orologio fallita", EventStartEnd.NonDefinito, EgId.SincroClockFallita),
               [11] = new EgId.EInfo("Sincronizzazione orologio non metrologica", EventStartEnd.NonDefinito, EgId.SincroClockNonMetrologica),
               [12] = new EgId.EInfo("Sincronizzazione orologio", EventStartEnd.NonDefinito, EgId.SincroClockOK),
               [13] = new EgId.EInfo("Sessione comunicazione locale", EventStartEnd.Inizio, EgId.ConnessioneLocale),
               [14] = new EgId.EInfo("Sessione comunicazione locale", EventStartEnd.Fine, EgId.ConnessioneLocale),
               [15] = new EgId.EInfo("Configurazione parametro metrologico", EventStartEnd.NonDefinito, EgId.ConfigurazioneParametroMetrologico),
               [16] = new EgId.EInfo("Configurazione parametro non metrologico", EventStartEnd.NonDefinito, EgId.ConfigurazioneParametroMetrologico),
               [17] = new EgId.EInfo("Configurazione: inizio sessione programmazione", EventStartEnd.NonDefinito, EgId.ConfigurazioneIiniziSessioneProgrammazione),                                            //Inserito 8/1/2015
               [18] = new EgId.EInfo("Configurazione: chiusura sessione programmazione con successo", EventStartEnd.NonDefinito, EgId.ConfigurazioneChiusuraSessioneProgrammazioneConSuccesso),                             //Inserito 8/1/2015
               [19] = new EgId.EInfo("Configurazione: chiusura sessione programmazione fallita", EventStartEnd.NonDefinito, EgId.ConfigurazioneChiusuraSessioneProgrammazioneFallita),                                  //Inserito 8/1/2015
               [20] = new EgId.EInfo("Algoritmo di misura in errore", EventStartEnd.Inizio, EgId.AlgoritmoMisurainErrore),
               [21] = new EgId.EInfo("Algoritmo di misura in errore", EventStartEnd.Fine, EgId.AlgoritmoMisurainErrore),
               [22] = new EgId.EInfo("Errore generico apparato", EventStartEnd.Inizio, EgId.ErroreGenerico),
               [23] = new EgId.EInfo("Errore generico apparato", EventStartEnd.Fine, EgId.ErroreGenerico),
               [24] = new EgId.EInfo("Nessun valore usabile per pressione differenziale", EventStartEnd.Inizio, EgId.NessunValoreUsabilePressionDifferenziale),                                              //Inserito 8/1/2015
               [25] = new EgId.EInfo("Nessun valore usabile per pressione differenziale", EventStartEnd.Fine, EgId.NessunValoreUsabilePressionDifferenziale),                                                //Inserito 8/1/2015
               [26] = new EgId.EInfo("Registro eventi metrologici completo", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
               [27] = new EgId.EInfo("Registro eventi metrologici = 90%", EventStartEnd.NonDefinito, EgId.RegistroEventi90),
               [28] = new EgId.EInfo("Errore unità di misura e conversione esterna", EventStartEnd.Inizio, EgId.ErroreUnitàMisuraeConversioneEsterna),                                                   //Inserito 8/1/2015
               [29] = new EgId.EInfo("Errore unità di misura e conversione esterna", EventStartEnd.Fine, EgId.ErroreUnitàMisuraeConversioneEsterna),                                                     //Inserito 8/1/2015
               [30] = new EgId.EInfo("Firmware scaricato e pronto per l'aggiornamento", EventStartEnd.NonDefinito, EgId.FirmwareScaricato),
               [31] = new EgId.EInfo("Aggiornamento Firmware eseguito", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
               [32] = new EgId.EInfo("Fattore di conversione del gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.FattoreConversioneGasSopraValoreSogliaMaxProgrammata),                      //Inserito 8/1/2015
               [33] = new EgId.EInfo("Fattore di conversione del gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.FattoreConversioneGasSopraValoreSogliaMaxProgrammata),                        //Inserito 8/1/2015
               [34] = new EgId.EInfo("Fattore di conversione del gas sotto il valore soglia minima programmata", EventStartEnd.Inizio, EgId.FattoreConversioneGasSottoValoreSogliaMinimaProgrammata),                       //Inserito 8/1/2015
               [35] = new EgId.EInfo("Fattore di conversione del gas sotto il valore soglia minima programmata", EventStartEnd.Fine, EgId.FattoreConversioneGasSottoValoreSogliaMinimaProgrammata),
               [36] = new EgId.EInfo("Portata del gas sotto il valore di soglia minima programmata (cut-off)", EventStartEnd.Inizio, EgId.PortataGasSottoValoreSogliaMinimaProgrammataCutOff),                         //Inserito 8/1/2015
               [37] = new EgId.EInfo("Portata del gas sotto il valore di soglia minima programmata (cut-off)", EventStartEnd.Fine, EgId.PortataGasSottoValoreSogliaMinimaProgrammataCutOff),                           //Inserito 8/1/2015
               [38] = new EgId.EInfo("Portata del gas sopra il valore soglia massima programmata (Qmax)", EventStartEnd.Inizio, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),                              //Inserito 8/1/2015
               [39] = new EgId.EInfo("Portata del gas sopra il valore soglia massima programmata (Qmax)", EventStartEnd.Fine, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),                                //Inserito 8/1/2015
               [40] = new EgId.EInfo("Portata superiore valore massimo consentito (fuori intervallo di lavoro)", EventStartEnd.Inizio, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
               [41] = new EgId.EInfo("Portata superiore valore massimo consentito (fuori intervallo di lavoro)", EventStartEnd.Fine, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
               [42] = new EgId.EInfo("Flusso inverso gas", EventStartEnd.Inizio, EgId.FlussoInversoGas),
               [43] = new EgId.EInfo("Flusso inverso gas", EventStartEnd.Fine, EgId.FlussoInversoGas),
               [44] = new EgId.EInfo("Limite di applicazione di pressione gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteAlta),             //Inserito 8/1/2015
               [45] = new EgId.EInfo("Limite di applicazione di pressione gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteAlta),               //Inserito 8/1/2015
               [46] = new EgId.EInfo("Limite di applicazione di pressione gas sotto il valore di soglia minima programmata", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteBassa),           //Inserito 8/1/2015
               [47] = new EgId.EInfo("Limite di applicazione di pressione gas sotto il valore di soglia minima programmata", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteBassa),             //Inserito 8/1/2015
               [48] = new EgId.EInfo("Pressione del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.PressioneGasSopraValoreMassimoFisicoFuoriCampoLavoro),     //Inserito 8/1/2015
               [49] = new EgId.EInfo("Pressione del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.PressioneGasSopraValoreMassimoFisicoFuoriCampoLavoro),       //Inserito 8/1/2015
               [50] = new EgId.EInfo("Pressione del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.PressioneGasSottoValoreMinimofisicoafuoricampolavoro),   //Inserito 8/1/2015
               [51] = new EgId.EInfo("Pressione del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.PressioneGasSottoValoreMinimofisicoafuoricampolavoro),     //Inserito 8/1/2015
               [52] = new EgId.EInfo("Pressione guasta", EventStartEnd.Inizio, EgId.GuastoSensorePressione),                                                                               //Inserito 8/1/2015
               [53] = new EgId.EInfo("Pressione guasta", EventStartEnd.Fine, EgId.GuastoSensorePressione),                                                                                 //Inserito 8/1/2015
               [54] = new EgId.EInfo("Limite di applicazione di temperatura gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.LimitetemperaturaGassopraSogliaMassimaProgrammata),           //Inserito 8/1/2015
               [55] = new EgId.EInfo("Limite di applicazione di temperatura gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.LimitetemperaturaGassopraSogliaMassimaProgrammata),             //Inserito 8/1/2015
               [56] = new EgId.EInfo("Limite di applicazione di temperatura gas sotto il valore di soglia minima programmata", EventStartEnd.Inizio, EgId.LimiteTemperaturaGasSottoSogliaMinimaProgrammata),         //Inserito 8/1/2015
               [57] = new EgId.EInfo("Limite di applicazione di temperatura gas sotto il valore di soglia minima programmata", EventStartEnd.Fine, EgId.LimiteTemperaturaGasSottoSogliaMinimaProgrammata),           //Inserito 8/1/2015
               [58] = new EgId.EInfo("Temperatura del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.TemperaturaGasSopraValoreMassimo),   //Inserito 8/1/2015
               [59] = new EgId.EInfo("Temperatura del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.TemperaturaGasSopraValoreMassimo),     //Inserito 8/1/2015
               [60] = new EgId.EInfo("Temperatura del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.TemperaturaGasSottoValoreMinimo), //Inserito 8/1/2015
               [61] = new EgId.EInfo("Temperatura del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.TemperaturaGasSottoValoreMinimo),   //Inserito 8/1/2015
               [62] = new EgId.EInfo("Temperatura guasta", EventStartEnd.Inizio, EgId.TemperaturaGuasta),                                                                             //Inserito 8/1/2015
               [63] = new EgId.EInfo("Temperatura guasta", EventStartEnd.Fine, EgId.TemperaturaGuasta),                                                                               //Inserito 8/1/2015
               [64] = new EgId.EInfo("Guasto Gascromatografo", EventStartEnd.Inizio, EgId.GuastoGascromatografo),                                                                         //Inserito 8/1/2015
               [65] = new EgId.EInfo("Guasto Gascromatografo", EventStartEnd.Fine, EgId.GuastoGascromatografo),                                                                           //Inserito 8/1/2015
               [66] = new EgId.EInfo("Errore memoria", EventStartEnd.NonDefinito, EgId.ErroreMemoria),
               [67] = new EgId.EInfo("Modificato UNI/TS Device Status", EventStartEnd.NonDefinito, EgId.StatoUNITSModificato),
               [68] = new EgId.EInfo("Password modificata", EventStartEnd.NonDefinito, EgId.PasswordModificata),                                                                       //Inserito 8/1/2015
               [69] = new EgId.EInfo("Password di default ripristinata", EventStartEnd.NonDefinito, EgId.PasswordDefaultRipristinata),                                                          //Inserito 8/1/2015
               [70] = new EgId.EInfo("Alimentazione – Mancanza critica", EventStartEnd.Inizio, EgId.MancanzaAlimentazioneCritica),                                                               //Inserito 8/1/2015
               [71] = new EgId.EInfo("Alimentazione – Mancanza critica", EventStartEnd.Fine, EgId.MancanzaAlimentazioneCritica),                                                                 //Inserito 8/1/2015
               [72] = new EgId.EInfo("Alimentazione – Mancanza alimentazione primaria", EventStartEnd.Inizio, EgId.MancanzaAlimentazionePrimaria),                                                //Inserito 8/1/2015
               [73] = new EgId.EInfo("Alimentazione - Mancanza alimentazione primaria", EventStartEnd.Fine, EgId.MancanzaAlimentazionePrimaria),                                                  //Inserito 8/1/2015 Modificato 7/6/2017
               [74] = new EgId.EInfo("Alimentazione – Livello batteria inferiore al 10%", EventStartEnd.Inizio, EgId.AlimentazioneLivelloBatteriaInferioreA10),
               [75] = new EgId.EInfo("Alimentazione – Livello Batteria inferiore al 10%", EventStartEnd.Fine, EgId.AlimentazioneLivelloBatteriaInferioreA10),                                                //Inserito 8/1/2015 Modificato 7/6/2017
               [76] = new EgId.EInfo("Alimentazione – Mancanza rete CA (fuori limiti) per più di 30 min", EventStartEnd.Inizio, EgId.AlimentazioneMancanzaRete),                              //Inserito 8/1/2015
               [77] = new EgId.EInfo("Alimentazione – Mancanza rete CA (fuori limiti) per più di 30 min", EventStartEnd.Fine, EgId.AlimentazioneMancanzaRete),                                //Inserito 8/1/2015
               [78] = new EgId.EInfo("Guasto dispositivo misuratore primario", EventStartEnd.Inizio, EgId.GuastoDispositivoMisuratorePrimario),                                                         //Inserito 8/1/2015
               [79] = new EgId.EInfo("Guasto dispositivo misuratore primario", EventStartEnd.Fine, EgId.GuastoDispositivoMisuratorePrimario),                                                           //Inserito 8/1/2015
               [80] = new EgId.EInfo("Rilevata manomissione (tamper)", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
               [81] = new EgId.EInfo("Rilevata manomissione (tamper)", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),
               [82] = new EgId.EInfo("Errore stampa", EventStartEnd.Inizio, EgId.ErroreStampa),                                                                                  //Inserito 8/1/2015
               [83] = new EgId.EInfo("Errore stampa", EventStartEnd.Fine, EgId.ErroreStampa),                                                                                    //Inserito 8/1/2015
               [84] = new EgId.EInfo("Errore modulo comunicazione remota", EventStartEnd.NonDefinito, EgId.ErroreModuloComunicazioneRemota),
               [85] = new EgId.EInfo("Grave errore software", EventStartEnd.NonDefinito, EgId.GraveErroreSoftware),
               [86] = new EgId.EInfo("DST (ora legale)", EventStartEnd.Inizio, EgId.DSTOraLegale),
               [87] = new EgId.EInfo("DST (ora legale)", EventStartEnd.Fine, EgId.DSTOraLegale),
               [88] = new EgId.EInfo("Errore generale (operazione push)", EventStartEnd.Inizio, EgId.ErroreGeneralePush),                                                              //Inserito 8/1/2015
               [89] = new EgId.EInfo("Errore generale (operazione push)", EventStartEnd.Fine, EgId.ErroreGeneralePush),                                                                //Inserito 8/1/2015
               [90] = new EgId.EInfo("Chiusura periodo di fatturazione - periodico", EventStartEnd.NonDefinito, EgId.ChiusuraPeriodoFatturazione),                                              //Inserito 8/1/2015
               [91] = new EgId.EInfo("Chiusura periodo di fatturazione – modifica piano tariffario", EventStartEnd.NonDefinito, EgId.ChiusuraPeriodoFatturazioneModificaPianoTariffario),                              //Inserito 8/1/2015
               [92] = new EgId.EInfo("Fine periodo fatturazione – Richiesta locale asincrona", EventStartEnd.NonDefinito, EgId.FinePeriodoFatturazioneRichiestaLocaleAsincrona),
               [93] = new EgId.EInfo("Fine periodo fatturazione – Richiesta remota asincrona", EventStartEnd.NonDefinito, EgId.FinePeriodoFatturazioneRichiestaRemotaAsincrona),
               [94] = new EgId.EInfo("Batteria sotto il livello critico", EventStartEnd.Fine, EgId.BatteriaSottoLivelloCritico),
               [95] = new EgId.EInfo("Batteria sotto il livello critico", EventStartEnd.Inizio, EgId.BatteriaSottoLivelloCritico),
               [96] = new EgId.EInfo("Aggiornamento nuovo firmware iniziato", EventStartEnd.NonDefinito, EgId.FirmwareInizioAggiornamento),
               [97] = new EgId.EInfo("Programmata data attivazione nuovo firmware", EventStartEnd.NonDefinito, EgId.FirmwareDataProg),
               [98] = new EgId.EInfo("Verifica nuovo firmware corretta", EventStartEnd.NonDefinito, EgId.FirmwareVerificaOK),
               [99] = new EgId.EInfo("Verifica nuovo firmware fallita", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
               [100] = new EgId.EInfo("Aggiornamento Firmware: attivazione con successo", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
               [101] = new EgId.EInfo("Aggiornamento Firmware: attivazione fallita", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneFallita),
               [102] = new EgId.EInfo("Valvola chiusa a causa di perdite", EventStartEnd.NonDefinito, EgId.ValveChiusaPerdite),
               [103] = new EgId.EInfo("Valvola chiusa in seguito a rimozione della batteria", EventStartEnd.NonDefinito, EgId.ValveChiusaBatteria),
               [104] = new EgId.EInfo("Valvola chiusa per valore sotto-soglia", EventStartEnd.NonDefinito, EgId.ValveChiusaSottoSoglia),
               [105] = new EgId.EInfo("Valvola chiusa per errore di misura", EventStartEnd.NonDefinito, EgId.ValveChiusaSottoSoglia),
               [106] = new EgId.EInfo("Password valvola non valida", EventStartEnd.NonDefinito, EgId.ValvePWDNonValida),
               [107] = new EgId.EInfo("Valvola chiusa perché impossibile instaurare una comunicazione con l'apparato per un tempo configurabile", EventStartEnd.NonDefinito, EgId.ValveProbComunicazione),
               [108] = new EgId.EInfo("Programmata nuova password per valvola", EventStartEnd.NonDefinito, EgId.ValvePWDNuova),
               [109] = new EgId.EInfo("Valvola nello stato “Ready To Connect” in seguito a password valida", EventStartEnd.NonDefinito, EgId.ValveReadyPWD),
               [110] = new EgId.EInfo("Valvola nello stato “Ready To Connect” in seguito a comunicazione corretta", EventStartEnd.NonDefinito, EgId.ValveReadyComunicazione),
               [111] = new EgId.EInfo("Valvola: finestra di riconnessione", EventStartEnd.Inizio, EgId.ValveFinestra),
               [112] = new EgId.EInfo("Valvola: finestra di riconnessione", EventStartEnd.Fine, EgId.ValveFinestra),
               [113] = new EgId.EInfo("Valvola chiusa ma perdite presenti", EventStartEnd.NonDefinito, EgId.ValveChiusaMaPerditePresenti),
               [114] = new EgId.EInfo("La valvola non puo essere aperta o chiusa", EventStartEnd.NonDefinito, EgId.ValveBloccata),
               [115] = new EgId.EInfo("Disconnessione di uno o più moduli fisici", EventStartEnd.NonDefinito, EgId.DisconnessioneDiUnoOPiùModuliFisici),
               [116] = new EgId.EInfo("Rilevata interferenza campi esterni", EventStartEnd.Inizio, EgId.RilevataInterferenzaCampiEsterni),
               [117] = new EgId.EInfo("Rilevata interferenza campi esterni", EventStartEnd.Fine, EgId.RilevataInterferenzaCampiEsterni),
               [118] = new EgId.EInfo("Accesso a parte elettronica", EventStartEnd.NonDefinito, EgId.AccessoParteElettronica),                                                              //Inserito 8/1/2015
               [119] = new EgId.EInfo("Decrittazione: errore", EventStartEnd.NonDefinito, EgId.DecrittazioneErrore),                                                                    //Inserito 8/1/2015
               [120] = new EgId.EInfo("Autenticazione: errore", EventStartEnd.NonDefinito, EgId.AutenticazioneErrore),                                                                   //Inserito 8/1/2015
               [121] = new EgId.EInfo("Accesso non autorizzato", EventStartEnd.NonDefinito, EgId.AccessoNonAutorizzato),                                                                  //Inserito 8/1/2015
               [122] = new EgId.EInfo("Programmazione chiavi crittografiche", EventStartEnd.NonDefinito, EgId.ProgrammazioneChiaviCrittografiche),                                                     //Inserito 8/1/2015
               [123] = new EgId.EInfo("Attivazione chiavi crittografiche", EventStartEnd.NonDefinito, EgId.AttivazioneChiaviCrittografiche),                                                        //Inserito 8/1/2015
               [124] = new EgId.EInfo("Rimozione non autorizzata della batteria", EventStartEnd.NonDefinito, EgId.RimozioneNonAutorizzataBatteria),                                                 //Inserito 8/1/2015
               [125] = new EgId.EInfo("Database Reset", EventStartEnd.NonDefinito, EgId.DBReset),
               [126] = new EgId.EInfo("Database Reset dopo Firmware Update", EventStartEnd.NonDefinito, EgId.DBResetAggFirmware),
               [127] = new EgId.EInfo("Database Corrotto", EventStartEnd.NonDefinito, EgId.DBCorrotto),
               [128] = new EgId.EInfo("Modificata Master Key", EventStartEnd.NonDefinito, EgId.ModificataMasterKey),
               [129] = new EgId.EInfo("Modificata Management Client Key (KEY_MANAGEMENT)", EventStartEnd.NonDefinito, EgId.ModificataManagementClientKey),
               [130] = new EgId.EInfo("Modificata Installer/Maintenance Client Key (KEY_INSTALLER)", EventStartEnd.NonDefinito, EgId.ModificataInstallerMaintenanceClientKey),
               [131] = new EgId.EInfo("Modificata Guarantor Authority Client Key (KEY_GARANTE)", EventStartEnd.NonDefinito, EgId.ModificataGuarantorAuthorityClientKey),
               [132] = new EgId.EInfo("Modificata Gateway Client Key (KEY_NETWORK)", EventStartEnd.NonDefinito, EgId.ModificataGatewayClientKey),
               [133] = new EgId.EInfo("Modificata Broadcasting Client Key (KEY_BROADCAST)", EventStartEnd.NonDefinito, EgId.ModificataBroadcastingClientKey),
               [134] = new EgId.EInfo("PM1 Power Level: Incrementato", EventStartEnd.NonDefinito, EgId.PM1PowerLevelIncrementato),
               [135] = new EgId.EInfo("PM1 Power Level: Diminuito", EventStartEnd.NonDefinito, EgId.PM1PowerLevelDiminuito),
               [136] = new EgId.EInfo("PM1 Power Level: Raggiunto il massimo", EventStartEnd.NonDefinito, EgId.PM1PowerLevelRaggiuntoMassimo),
               [137] = new EgId.EInfo("PM1 Power Level: Raggiunto il minimo", EventStartEnd.NonDefinito, EgId.PM1PowerLevelRaggiuntoMinimo),
               [138] = new EgId.EInfo("PM1 Channel: Modificato", EventStartEnd.NonDefinito, EgId.PM1ChannelModificato),
               [139] = new EgId.EInfo("PM1 Active mode", EventStartEnd.Inizio, EgId.PM1ActiveMode),
               [140] = new EgId.EInfo("PM1 Active mode", EventStartEnd.Fine, EgId.PM1ActiveMode),
               [141] = new EgId.EInfo("PM1 Orphaned mode", EventStartEnd.Inizio, EgId.PM1Orphanedmode),
               [142] = new EgId.EInfo("PM1 Orphaned modE", EventStartEnd.Fine, EgId.PM1Orphanedmode),
               [144] = new EgId.EInfo("PM1: PIB Aggiornato", EventStartEnd.NonDefinito, EgId.PM1PIBAggiornato),
               [145] = new EgId.EInfo("PM1: MIB Aggiornato", EventStartEnd.NonDefinito, EgId.PM1MIBAggiornato),
               [146] = new EgId.EInfo("PM1: Accesso sincrono modificato", EventStartEnd.NonDefinito, EgId.PM1AccessosincronoModificato),
               [147] = new EgId.EInfo("PM1: Periodo sincrono modificato", EventStartEnd.NonDefinito, EgId.PM1PeriodosincronoModificato),
               [148] = new EgId.EInfo("PM1: Maintenance Window modificata", EventStartEnd.NonDefinito, EgId.PM1MaintenanceWindowModificata),
               [149] = new EgId.EInfo("PM1: Orphaned mode: soglia modificata", EventStartEnd.NonDefinito, EgId.PM1OrphanedmodeSogliamodificata),
               [150] = new EgId.EInfo("PM1: parametri di affiliazione modificati", EventStartEnd.NonDefinito, EgId.PM1parametriAffiliazioneModificati),
               [151] = new EgId.EInfo("RF module Secondary Address: Modificato", EventStartEnd.NonDefinito, EgId.RFModuleSecondaryAddressModificato),
               [152] = new EgId.EInfo("Valvola: Configurazione PGV modificata", EventStartEnd.NonDefinito, EgId.ValveConfigModificata),
               [153] = new EgId.EInfo("Ora convenzionale fine giorno gas modificata", EventStartEnd.NonDefinito, EgId.OFGModificata),
               [154] = new EgId.EInfo("periodo di fatturazione aggiornato", EventStartEnd.NonDefinito, EgId.PeriodoFatturazioneAggiornato),
               [155] = new EgId.EInfo("Push Scheduler 1: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler1Modificato),
               [156] = new EgId.EInfo("Push Setup 1: modificato", EventStartEnd.NonDefinito, EgId.PushSetup1Modificato),
               [157] = new EgId.EInfo("Push Scheduler 2: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler2Modificato),
               [158] = new EgId.EInfo("Push Setup 2: modificato", EventStartEnd.NonDefinito, EgId.PushSetup2Modificato),
               [159] = new EgId.EInfo("Push Scheduler 3: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler3Modificato),
               [160] = new EgId.EInfo("Push Setup 3: modificato", EventStartEnd.NonDefinito, EgId.PushSetup3Modificato),
               [161] = new EgId.EInfo("Push Scheduler 4: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler4Modificato),
               [162] = new EgId.EInfo("Push Setup 4: modificato", EventStartEnd.NonDefinito, EgId.PushSetup4Modificato),
               [163] = new EgId.EInfo("Installer/Maintainer: Utenti modificati", EventStartEnd.NonDefinito, EgId.InstallerMaintainerUtentiModificati),
               [164] = new EgId.EInfo("Installer/Maintainer: Attivazione", EventStartEnd.NonDefinito, EgId.InstallerMaintainerAttivazione),
               [165] = new EgId.EInfo("Soglie Frame Counter: Modificate", EventStartEnd.NonDefinito, EgId.SoglieFrameCounterModificate),
               [166] = new EgId.EInfo("Predisposizioni orologio: Modificate", EventStartEnd.NonDefinito, EgId.PredisposizioniOrologioModificate),
               [167] = new EgId.EInfo("Algoritmo di sincronizzazione: Modificato", EventStartEnd.NonDefinito, EgId.AlgoritmoSincronizzazioneModificato),
               [168] = new EgId.EInfo("Metering Point Identifier: Modificato", EventStartEnd.NonDefinito, EgId.MeteringPointIdentifierModificato),
               [169] = new EgId.EInfo("Temperatura Base: Aggiornata", EventStartEnd.NonDefinito, EgId.TemperaturaBaseAggiornata),
               [170] = new EgId.EInfo("Temperatura di rimpiazzo (fallback): Aggiornata", EventStartEnd.NonDefinito, EgId.TemperaturaRimpiazzoAggiornata),
               [171] = new EgId.EInfo("Connessione Remota", EventStartEnd.Inizio, EgId.ConnessioneRemota),                                                                       //GW 6.4.14.6.2
               [172] = new EgId.EInfo("Connessione Remota", EventStartEnd.Fine, EgId.ConnessioneRemota),                                                                         //GW 6.4.14.6.2
               [173] = new EgId.EInfo("Connessione Remota: timeout", EventStartEnd.Fine, EgId.TimeoutConnessioneRemota),                                                         //GW 6.4.14.6.2
               [174] = new EgId.EInfo("Finestra di manutenzione: fallimento per guasto hardware", EventStartEnd.NonDefinito, EgId.FinestraManutenzioneFallimentoGuastoHardware), //GW 6.4.14.6.2
               [175] = new EgId.EInfo("Finestra di manutenzione: fallimento per guasto software", EventStartEnd.NonDefinito, EgId.FinestraManutenzioneFallimentoGuastoSoftware), //GW 6.4.14.6.2
               [176] = new EgId.EInfo("Finestra di manutenzione", EventStartEnd.Inizio, EgId.FinestraManutenzione),                                                              //GW 6.4.14.6.2
               [177] = new EgId.EInfo("Finestra di manutenzione", EventStartEnd.Fine, EgId.FinestraManutenzione),                                                                //GW 6.4.14.6.2
               [178] = new EgId.EInfo("Attivazione manuale della connessione remota", EventStartEnd.NonDefinito, EgId.AttivazioneManualeDellaConnessioneRemota),
               [179] = new EgId.EInfo("Valvola chiusa per raggiunto massimo numero di tentativi di frode", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),        //FAQ
               [180] = new EgId.EInfo("Valvola chiusa per tempo eccessivo di sostituzione batteria", EventStartEnd.NonDefinito, EgId.ValveChiusaTimeoutCambioBatteria),          //FAQ
               [181] = new EgId.EInfo("Associazione Installer/Maintaner disabilitata", EventStartEnd.NonDefinito, EgId.AssociazioneInstallerMaintaner),                          //FAQ
               //Eventi custom Fiorentini e Digicom
               [193] = new EgId.EInfo("Firmware Upgrade log LR pieno", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
               [194] = new EgId.EInfo("Parameter monitor log LR pieno", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),

               [200] = new EgId.EInfo("Apertura valvola", EventStartEnd.NonDefinito, EgId.ValveApertura),
               [201] = new EgId.EInfo("Chiusura valvola da scheduler", EventStartEnd.NonDefinito, EgId.ValveChiusaScheduler),
               [202] = new EgId.EInfo("Chiusura valvola per tamper", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),
               [203] = new EgId.EInfo("Chiusura valvola da comando", EventStartEnd.NonDefinito, EgId.ValveChiusaComando),
               [204] = new EgId.EInfo("Chiusura valvola timeout cambio batteria", EventStartEnd.NonDefinito, EgId.ValveChiusaBatteria),
               [205] = new EgId.EInfo("Apertura finestra cambio batteria(GSM)", EventStartEnd.Inizio, EgId.CambioBatteria),
               [206] = new EgId.EInfo("Apertura finestra cambio batteria(GSM)", EventStartEnd.Fine, EgId.CambioBatteria),
               [207] = new EgId.EInfo("Apertura finestra GSM", EventStartEnd.Inizio, EgId.AperturaFinestraGSM),
               [208] = new EgId.EInfo("Apertura finestra GSM", EventStartEnd.Fine, EgId.AperturaFinestraGSM),
               [210] = new EgId.EInfo("Apertura finestra I/M", EventStartEnd.Inizio, EgId.AperturaFinestraIM),                                                      //Custom NB-IoT
               [211] = new EgId.EInfo("Apertura finestra I/M", EventStartEnd.Fine, EgId.AperturaFinestraIM),                                                        //Custom NB-IoT

               [220] = new EgId.EInfo("Reset per watchdog", EventStartEnd.NonDefinito, EgId.ResetApparato),
               [221] = new EgId.EInfo("Reset per errore Software", EventStartEnd.NonDefinito, EgId.ResetApparato),
               [222] = new EgId.EInfo("Reset per causa sconosciuta", EventStartEnd.NonDefinito, EgId.ResetApparato),
               [223] = new EgId.EInfo("Rilevato terremoto", EventStartEnd.NonDefinito, EgId.RilevamentoTerremoto),
               [224] = new EgId.EInfo("Chiusura valvola per allarme", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),
               [225] = new EgId.EInfo("Allarme presenza di aria nel tubo", EventStartEnd.Inizio, EgId.RilevamentoAria),
               [226] = new EgId.EInfo("Allarme presenza di aria nel tubo", EventStartEnd.Fine, EgId.RilevamentoAria),
               [228] = new EgId.EInfo("Guasto I2C per rilevazione terremoto", EventStartEnd.NonDefinito, EgId.ErroreSensore),
               [230] = new EgId.EInfo("Salvataggio dati in flash fallita", EventStartEnd.NonDefinito, EgId.ErroreGenerico)
           });

        /// <summary>
        /// FIORENTINI_RSE_169  VF >= 9.2
        /// FIORENTINI_SSM_169 ????  VF >= 9.2  Non sembrerebbe
        /// FIORENTINI_RSE_GSM, TEXNOPARK_GPRS ???,  FIORENTINI_HME_GPRS???  VF >= 8.2  siamo sicuri che hanno tutti la stessa numerazione?
        /// FIORENTINI_RSE_NBOT, FIORENTINI_SSM_ICON_NBIOT VF >= 10.4
        /// FIORENTINI_RSV_NBIOT, FIORENTINI_SSM_NTC_NBIOT
        /// Manca il FIORENTINI_HM_ICON_NBIOT?? Non dovrebbe esserci anche lui qui??
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> EventDescription_12 = new ReadOnlyDictionary<int, EgId.EInfoBase>(
            new Dictionary<int, EgId.EInfoBase>()
            {
                [1] = new EgId.EInfo("Reset apparato", EventStartEnd.NonDefinito, EgId.ResetApparato),
                [2] = new EgId.EInfo("Reset registro eventi metrologici", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici),
                [3] = new EgId.EInfo("Reset registro eventi non metrologici", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiNonMetrologici),
                [4] = new EgId.EInfo("Input ausiliario #N attivo", EventStartEnd.Inizio, EgId.InputAusiliarioNAttivo),                                                                 //Inserito 8/1/2015
                [5] = new EgId.EInfo("Input ausiliario #N attivo", EventStartEnd.Fine, EgId.InputAusiliarioNAttivo),                                                                   //Inserito 8/1/2015
                [6] = new EgId.EInfo("Input ausiliario rilevazione continuità cavi #N ON", EventStartEnd.Inizio, EgId.InputAusiliarioRilevazioneContinuitàCaviON),                                                 //Inserito 8/1/2015
                [7] = new EgId.EInfo("Input ausiliario rilevazione continuità cavi #N ON", EventStartEnd.Fine, EgId.InputAusiliarioRilevazioneContinuitàCaviON),                                                   //Inserito 8/1/2015
                [8] = new EgId.EInfo("Attivazione nuovo piano tariffario", EventStartEnd.NonDefinito, EgId.AttivazPianoTariffario),
                [9] = new EgId.EInfo("Programmazione nuovo piano tariffario", EventStartEnd.NonDefinito, EgId.ProgPianoTariffario),
                [10] = new EgId.EInfo("Sincronizzazione orologio fallita", EventStartEnd.NonDefinito, EgId.SincroClockFallita),
                [11] = new EgId.EInfo("Sincronizzazione orologio non metrologica", EventStartEnd.NonDefinito, EgId.SincroClockNonMetrologica),
                [12] = new EgId.EInfo("Sincronizzazione orologio", EventStartEnd.NonDefinito, EgId.SincroClockOK),
                [13] = new EgId.EInfo("Sessione comunicazione locale", EventStartEnd.Inizio, EgId.ConnessioneLocale),
                [14] = new EgId.EInfo("Sessione comunicazione locale", EventStartEnd.Fine, EgId.ConnessioneLocale),
                [15] = new EgId.EInfo("Configurazione parametro metrologico", EventStartEnd.NonDefinito, EgId.ConfigurazioneParametroMetrologico),
                [16] = new EgId.EInfo("Configurazione parametro non metrologico", EventStartEnd.NonDefinito, EgId.ConfigurazioneParametroMetrologico),
                [17] = new EgId.EInfo("Configurazione: inizio sessione programmazione", EventStartEnd.NonDefinito, EgId.ConfigurazioneIiniziSessioneProgrammazione),                                            //Inserito 8/1/2015
                [18] = new EgId.EInfo("Configurazione: chiusura sessione programmazione con successo", EventStartEnd.NonDefinito, EgId.ConfigurazioneChiusuraSessioneProgrammazioneConSuccesso),                             //Inserito 8/1/2015
                [19] = new EgId.EInfo("Configurazione: chiusura sessione programmazione fallita", EventStartEnd.NonDefinito, EgId.ConfigurazioneChiusuraSessioneProgrammazioneFallita),                                  //Inserito 8/1/2015
                [20] = new EgId.EInfo("Algoritmo di misura in errore", EventStartEnd.Inizio, EgId.AlgoritmoMisurainErrore),
                [21] = new EgId.EInfo("Algoritmo di misura in errore", EventStartEnd.Fine, EgId.AlgoritmoMisurainErrore),
                [22] = new EgId.EInfo("Errore generico apparato", EventStartEnd.Inizio, EgId.ErroreGenerico),
                [23] = new EgId.EInfo("Errore generico apparato", EventStartEnd.Fine, EgId.ErroreGenerico),
                [24] = new EgId.EInfo("Nessun valore usabile per pressione differenziale", EventStartEnd.Inizio, EgId.NessunValoreUsabilePressionDifferenziale),
                [25] = new EgId.EInfo("Nessun valore usabile per pressione differenziale", EventStartEnd.Fine, EgId.NessunValoreUsabilePressionDifferenziale),                                                //Inserito 8/1/2015
                [26] = new EgId.EInfo("Registro eventi metrologici completo", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
                [27] = new EgId.EInfo("Registro eventi metrologici = 90%", EventStartEnd.NonDefinito, EgId.RegistroEventi90),
                [28] = new EgId.EInfo("Errore unità di misura e conversione esterna", EventStartEnd.Inizio, EgId.ErroreUnitàMisuraeConversioneEsterna),                                                   //Inserito 8/1/2015
                [29] = new EgId.EInfo("Errore unità di misura e conversione esterna", EventStartEnd.Fine, EgId.ErroreUnitàMisuraeConversioneEsterna),
                //UNITS12
                [30] = new EgId.EInfo("Valvola chiusa per comando remoto/locale", EventStartEnd.NonDefinito, EgId.ValveChiusaComando),
                [31] = new EgId.EInfo("Valvola portata allo stato aperto", EventStartEnd.NonDefinito, EgId.ValveApertura),
                //Di nuovo Standard Units
                [32] = new EgId.EInfo("Fattore di conversione del gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.FattoreConversioneGasSopraValoreSogliaMaxProgrammata),                      //Inserito 8/1/2015
                [33] = new EgId.EInfo("Fattore di conversione del gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.FattoreConversioneGasSopraValoreSogliaMaxProgrammata),                        //Inserito 8/1/2015
                [34] = new EgId.EInfo("Fattore di conversione del gas sotto il valore soglia minima programmata", EventStartEnd.Inizio, EgId.FattoreConversioneGasSottoValoreSogliaMinimaProgrammata),                       //Inserito 8/1/2015
                [35] = new EgId.EInfo("Fattore di conversione del gas sotto il valore soglia minima programmata", EventStartEnd.Fine, EgId.FattoreConversioneGasSottoValoreSogliaMinimaProgrammata),
                [36] = new EgId.EInfo("Portata del gas sotto il valore di soglia minima programmata (cut-off)", EventStartEnd.Inizio, EgId.PortataGasSottoValoreSogliaMinimaProgrammataCutOff),                         //Inserito 8/1/2015
                [37] = new EgId.EInfo("Portata del gas sotto il valore di soglia minima programmata (cut-off)", EventStartEnd.Fine, EgId.PortataGasSottoValoreSogliaMinimaProgrammataCutOff),                           //Inserito 8/1/2015
                [38] = new EgId.EInfo("Portata del gas sopra il valore soglia massima programmata (Qmax)", EventStartEnd.Inizio, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),                              //Inserito 8/1/2015
                [39] = new EgId.EInfo("Portata del gas sopra il valore soglia massima programmata (Qmax)", EventStartEnd.Fine, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),                                //Inserito 8/1/2015
                [40] = new EgId.EInfo("Portata superiore valore massimo consentito (fuori intervallo di lavoro)", EventStartEnd.Inizio, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
                [41] = new EgId.EInfo("Portata superiore valore massimo consentito (fuori intervallo di lavoro)", EventStartEnd.Fine, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
                [42] = new EgId.EInfo("Flusso inverso gas", EventStartEnd.Inizio, EgId.FlussoInversoGas),
                [43] = new EgId.EInfo("Flusso inverso gas", EventStartEnd.Fine, EgId.FlussoInversoGas),
                [44] = new EgId.EInfo("Limite di applicazione di pressione gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteAlta),             //Inserito 8/1/2015
                [45] = new EgId.EInfo("Limite di applicazione di pressione gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteAlta),               //Inserito 8/1/2015
                [46] = new EgId.EInfo("Limite di applicazione di pressione gas sotto il valore di soglia minima programmata", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteBassa),           //Inserito 8/1/2015
                [47] = new EgId.EInfo("Limite di applicazione di pressione gas sotto il valore di soglia minima programmata", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteBassa),             //Inserito 8/1/2015
                [48] = new EgId.EInfo("Pressione del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.PressioneGasSopraValoreMassimoFisicoFuoriCampoLavoro),     //Inserito 8/1/2015
                [49] = new EgId.EInfo("Pressione del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.PressioneGasSopraValoreMassimoFisicoFuoriCampoLavoro),       //Inserito 8/1/2015
                [50] = new EgId.EInfo("Pressione del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.PressioneGasSottoValoreMinimofisicoafuoricampolavoro),   //Inserito 8/1/2015
                [51] = new EgId.EInfo("Pressione del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.PressioneGasSottoValoreMinimofisicoafuoricampolavoro),     //Inserito 8/1/2015
                [52] = new EgId.EInfo("Pressione guasta", EventStartEnd.Inizio, EgId.GuastoSensorePressione),                                                                               //Inserito 8/1/2015
                [53] = new EgId.EInfo("Pressione guasta", EventStartEnd.Fine, EgId.GuastoSensorePressione),                                                                                 //Inserito 8/1/2015
                [54] = new EgId.EInfo("Limite di applicazione di temperatura gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.LimitetemperaturaGassopraSogliaMassimaProgrammata),           //Inserito 8/1/2015
                [55] = new EgId.EInfo("Limite di applicazione di temperatura gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.LimitetemperaturaGassopraSogliaMassimaProgrammata),             //Inserito 8/1/2015
                [56] = new EgId.EInfo("Limite di applicazione di temperatura gas sotto il valore di soglia minima programmata", EventStartEnd.Inizio, EgId.LimiteTemperaturaGasSottoSogliaMinimaProgrammata),         //Inserito 8/1/2015
                [57] = new EgId.EInfo("Limite di applicazione di temperatura gas sotto il valore di soglia minima programmata", EventStartEnd.Fine, EgId.LimiteTemperaturaGasSottoSogliaMinimaProgrammata),           //Inserito 8/1/2015
                [58] = new EgId.EInfo("Temperatura del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.TemperaturaGasSopraValoreMassimo),   //Inserito 8/1/2015
                [59] = new EgId.EInfo("Temperatura del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.TemperaturaGasSopraValoreMassimo),     //Inserito 8/1/2015
                [60] = new EgId.EInfo("Temperatura del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.TemperaturaGasSottoValoreMinimo), //Inserito 8/1/2015
                [61] = new EgId.EInfo("Temperatura del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.TemperaturaGasSottoValoreMinimo),   //Inserito 8/1/2015
                [62] = new EgId.EInfo("Temperatura guasta", EventStartEnd.Inizio, EgId.TemperaturaGuasta),                                                                             //Inserito 8/1/2015
                [63] = new EgId.EInfo("Temperatura guasta", EventStartEnd.Fine, EgId.TemperaturaGuasta),                                                                               //Inserito 8/1/2015
                [64] = new EgId.EInfo("Guasto Gascromatografo", EventStartEnd.Inizio, EgId.GuastoGascromatografo),                                                                         //Inserito 8/1/2015
                [65] = new EgId.EInfo("Guasto Gascromatografo", EventStartEnd.Fine, EgId.GuastoGascromatografo),                                                                           //Inserito 8/1/2015
                [66] = new EgId.EInfo("Errore memoria", EventStartEnd.NonDefinito, EgId.ErroreMemoria),
                [67] = new EgId.EInfo("Modificato UNI/TS Device Status", EventStartEnd.NonDefinito, EgId.StatoUNITSModificato),
                [68] = new EgId.EInfo("Password modificata", EventStartEnd.NonDefinito, EgId.PasswordModificata),                                                                       //Inserito 8/1/2015
                [69] = new EgId.EInfo("Password di default ripristinata", EventStartEnd.NonDefinito, EgId.PasswordDefaultRipristinata),                                                          //Inserito 8/1/2015
                [70] = new EgId.EInfo("Alimentazione – Mancanza critica", EventStartEnd.Inizio, EgId.MancanzaAlimentazioneCritica),                                                               //Inserito 8/1/2015
                [71] = new EgId.EInfo("Alimentazione – Mancanza critica", EventStartEnd.Fine, EgId.MancanzaAlimentazioneCritica),                                                                 //Inserito 8/1/2015
                [72] = new EgId.EInfo("Alimentazione – Mancanza alimentazione primaria", EventStartEnd.Inizio, EgId.MancanzaAlimentazionePrimaria),                                                //Inserito 8/1/2015
                [73] = new EgId.EInfo("Alimentazione - Mancanza alimentazione primaria", EventStartEnd.Fine, EgId.MancanzaAlimentazionePrimaria),                                                  //Inserito 8/1/2015 Modificato 7/6/2017
                [74] = new EgId.EInfo("Alimentazione – Livello batteria inferiore al 10%", EventStartEnd.Inizio, EgId.AlimentazioneLivelloBatteriaInferioreA10),
                [75] = new EgId.EInfo("Alimentazione – Livello Batteria inferiore al 10%", EventStartEnd.Fine, EgId.AlimentazioneLivelloBatteriaInferioreA10),                                                //Inserito 8/1/2015 Modificato 7/6/2017
                [76] = new EgId.EInfo("Alimentazione – Mancanza rete CA (fuori limiti) per più di 30 min", EventStartEnd.Inizio, EgId.AlimentazioneMancanzaRete),                              //Inserito 8/1/2015
                [77] = new EgId.EInfo("Alimentazione – Mancanza rete CA (fuori limiti) per più di 30 min", EventStartEnd.Fine, EgId.AlimentazioneMancanzaRete),                                //Inserito 8/1/2015
                [78] = new EgId.EInfo("Guasto dispositivo misuratore primario", EventStartEnd.Inizio, EgId.GuastoDispositivoMisuratorePrimario),                                                         //Inserito 8/1/2015
                [79] = new EgId.EInfo("Guasto dispositivo misuratore primario", EventStartEnd.Fine, EgId.GuastoDispositivoMisuratorePrimario),                                                           //Inserito 8/1/2015
                [80] = new EgId.EInfo("Rilevata manomissione (tamper)", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
                [81] = new EgId.EInfo("Rilevata manomissione (tamper)", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),
                [82] = new EgId.EInfo("Errore stampa", EventStartEnd.Inizio, EgId.ErroreStampa),                                                                                  //Inserito 8/1/2015
                [83] = new EgId.EInfo("Errore stampa", EventStartEnd.Fine, EgId.ErroreStampa),                                                                                    //Inserito 8/1/2015
                [84] = new EgId.EInfo("Errore modulo comunicazione remota", EventStartEnd.NonDefinito, EgId.ErroreModuloComunicazioneRemota),
                [85] = new EgId.EInfo("Grave errore software", EventStartEnd.NonDefinito, EgId.GraveErroreSoftware),
                [86] = new EgId.EInfo("DST (ora legale)", EventStartEnd.Inizio, EgId.DSTOraLegale),
                [87] = new EgId.EInfo("DST (ora legale)", EventStartEnd.Fine, EgId.DSTOraLegale),
                [88] = new EgId.EInfo("Errore generale (operazione push)", EventStartEnd.Inizio, EgId.ErroreGeneralePush),                                                              //Inserito 8/1/2015
                [89] = new EgId.EInfo("Errore generale (operazione push)", EventStartEnd.Fine, EgId.ErroreGeneralePush),                                                                //Inserito 8/1/2015
                [90] = new EgId.EInfo("Chiusura periodo di fatturazione - periodico", EventStartEnd.NonDefinito, EgId.ChiusuraPeriodoFatturazione),                                              //Inserito 8/1/2015
                [91] = new EgId.EInfo("Chiusura periodo di fatturazione – modifica piano tariffario", EventStartEnd.NonDefinito, EgId.ChiusuraPeriodoFatturazioneModificaPianoTariffario),                              //Inserito 8/1/2015
                [92] = new EgId.EInfo("Fine periodo fatturazione – Richiesta locale asincrona", EventStartEnd.NonDefinito, EgId.FinePeriodoFatturazioneRichiestaLocaleAsincrona),
                [93] = new EgId.EInfo("Fine periodo fatturazione – Richiesta remota asincrona", EventStartEnd.NonDefinito, EgId.FinePeriodoFatturazioneRichiestaRemotaAsincrona),
                [94] = new EgId.EInfo("Batteria sotto il livello critico", EventStartEnd.Fine, EgId.BatteriaSottoLivelloCritico),
                [95] = new EgId.EInfo("Batteria sotto il livello critico", EventStartEnd.Inizio, EgId.BatteriaSottoLivelloCritico),
                [96] = new EgId.EInfo("Aggiornamento nuovo firmware iniziato", EventStartEnd.NonDefinito, EgId.FirmwareInizioAggiornamento),
                [97] = new EgId.EInfo("Programmata data attivazione nuovo firmware", EventStartEnd.NonDefinito, EgId.FirmwareDataProg),
                [98] = new EgId.EInfo("Verifica nuovo firmware corretta", EventStartEnd.NonDefinito, EgId.FirmwareVerificaOK),
                [99] = new EgId.EInfo("Verifica nuovo firmware fallita", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
                [100] = new EgId.EInfo("Aggiornamento Firmware: attivazione con successo", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
                [101] = new EgId.EInfo("Aggiornamento Firmware: attivazione fallita", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneFallita),
                [102] = new EgId.EInfo("Valvola chiusa a causa di perdite", EventStartEnd.NonDefinito, EgId.ValveChiusaPerdite),
                [103] = new EgId.EInfo("Valvola chiusa in seguito a rimozione della batteria", EventStartEnd.NonDefinito, EgId.ValveChiusaBatteria),
                [104] = new EgId.EInfo("Valvola chiusa per valore sotto-soglia", EventStartEnd.NonDefinito, EgId.ValveChiusaSottoSoglia),
                [105] = new EgId.EInfo("Valvola chiusa per errore di misura", EventStartEnd.NonDefinito, EgId.ValveChiusaSottoSoglia),
                [106] = new EgId.EInfo("Password valvola non valida", EventStartEnd.NonDefinito, EgId.ValvePWDNonValida),
                [107] = new EgId.EInfo("Valvola chiusa perché impossibile instaurare una comunicazione con l'apparato per un tempo configurabile", EventStartEnd.NonDefinito, EgId.ValveProbComunicazione),
                [108] = new EgId.EInfo("Programmata nuova password per valvola", EventStartEnd.NonDefinito, EgId.ValvePWDNuova),
                [109] = new EgId.EInfo("Valvola nello stato “Ready To Connect” in seguito a password valida", EventStartEnd.NonDefinito, EgId.ValveReadyPWD),
                [110] = new EgId.EInfo("Valvola nello stato “Ready To Connect” in seguito a comunicazione corretta", EventStartEnd.NonDefinito, EgId.ValveReadyComunicazione),
                [111] = new EgId.EInfo("Valvola: finestra di riconnessione", EventStartEnd.Inizio, EgId.ValveFinestra),
                [112] = new EgId.EInfo("Valvola: finestra di riconnessione", EventStartEnd.Fine, EgId.ValveFinestra),
                [113] = new EgId.EInfo("Valvola chiusa ma perdite presenti", EventStartEnd.NonDefinito, EgId.ValveChiusaMaPerditePresenti),
                [114] = new EgId.EInfo("La valvola non puo essere aperta o chiusa", EventStartEnd.NonDefinito, EgId.ValveBloccata),
                [115] = new EgId.EInfo("Disconnessione di uno o più moduli fisici", EventStartEnd.NonDefinito, EgId.DisconnessioneDiUnoOPiùModuliFisici),
                [116] = new EgId.EInfo("Rilevata interferenza campi esterni", EventStartEnd.Inizio, EgId.RilevataInterferenzaCampiEsterni),
                [117] = new EgId.EInfo("Rilevata interferenza campi esterni", EventStartEnd.Fine, EgId.RilevataInterferenzaCampiEsterni),
                [118] = new EgId.EInfo("Accesso a parte elettronica", EventStartEnd.NonDefinito, EgId.AccessoParteElettronica),                                                              //Inserito 8/1/2015
                [119] = new EgId.EInfo("Decrittazione: errore", EventStartEnd.NonDefinito, EgId.DecrittazioneErrore),                                                                    //Inserito 8/1/2015
                [120] = new EgId.EInfo("Autenticazione: errore", EventStartEnd.NonDefinito, EgId.AutenticazioneErrore),                                                                   //Inserito 8/1/2015
                [121] = new EgId.EInfo("Accesso non autorizzato", EventStartEnd.NonDefinito, EgId.AccessoNonAutorizzato),                                                                  //Inserito 8/1/2015
                [122] = new EgId.EInfo("Programmazione chiavi crittografiche", EventStartEnd.NonDefinito, EgId.ProgrammazioneChiaviCrittografiche),                                                     //Inserito 8/1/2015
                [123] = new EgId.EInfo("Attivazione chiavi crittografiche", EventStartEnd.NonDefinito, EgId.AttivazioneChiaviCrittografiche),                                                        //Inserito 8/1/2015
                [124] = new EgId.EInfo("Rimozione non autorizzata della batteria", EventStartEnd.NonDefinito, EgId.RimozioneNonAutorizzataBatteria),                                                 //Inserito 8/1/2015
                [125] = new EgId.EInfo("Database Reset", EventStartEnd.NonDefinito, EgId.DBReset),
                [126] = new EgId.EInfo("Database Reset dopo Firmware Update", EventStartEnd.NonDefinito, EgId.DBResetAggFirmware),
                [127] = new EgId.EInfo("Database Corrotto", EventStartEnd.NonDefinito, EgId.DBCorrotto),
                [128] = new EgId.EInfo("Modificata Master Key", EventStartEnd.NonDefinito, EgId.ModificataMasterKey),
                [129] = new EgId.EInfo("Modificata Management Client Key (KEY_MANAGEMENT)", EventStartEnd.NonDefinito, EgId.ModificataManagementClientKey),
                [130] = new EgId.EInfo("Modificata Installer/Maintenance Client Key (KEY_INSTALLER)", EventStartEnd.NonDefinito, EgId.ModificataInstallerMaintenanceClientKey),
                [131] = new EgId.EInfo("Modificata Guarantor Authority Client Key (KEY_GARANTE)", EventStartEnd.NonDefinito, EgId.ModificataGuarantorAuthorityClientKey),
                [132] = new EgId.EInfo("Modificata Gateway Client Key (KEY_NETWORK)", EventStartEnd.NonDefinito, EgId.ModificataGatewayClientKey),
                [133] = new EgId.EInfo("Modificata Broadcasting Client Key (KEY_BROADCAST)", EventStartEnd.NonDefinito, EgId.ModificataBroadcastingClientKey),
                [134] = new EgId.EInfo("PM1 Power Level: Incrementato", EventStartEnd.NonDefinito, EgId.PM1PowerLevelIncrementato),
                [135] = new EgId.EInfo("PM1 Power Level: Diminuito", EventStartEnd.NonDefinito, EgId.PM1PowerLevelDiminuito),
                [136] = new EgId.EInfo("PM1 Power Level: Raggiunto il massimo", EventStartEnd.NonDefinito, EgId.PM1PowerLevelRaggiuntoMassimo),
                [137] = new EgId.EInfo("PM1 Power Level: Raggiunto il minimo", EventStartEnd.NonDefinito, EgId.PM1PowerLevelRaggiuntoMinimo),
                [138] = new EgId.EInfo("PM1 Channel: Modificato", EventStartEnd.NonDefinito, EgId.PM1ChannelModificato),
                [139] = new EgId.EInfo("PM1 Active mode", EventStartEnd.Inizio, EgId.PM1ActiveMode),
                [140] = new EgId.EInfo("PM1 Active mode", EventStartEnd.Fine, EgId.PM1ActiveMode),
                [141] = new EgId.EInfo("PM1 Orphaned mode", EventStartEnd.Inizio, EgId.PM1Orphanedmode),
                [142] = new EgId.EInfo("PM1 Orphaned modE", EventStartEnd.Fine, EgId.PM1Orphanedmode),
                [144] = new EgId.EInfo("PM1: PIB Aggiornato", EventStartEnd.NonDefinito, EgId.PM1PIBAggiornato),
                [145] = new EgId.EInfo("PM1: MIB Aggiornato", EventStartEnd.NonDefinito, EgId.PM1MIBAggiornato),
                [146] = new EgId.EInfo("PM1: Accesso sincrono modificato", EventStartEnd.NonDefinito, EgId.PM1AccessosincronoModificato),
                [147] = new EgId.EInfo("PM1: Periodo sincrono modificato", EventStartEnd.NonDefinito, EgId.PM1PeriodosincronoModificato),
                [148] = new EgId.EInfo("PM1: Maintenance Window modificata", EventStartEnd.NonDefinito, EgId.PM1MaintenanceWindowModificata),
                [149] = new EgId.EInfo("PM1: Orphaned mode: soglia modificata", EventStartEnd.NonDefinito, EgId.PM1OrphanedmodeSogliamodificata),
                [150] = new EgId.EInfo("PM1: parametri di affiliazione modificati", EventStartEnd.NonDefinito, EgId.PM1parametriAffiliazioneModificati),
                [151] = new EgId.EInfo("RF module Secondary Address: Modificato", EventStartEnd.NonDefinito, EgId.RFModuleSecondaryAddressModificato),
                [152] = new EgId.EInfo("Valvola: Configurazione PGV modificata", EventStartEnd.NonDefinito, EgId.ValveConfigModificata),
                [153] = new EgId.EInfo("Ora convenzionale fine giorno gas modificata", EventStartEnd.NonDefinito, EgId.OFGModificata),
                [154] = new EgId.EInfo("periodo di fatturazione aggiornato", EventStartEnd.NonDefinito, EgId.PeriodoFatturazioneAggiornato),
                [155] = new EgId.EInfo("Push Scheduler 1: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler1Modificato),
                [156] = new EgId.EInfo("Push Setup 1: modificato", EventStartEnd.NonDefinito, EgId.PushSetup1Modificato),
                [157] = new EgId.EInfo("Push Scheduler 2: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler2Modificato),
                [158] = new EgId.EInfo("Push Setup 2: modificato", EventStartEnd.NonDefinito, EgId.PushSetup2Modificato),
                [159] = new EgId.EInfo("Push Scheduler 3: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler3Modificato),
                [160] = new EgId.EInfo("Push Setup 3: modificato", EventStartEnd.NonDefinito, EgId.PushSetup3Modificato),
                [161] = new EgId.EInfo("Push Scheduler 4: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler4Modificato),
                [162] = new EgId.EInfo("Push Setup 4: modificato", EventStartEnd.NonDefinito, EgId.PushSetup4Modificato),
                [163] = new EgId.EInfo("Installer/Maintainer: Utenti modificati", EventStartEnd.NonDefinito, EgId.InstallerMaintainerUtentiModificati),
                [164] = new EgId.EInfo("Installer/Maintainer: Attivazione", EventStartEnd.NonDefinito, EgId.InstallerMaintainerAttivazione),
                [165] = new EgId.EInfo("Soglie Frame Counter: Modificate", EventStartEnd.NonDefinito, EgId.SoglieFrameCounterModificate),
                [166] = new EgId.EInfo("Predisposizioni orologio: Modificate", EventStartEnd.NonDefinito, EgId.PredisposizioniOrologioModificate),
                [167] = new EgId.EInfo("Algoritmo di sincronizzazione: Modificato", EventStartEnd.NonDefinito, EgId.AlgoritmoSincronizzazioneModificato),
                [168] = new EgId.EInfo("Metering Point Identifier: Modificato", EventStartEnd.NonDefinito, EgId.MeteringPointIdentifierModificato),
                [169] = new EgId.EInfo("Temperatura Base: Aggiornata", EventStartEnd.NonDefinito, EgId.TemperaturaBaseAggiornata),
                [170] = new EgId.EInfo("Temperatura di rimpiazzo (fallback): Aggiornata", EventStartEnd.NonDefinito, EgId.TemperaturaRimpiazzoAggiornata),
                [171] = new EgId.EInfo("Connessione Remota", EventStartEnd.Inizio, EgId.ConnessioneRemota),                                                                       //GW 6.4.14.6.2
                [172] = new EgId.EInfo("Connessione Remota", EventStartEnd.Fine, EgId.ConnessioneRemota),                                                                         //GW 6.4.14.6.2
                [173] = new EgId.EInfo("Connessione Remota: timeout", EventStartEnd.Fine, EgId.TimeoutConnessioneRemota),                                                         //GW 6.4.14.6.2
                [174] = new EgId.EInfo("Finestra di manutenzione: fallimento per guasto hardware", EventStartEnd.NonDefinito, EgId.FinestraManutenzioneFallimentoGuastoHardware), //GW 6.4.14.6.2
                [175] = new EgId.EInfo("Finestra di manutenzione: fallimento per guasto software", EventStartEnd.NonDefinito, EgId.FinestraManutenzioneFallimentoGuastoSoftware), //GW 6.4.14.6.2
                [176] = new EgId.EInfo("Finestra di manutenzione", EventStartEnd.Inizio, EgId.FinestraManutenzione),                                                              //GW 6.4.14.6.2
                [177] = new EgId.EInfo("Finestra di manutenzione", EventStartEnd.Fine, EgId.FinestraManutenzione),                                                                //GW 6.4.14.6.2
                [178] = new EgId.EInfo("Attivazione manuale della connessione remota", EventStartEnd.NonDefinito, EgId.AttivazioneManualeDellaConnessioneRemota),
                [179] = new EgId.EInfo("Valvola chiusa per raggiunto massimo numero di tentativi di frode", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),        //FAQ
                [180] = new EgId.EInfo("Valvola chiusa per tempo eccessivo di sostituzione batteria", EventStartEnd.NonDefinito, EgId.ValveChiusaTimeoutCambioBatteria),          //FAQ
                [181] = new EgId.EInfo("Associazione Installer/Maintaner disabilitata", EventStartEnd.NonDefinito, EgId.AssociazioneInstallerMaintaner),                          //FAQ
                //Custom Fiorentini e Custon Digicom
                [193] = new EgId.EInfo("Firmware Upgrade log LR pieno", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
                [194] = new EgId.EInfo("Parameter monitor log LR pieno", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
                [200] = new EgId.EInfo("Apertura valvola", EventStartEnd.NonDefinito, EgId.ValveApertura),
                [201] = new EgId.EInfo("Chiusura valvola da scheduler", EventStartEnd.NonDefinito, EgId.ValveChiusaScheduler),
                [202] = new EgId.EInfo("Chiusura valvola per tamper", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),
                [203] = new EgId.EInfo("Chiusura valvola da comando", EventStartEnd.NonDefinito, EgId.ValveChiusaComando),
                [204] = new EgId.EInfo("Chiusura valvola timeout cambio batteria", EventStartEnd.NonDefinito, EgId.ValveChiusaBatteria),
                [205] = new EgId.EInfo("Apertura finestra cambio batteria(GSM)", EventStartEnd.Inizio, EgId.CambioBatteria),
                [206] = new EgId.EInfo("Apertura finestra cambio batteria(GSM)", EventStartEnd.Fine, EgId.CambioBatteria),
                [207] = new EgId.EInfo("Apertura finestra GSM", EventStartEnd.Inizio, EgId.AperturaFinestraGSM),
                [208] = new EgId.EInfo("Apertura finestra GSM", EventStartEnd.Fine, EgId.AperturaFinestraGSM),
                [210] = new EgId.EInfo("Apertura finestra I/M", EventStartEnd.Inizio, EgId.AperturaFinestraIM),                                                      //Custom NB-IoT
                [211] = new EgId.EInfo("Apertura finestra I/M", EventStartEnd.Fine, EgId.AperturaFinestraIM),                                                        //Custom NB-IoT
                [220] = new EgId.EInfo("Reset per watchdog", EventStartEnd.NonDefinito, EgId.ResetApparato),
                [221] = new EgId.EInfo("Reset per errore Software", EventStartEnd.NonDefinito, EgId.ResetApparato),
                [222] = new EgId.EInfo("Reset per causa sconosciuta", EventStartEnd.NonDefinito, EgId.ResetApparato),
                [223] = new EgId.EInfo("Rilevato terremoto", EventStartEnd.NonDefinito, EgId.RilevamentoTerremoto),
                [224] = new EgId.EInfo("Chiusura valvola per allarme", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),
                [225] = new EgId.EInfo("Allarme presenza di aria nel tubo", EventStartEnd.Inizio, EgId.RilevamentoAria),
                [226] = new EgId.EInfo("Allarme presenza di aria nel tubo", EventStartEnd.Fine, EgId.RilevamentoAria),
                [228] = new EgId.EInfo("Guasto I2C per rilevazione terremoto", EventStartEnd.NonDefinito, EgId.ErroreSensore),
                [230] = new EgId.EInfo("Salvataggio dati in flash fallita", EventStartEnd.NonDefinito, EgId.ErroreGenerico)

            });

        /// <summary>
        /// DRESSER_GSM_UNITS
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> Dresser_EventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
         new Dictionary<int, EgId.EInfoBase>()
         {
             [1] = new EgId.EInfo("Reset apparato", EventStartEnd.NonDefinito, EgId.ResetApparato),
             [2] = new EgId.EInfo("Reset registro eventi metrologici", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici),
             [3] = new EgId.EInfo("Reset registro eventi non metrologici", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiNonMetrologici),
             [4] = new EgId.EInfo("Input ausiliario #N attivo", EventStartEnd.Inizio, EgId.InputAusiliarioNAttivo),                                                                 //Inserito 8/1/2015
             [5] = new EgId.EInfo("Input ausiliario #N attivo", EventStartEnd.Fine, EgId.InputAusiliarioNAttivo),                                                                   //Inserito 8/1/2015
             [6] = new EgId.EInfo("Input ausiliario rilevazione continuità cavi #N ON", EventStartEnd.Inizio, EgId.InputAusiliarioRilevazioneContinuitàCaviON),                                                 //Inserito 8/1/2015
             [7] = new EgId.EInfo("Input ausiliario rilevazione continuità cavi #N ON", EventStartEnd.Fine, EgId.InputAusiliarioRilevazioneContinuitàCaviON),                                                   //Inserito 8/1/2015
             [8] = new EgId.EInfo("Attivazione nuovo piano tariffario", EventStartEnd.NonDefinito, EgId.AttivazPianoTariffario),
             [9] = new EgId.EInfo("Programmazione nuovo piano tariffario", EventStartEnd.NonDefinito, EgId.ProgPianoTariffario),
             [10] = new EgId.EInfo("Sincronizzazione orologio fallita", EventStartEnd.NonDefinito, EgId.SincroClockFallita),
             [11] = new EgId.EInfo("Sincronizzazione orologio non metrologica", EventStartEnd.NonDefinito, EgId.SincroClockNonMetrologica),
             [12] = new EgId.EInfo("Sincronizzazione orologio", EventStartEnd.NonDefinito, EgId.SincroClockOK),
             [13] = new EgId.EInfo("Sessione comunicazione locale", EventStartEnd.Inizio, EgId.ConnessioneLocale),
             [14] = new EgId.EInfo("Sessione comunicazione locale", EventStartEnd.Fine, EgId.ConnessioneLocale),
             [15] = new EgId.EInfo("Configurazione parametro metrologico", EventStartEnd.NonDefinito, EgId.ConfigurazioneParametroMetrologico),
             [16] = new EgId.EInfo("Configurazione parametro non metrologico", EventStartEnd.NonDefinito, EgId.ConfigurazioneParametroMetrologico),
             [17] = new EgId.EInfo("Configurazione: inizio sessione programmazione", EventStartEnd.NonDefinito, EgId.ConfigurazioneIiniziSessioneProgrammazione),                                            //Inserito 8/1/2015
             [18] = new EgId.EInfo("Configurazione: chiusura sessione programmazione con successo", EventStartEnd.NonDefinito, EgId.ConfigurazioneChiusuraSessioneProgrammazioneConSuccesso),                             //Inserito 8/1/2015
             [19] = new EgId.EInfo("Configurazione: chiusura sessione programmazione fallita", EventStartEnd.NonDefinito, EgId.ConfigurazioneChiusuraSessioneProgrammazioneFallita),                                  //Inserito 8/1/2015
             [20] = new EgId.EInfo("Algoritmo di misura in errore", EventStartEnd.Inizio, EgId.AlgoritmoMisurainErrore),
             [21] = new EgId.EInfo("Algoritmo di misura in errore", EventStartEnd.Fine, EgId.AlgoritmoMisurainErrore),
             [22] = new EgId.EInfo("Errore generico apparato", EventStartEnd.Inizio, EgId.ErroreGenerico),
             [23] = new EgId.EInfo("Errore generico apparato", EventStartEnd.Fine, EgId.ErroreGenerico),
             [24] = new EgId.EInfo("Nessun valore usabile per pressione differenziale", EventStartEnd.Inizio, EgId.NessunValoreUsabilePressionDifferenziale),                                              //Inserito 8/1/2015
             [25] = new EgId.EInfo("Nessun valore usabile per pressione differenziale", EventStartEnd.Fine, EgId.NessunValoreUsabilePressionDifferenziale),                                                //Inserito 8/1/2015
             [26] = new EgId.EInfo("Registro eventi metrologici completo", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
             [27] = new EgId.EInfo("Registro eventi metrologici = 90%", EventStartEnd.NonDefinito, EgId.RegistroEventi90),
             [28] = new EgId.EInfo("Errore unità di misura e conversione esterna", EventStartEnd.Inizio, EgId.ErroreUnitàMisuraeConversioneEsterna),                                                   //Inserito 8/1/2015
             [29] = new EgId.EInfo("Errore unità di misura e conversione esterna", EventStartEnd.Fine, EgId.ErroreUnitàMisuraeConversioneEsterna),                                                     //Inserito 8/1/2015
             [30] = new EgId.EInfo("Firmware scaricato e pronto per l'aggiornamento", EventStartEnd.NonDefinito, EgId.FirmwareScaricato),
             [31] = new EgId.EInfo("Aggiornamento Firmware eseguito", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
             [32] = new EgId.EInfo("Fattore di conversione del gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.FattoreConversioneGasSopraValoreSogliaMaxProgrammata),                      //Inserito 8/1/2015
             [33] = new EgId.EInfo("Fattore di conversione del gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.FattoreConversioneGasSopraValoreSogliaMaxProgrammata),                        //Inserito 8/1/2015
             [34] = new EgId.EInfo("Fattore di conversione del gas sotto il valore soglia minima programmata", EventStartEnd.Inizio, EgId.FattoreConversioneGasSottoValoreSogliaMinimaProgrammata),                       //Inserito 8/1/2015
             [35] = new EgId.EInfo("Fattore di conversione del gas sotto il valore soglia minima programmata", EventStartEnd.Fine, EgId.FattoreConversioneGasSottoValoreSogliaMinimaProgrammata),
             [36] = new EgId.EInfo("Portata del gas sotto il valore di soglia minima programmata (cut-off)", EventStartEnd.Inizio, EgId.PortataGasSottoValoreSogliaMinimaProgrammataCutOff),                         //Inserito 8/1/2015
             [37] = new EgId.EInfo("Portata del gas sotto il valore di soglia minima programmata (cut-off)", EventStartEnd.Fine, EgId.PortataGasSottoValoreSogliaMinimaProgrammataCutOff),                           //Inserito 8/1/2015
             [38] = new EgId.EInfo("Portata del gas sopra il valore soglia massima programmata (Qmax)", EventStartEnd.Inizio, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),                              //Inserito 8/1/2015
             [39] = new EgId.EInfo("Portata del gas sopra il valore soglia massima programmata (Qmax)", EventStartEnd.Fine, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),                                //Inserito 8/1/2015
             [40] = new EgId.EInfo("Portata superiore valore massimo consentito (fuori intervallo di lavoro)", EventStartEnd.Inizio, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
             [41] = new EgId.EInfo("Portata superiore valore massimo consentito (fuori intervallo di lavoro)", EventStartEnd.Fine, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
             [42] = new EgId.EInfo("Flusso inverso gas", EventStartEnd.Inizio, EgId.FlussoInversoGas),
             [43] = new EgId.EInfo("Flusso inverso gas", EventStartEnd.Fine, EgId.FlussoInversoGas),
             [44] = new EgId.EInfo("Limite di applicazione di pressione gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteAlta),             //Inserito 8/1/2015
             [45] = new EgId.EInfo("Limite di applicazione di pressione gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteAlta),               //Inserito 8/1/2015
             [46] = new EgId.EInfo("Limite di applicazione di pressione gas sotto il valore di soglia minima programmata", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteBassa),           //Inserito 8/1/2015
             [47] = new EgId.EInfo("Limite di applicazione di pressione gas sotto il valore di soglia minima programmata", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteBassa),             //Inserito 8/1/2015
             [48] = new EgId.EInfo("Pressione del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.PressioneGasSopraValoreMassimoFisicoFuoriCampoLavoro),     //Inserito 8/1/2015
             [49] = new EgId.EInfo("Pressione del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.PressioneGasSopraValoreMassimoFisicoFuoriCampoLavoro),       //Inserito 8/1/2015
             [50] = new EgId.EInfo("Pressione del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.PressioneGasSottoValoreMinimofisicoafuoricampolavoro),   //Inserito 8/1/2015
             [51] = new EgId.EInfo("Pressione del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.PressioneGasSottoValoreMinimofisicoafuoricampolavoro),     //Inserito 8/1/2015
             [52] = new EgId.EInfo("Pressione guasta", EventStartEnd.Inizio, EgId.GuastoSensorePressione),                                                                               //Inserito 8/1/2015
             [53] = new EgId.EInfo("Pressione guasta", EventStartEnd.Fine, EgId.GuastoSensorePressione),                                                                                 //Inserito 8/1/2015
             [54] = new EgId.EInfo("Limite di applicazione di temperatura gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.LimitetemperaturaGassopraSogliaMassimaProgrammata),           //Inserito 8/1/2015
             [55] = new EgId.EInfo("Limite di applicazione di temperatura gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.LimitetemperaturaGassopraSogliaMassimaProgrammata),             //Inserito 8/1/2015
             [56] = new EgId.EInfo("Limite di applicazione di temperatura gas sotto il valore di soglia minima programmata", EventStartEnd.Inizio, EgId.LimiteTemperaturaGasSottoSogliaMinimaProgrammata),         //Inserito 8/1/2015
             [57] = new EgId.EInfo("Limite di applicazione di temperatura gas sotto il valore di soglia minima programmata", EventStartEnd.Fine, EgId.LimiteTemperaturaGasSottoSogliaMinimaProgrammata),           //Inserito 8/1/2015
             [58] = new EgId.EInfo("Temperatura del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.TemperaturaGasSopraValoreMassimo),   //Inserito 8/1/2015
             [59] = new EgId.EInfo("Temperatura del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.TemperaturaGasSopraValoreMassimo),     //Inserito 8/1/2015
             [60] = new EgId.EInfo("Temperatura del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.TemperaturaGasSottoValoreMinimo), //Inserito 8/1/2015
             [61] = new EgId.EInfo("Temperatura del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.TemperaturaGasSottoValoreMinimo),   //Inserito 8/1/2015
             [62] = new EgId.EInfo("Temperatura guasta", EventStartEnd.Inizio, EgId.TemperaturaGuasta),                                                                             //Inserito 8/1/2015
             [63] = new EgId.EInfo("Temperatura guasta", EventStartEnd.Fine, EgId.TemperaturaGuasta),                                                                               //Inserito 8/1/2015
             [64] = new EgId.EInfo("Guasto Gascromatografo", EventStartEnd.Inizio, EgId.GuastoGascromatografo),                                                                         //Inserito 8/1/2015
             [65] = new EgId.EInfo("Guasto Gascromatografo", EventStartEnd.Fine, EgId.GuastoGascromatografo),                                                                           //Inserito 8/1/2015
             [66] = new EgId.EInfo("Errore memoria", EventStartEnd.NonDefinito, EgId.ErroreMemoria),
             [67] = new EgId.EInfo("Modificato UNI/TS Device Status", EventStartEnd.NonDefinito, EgId.StatoUNITSModificato),
             [68] = new EgId.EInfo("Password modificata", EventStartEnd.NonDefinito, EgId.PasswordModificata),                                                                       //Inserito 8/1/2015
             [69] = new EgId.EInfo("Password di default ripristinata", EventStartEnd.NonDefinito, EgId.PasswordDefaultRipristinata),                                                          //Inserito 8/1/2015
             [70] = new EgId.EInfo("Alimentazione – Mancanza critica", EventStartEnd.Inizio, EgId.MancanzaAlimentazioneCritica),                                                               //Inserito 8/1/2015
             [71] = new EgId.EInfo("Alimentazione – Mancanza critica", EventStartEnd.Fine, EgId.MancanzaAlimentazioneCritica),                                                                 //Inserito 8/1/2015
             [72] = new EgId.EInfo("Alimentazione – Mancanza alimentazione primaria", EventStartEnd.Inizio, EgId.MancanzaAlimentazionePrimaria),                                                //Inserito 8/1/2015
             [73] = new EgId.EInfo("Alimentazione - Mancanza alimentazione primaria", EventStartEnd.Fine, EgId.MancanzaAlimentazionePrimaria),                                                  //Inserito 8/1/2015 Modificato 7/6/2017
             [74] = new EgId.EInfo("Alimentazione – Livello batteria inferiore al 10%", EventStartEnd.Inizio, EgId.AlimentazioneLivelloBatteriaInferioreA10),
             [75] = new EgId.EInfo("Alimentazione – Livello Batteria inferiore al 10%", EventStartEnd.Fine, EgId.AlimentazioneLivelloBatteriaInferioreA10),                                                //Inserito 8/1/2015 Modificato 7/6/2017
             [76] = new EgId.EInfo("Alimentazione – Mancanza rete CA (fuori limiti) per più di 30 min", EventStartEnd.Inizio, EgId.AlimentazioneMancanzaRete),                              //Inserito 8/1/2015
             [77] = new EgId.EInfo("Alimentazione – Mancanza rete CA (fuori limiti) per più di 30 min", EventStartEnd.Fine, EgId.AlimentazioneMancanzaRete),                                //Inserito 8/1/2015
             [78] = new EgId.EInfo("Guasto dispositivo misuratore primario", EventStartEnd.Inizio, EgId.GuastoDispositivoMisuratorePrimario),                                                         //Inserito 8/1/2015
             [79] = new EgId.EInfo("Guasto dispositivo misuratore primario", EventStartEnd.Fine, EgId.GuastoDispositivoMisuratorePrimario),                                                           //Inserito 8/1/2015
             [80] = new EgId.EInfo("Rilevata manomissione (tamper)", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
             [81] = new EgId.EInfo("Rilevata manomissione (tamper)", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),
             [82] = new EgId.EInfo("Errore stampa", EventStartEnd.Inizio, EgId.ErroreStampa),                                                                                  //Inserito 8/1/2015
             [83] = new EgId.EInfo("Errore stampa", EventStartEnd.Fine, EgId.ErroreStampa),                                                                                    //Inserito 8/1/2015
             [84] = new EgId.EInfo("Errore modulo comunicazione remota", EventStartEnd.NonDefinito, EgId.ErroreModuloComunicazioneRemota),
             [85] = new EgId.EInfo("Grave errore software", EventStartEnd.NonDefinito, EgId.GraveErroreSoftware),
             [86] = new EgId.EInfo("DST (ora legale)", EventStartEnd.Inizio, EgId.DSTOraLegale),
             [87] = new EgId.EInfo("DST (ora legale)", EventStartEnd.Fine, EgId.DSTOraLegale),
             [88] = new EgId.EInfo("Errore generale (operazione push)", EventStartEnd.Inizio, EgId.ErroreGeneralePush),                                                              //Inserito 8/1/2015
             [89] = new EgId.EInfo("Errore generale (operazione push)", EventStartEnd.Fine, EgId.ErroreGeneralePush),                                                                //Inserito 8/1/2015
             [90] = new EgId.EInfo("Chiusura periodo di fatturazione - periodico", EventStartEnd.NonDefinito, EgId.ChiusuraPeriodoFatturazione),                                              //Inserito 8/1/2015
             [91] = new EgId.EInfo("Chiusura periodo di fatturazione – modifica piano tariffario", EventStartEnd.NonDefinito, EgId.ChiusuraPeriodoFatturazioneModificaPianoTariffario),                              //Inserito 8/1/2015
             [92] = new EgId.EInfo("Fine periodo fatturazione – Richiesta locale asincrona", EventStartEnd.NonDefinito, EgId.FinePeriodoFatturazioneRichiestaLocaleAsincrona),
             [93] = new EgId.EInfo("Fine periodo fatturazione – Richiesta remota asincrona", EventStartEnd.NonDefinito, EgId.FinePeriodoFatturazioneRichiestaRemotaAsincrona),
             [94] = new EgId.EInfo("Batteria sotto il livello critico", EventStartEnd.Fine, EgId.BatteriaSottoLivelloCritico),
             [95] = new EgId.EInfo("Batteria sotto il livello critico", EventStartEnd.Inizio, EgId.BatteriaSottoLivelloCritico),
             [96] = new EgId.EInfo("Aggiornamento nuovo firmware iniziato", EventStartEnd.NonDefinito, EgId.FirmwareInizioAggiornamento),
             [97] = new EgId.EInfo("Programmata data attivazione nuovo firmware", EventStartEnd.NonDefinito, EgId.FirmwareDataProg),
             [98] = new EgId.EInfo("Verifica nuovo firmware corretta", EventStartEnd.NonDefinito, EgId.FirmwareVerificaOK),
             [99] = new EgId.EInfo("Verifica nuovo firmware fallita", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
             [100] = new EgId.EInfo("Aggiornamento Firmware: attivazione con successo", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
             [101] = new EgId.EInfo("Aggiornamento Firmware: attivazione fallita", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneFallita),
             [102] = new EgId.EInfo("Valvola chiusa a causa di perdite", EventStartEnd.NonDefinito, EgId.ValveChiusaPerdite),
             [103] = new EgId.EInfo("Valvola chiusa in seguito a rimozione della batteria", EventStartEnd.NonDefinito, EgId.ValveChiusaBatteria),
             [104] = new EgId.EInfo("Valvola chiusa per valore sotto-soglia", EventStartEnd.NonDefinito, EgId.ValveChiusaSottoSoglia),
             [105] = new EgId.EInfo("Valvola chiusa per errore di misura", EventStartEnd.NonDefinito, EgId.ValveChiusaSottoSoglia),
             [106] = new EgId.EInfo("Password valvola non valida", EventStartEnd.NonDefinito, EgId.ValvePWDNonValida),
             [107] = new EgId.EInfo("Valvola chiusa perché impossibile instaurare una comunicazione con l'apparato per un tempo configurabile", EventStartEnd.NonDefinito, EgId.ValveProbComunicazione),
             [108] = new EgId.EInfo("Programmata nuova password per valvola", EventStartEnd.NonDefinito, EgId.ValvePWDNuova),
             [109] = new EgId.EInfo("Valvola nello stato “Ready To Connect” in seguito a password valida", EventStartEnd.NonDefinito, EgId.ValveReadyPWD),
             [110] = new EgId.EInfo("Valvola nello stato “Ready To Connect” in seguito a comunicazione corretta", EventStartEnd.NonDefinito, EgId.ValveReadyComunicazione),
             [111] = new EgId.EInfo("Valvola: finestra di riconnessione", EventStartEnd.Inizio, EgId.ValveFinestra),
             [112] = new EgId.EInfo("Valvola: finestra di riconnessione", EventStartEnd.Fine, EgId.ValveFinestra),
             [113] = new EgId.EInfo("Valvola chiusa ma perdite presenti", EventStartEnd.NonDefinito, EgId.ValveChiusaMaPerditePresenti),
             [114] = new EgId.EInfo("La valvola non puo essere aperta o chiusa", EventStartEnd.NonDefinito, EgId.ValveBloccata),
             [115] = new EgId.EInfo("Disconnessione di uno o più moduli fisici", EventStartEnd.NonDefinito, EgId.DisconnessioneDiUnoOPiùModuliFisici),
             [116] = new EgId.EInfo("Rilevata interferenza campi esterni", EventStartEnd.Inizio, EgId.RilevataInterferenzaCampiEsterni),
             [117] = new EgId.EInfo("Rilevata interferenza campi esterni", EventStartEnd.Fine, EgId.RilevataInterferenzaCampiEsterni),
             [118] = new EgId.EInfo("Accesso a parte elettronica", EventStartEnd.NonDefinito, EgId.AccessoParteElettronica),                                                              //Inserito 8/1/2015
             [119] = new EgId.EInfo("Decrittazione: errore", EventStartEnd.NonDefinito, EgId.DecrittazioneErrore),                                                                    //Inserito 8/1/2015
             [120] = new EgId.EInfo("Autenticazione: errore", EventStartEnd.NonDefinito, EgId.AutenticazioneErrore),                                                                   //Inserito 8/1/2015
             [121] = new EgId.EInfo("Accesso non autorizzato", EventStartEnd.NonDefinito, EgId.AccessoNonAutorizzato),                                                                  //Inserito 8/1/2015
             [122] = new EgId.EInfo("Programmazione chiavi crittografiche", EventStartEnd.NonDefinito, EgId.ProgrammazioneChiaviCrittografiche),                                                     //Inserito 8/1/2015
             [123] = new EgId.EInfo("Attivazione chiavi crittografiche", EventStartEnd.NonDefinito, EgId.AttivazioneChiaviCrittografiche),                                                        //Inserito 8/1/2015
             [124] = new EgId.EInfo("Rimozione non autorizzata della batteria", EventStartEnd.NonDefinito, EgId.RimozioneNonAutorizzataBatteria),                                                 //Inserito 8/1/2015
             [125] = new EgId.EInfo("Database Reset", EventStartEnd.NonDefinito, EgId.DBReset),
             [126] = new EgId.EInfo("Database Reset dopo Firmware Update", EventStartEnd.NonDefinito, EgId.DBResetAggFirmware),
             [127] = new EgId.EInfo("Database Corrotto", EventStartEnd.NonDefinito, EgId.DBCorrotto),
             [128] = new EgId.EInfo("Modificata Master Key", EventStartEnd.NonDefinito, EgId.ModificataMasterKey),
             [129] = new EgId.EInfo("Modificata Management Client Key (KEY_MANAGEMENT)", EventStartEnd.NonDefinito, EgId.ModificataManagementClientKey),
             [130] = new EgId.EInfo("Modificata Installer/Maintenance Client Key (KEY_INSTALLER)", EventStartEnd.NonDefinito, EgId.ModificataInstallerMaintenanceClientKey),
             [131] = new EgId.EInfo("Modificata Guarantor Authority Client Key (KEY_GARANTE)", EventStartEnd.NonDefinito, EgId.ModificataGuarantorAuthorityClientKey),
             [132] = new EgId.EInfo("Modificata Gateway Client Key (KEY_NETWORK)", EventStartEnd.NonDefinito, EgId.ModificataGatewayClientKey),
             [133] = new EgId.EInfo("Modificata Broadcasting Client Key (KEY_BROADCAST)", EventStartEnd.NonDefinito, EgId.ModificataBroadcastingClientKey),
             [134] = new EgId.EInfo("PM1 Power Level: Incrementato", EventStartEnd.NonDefinito, EgId.PM1PowerLevelIncrementato),
             [135] = new EgId.EInfo("PM1 Power Level: Diminuito", EventStartEnd.NonDefinito, EgId.PM1PowerLevelDiminuito),
             [136] = new EgId.EInfo("PM1 Power Level: Raggiunto il massimo", EventStartEnd.NonDefinito, EgId.PM1PowerLevelRaggiuntoMassimo),
             [137] = new EgId.EInfo("PM1 Power Level: Raggiunto il minimo", EventStartEnd.NonDefinito, EgId.PM1PowerLevelRaggiuntoMinimo),
             [138] = new EgId.EInfo("PM1 Channel: Modificato", EventStartEnd.NonDefinito, EgId.PM1ChannelModificato),
             [139] = new EgId.EInfo("PM1 Active mode", EventStartEnd.Inizio, EgId.PM1ActiveMode),
             [140] = new EgId.EInfo("PM1 Active mode", EventStartEnd.Fine, EgId.PM1ActiveMode),
             [141] = new EgId.EInfo("PM1 Orphaned mode", EventStartEnd.Inizio, EgId.PM1Orphanedmode),
             [142] = new EgId.EInfo("PM1 Orphaned modE", EventStartEnd.Fine, EgId.PM1Orphanedmode),
             [144] = new EgId.EInfo("PM1: PIB Aggiornato", EventStartEnd.NonDefinito, EgId.PM1PIBAggiornato),
             [145] = new EgId.EInfo("PM1: MIB Aggiornato", EventStartEnd.NonDefinito, EgId.PM1MIBAggiornato),
             [146] = new EgId.EInfo("PM1: Accesso sincrono modificato", EventStartEnd.NonDefinito, EgId.PM1AccessosincronoModificato),
             [147] = new EgId.EInfo("PM1: Periodo sincrono modificato", EventStartEnd.NonDefinito, EgId.PM1PeriodosincronoModificato),
             [148] = new EgId.EInfo("PM1: Maintenance Window modificata", EventStartEnd.NonDefinito, EgId.PM1MaintenanceWindowModificata),
             [149] = new EgId.EInfo("PM1: Orphaned mode: soglia modificata", EventStartEnd.NonDefinito, EgId.PM1OrphanedmodeSogliamodificata),
             [150] = new EgId.EInfo("PM1: parametri di affiliazione modificati", EventStartEnd.NonDefinito, EgId.PM1parametriAffiliazioneModificati),
             [151] = new EgId.EInfo("RF module Secondary Address: Modificato", EventStartEnd.NonDefinito, EgId.RFModuleSecondaryAddressModificato),
             [152] = new EgId.EInfo("Valvola: Configurazione PGV modificata", EventStartEnd.NonDefinito, EgId.ValveConfigModificata),
             [153] = new EgId.EInfo("Ora convenzionale fine giorno gas modificata", EventStartEnd.NonDefinito, EgId.OFGModificata),
             [154] = new EgId.EInfo("periodo di fatturazione aggiornato", EventStartEnd.NonDefinito, EgId.PeriodoFatturazioneAggiornato),
             [155] = new EgId.EInfo("Push Scheduler 1: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler1Modificato),
             [156] = new EgId.EInfo("Push Setup 1: modificato", EventStartEnd.NonDefinito, EgId.PushSetup1Modificato),
             [157] = new EgId.EInfo("Push Scheduler 2: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler2Modificato),
             [158] = new EgId.EInfo("Push Setup 2: modificato", EventStartEnd.NonDefinito, EgId.PushSetup2Modificato),
             [159] = new EgId.EInfo("Push Scheduler 3: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler3Modificato),
             [160] = new EgId.EInfo("Push Setup 3: modificato", EventStartEnd.NonDefinito, EgId.PushSetup3Modificato),
             [161] = new EgId.EInfo("Push Scheduler 4: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler4Modificato),
             [162] = new EgId.EInfo("Push Setup 4: modificato", EventStartEnd.NonDefinito, EgId.PushSetup4Modificato),
             [163] = new EgId.EInfo("Installer/Maintainer: Utenti modificati", EventStartEnd.NonDefinito, EgId.InstallerMaintainerUtentiModificati),
             [164] = new EgId.EInfo("Installer/Maintainer: Attivazione", EventStartEnd.NonDefinito, EgId.InstallerMaintainerAttivazione),
             [165] = new EgId.EInfo("Soglie Frame Counter: Modificate", EventStartEnd.NonDefinito, EgId.SoglieFrameCounterModificate),
             [166] = new EgId.EInfo("Predisposizioni orologio: Modificate", EventStartEnd.NonDefinito, EgId.PredisposizioniOrologioModificate),
             [167] = new EgId.EInfo("Algoritmo di sincronizzazione: Modificato", EventStartEnd.NonDefinito, EgId.AlgoritmoSincronizzazioneModificato),
             [168] = new EgId.EInfo("Metering Point Identifier: Modificato", EventStartEnd.NonDefinito, EgId.MeteringPointIdentifierModificato),
             [169] = new EgId.EInfo("Temperatura Base: Aggiornata", EventStartEnd.NonDefinito, EgId.TemperaturaBaseAggiornata),
             [170] = new EgId.EInfo("Temperatura di rimpiazzo (fallback): Aggiornata", EventStartEnd.NonDefinito, EgId.TemperaturaRimpiazzoAggiornata),
             [171] = new EgId.EInfo("Connessione Remota", EventStartEnd.Inizio, EgId.ConnessioneRemota),                                                                       //GW 6.4.14.6.2
             [172] = new EgId.EInfo("Connessione Remota", EventStartEnd.Fine, EgId.ConnessioneRemota),                                                                         //GW 6.4.14.6.2
             [173] = new EgId.EInfo("Connessione Remota: timeout", EventStartEnd.Fine, EgId.TimeoutConnessioneRemota),                                                         //GW 6.4.14.6.2
             [174] = new EgId.EInfo("Finestra di manutenzione: fallimento per guasto hardware", EventStartEnd.NonDefinito, EgId.FinestraManutenzioneFallimentoGuastoHardware), //GW 6.4.14.6.2
             [175] = new EgId.EInfo("Finestra di manutenzione: fallimento per guasto software", EventStartEnd.NonDefinito, EgId.FinestraManutenzioneFallimentoGuastoSoftware), //GW 6.4.14.6.2
             [176] = new EgId.EInfo("Finestra di manutenzione", EventStartEnd.Inizio, EgId.FinestraManutenzione),                                                              //GW 6.4.14.6.2
             [177] = new EgId.EInfo("Finestra di manutenzione", EventStartEnd.Fine, EgId.FinestraManutenzione),                                                                //GW 6.4.14.6.2
             [178] = new EgId.EInfo("Attivazione manuale della connessione remota", EventStartEnd.NonDefinito, EgId.AttivazioneManualeDellaConnessioneRemota),
             [179] = new EgId.EInfo("Valvola chiusa per raggiunto massimo numero di tentativi di frode", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),        //FAQ
             [180] = new EgId.EInfo("Valvola chiusa per tempo eccessivo di sostituzione batteria", EventStartEnd.NonDefinito, EgId.ValveChiusaTimeoutCambioBatteria),          //FAQ
             [181] = new EgId.EInfo("Associazione Installer/Maintaner disabilitata", EventStartEnd.NonDefinito, EgId.AssociazioneInstallerMaintaner),                          //FAQ
             // Eventi custom Dresser
             [193] = new EgId.EInfoBase("Rilevata apertura vano batteria", EventStartEnd.Inizio),
             [194] = new EgId.EInfoBase("Rilevata apertura vano batteria", EventStartEnd.Fine),
             [197] = new EgId.EInfoBase("SIM Failure", EventStartEnd.NonDefinito),
             [199] = new EgId.EInfoBase("RD IMSI FAIL", EventStartEnd.NonDefinito),
             [201] = new EgId.EInfoBase("BAD RX Signal", EventStartEnd.NonDefinito),
             [202] = new EgId.EInfoBase("RD IMSI FAIL", EventStartEnd.NonDefinito),
             [203] = new EgId.EInfoBase("Init Flags Allarmi", EventStartEnd.NonDefinito),
             [204] = new EgId.EInfoBase("Init Registri Diagnostici", EventStartEnd.NonDefinito),
             [205] = new EgId.EInfoBase("Attivato sostituzione batteria", EventStartEnd.NonDefinito),
             [206] = new EgId.EInfoBase("Richiesta reboot applicativo", EventStartEnd.NonDefinito),
             [207] = new EgId.EInfoBase("Richiesta connessione host", EventStartEnd.NonDefinito),
             [208] = new EgId.EInfoBase("Rebbot per swap software", EventStartEnd.NonDefinito),
             [209] = new EgId.EInfoBase("Sincronizzazione in corso", EventStartEnd.NonDefinito),
             [210] = new EgId.EInfoBase("Attuato comando valvola", EventStartEnd.NonDefinito),
             [211] = new EgId.EInfoBase("Quota radio limite", EventStartEnd.NonDefinito),
             [212] = new EgId.EInfoBase("Quota radio finita", EventStartEnd.NonDefinito),
             [214] = new EgId.EInfoBase("Avvio applicativo", EventStartEnd.NonDefinito),
             [215] = new EgId.EInfoBase("Valvola non allineata", EventStartEnd.NonDefinito),
         });

        /// <summary>
        /// ELSTER_THEMISUNO (Codici estratti dal manuale ThemisUno. Sono relativi alla Release G(Metrology 2.5.9 – Application 1.4.62))
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> ThemisUno_EventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
         new Dictionary<int, EgId.EInfoBase>()
         {
             [1] = new EgId.EInfo("Reset apparato", EventStartEnd.NonDefinito, EgId.ResetApparato),
             [2] = new EgId.EInfo("Reset registro eventi metrologici", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici),
             [3] = new EgId.EInfo("Reset registro eventi non metrologici", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiNonMetrologici),
             [4] = new EgId.EInfo("Input ausiliario #N attivo", EventStartEnd.Inizio, EgId.InputAusiliarioNAttivo),                                                                 //Inserito 8/1/2015
             [5] = new EgId.EInfo("Input ausiliario #N attivo", EventStartEnd.Fine, EgId.InputAusiliarioNAttivo),                                                                   //Inserito 8/1/2015
             [6] = new EgId.EInfo("Input ausiliario rilevazione continuità cavi #N ON", EventStartEnd.Inizio, EgId.InputAusiliarioRilevazioneContinuitàCaviON),                                                 //Inserito 8/1/2015
             [7] = new EgId.EInfo("Input ausiliario rilevazione continuità cavi #N ON", EventStartEnd.Fine, EgId.InputAusiliarioRilevazioneContinuitàCaviON),                                                   //Inserito 8/1/2015
             [8] = new EgId.EInfo("Attivazione nuovo piano tariffario", EventStartEnd.NonDefinito, EgId.AttivazPianoTariffario),
             [9] = new EgId.EInfo("Programmazione nuovo piano tariffario", EventStartEnd.NonDefinito, EgId.ProgPianoTariffario),
             [10] = new EgId.EInfo("Sincronizzazione orologio fallita", EventStartEnd.NonDefinito, EgId.SincroClockFallita),
             [11] = new EgId.EInfo("Sincronizzazione orologio non metrologica", EventStartEnd.NonDefinito, EgId.SincroClockNonMetrologica),
             [12] = new EgId.EInfo("Sincronizzazione orologio", EventStartEnd.NonDefinito, EgId.SincroClockOK),
             [13] = new EgId.EInfo("Sessione comunicazione locale", EventStartEnd.Inizio, EgId.ConnessioneLocale),
             [14] = new EgId.EInfo("Sessione comunicazione locale", EventStartEnd.Fine, EgId.ConnessioneLocale),
             [15] = new EgId.EInfo("Configurazione parametro metrologico", EventStartEnd.NonDefinito, EgId.ConfigurazioneParametroMetrologico),
             [16] = new EgId.EInfo("Configurazione parametro non metrologico", EventStartEnd.NonDefinito, EgId.ConfigurazioneParametroMetrologico),
             [17] = new EgId.EInfo("Configurazione: inizio sessione programmazione", EventStartEnd.NonDefinito, EgId.ConfigurazioneIiniziSessioneProgrammazione),                                            //Inserito 8/1/2015
             [18] = new EgId.EInfo("Configurazione: chiusura sessione programmazione con successo", EventStartEnd.NonDefinito, EgId.ConfigurazioneChiusuraSessioneProgrammazioneConSuccesso),                             //Inserito 8/1/2015
             [19] = new EgId.EInfo("Configurazione: chiusura sessione programmazione fallita", EventStartEnd.NonDefinito, EgId.ConfigurazioneChiusuraSessioneProgrammazioneFallita),                                  //Inserito 8/1/2015
             [20] = new EgId.EInfo("Algoritmo di misura in errore", EventStartEnd.Inizio, EgId.AlgoritmoMisurainErrore),
             [21] = new EgId.EInfo("Algoritmo di misura in errore", EventStartEnd.Fine, EgId.AlgoritmoMisurainErrore),
             [22] = new EgId.EInfo("Errore generico apparato", EventStartEnd.Inizio, EgId.ErroreGenerico),
             [23] = new EgId.EInfo("Errore generico apparato", EventStartEnd.Fine, EgId.ErroreGenerico),
             [24] = new EgId.EInfo("Nessun valore usabile per pressione differenziale", EventStartEnd.Inizio, EgId.NessunValoreUsabilePressionDifferenziale),                                              //Inserito 8/1/2015
             [25] = new EgId.EInfo("Nessun valore usabile per pressione differenziale", EventStartEnd.Fine, EgId.NessunValoreUsabilePressionDifferenziale),                                                //Inserito 8/1/2015
             [26] = new EgId.EInfo("Registro eventi metrologici completo", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
             [27] = new EgId.EInfo("Registro eventi metrologici = 90%", EventStartEnd.NonDefinito, EgId.RegistroEventi90),
             [28] = new EgId.EInfo("Errore unità di misura e conversione esterna", EventStartEnd.Inizio, EgId.ErroreUnitàMisuraeConversioneEsterna),                                                   //Inserito 8/1/2015
             [29] = new EgId.EInfo("Errore unità di misura e conversione esterna", EventStartEnd.Fine, EgId.ErroreUnitàMisuraeConversioneEsterna),
             //Inserito 8/1/2015

             [30] = new EgId.EInfo("Valvola chiusa su comando", EventStartEnd.NonDefinito, EgId.ValveChiusaComando),
             [31] = new EgId.EInfo("Valvola aperta", EventStartEnd.NonDefinito, EgId.ValveApertura),

             [32] = new EgId.EInfo("Fattore di conversione del gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.FattoreConversioneGasSopraValoreSogliaMaxProgrammata),                      //Inserito 8/1/2015
             [33] = new EgId.EInfo("Fattore di conversione del gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.FattoreConversioneGasSopraValoreSogliaMaxProgrammata),                        //Inserito 8/1/2015
             [34] = new EgId.EInfo("Fattore di conversione del gas sotto il valore soglia minima programmata", EventStartEnd.Inizio, EgId.FattoreConversioneGasSottoValoreSogliaMinimaProgrammata),                       //Inserito 8/1/2015
             [35] = new EgId.EInfo("Fattore di conversione del gas sotto il valore soglia minima programmata", EventStartEnd.Fine, EgId.FattoreConversioneGasSottoValoreSogliaMinimaProgrammata),
             [36] = new EgId.EInfo("Portata del gas sotto il valore di soglia minima programmata (cut-off)", EventStartEnd.Inizio, EgId.PortataGasSottoValoreSogliaMinimaProgrammataCutOff),                         //Inserito 8/1/2015
             [37] = new EgId.EInfo("Portata del gas sotto il valore di soglia minima programmata (cut-off)", EventStartEnd.Fine, EgId.PortataGasSottoValoreSogliaMinimaProgrammataCutOff),                           //Inserito 8/1/2015
             [38] = new EgId.EInfo("Portata del gas sopra il valore soglia massima programmata (Qmax)", EventStartEnd.Inizio, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),                              //Inserito 8/1/2015
             [39] = new EgId.EInfo("Portata del gas sopra il valore soglia massima programmata (Qmax)", EventStartEnd.Fine, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),                                //Inserito 8/1/2015
             [40] = new EgId.EInfo("Portata superiore valore massimo consentito (fuori intervallo di lavoro)", EventStartEnd.Inizio, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
             [41] = new EgId.EInfo("Portata superiore valore massimo consentito (fuori intervallo di lavoro)", EventStartEnd.Fine, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
             [42] = new EgId.EInfo("Flusso inverso gas", EventStartEnd.Inizio, EgId.FlussoInversoGas),
             [43] = new EgId.EInfo("Flusso inverso gas", EventStartEnd.Fine, EgId.FlussoInversoGas),
             [44] = new EgId.EInfo("Limite di applicazione di pressione gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteAlta),             //Inserito 8/1/2015
             [45] = new EgId.EInfo("Limite di applicazione di pressione gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteAlta),               //Inserito 8/1/2015
             [46] = new EgId.EInfo("Limite di applicazione di pressione gas sotto il valore di soglia minima programmata", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteBassa),           //Inserito 8/1/2015
             [47] = new EgId.EInfo("Limite di applicazione di pressione gas sotto il valore di soglia minima programmata", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteBassa),             //Inserito 8/1/2015
             [48] = new EgId.EInfo("Pressione del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.PressioneGasSopraValoreMassimoFisicoFuoriCampoLavoro),     //Inserito 8/1/2015
             [49] = new EgId.EInfo("Pressione del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.PressioneGasSopraValoreMassimoFisicoFuoriCampoLavoro),       //Inserito 8/1/2015
             [50] = new EgId.EInfo("Pressione del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.PressioneGasSottoValoreMinimofisicoafuoricampolavoro),   //Inserito 8/1/2015
             [51] = new EgId.EInfo("Pressione del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.PressioneGasSottoValoreMinimofisicoafuoricampolavoro),     //Inserito 8/1/2015
             [52] = new EgId.EInfo("Pressione guasta", EventStartEnd.Inizio, EgId.GuastoSensorePressione),                                                                               //Inserito 8/1/2015
             [53] = new EgId.EInfo("Pressione guasta", EventStartEnd.Fine, EgId.GuastoSensorePressione),                                                                                 //Inserito 8/1/2015
             [54] = new EgId.EInfo("Limite di applicazione di temperatura gas sopra il valore soglia massima programmata", EventStartEnd.Inizio, EgId.LimitetemperaturaGassopraSogliaMassimaProgrammata),           //Inserito 8/1/2015
             [55] = new EgId.EInfo("Limite di applicazione di temperatura gas sopra il valore soglia massima programmata", EventStartEnd.Fine, EgId.LimitetemperaturaGassopraSogliaMassimaProgrammata),             //Inserito 8/1/2015
             [56] = new EgId.EInfo("Limite di applicazione di temperatura gas sotto il valore di soglia minima programmata", EventStartEnd.Inizio, EgId.LimiteTemperaturaGasSottoSogliaMinimaProgrammata),         //Inserito 8/1/2015
             [57] = new EgId.EInfo("Limite di applicazione di temperatura gas sotto il valore di soglia minima programmata", EventStartEnd.Fine, EgId.LimiteTemperaturaGasSottoSogliaMinimaProgrammata),           //Inserito 8/1/2015
             [58] = new EgId.EInfo("Temperatura del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.TemperaturaGasSopraValoreMassimo),   //Inserito 8/1/2015
             [59] = new EgId.EInfo("Temperatura del gas sopra valore massimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.TemperaturaGasSopraValoreMassimo),     //Inserito 8/1/2015
             [60] = new EgId.EInfo("Temperatura del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Inizio, EgId.TemperaturaGasSottoValoreMinimo), //Inserito 8/1/2015
             [61] = new EgId.EInfo("Temperatura del gas sotto il valore minimo fisico accettato (fuori dal campo di lavoro fisico)", EventStartEnd.Fine, EgId.TemperaturaGasSottoValoreMinimo),   //Inserito 8/1/2015
             [62] = new EgId.EInfo("Temperatura guasta", EventStartEnd.Inizio, EgId.TemperaturaGuasta),                                                                             //Inserito 8/1/2015
             [63] = new EgId.EInfo("Temperatura guasta", EventStartEnd.Fine, EgId.TemperaturaGuasta),                                                                               //Inserito 8/1/2015
             [64] = new EgId.EInfo("Guasto Gascromatografo", EventStartEnd.Inizio, EgId.GuastoGascromatografo),                                                                         //Inserito 8/1/2015
             [65] = new EgId.EInfo("Guasto Gascromatografo", EventStartEnd.Fine, EgId.GuastoGascromatografo),                                                                           //Inserito 8/1/2015
             [66] = new EgId.EInfo("Errore memoria", EventStartEnd.NonDefinito, EgId.ErroreMemoria),
             [67] = new EgId.EInfo("Modificato UNI/TS Device Status", EventStartEnd.NonDefinito, EgId.StatoUNITSModificato),
             [68] = new EgId.EInfo("Password modificata", EventStartEnd.NonDefinito, EgId.PasswordModificata),                                                                       //Inserito 8/1/2015
             [69] = new EgId.EInfo("Password di default ripristinata", EventStartEnd.NonDefinito, EgId.PasswordDefaultRipristinata),                                                          //Inserito 8/1/2015
             [70] = new EgId.EInfo("Alimentazione – Mancanza critica", EventStartEnd.Inizio, EgId.MancanzaAlimentazioneCritica),                                                               //Inserito 8/1/2015
             [71] = new EgId.EInfo("Alimentazione – Mancanza critica", EventStartEnd.Fine, EgId.MancanzaAlimentazioneCritica),                                                                 //Inserito 8/1/2015
             [72] = new EgId.EInfo("Alimentazione – Mancanza alimentazione primaria", EventStartEnd.Inizio, EgId.MancanzaAlimentazionePrimaria),                                                //Inserito 8/1/2015
             [73] = new EgId.EInfo("Alimentazione - Mancanza alimentazione primaria", EventStartEnd.Fine, EgId.MancanzaAlimentazionePrimaria),                                                  //Inserito 8/1/2015 Modificato 7/6/2017
             [74] = new EgId.EInfo("Alimentazione – Livello batteria inferiore al 10%", EventStartEnd.Inizio, EgId.AlimentazioneLivelloBatteriaInferioreA10),
             [75] = new EgId.EInfo("Alimentazione – Livello Batteria inferiore al 10%", EventStartEnd.Fine, EgId.AlimentazioneLivelloBatteriaInferioreA10),                                                //Inserito 8/1/2015 Modificato 7/6/2017
             [76] = new EgId.EInfo("Alimentazione – Mancanza rete CA (fuori limiti) per più di 30 min", EventStartEnd.Inizio, EgId.AlimentazioneMancanzaRete),                              //Inserito 8/1/2015
             [77] = new EgId.EInfo("Alimentazione – Mancanza rete CA (fuori limiti) per più di 30 min", EventStartEnd.Fine, EgId.AlimentazioneMancanzaRete),                                //Inserito 8/1/2015
             [78] = new EgId.EInfo("Guasto dispositivo misuratore primario", EventStartEnd.Inizio, EgId.GuastoDispositivoMisuratorePrimario),                                                         //Inserito 8/1/2015
             [79] = new EgId.EInfo("Guasto dispositivo misuratore primario", EventStartEnd.Fine, EgId.GuastoDispositivoMisuratorePrimario),                                                           //Inserito 8/1/2015
             [80] = new EgId.EInfo("Rilevata manomissione (tamper)", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
             [81] = new EgId.EInfo("Rilevata manomissione (tamper)", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),
             [82] = new EgId.EInfo("Errore stampa", EventStartEnd.Inizio, EgId.ErroreStampa),                                                                                  //Inserito 8/1/2015
             [83] = new EgId.EInfo("Errore stampa", EventStartEnd.Fine, EgId.ErroreStampa),                                                                                    //Inserito 8/1/2015
             [84] = new EgId.EInfo("Errore modulo comunicazione remota", EventStartEnd.NonDefinito, EgId.ErroreModuloComunicazioneRemota),
             [85] = new EgId.EInfo("Grave errore software", EventStartEnd.NonDefinito, EgId.GraveErroreSoftware),
             [86] = new EgId.EInfo("DST (ora legale)", EventStartEnd.Inizio, EgId.DSTOraLegale),
             [87] = new EgId.EInfo("DST (ora legale)", EventStartEnd.Fine, EgId.DSTOraLegale),
             [88] = new EgId.EInfo("Errore generale (operazione push)", EventStartEnd.Inizio, EgId.ErroreGeneralePush),                                                              //Inserito 8/1/2015
             [89] = new EgId.EInfo("Errore generale (operazione push)", EventStartEnd.Fine, EgId.ErroreGeneralePush),                                                                //Inserito 8/1/2015
             [90] = new EgId.EInfo("Chiusura periodo di fatturazione - periodico", EventStartEnd.NonDefinito, EgId.ChiusuraPeriodoFatturazione),                                              //Inserito 8/1/2015
             [91] = new EgId.EInfo("Chiusura periodo di fatturazione – modifica piano tariffario", EventStartEnd.NonDefinito, EgId.ChiusuraPeriodoFatturazioneModificaPianoTariffario),                              //Inserito 8/1/2015
             [92] = new EgId.EInfo("Fine periodo fatturazione – Richiesta locale asincrona", EventStartEnd.NonDefinito, EgId.FinePeriodoFatturazioneRichiestaLocaleAsincrona),
             [93] = new EgId.EInfo("Fine periodo fatturazione – Richiesta remota asincrona", EventStartEnd.NonDefinito, EgId.FinePeriodoFatturazioneRichiestaRemotaAsincrona),
             [94] = new EgId.EInfo("Batteria sotto il livello critico", EventStartEnd.Fine, EgId.BatteriaSottoLivelloCritico),
             [95] = new EgId.EInfo("Batteria sotto il livello critico", EventStartEnd.Inizio, EgId.BatteriaSottoLivelloCritico),
             [96] = new EgId.EInfo("Aggiornamento nuovo firmware iniziato", EventStartEnd.NonDefinito, EgId.FirmwareInizioAggiornamento),
             [97] = new EgId.EInfo("Programmata data attivazione nuovo firmware", EventStartEnd.NonDefinito, EgId.FirmwareDataProg),
             [98] = new EgId.EInfo("Verifica nuovo firmware corretta", EventStartEnd.NonDefinito, EgId.FirmwareVerificaOK),
             [99] = new EgId.EInfo("Verifica nuovo firmware fallita", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
             [100] = new EgId.EInfo("Aggiornamento Firmware: attivazione con successo", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
             [101] = new EgId.EInfo("Aggiornamento Firmware: attivazione fallita", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneFallita),
             [102] = new EgId.EInfo("Valvola chiusa a causa di perdite", EventStartEnd.NonDefinito, EgId.ValveChiusaPerdite),
             [103] = new EgId.EInfo("Valvola chiusa in seguito a rimozione della batteria", EventStartEnd.NonDefinito, EgId.ValveChiusaBatteria),
             [104] = new EgId.EInfo("Valvola chiusa per valore sotto-soglia", EventStartEnd.NonDefinito, EgId.ValveChiusaSottoSoglia),
             [105] = new EgId.EInfo("Valvola chiusa per errore di misura", EventStartEnd.NonDefinito, EgId.ValveChiusaSottoSoglia),
             [106] = new EgId.EInfo("Password valvola non valida", EventStartEnd.NonDefinito, EgId.ValvePWDNonValida),
             [107] = new EgId.EInfo("Valvola chiusa perché impossibile instaurare una comunicazione con l'apparato per un tempo configurabile", EventStartEnd.NonDefinito, EgId.ValveProbComunicazione),
             [108] = new EgId.EInfo("Programmata nuova password per valvola", EventStartEnd.NonDefinito, EgId.ValvePWDNuova),
             [109] = new EgId.EInfo("Valvola nello stato “Ready To Connect” in seguito a password valida", EventStartEnd.NonDefinito, EgId.ValveReadyPWD),
             [110] = new EgId.EInfo("Valvola nello stato “Ready To Connect” in seguito a comunicazione corretta", EventStartEnd.NonDefinito, EgId.ValveReadyComunicazione),
             [111] = new EgId.EInfo("Valvola: finestra di riconnessione", EventStartEnd.Inizio, EgId.ValveFinestra),
             [112] = new EgId.EInfo("Valvola: finestra di riconnessione", EventStartEnd.Fine, EgId.ValveFinestra),
             [113] = new EgId.EInfo("Valvola chiusa ma perdite presenti", EventStartEnd.NonDefinito, EgId.ValveChiusaMaPerditePresenti),
             [114] = new EgId.EInfo("La valvola non puo essere aperta o chiusa", EventStartEnd.NonDefinito, EgId.ValveBloccata),
             [115] = new EgId.EInfo("Disconnessione di uno o più moduli fisici", EventStartEnd.NonDefinito, EgId.DisconnessioneDiUnoOPiùModuliFisici),
             [116] = new EgId.EInfo("Rilevata interferenza campi esterni", EventStartEnd.Inizio, EgId.RilevataInterferenzaCampiEsterni),
             [117] = new EgId.EInfo("Rilevata interferenza campi esterni", EventStartEnd.Fine, EgId.RilevataInterferenzaCampiEsterni),
             [118] = new EgId.EInfo("Accesso a parte elettronica", EventStartEnd.NonDefinito, EgId.AccessoParteElettronica),                                                              //Inserito 8/1/2015
             [119] = new EgId.EInfo("Decrittazione: errore", EventStartEnd.NonDefinito, EgId.DecrittazioneErrore),                                                                    //Inserito 8/1/2015
             [120] = new EgId.EInfo("Autenticazione: errore", EventStartEnd.NonDefinito, EgId.AutenticazioneErrore),                                                                   //Inserito 8/1/2015
             [121] = new EgId.EInfo("Accesso non autorizzato", EventStartEnd.NonDefinito, EgId.AccessoNonAutorizzato),                                                                  //Inserito 8/1/2015
             [122] = new EgId.EInfo("Programmazione chiavi crittografiche", EventStartEnd.NonDefinito, EgId.ProgrammazioneChiaviCrittografiche),                                                     //Inserito 8/1/2015
             [123] = new EgId.EInfo("Attivazione chiavi crittografiche", EventStartEnd.NonDefinito, EgId.AttivazioneChiaviCrittografiche),                                                        //Inserito 8/1/2015
             [124] = new EgId.EInfo("Rimozione non autorizzata della batteria", EventStartEnd.NonDefinito, EgId.RimozioneNonAutorizzataBatteria),                                                 //Inserito 8/1/2015
             [125] = new EgId.EInfo("Database Reset", EventStartEnd.NonDefinito, EgId.DBReset),
             [126] = new EgId.EInfo("Database Reset dopo Firmware Update", EventStartEnd.NonDefinito, EgId.DBResetAggFirmware),
             [127] = new EgId.EInfo("Database Corrotto", EventStartEnd.NonDefinito, EgId.DBCorrotto),
             [128] = new EgId.EInfo("Modificata Master Key", EventStartEnd.NonDefinito, EgId.ModificataMasterKey),
             [129] = new EgId.EInfo("Modificata Management Client Key (KEY_MANAGEMENT)", EventStartEnd.NonDefinito, EgId.ModificataManagementClientKey),
             [130] = new EgId.EInfo("Modificata Installer/Maintenance Client Key (KEY_INSTALLER)", EventStartEnd.NonDefinito, EgId.ModificataInstallerMaintenanceClientKey),
             [131] = new EgId.EInfo("Modificata Guarantor Authority Client Key (KEY_GARANTE)", EventStartEnd.NonDefinito, EgId.ModificataGuarantorAuthorityClientKey),
             [132] = new EgId.EInfo("Modificata Gateway Client Key (KEY_NETWORK)", EventStartEnd.NonDefinito, EgId.ModificataGatewayClientKey),
             [133] = new EgId.EInfo("Modificata Broadcasting Client Key (KEY_BROADCAST)", EventStartEnd.NonDefinito, EgId.ModificataBroadcastingClientKey),
             [134] = new EgId.EInfo("PM1 Power Level: Incrementato", EventStartEnd.NonDefinito, EgId.PM1PowerLevelIncrementato),
             [135] = new EgId.EInfo("PM1 Power Level: Diminuito", EventStartEnd.NonDefinito, EgId.PM1PowerLevelDiminuito),
             [136] = new EgId.EInfo("PM1 Power Level: Raggiunto il massimo", EventStartEnd.NonDefinito, EgId.PM1PowerLevelRaggiuntoMassimo),
             [137] = new EgId.EInfo("PM1 Power Level: Raggiunto il minimo", EventStartEnd.NonDefinito, EgId.PM1PowerLevelRaggiuntoMinimo),
             [138] = new EgId.EInfo("PM1 Channel: Modificato", EventStartEnd.NonDefinito, EgId.PM1ChannelModificato),
             [139] = new EgId.EInfo("PM1 Active mode", EventStartEnd.Inizio, EgId.PM1ActiveMode),
             [140] = new EgId.EInfo("PM1 Active mode", EventStartEnd.Fine, EgId.PM1ActiveMode),
             [141] = new EgId.EInfo("PM1 Orphaned mode", EventStartEnd.Inizio, EgId.PM1Orphanedmode),
             [142] = new EgId.EInfo("PM1 Orphaned modE", EventStartEnd.Fine, EgId.PM1Orphanedmode),
             [144] = new EgId.EInfo("PM1: PIB Aggiornato", EventStartEnd.NonDefinito, EgId.PM1PIBAggiornato),
             [145] = new EgId.EInfo("PM1: MIB Aggiornato", EventStartEnd.NonDefinito, EgId.PM1MIBAggiornato),
             [146] = new EgId.EInfo("PM1: Accesso sincrono modificato", EventStartEnd.NonDefinito, EgId.PM1AccessosincronoModificato),
             [147] = new EgId.EInfo("PM1: Periodo sincrono modificato", EventStartEnd.NonDefinito, EgId.PM1PeriodosincronoModificato),
             [148] = new EgId.EInfo("PM1: Maintenance Window modificata", EventStartEnd.NonDefinito, EgId.PM1MaintenanceWindowModificata),
             [149] = new EgId.EInfo("PM1: Orphaned mode: soglia modificata", EventStartEnd.NonDefinito, EgId.PM1OrphanedmodeSogliamodificata),
             [150] = new EgId.EInfo("PM1: parametri di affiliazione modificati", EventStartEnd.NonDefinito, EgId.PM1parametriAffiliazioneModificati),
             [151] = new EgId.EInfo("RF module Secondary Address: Modificato", EventStartEnd.NonDefinito, EgId.RFModuleSecondaryAddressModificato),
             [152] = new EgId.EInfo("Valvola: Configurazione PGV modificata", EventStartEnd.NonDefinito, EgId.ValveConfigModificata),
             [153] = new EgId.EInfo("Ora convenzionale fine giorno gas modificata", EventStartEnd.NonDefinito, EgId.OFGModificata),
             [154] = new EgId.EInfo("periodo di fatturazione aggiornato", EventStartEnd.NonDefinito, EgId.PeriodoFatturazioneAggiornato),
             [155] = new EgId.EInfo("Push Scheduler 1: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler1Modificato),
             [156] = new EgId.EInfo("Push Setup 1: modificato", EventStartEnd.NonDefinito, EgId.PushSetup1Modificato),
             [157] = new EgId.EInfo("Push Scheduler 2: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler2Modificato),
             [158] = new EgId.EInfo("Push Setup 2: modificato", EventStartEnd.NonDefinito, EgId.PushSetup2Modificato),
             [159] = new EgId.EInfo("Push Scheduler 3: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler3Modificato),
             [160] = new EgId.EInfo("Push Setup 3: modificato", EventStartEnd.NonDefinito, EgId.PushSetup3Modificato),
             [161] = new EgId.EInfo("Push Scheduler 4: modificato", EventStartEnd.NonDefinito, EgId.PushScheduler4Modificato),
             [162] = new EgId.EInfo("Push Setup 4: modificato", EventStartEnd.NonDefinito, EgId.PushSetup4Modificato),
             [163] = new EgId.EInfo("Installer/Maintainer: Utenti modificati", EventStartEnd.NonDefinito, EgId.InstallerMaintainerUtentiModificati),
             [164] = new EgId.EInfo("Installer/Maintainer: Attivazione", EventStartEnd.NonDefinito, EgId.InstallerMaintainerAttivazione),
             [165] = new EgId.EInfo("Soglie Frame Counter: Modificate", EventStartEnd.NonDefinito, EgId.SoglieFrameCounterModificate),
             [166] = new EgId.EInfo("Predisposizioni orologio: Modificate", EventStartEnd.NonDefinito, EgId.PredisposizioniOrologioModificate),
             [167] = new EgId.EInfo("Algoritmo di sincronizzazione: Modificato", EventStartEnd.NonDefinito, EgId.AlgoritmoSincronizzazioneModificato),
             [168] = new EgId.EInfo("Metering Point Identifier: Modificato", EventStartEnd.NonDefinito, EgId.MeteringPointIdentifierModificato),
             [169] = new EgId.EInfo("Temperatura Base: Aggiornata", EventStartEnd.NonDefinito, EgId.TemperaturaBaseAggiornata),
             [170] = new EgId.EInfo("Temperatura di rimpiazzo (fallback): Aggiornata", EventStartEnd.NonDefinito, EgId.TemperaturaRimpiazzoAggiornata),
             [171] = new EgId.EInfo("Connessione Remota", EventStartEnd.Inizio, EgId.ConnessioneRemota),                                                                       //GW 6.4.14.6.2
             [172] = new EgId.EInfo("Connessione Remota", EventStartEnd.Fine, EgId.ConnessioneRemota),                                                                         //GW 6.4.14.6.2
             [173] = new EgId.EInfo("Connessione Remota: timeout", EventStartEnd.Fine, EgId.TimeoutConnessioneRemota),                                                         //GW 6.4.14.6.2
             [174] = new EgId.EInfo("Finestra di manutenzione: fallimento per guasto hardware", EventStartEnd.NonDefinito, EgId.FinestraManutenzioneFallimentoGuastoHardware), //GW 6.4.14.6.2
             [175] = new EgId.EInfo("Finestra di manutenzione: fallimento per guasto software", EventStartEnd.NonDefinito, EgId.FinestraManutenzioneFallimentoGuastoSoftware), //GW 6.4.14.6.2
             [176] = new EgId.EInfo("Finestra di manutenzione", EventStartEnd.Inizio, EgId.FinestraManutenzione),                                                              //GW 6.4.14.6.2
             [177] = new EgId.EInfo("Finestra di manutenzione", EventStartEnd.Fine, EgId.FinestraManutenzione),                                                                //GW 6.4.14.6.2
             [178] = new EgId.EInfo("Attivazione manuale della connessione remota", EventStartEnd.NonDefinito, EgId.AttivazioneManualeDellaConnessioneRemota),
             [179] = new EgId.EInfo("Valvola chiusa per raggiunto massimo numero di tentativi di frode", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),        //FAQ
             [180] = new EgId.EInfo("Valvola chiusa per tempo eccessivo di sostituzione batteria", EventStartEnd.NonDefinito, EgId.ValveChiusaTimeoutCambioBatteria),          //FAQ
             [181] = new EgId.EInfo("Associazione Installer/Maintaner disabilitata", EventStartEnd.NonDefinito, EgId.AssociazioneInstallerMaintaner),                          //FAQ
             [192] = new EgId.EInfo("Errore posizione valvola", EventStartEnd.NonDefinito, EgId.ValveBloccata),
             [193] = new EgId.EInfo("Valvola abilitata all'apertura", EventStartEnd.NonDefinito, EgId.ValveApertura),
             [194] = new EgId.EInfo("Modifica del bit 8 del PGV della configurazione valvola", EventStartEnd.NonDefinito, EgId.ValveConfigModificata),
             [195] = new EgId.EInfoBase("Fallimento Miser Mode", EventStartEnd.NonDefinito),

         });

        /// <summary>
        /// FIORENTINI_SSM_ICON250_LTE  LogSource.metrological_alarm
        /// </summary>
        public readonly static Dictionary<int, EgId.EInfoBase> SSM_AlarmDescription = new Dictionary<int, EgId.EInfoBase>()
        {
            [1] = new EgId.EInfo("START_US_SENSOR_ERROR_NOTIFICATION", EventStartEnd.Inizio, EgId.ErroreGenerico),
            [2] = new EgId.EInfo("STOP_US_SENSOR_ERROR_NOTIFICATION", EventStartEnd.Fine, EgId.ErroreGenerico),
            [3] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [4] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [5] = new EgId.EInfo("START_INVERSE_FLOW_DETECTED", EventStartEnd.Inizio, EgId.FlussoInversoGas),
            [6] = new EgId.EInfo("STOP_INVERSE_FLOW_DETECTED", EventStartEnd.Fine, EgId.FlussoInversoGas),
            [7] = new EgId.EInfo("START_FLOWRATE_OVERFLOW_DETECTED", EventStartEnd.Inizio, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),
            [8] = new EgId.EInfo("STOP_FLOWRATE_OVERFLOW_DETECTED", EventStartEnd.Fine, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),
            [9] = new EgId.EInfo("START_FLOWRATE_OVERLOAD_DETECTED", EventStartEnd.Inizio, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
            [10] = new EgId.EInfo("STOP_FLOWRATE_OVERLOAD_DETECTED", EventStartEnd.Fine, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
            [11] = new EgId.EInfo("START_TAMPERING_EVENT_NOTIFICATION", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
            [12] = new EgId.EInfo("STOP_TAMPERING_EVENT_NOTIFICATION", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),
            [13] = new EgId.EInfo("START_BATTERY_LOW_NOTIFICATION", EventStartEnd.Inizio, EgId.AlimentazioneLivelloBatteriaInferioreA10),
            [14] = new EgId.EInfo("STOP_BATTERY_LOW_NOTIFICATION", EventStartEnd.Fine, EgId.AlimentazioneLivelloBatteriaInferioreA10),
            [15] = new EgId.EInfo("START_BATTERY_CRITICAL_NOTIFICATION", EventStartEnd.Inizio, EgId.BatteriaSottoLivelloCritico),
            [16] = new EgId.EInfo("STOP_BATTERY_CRITICAL_NOTIFICATION", EventStartEnd.Fine, EgId.BatteriaSottoLivelloCritico),
            [17] = new EgId.EInfo("START_TEMPERATURE_ABOVE_MAX_NOTIFICATION", EventStartEnd.Inizio, EgId.TemperaturaGasSopraValoreMassimo),
            [18] = new EgId.EInfo("STOP_TEMPERATURE_ABOVE_MAX_NOTIFICATION", EventStartEnd.Fine, EgId.TemperaturaGasSopraValoreMassimo),
            [19] = new EgId.EInfo("START_TEMPERATURE_BELOW_MIN_NOTIFICATION", EventStartEnd.Inizio, EgId.TemperaturaGasSottoValoreMinimo),
            [20] = new EgId.EInfo("STOP_TEMPERATURE_BELOW_MIN_NOTIFICATION", EventStartEnd.Fine, EgId.TemperaturaGasSottoValoreMinimo),
            [21] = new EgId.EInfo("START_TEMPERATURE_READ_ERROR_NOTIFICATION", EventStartEnd.Inizio, EgId.AnalogueErrorGasTemperature),
            [22] = new EgId.EInfo("STOP_TEMPERATURE_READ_ERROR_NOTIFICATION", EventStartEnd.Fine, EgId.AnalogueErrorGasTemperature),
            [23] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [24] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [25] = new EgId.EInfo("START_AIR_DETECTION_NOTIFICATION", EventStartEnd.Inizio, EgId.RilevamentoAria),
            [26] = new EgId.EInfo("STOP_AIR_DETECTION_NOTIFICATION", EventStartEnd.Fine, EgId.RilevamentoAria),
            [27] = new EgId.EInfo("FW_INTEGRITY_ERROR_NOTIFICATION", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
            [28] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [29] = new EgId.EInfo("FW_RESET_NOTIFICATION", EventStartEnd.NonDefinito, EgId.FirmwareReset),
            [30] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [31] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [32] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [33] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [34] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [35] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [36] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [37] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [38] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [39] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [40] = new EgId.EInfo("START_PRESSURE_ABOVE_HIGH_HIGH_THRESHOLD_NOTIFICATION", EventStartEnd.Inizio, EgId.PressioneGasSopraValoreMassimoFisicoFuoriCampoLavoro),
            [41] = new EgId.EInfo("STOP_PRESSURE_ABOVE_HIGH_HIGH_THRESHOLD_NOTIFICATION", EventStartEnd.Fine, EgId.PressioneGasSopraValoreMassimoFisicoFuoriCampoLavoro),
            [42] = new EgId.EInfo("START_PRESSURE_BELOW_LOW_LOW_THRESHOLD_NOTIFICATION", EventStartEnd.Inizio, EgId.PressioneGasSottoValoreMinimofisicoafuoricampolavoro),
            [43] = new EgId.EInfo("STOP_PRESSURE_BELOW_LOW_LOW_THRESHOLD_NOTIFICATION", EventStartEnd.Fine, EgId.PressioneGasSottoValoreMinimofisicoafuoricampolavoro),
            [44] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [45] = new EgId.EInfo("RESERVED", EventStartEnd.NonDefinito, EgId.Riservato),
            [46] = new EgId.EInfo("EARTHQUAKE_NOTIFICATION", EventStartEnd.NonDefinito, EgId.RilevamentoTerremoto),
            [47] = new EgId.EInfo("VALVE_CLOSED_ALARM_NOTIFICATION", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),
            [48] = new EgId.EInfo("START_PRESSURE_ABOVE_HIGH_THRESHOLD_NOTIFICATION", EventStartEnd.Inizio, EgId.GasPressureAboveMidHighThreshold),
            [49] = new EgId.EInfo("STOP_PRESSURE_ABOVE_HIGH_THRESHOLD_NOTIFICATION", EventStartEnd.Fine, EgId.GasPressureAboveMidHighThreshold),
            [50] = new EgId.EInfo("START_PRESSURE_BELOW_LOW_THRESHOLD_NOTIFICATION", EventStartEnd.Inizio, EgId.GasPressureBelowMidLowThreshold),
            [51] = new EgId.EInfo("STOP_PRESSURE_BELOW_LOW_THRESHOLD_NOTIFICATION", EventStartEnd.Fine, EgId.GasPressureBelowMidLowThreshold),
        };

        /// <summary>
        /// FIORENTINI_SSM_ICON250_LTE  LogSource.metrological   Come documento CodiciEvento.doc fornito da Fiorentini
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> SSM_EventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
         new Dictionary<int, EgId.EInfoBase>()
         {
             [1] = new EgId.EInfo("DEVICE_RESET", EventStartEnd.NonDefinito, EgId.ResetApparato),
             [2] = new EgId.EInfo("RESET_METROLOGIC_LOGBOOK", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici),
             [3] = new EgId.EInfo("RESET_EVENT_LOGBOOK", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiNonMetrologici),
             [10] = new EgId.EInfo("CLOCK_SYNCHRONIZATION_FAILED", EventStartEnd.NonDefinito, EgId.SincroClockFallita),
             [11] = new EgId.EInfo("NON_METROLOGIC_CLOCK_SYNCHRONIZATION", EventStartEnd.NonDefinito, EgId.SincroClockNonMetrologica),
             [12] = new EgId.EInfo("CLOCK_SYNCHRONIZATION", EventStartEnd.NonDefinito, EgId.SincroClockOK),
             [13] = new EgId.EInfo("LOCAL_COMMUNICATION_SESSION_BEGIN", EventStartEnd.Inizio, EgId.ConnessioneLocale),
             [14] = new EgId.EInfo("LOCAL_COMMUNICATION_SESSION_END", EventStartEnd.Fine, EgId.ConnessioneLocale),

             [20] = new EgId.EInfo("MEASURE_ALGORITHM_ERROR_BEGIN", EventStartEnd.Inizio, EgId.AlgoritmoMisurainErrore),
             [21] = new EgId.EInfo("MEASURE_ALGORITHM_ERROR_END", EventStartEnd.Fine, EgId.AlgoritmoMisurainErrore),
             [26] = new EgId.EInfo("METROLOGIC_LOGBOOK_FULL", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
             [27] = new EgId.EInfo("METROLOGIC_LOGBOOK_ALMOST_FULL", EventStartEnd.NonDefinito, EgId.RegistroEventi90),
             [38] = new EgId.EInfo("FLOW_ABOVE_THRESHOLD_BEGIN", EventStartEnd.Inizio, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),                              //Inserito 8/1/2015
             [39] = new EgId.EInfo("FLOW_ABOVE_THRESHOLD_END", EventStartEnd.Fine, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),                                //Inserito 8/1/2015
             [40] = new EgId.EInfo("FLOW_ABOVE_OVERLOAD_THRESHOLD_BEGIN", EventStartEnd.Inizio, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
             [41] = new EgId.EInfo("FLOW_ABOVE_OVERLOAD_THRESHOLD_END", EventStartEnd.Fine, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
             [42] = new EgId.EInfo("REVERSE_FLOW_BEGIN", EventStartEnd.Inizio, EgId.FlussoInversoGas),
             [43] = new EgId.EInfo("REVERSE_FLOW_END", EventStartEnd.Fine, EgId.FlussoInversoGas),
             [44] = new EgId.EInfo("GAS_PRESSURE_ABOVE_UPPER_THRESHOLD_BEGIN", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteAlta),             //Inserito 8/1/2015
             [45] = new EgId.EInfo("GAS_PRESSURE_ABOVE_UPPER_THRESHOLD_END", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteAlta),               //Inserito 8/1/2015
             [46] = new EgId.EInfo("GAS_PRESSURE_BELOW_LOWER_THRESHOLD_BEGIN", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteBassa),           //Inserito 8/1/2015
             [47] = new EgId.EInfo("GAS_PRESSURE_BELOW_LOWER_THRESHOLD_END", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteBassa),             //Inserito 8/1/2015
             [52] = new EgId.EInfo("PRESSURE_READING_ERROR_BEGIN", EventStartEnd.Inizio, EgId.GuastoSensorePressione),                                                                               //Inserito 8/1/2015
             [53] = new EgId.EInfo("PRESSURE_READING_ERROR_END", EventStartEnd.Fine, EgId.GuastoSensorePressione),                                                                                 //Inserito 8/1/2015
             [58] = new EgId.EInfo("GAS_TEMPERATURE_ABOVE_UPPER_THRESHOLD_BEGIN", EventStartEnd.Inizio, EgId.TemperaturaGasSopraValoreMassimo),   //Inserito 8/1/2015
             [59] = new EgId.EInfo("GAS_TEMPERATURE_ABOVE_UPPER_THRESHOLD_END", EventStartEnd.Fine, EgId.TemperaturaGasSopraValoreMassimo),     //Inserito 8/1/2015
             [60] = new EgId.EInfo("GAS_TEMPERATURE_BELOW_LOWER_THRESHOLD_BEGIN", EventStartEnd.Inizio, EgId.TemperaturaGasSottoValoreMinimo), //Inserito 8/1/2015
             [61] = new EgId.EInfo("GAS_TEMPERATURE_BELOW_LOWER_THRESHOLD_END", EventStartEnd.Fine, EgId.TemperaturaGasSottoValoreMinimo),   //Inserito 8/1/2015
             [62] = new EgId.EInfo("TEMPERATURE_READING_ERROR_BEGIN", EventStartEnd.Inizio, EgId.TemperaturaGuasta),                                                                             //Inserito 8/1/2015
             [63] = new EgId.EInfo("TEMPERATURE_READING_ERROR_END", EventStartEnd.Fine, EgId.TemperaturaGuasta),                                                                               //Inserito 8/1/2015
             [66] = new EgId.EInfo("NON_VOLATILE_MEMORY_ERROR", EventStartEnd.NonDefinito, EgId.ErroreMemoria),
             [67] = new EgId.EInfo("UNITS_DEVICE_STATUS_MODIFIED", EventStartEnd.NonDefinito, EgId.StatoUNITSModificato),
             [73] = new EgId.EInfo("MAIN_POWER_SUPPLY_INTERRUPTION_END", EventStartEnd.Fine, EgId.MancanzaAlimentazionePrimaria),                                                  //Inserito 8/1/2015 Modificato 7/6/2017
             [74] = new EgId.EInfo("BATTERY_LEVEL_LESS_THAN_10_PERC_BEGIN", EventStartEnd.Inizio, EgId.AlimentazioneLivelloBatteriaInferioreA10),
             [80] = new EgId.EInfo("TAMPERING_DETECTION_BEGIN", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
             [81] = new EgId.EInfo("TAMPERING_DETECTION_END", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),
             [84] = new EgId.EInfo("REMOTE_COMMUNICATION_MODULE_ERROR", EventStartEnd.NonDefinito, EgId.ErroreModuloComunicazioneRemota),
             [85] = new EgId.EInfo("SERIOUS_SOFTWARE_ERROR", EventStartEnd.NonDefinito, EgId.GraveErroreSoftware),
             [86] = new EgId.EInfo("DST_BEGIN", EventStartEnd.Inizio, EgId.DSTOraLegale),
             [87] = new EgId.EInfo("DST_END", EventStartEnd.Fine, EgId.DSTOraLegale),
             [94] = new EgId.EInfo("BATTERY_CRITICAL_LEVEL_BEGIN", EventStartEnd.Fine, EgId.BatteriaSottoLivelloCritico),
             [96] = new EgId.EInfo("FW_UPGRADE_BEGIN_UPLOAD", EventStartEnd.NonDefinito, EgId.FirmwareInizioAggiornamento),
             [97] = new EgId.EInfo("FW_UPGRADE_ACTIVATION_DATE_SET", EventStartEnd.NonDefinito, EgId.FirmwareDataProg),
             [98] = new EgId.EInfo("FW_UPGRADE_VERIFICATION_SUCCESS", EventStartEnd.NonDefinito, EgId.FirmwareVerificaOK),
             [99] = new EgId.EInfo("FW_UPGRADE_VERIFICATION_FAILURE", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
             [100] = new EgId.EInfo("FW_UPGRADE_ACTIVATION_SUCCESS", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
             [101] = new EgId.EInfo("FW_UPGRADE_ACTIVATION_FAILURE", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneFallita),
             [102] = new EgId.EInfo("VALVE_CLOSURE_DUE_TO_LEAKAGE", EventStartEnd.NonDefinito, EgId.ValveChiusaPerdite),
             [103] = new EgId.EInfo("VALVE_CLOSURE_DUE_TO_POWER_SUPPLY_INTERRUPTION", EventStartEnd.NonDefinito, EgId.ValveChiusaBatteria),
             [104] = new EgId.EInfo("VALVE_CLOSURE_DUE_TO_CRITICAL_BATTERY", EventStartEnd.NonDefinito, EgId.ValveChiusaSottoSoglia),
             [105] = new EgId.EInfo("VALVE_CLOSURE_DUE_TO_MEASURE_ERROR", EventStartEnd.NonDefinito, EgId.ValveChiusaSottoSoglia),
             [107] = new EgId.EInfo("VALVE_CLOSURE_DUE_TO_MISSING_COMMUNICATION", EventStartEnd.NonDefinito, EgId.ValveProbComunicazione),
             [110] = new EgId.EInfo("VALVE_READY_TO_OPEN_BY_COMMAND", EventStartEnd.NonDefinito, EgId.ValveReadyComunicazione),
             [111] = new EgId.EInfo("VALVE_OPENING_WINDOW_BEGIN", EventStartEnd.Inizio, EgId.ValveFinestra),
             [112] = new EgId.EInfo("VALVE_OPENING_WINDOW_END", EventStartEnd.Fine, EgId.ValveFinestra),
             [113] = new EgId.EInfo("VALVE_CLOSED_WITH_LEAKAGE_DETECTED", EventStartEnd.NonDefinito, EgId.ValveChiusaMaPerditePresenti),
             [114] = new EgId.EInfo("VALVE_MOVING_ERROR", EventStartEnd.NonDefinito, EgId.ValveBloccata),
             [129] = new EgId.EInfo("MANAGEMENT_CLIENT_KEY_MODIFICATION", EventStartEnd.NonDefinito, EgId.ModificataManagementClientKey),
             [130] = new EgId.EInfo("INSTALLER_MAINTAINER_CLIENT_KEY_MODIFICATION", EventStartEnd.NonDefinito, EgId.ModificataInstallerMaintenanceClientKey),
             [131] = new EgId.EInfo("LOCAL_CLIENT_KEY_MODIFICATION", EventStartEnd.NonDefinito, EgId.ModificataGuarantorAuthorityClientKey),
             [132] = new EgId.EInfo("HISTORICAL_ARCHIVE_WRITING_ERROR", EventStartEnd.NonDefinito, EgId.AllarmeHardwareSalvataggioDati),
             [152] = new EgId.EInfo("VALVE_PGV_CONFIGURATION_MODIFIED", EventStartEnd.NonDefinito, EgId.ValveConfigModificata),
             [153] = new EgId.EInfo("GAS_DAY_START_TIME_MODIFIED", EventStartEnd.NonDefinito, EgId.OFGModificata),
             [155] = new EgId.EInfo("PUSH_SCHEDULER_1_MODIFIED", EventStartEnd.NonDefinito, EgId.PushScheduler1Modificato),
             [156] = new EgId.EInfo("PUSH_SETUP_1_MODIFIED", EventStartEnd.NonDefinito, EgId.PushSetup1Modificato),
             [157] = new EgId.EInfo("PUSH_SCHEDULER_2_MODIFIED", EventStartEnd.NonDefinito, EgId.PushScheduler2Modificato),
             [158] = new EgId.EInfo("PUSH_SETUP_2_MODIFIED", EventStartEnd.NonDefinito, EgId.PushSetup2Modificato),
             [159] = new EgId.EInfo("PUSH_SCHEDULER_3_MODIFIED", EventStartEnd.NonDefinito, EgId.PushScheduler3Modificato),
             [160] = new EgId.EInfo("PUSH_SETUP_3_MODIFIED", EventStartEnd.NonDefinito, EgId.PushSetup3Modificato),
             [161] = new EgId.EInfo("PUSH_SCHEDULER_4_MODIFIED", EventStartEnd.NonDefinito, EgId.PushScheduler4Modificato),
             [162] = new EgId.EInfo("PUSH_SETUP_4_MODIFIED", EventStartEnd.NonDefinito, EgId.PushSetup4Modificato),
             [163] = new EgId.EInfo("INSTALLER_MAINTAINER_USER_LIST_MODIFIED", EventStartEnd.NonDefinito, EgId.InstallerMaintainerUtentiModificati),
             [164] = new EgId.EInfo("INSTALLER_MAINTAINER_USER_ACTIVATION", EventStartEnd.NonDefinito, EgId.InstallerMaintainerAttivazione),
             [165] = new EgId.EInfo("FRAME_COUNTER_THRESHOLD_MODIFIED", EventStartEnd.NonDefinito, EgId.SoglieFrameCounterModificate),
             [166] = new EgId.EInfo("CLOCK_ATTRIBUTES_SETTING", EventStartEnd.NonDefinito, EgId.PredisposizioniOrologioModificate),
             [168] = new EgId.EInfo("METERING_POINT_IDENTIFIER_MODIFIED", EventStartEnd.NonDefinito, EgId.MeteringPointIdentifierModificato),
             [169] = new EgId.EInfo("BASE_TEMPERATURE_UPDATE", EventStartEnd.NonDefinito, EgId.TemperaturaBaseAggiornata),
             [170] = new EgId.EInfo("FALLBACK_TEMPERATURE_UPDATE", EventStartEnd.NonDefinito, EgId.TemperaturaRimpiazzoAggiornata),
             [171] = new EgId.EInfo("REMOTE_CONNECTION_START", EventStartEnd.Inizio, EgId.ConnessioneRemota),                                                                       //GW 6.4.14.6.2
             [172] = new EgId.EInfo("REMOTE_CONNECTION_END", EventStartEnd.Fine, EgId.ConnessioneRemota),                                                                         //GW 6.4.14.6.2
             [173] = new EgId.EInfo("REMOTE_CONNECTION_TIMEOUT", EventStartEnd.Fine, EgId.TimeoutConnessioneRemota),                                                         //GW 6.4.14.6.2
             [174] = new EgId.EInfo("MANTEINER_TIME_WINDOW_ERROR", EventStartEnd.NonDefinito, EgId.FinestraManutenzioneFallimentoGuastoHardware), //GW 6.4.14.6.2
             [175] = new EgId.EInfo("MANTEINER_TIME_WINDOW_ERROR", EventStartEnd.NonDefinito, EgId.FinestraManutenzioneFallimentoGuastoSoftware), //GW 6.4.14.6.2
             [176] = new EgId.EInfo("MANTEINER_TIME_WINDOW_START", EventStartEnd.Inizio, EgId.FinestraManutenzione),                                                              //GW 6.4.14.6.2
             [177] = new EgId.EInfo("MANTEINER_TIME_WINDOW_END", EventStartEnd.Fine, EgId.FinestraManutenzione),                                                                //GW 6.4.14.6.2
             [179] = new EgId.EInfo("VALVE_CLOSURE_DUE_TO_TAMPERING", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),        //FAQ
             [181] = new EgId.EInfo("INSTALLER_MAINTAINER_CLIENT_DISABLED", EventStartEnd.NonDefinito, EgId.AssociazioneInstallerMaintaner),
             [193] = new EgId.EInfo("FWUPGRADE_LOGBOOK_FULL", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
             [200] = new EgId.EInfo("VALVE_OPEN", EventStartEnd.NonDefinito, EgId.ValveApertura),
             [201] = new EgId.EInfo("VALVE_CLOSURE_DUE_TO_SCHEDULER", EventStartEnd.NonDefinito, EgId.ValveChiusaScheduler),

             [220] = new EgId.EInfo("DEVICE_RESET_BY_WATCHDOG", EventStartEnd.NonDefinito, EgId.ResetApparato),
             [221] = new EgId.EInfo("DEVICE_RESET_BY_SW_ERROR", EventStartEnd.NonDefinito, EgId.ResetApparato),
             [222] = new EgId.EInfo("DEVICE_RESET_BY_UNKNOWN_CAUSE", EventStartEnd.NonDefinito, EgId.ResetApparato),

             [223] = new EgId.EInfo("EARTHQUAKE_DETECTED", EventStartEnd.NonDefinito, EgId.RilevamentoTerremoto),
             [224] = new EgId.EInfo("VALVE_CLOSURE_DUE_TO_ALARM", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),
             [225] = new EgId.EInfo("AIR_IN_GAS_PIPE_ALARM_BEGIN", EventStartEnd.Inizio, EgId.RilevamentoAria),
             [226] = new EgId.EInfo("AIR_IN_GAS_PIPE_ALARM_END", EventStartEnd.Fine, EgId.RilevamentoAria),

             [228] = new EgId.EInfo("EARTHQUAKE_I2C_FAILURE", EventStartEnd.NonDefinito, EgId.ErroreSensore),

             [233] = new EgId.EInfo("GAS_PRESSURE_ABOVE_MID_UP_THRESHOLD_BEGIN", EventStartEnd.Inizio, EgId.GasPressureAboveMidHighThreshold),
             [234] = new EgId.EInfo("GAS_PRESSURE_ABOVE_MID_UP_THRESHOLD_END", EventStartEnd.Fine, EgId.GasPressureAboveMidHighThreshold),
             [235] = new EgId.EInfo("GAS_PRESSURE_BELOW_MID_LOW_THRESHOLD_BEGIN", EventStartEnd.Inizio, EgId.GasPressureBelowMidLowThreshold),
             [236] = new EgId.EInfo("GAS_PRESSURE_BELOW_MID_LOW_THRESHOLD_END", EventStartEnd.Fine, EgId.GasPressureBelowMidLowThreshold),
             [237] = new EgId.EInfo("COMM_BATTERY_LEVEL_LESS_THAN_10_PERC_BEGIN", EventStartEnd.Inizio, EgId.AlimentazioneLivelloBatteriaInferioreA10),
             [238] = new EgId.EInfo("COMM_BATTERY_LEVEL_LESS_THAN_10_PERC_END", EventStartEnd.Fine, EgId.AlimentazioneLivelloBatteriaInferioreA10),
             [239] = new EgId.EInfo("COMM_BATTERY_CRITICAL_LEVEL_BEGIN", EventStartEnd.Inizio, EgId.BatteriaSottoLivelloCritico),
             [240] = new EgId.EInfo("COMM_BATTERY_CRITICAL_LEVEL_END", EventStartEnd.Fine, EgId.BatteriaSottoLivelloCritico),
             [244] = new EgId.EInfo("COMM_MODULE_REPLACEMENT", EventStartEnd.NonDefinito, EgId.CommunicationModuleReplacement),
             [245] = new EgId.EInfo("DIAGNOSTIC_RESET_OCCURED", EventStartEnd.NonDefinito, EgId.DiagnosticRegisterReset),
             [246] = new EgId.EInfo("AMBIENT_TEMPERATURE_OUT_OF_RANGE_BEGIN", EventStartEnd.Inizio, EgId.AmbientalTemperatureOutOfRange),
             [247] = new EgId.EInfo("AMBIENT_TEMPERATURE_OUT_OF_RANGE_END", EventStartEnd.Fine, EgId.AmbientalTemperatureOutOfRange),
         });

        /// <summary>
        /// AEM_GSM_UNITS
        /// </summary>
        public static readonly Dictionary<int, EgId.EInfoBase> Aem_EventDescription = new Dictionary<int, EgId.EInfoBase>()
        {
            { 1, new EgId.EInfoBase("Coperchio superiore aperto", EventStartEnd.Inizio) },
            { 2, new EgId.EInfoBase("Coperchio inferiore aperto", EventStartEnd.Inizio) },
            { 3, new EgId.EInfoBase("Flusso invertito", EventStartEnd.Inizio) },
            { 4, new EgId.EInfoBase("Portata superiore al valore di 7200 litri/ora", EventStartEnd.Inizio) },
            { 5, new EgId.EInfoBase("Temperatura sopra a +55° Celsius", EventStartEnd.Inizio) },
            { 6, new EgId.EInfoBase("Temperatura sotto a -25° Celsius", EventStartEnd.Inizio) },
            { 7, new EgId.EInfoBase("Fallimento tentativo apertura valvola", EventStartEnd.Inizio) },
            { 8, new EgId.EInfoBase("Fallimento tentativo chiusura valvola", EventStartEnd.Inizio) },
            { 9, new EgId.EInfo("Database corrotto", EventStartEnd.Inizio, EgId.DBCorrotto) },
            { 10, new EgId.EInfoBase("Errore nel calcolo del volume", EventStartEnd.Inizio) },
            { 11, new EgId.EInfoBase("Orologio interno non sincronizzato", EventStartEnd.Inizio) },
            { 12, new EgId.EInfo("Buffer eventi pieno", EventStartEnd.Inizio, EgId.RegistroEventiPieno) },
            { 13, new EgId.EInfoBase("Allarme generico", EventStartEnd.Inizio) },
            { 14, new EgId.EInfo("Buffer eventi 90% pieno", EventStartEnd.Inizio, EgId.RegistroEventi90) },
            { 15, new EgId.EInfoBase("Batteria 90% consumata", EventStartEnd.Inizio) },
            { 16, new EgId.EInfoBase("No batteria", EventStartEnd.Inizio) },
            { 17, new EgId.EInfoBase("Fallimento del sensore US", EventStartEnd.Inizio) },
            { 18, new EgId.EInfoBase("Voltaggio sotto 3.3 V", EventStartEnd.Inizio) },
            { 19, new EgId.EInfoBase("Errore sensore di temperatura", EventStartEnd.Inizio) },
            { 20, new EgId.EInfoBase("Portata superiore al valore nominale", EventStartEnd.Inizio) },
            { 21, new EgId.EInfoBase("Portata superiore al valore massimo di 7200 litri/ora", EventStartEnd.Inizio) },
            { 22, new EgId.EInfoBase("Temperatura sotto a -25° Celsius", EventStartEnd.Inizio) },
            { 23, new EgId.EInfoBase("Temperatura sopra a +55° Celsius", EventStartEnd.Inizio) },
            { 24, new EgId.EInfoBase("Coperchio superiore aperto", EventStartEnd.Fine) },
            { 25, new EgId.EInfoBase("Coperchio inferiore aperto", EventStartEnd.Fine) },
            { 26, new EgId.EInfoBase("Flusso invertito", EventStartEnd.Fine) },
            { 27, new EgId.EInfoBase("Portata superiore al valore di 7200 litri/ora", EventStartEnd.Fine) },
            { 28, new EgId.EInfoBase("Temperatura sopra a +55° Celsius", EventStartEnd.Fine) },
            { 29, new EgId.EInfoBase("Temperatura sotto a -25° Celsius", EventStartEnd.Fine) },
            { 30, new EgId.EInfoBase("Fallimento tentativo apertura valvola", EventStartEnd.Fine) },
            { 31, new EgId.EInfoBase("Fallimento tentativo chiusura valvola", EventStartEnd.Fine) },
            { 32, new EgId.EInfoBase("Database corrotto", EventStartEnd.Fine) },
            { 33, new EgId.EInfoBase("Errore nel calcolo del volume", EventStartEnd.Fine) },
            { 34, new EgId.EInfoBase("Orologio interno non sincronizzato", EventStartEnd.Fine) },
            { 35, new EgId.EInfo("Buffer eventi pieno", EventStartEnd.Fine, EgId.RegistroEventiPieno) },
            { 36, new EgId.EInfoBase("Allarme generico", EventStartEnd.Fine) },
            { 37, new EgId.EInfo("Buffer evento 90% pieno", EventStartEnd.Fine, EgId.RegistroEventi90) },
            { 38, new EgId.EInfoBase("Batteria 90% consumata", EventStartEnd.Fine) },
            { 39, new EgId.EInfoBase("No batteria", EventStartEnd.Fine) },
            { 40, new EgId.EInfoBase("Fallimento del sensore US", EventStartEnd.Fine) },
            { 41, new EgId.EInfoBase("Voltaggio sotto 3.3 V", EventStartEnd.Fine) },
            { 42, new EgId.EInfoBase("Errore sensore di temperatura", EventStartEnd.Fine) },
            { 43, new EgId.EInfoBase("Portata superiore al valore nominale", EventStartEnd.Fine) },
            { 44, new EgId.EInfoBase("Portata superiore al valore massimo di 7200 litri/ora", EventStartEnd.Fine) },
            { 45, new EgId.EInfoBase("Temperatura sotto a -25° Celsius", EventStartEnd.Fine) },
            { 46, new EgId.EInfoBase("Temperatura sopra a +55° Celsius", EventStartEnd.Fine) },
            { 47, new EgId.EInfoBase("Re sincronizzazione dell’orologio", EventStartEnd.NonDefinito) },
            { 48, new EgId.EInfoBase("Temperatura base", EventStartEnd.NonDefinito) },
            { 49, new EgId.EInfoBase("Pressione base", EventStartEnd.NonDefinito) },
            { 50, new EgId.EInfoBase("Pressione di lavoro", EventStartEnd.NonDefinito) },
            { 51, new EgId.EInfoBase("Chiusura valvola", EventStartEnd.NonDefinito) },
            { 52, new EgId.EInfoBase("Apertura valvola", EventStartEnd.NonDefinito) },
            { 53, new EgId.EInfoBase("Autorizzazione per il funzionamento della valvola", EventStartEnd.NonDefinito) },
            { 54, new EgId.EInfoBase("Gas giornaliero", EventStartEnd.NonDefinito) },
            { 55, new EgId.EInfoBase("Piano tariffario", EventStartEnd.NonDefinito) },
            { 56, new EgId.EInfoBase("Cambio dello stato del misuratore in modalità servizio", EventStartEnd.NonDefinito) },
            { 57, new EgId.EInfoBase("Cambio dello stato del misuratore in modalità normale", EventStartEnd.NonDefinito) },
            { 58, new EgId.EInfoBase("Errore nella re sincronizzazione dell’orologio", EventStartEnd.Errore) },
            { 59, new EgId.EInfoBase("Errore temperatura base", EventStartEnd.Errore) },
            { 60, new EgId.EInfoBase("Errore pressione base", EventStartEnd.Errore) },
            { 61, new EgId.EInfoBase("Errore pressione di lavoro", EventStartEnd.Errore) },
            { 62, new EgId.EInfoBase("Errore chiusura valvola", EventStartEnd.Errore) },
            { 63, new EgId.EInfoBase("Errore apertura valvola", EventStartEnd.Errore) },
            { 64, new EgId.EInfoBase("Errore autorizzazione per il funzionamento della valvola", EventStartEnd.Errore) },
            { 65, new EgId.EInfoBase("Errore gas giornaliero", EventStartEnd.Errore) },
            { 66, new EgId.EInfoBase("Errore piano tariffario", EventStartEnd.Errore) },
            { 67, new EgId.EInfoBase("Errore cambio dello stato del misuratore in modalità servizio", EventStartEnd.Errore) },
            { 68, new EgId.EInfoBase("Errore cambio dello stato del misuratore in modalità normale", EventStartEnd.Errore) },
            { 69, new EgId.EInfoBase("Tentativo di accesso del DLMS con una password errata", EventStartEnd.Errore) },
            { 70, new EgId.EInfoBase("Firmware della scheda di comunicazione aggiornato", EventStartEnd.NonDefinito) }
        };

        /// <summary>
        /// AEM_GSM
        /// </summary>
        public static readonly Dictionary<int, EgId.EInfoBase> StandardAEM_EventDescription = new Dictionary<int, EgId.EInfoBase>()
        {
            { 1, new EgId.EInfoBase("Coperchio superiore aperto", EventStartEnd.Inizio) },
            { 2, new EgId.EInfoBase("Coperchio inferiore aperto", EventStartEnd.Inizio) },
            { 3, new EgId.EInfoBase("Flusso invertito", EventStartEnd.Inizio) },
            { 4, new EgId.EInfoBase("Portata superiore al valore di 7200 litri/ora", EventStartEnd.Inizio) },
            { 5, new EgId.EInfoBase("Temperatura sopra a +55° Celsius", EventStartEnd.Inizio) },
            { 6, new EgId.EInfoBase("Temperatura sotto a -25° Celsius", EventStartEnd.Inizio) },
            { 7, new EgId.EInfoBase("Fallimento tentativo apertura valvola", EventStartEnd.Inizio) },
            { 8, new EgId.EInfoBase("Fallimento tentativo chiusura valvola", EventStartEnd.Inizio) },
            { 9, new EgId.EInfo("Database corrotto", EventStartEnd.Inizio, EgId.DBCorrotto) },
            { 10, new EgId.EInfoBase("Errore nel calcolo del volume", EventStartEnd.Inizio) },
            { 11, new EgId.EInfoBase("Orologio interno non sincronizzato", EventStartEnd.Inizio) },
            { 12, new EgId.EInfo("Buffer eventi pieno", EventStartEnd.Inizio, EgId.RegistroEventiPieno) },
            { 13, new EgId.EInfoBase("Allarme generico", EventStartEnd.Inizio) },
            { 14, new EgId.EInfo("Buffer eventi 90% pieno", EventStartEnd.Inizio, EgId.RegistroEventi90) },
            { 15, new EgId.EInfoBase("Batteria 90% consumata", EventStartEnd.Inizio) },
            { 16, new EgId.EInfoBase("No batteria", EventStartEnd.Inizio) },
            { 17, new EgId.EInfoBase("Fallimento del sensore US", EventStartEnd.Inizio) },
            { 18, new EgId.EInfoBase("Voltaggio sotto 3.3 V", EventStartEnd.Inizio) },
            { 19, new EgId.EInfoBase("Errore sensore di temperatura", EventStartEnd.Inizio) },
            { 20, new EgId.EInfoBase("Portata superiore al valore nominale", EventStartEnd.Inizio) },
            { 21, new EgId.EInfoBase("Portata superiore al valore massimo di 7200 litri/ora", EventStartEnd.Inizio) },
            { 22, new EgId.EInfoBase("Temperatura sotto a -25° Celsius", EventStartEnd.Inizio) },
            { 23, new EgId.EInfoBase("Temperatura sopra a +55° Celsius", EventStartEnd.Inizio) },
            { 24, new EgId.EInfoBase("Coperchio superiore aperto", EventStartEnd.Fine) },
            { 25, new EgId.EInfoBase("Coperchio inferiore aperto", EventStartEnd.Fine) },
            { 26, new EgId.EInfoBase("Flusso invertito", EventStartEnd.Fine) },
            { 27, new EgId.EInfoBase("Portata superiore al valore di 7200 litri/ora", EventStartEnd.Fine) },
            { 28, new EgId.EInfoBase("Temperatura sopra a +55° Celsius", EventStartEnd.Fine) },
            { 29, new EgId.EInfoBase("Temperatura sotto a -25° Celsius", EventStartEnd.Fine) },
            { 30, new EgId.EInfoBase("Fallimento tentativo apertura valvola", EventStartEnd.Fine) },
            { 31, new EgId.EInfoBase("Fallimento tentativo chiusura valvola", EventStartEnd.Fine) },
            { 32, new EgId.EInfoBase("Database corrotto", EventStartEnd.Fine) },
            { 33, new EgId.EInfoBase("Errore nel calcolo del volume", EventStartEnd.Fine) },
            { 34, new EgId.EInfoBase("Orologio interno non sincronizzato", EventStartEnd.Fine) },
            { 35, new EgId.EInfo("Buffer eventi pieno", EventStartEnd.Fine, EgId.RegistroEventiPieno) },
            { 36, new EgId.EInfoBase("Allarme generico", EventStartEnd.Fine) },
            { 37, new EgId.EInfo("Buffer evento 90% pieno", EventStartEnd.Fine, EgId.RegistroEventi90) },
            { 38, new EgId.EInfoBase("Batteria 90% consumata", EventStartEnd.Fine) },
            { 39, new EgId.EInfoBase("No batteria", EventStartEnd.Fine) },
            { 40, new EgId.EInfoBase("Fallimento del sensore US", EventStartEnd.Fine) },
            { 41, new EgId.EInfoBase("Voltaggio sotto 3.3 V", EventStartEnd.Fine) },
            { 42, new EgId.EInfoBase("Errore sensore di temperatura", EventStartEnd.Fine) },
            { 43, new EgId.EInfoBase("Portata superiore al valore nominale", EventStartEnd.Fine) },
            { 44, new EgId.EInfoBase("Portata superiore al valore massimo di 7200 litri/ora", EventStartEnd.Fine) },
            { 45, new EgId.EInfoBase("Temperatura sotto a -25° Celsius", EventStartEnd.Fine) },
            { 46, new EgId.EInfoBase("Temperatura sopra a +55° Celsius", EventStartEnd.Fine) },
            { 47, new EgId.EInfoBase("Re sincronizzazione dell’orologio", EventStartEnd.NonDefinito) },
            { 48, new EgId.EInfoBase("Temperatura base", EventStartEnd.NonDefinito) },
            { 49, new EgId.EInfoBase("Pressione base", EventStartEnd.NonDefinito) },
            { 50, new EgId.EInfoBase("Pressione di lavoro", EventStartEnd.NonDefinito) },
            { 51, new EgId.EInfoBase("Chiusura valvola", EventStartEnd.NonDefinito) },
            { 52, new EgId.EInfoBase("Apertura valvola", EventStartEnd.NonDefinito) },
            { 53, new EgId.EInfoBase("Autorizzazione per il funzionamento della valvola", EventStartEnd.NonDefinito) },
            { 54, new EgId.EInfoBase("Gas giornaliero", EventStartEnd.NonDefinito) },
            { 55, new EgId.EInfoBase("Piano tariffario", EventStartEnd.NonDefinito) },
            { 56, new EgId.EInfoBase("Cambio dello stato del misuratore in modalità servizio", EventStartEnd.NonDefinito) },
            { 57, new EgId.EInfoBase("Cambio dello stato del misuratore in modalità normale", EventStartEnd.NonDefinito) },
            { 58, new EgId.EInfoBase("Errore nella re sincronizzazione dell’orologio", EventStartEnd.Errore) },
            { 59, new EgId.EInfoBase("Errore temperatura base", EventStartEnd.Errore) },
            { 60, new EgId.EInfoBase("Errore pressione base", EventStartEnd.Errore) },
            { 61, new EgId.EInfoBase("Errore pressione di lavoro", EventStartEnd.Errore) },
            { 62, new EgId.EInfoBase("Errore chiusura valvola", EventStartEnd.Errore) },
            { 63, new EgId.EInfoBase("Errore apertura valvola", EventStartEnd.Errore) },
            { 64, new EgId.EInfoBase("Errore autorizzazione per il funzionamento della valvola", EventStartEnd.Errore) },
            { 65, new EgId.EInfoBase("Errore gas giornaliero", EventStartEnd.Errore) },
            { 66, new EgId.EInfoBase("Errore piano tariffario", EventStartEnd.Errore) },
            { 67, new EgId.EInfoBase("Errore cambio dello stato del misuratore in modalità servizio", EventStartEnd.Errore) },
            { 68, new EgId.EInfoBase("Errore cambio dello stato del misuratore in modalità normale", EventStartEnd.Errore) },
            { 69, new EgId.EInfoBase("Tentativo di accesso del DLMS con una password errata", EventStartEnd.Errore) },
            { 70, new EgId.EInfoBase("Firmware della scheda di comunicazione aggiornato", EventStartEnd.NonDefinito) }
        };

        /// <summary>
        /// EDMI_PP4
        /// </summary>
        public static readonly Dictionary<int, EgId.EInfoBase> Edmi_EventDescription = new Dictionary<int, EgId.EInfoBase>()
        {
            {0x00, new EgId.EInfoBase("Fatal Error", EventStartEnd.NonDefinito) },
            {0x01, new EgId.EInfoBase("The EFA log has been erased", EventStartEnd.NonDefinito) },
            {0x02, new EgId.EInfoBase("The EFA latched events have been cleared", EventStartEnd.NonDefinito) },
            {0x03, new EgId.EInfoBase("The configuration dataflash failed to be initialised", EventStartEnd.NonDefinito) },
            {0x04, new EgId.EInfoBase("The power monitoring dataflash failed to be initialised", EventStartEnd.NonDefinito) },
            {0x05, new EgId.EInfoBase("The power monitor data failed to be updated", EventStartEnd.NonDefinito) },
            {0x06, new EgId.EInfoBase("A new battery was successfully installed and the data reset", EventStartEnd.NonDefinito) },
            {0x07, new EgId.EInfoBase("The power monitor data failed to be reset when the battery was installed", EventStartEnd.NonDefinito) },
            {0x08, new EgId.EInfoBase("The hardware self test event executed", EventStartEnd.NonDefinito) },
            {0x09, new EgId.EInfoBase("Failed to write the system status", EventStartEnd.NonDefinito) },
            {0x0A, new EgId.EInfoBase("Failed to read the system status", EventStartEnd.NonDefinito) },
            {0x0B, new EgId.EInfoBase("Failed to write the commissioning status", EventStartEnd.NonDefinito) },
            {0x0C, new EgId.EInfoBase("Failed to read the commissioning status", EventStartEnd.NonDefinito) },
            {0x0D, new EgId.EInfoBase("Power On Reset", EventStartEnd.NonDefinito) },
            {0x0E, new EgId.EInfoBase("Software Reset", EventStartEnd.NonDefinito) },
            {0x0F, new EgId.EInfoBase("Watchdog Reset", EventStartEnd.NonDefinito) },
            {0x10, new EgId.EInfoBase("Unknown Reset", EventStartEnd.NonDefinito) },
            {0x11, new EgId.EInfoBase("Firmware upgrade completed", EventStartEnd.NonDefinito) },
            {0x12, new EgId.EInfoBase("Failed to set the RTC alarm", EventStartEnd.NonDefinito) },
            {0x13, new EgId.EInfoBase("Failed to start the system controller connect timer", EventStartEnd.NonDefinito) },
            {0x14, new EgId.EInfoBase("Failed to stop the system controller connect timer", EventStartEnd.NonDefinito) },
            {0x15, new EgId.EInfoBase("Failed to start the system controller OK timer", EventStartEnd.NonDefinito) },
            {0x16, new EgId.EInfoBase("Failed to stop the system controller OK timer", EventStartEnd.NonDefinito) },
            {0x17, new EgId.EInfoBase("Failed to process a keypress event", EventStartEnd.NonDefinito) },
            {0x18, new EgId.EInfoBase("Failed to write the datalog", EventStartEnd.NonDefinito) },
            {0x19, new EgId.EInfoBase("Module tamper", EventStartEnd.Inizio) },
            {0x1A, new EgId.EInfoBase("Module tamper", EventStartEnd.Fine) },
            {0x1B, new EgId.EInfoBase("Battery tamper", EventStartEnd.Inizio) },
            {0x1C, new EgId.EInfoBase("Battery tamper", EventStartEnd.Fine) },
            {0x1D, new EgId.EInfoBase("Reverted to factory default image", EventStartEnd.NonDefinito) },
            {0x1E, new EgId.EInfoBase("Failed to read the bootloader data", EventStartEnd.NonDefinito) },
            {0x1F, new EgId.EInfoBase("Failed to write the bootloader data", EventStartEnd.NonDefinito) },
            {0x20, new EgId.EInfoBase("No valid configuration is available in dataflash so the default configuration is being used", EventStartEnd.NonDefinito) },
            {0x21, new EgId.EInfoBase("Module task failed to allocate an event", EventStartEnd.NonDefinito) },
            {0x22, new EgId.EInfoBase("Module task started", EventStartEnd.NonDefinito) },
            {0x23, new EgId.EInfoBase("Module task shut down", EventStartEnd.NonDefinito) },
            {0x24, new EgId.EInfoBase("Module task idle timeout", EventStartEnd.NonDefinito) },
            {0x25, new EgId.EInfoBase("Module task failed to obtain configuration", EventStartEnd.NonDefinito) },
            {0x26, new EgId.EInfoBase("Module task failed to obtain serial number", EventStartEnd.NonDefinito) },
            {0x27, new EgId.EInfoBase("Protocol task has no server address", EventStartEnd.NonDefinito) },
            {0x28, new EgId.EInfoBase("Protocol task started", EventStartEnd.NonDefinito) },
            {0x29, new EgId.EInfoBase("Protocol task shutdown", EventStartEnd.NonDefinito) },
            {0x2A, new EgId.EInfoBase("Protocol task failed to allocate an event", EventStartEnd.NonDefinito) },
            {0x2B, new EgId.EInfoBase("Valve closed", EventStartEnd.NonDefinito) },
            {0x2C, new EgId.EInfoBase("Valve opening pending key press confirmation", EventStartEnd.NonDefinito) },
            {0x2D, new EgId.EInfoBase("A pending opening of the valve has been cancelled", EventStartEnd.NonDefinito) },
            {0x2E, new EgId.EInfoBase("Valve opened", EventStartEnd.NonDefinito) },
            {0x2F, new EgId.EInfoBase("A firmware download was rejected because the firmware download log is full", EventStartEnd.NonDefinito) },
            {0x30, new EgId.EInfoBase("A firmware image has been successfully downloaded", EventStartEnd.NonDefinito) },
            {0x31, new EgId.EInfoBase("A firmware image has been downloaded but its CRC check failed", EventStartEnd.NonDefinito) },
            {0x32, new EgId.EInfoBase("The firmware download log has been filled", EventStartEnd.NonDefinito) },
            {0x33, new EgId.EInfoBase("An attempt to apply an update firmware image failed because the firmware download log is full", EventStartEnd.NonDefinito) },
            {0x34, new EgId.EInfoBase("Module task has registered with a provider", EventStartEnd.NonDefinito) },
            {0x35, new EgId.EInfoBase("Current GSM cell does not support GPRS", EventStartEnd.NonDefinito) },
            {0x36, new EgId.EInfoBase("A small adjustment has been made to the RTC time", EventStartEnd.NonDefinito) },
            {0x37, new EgId.EInfoBase("A large adjustment has been made to the RTC time", EventStartEnd.NonDefinito) },
            {0x38, new EgId.EInfoBase("The GSM network survey and selection has started", EventStartEnd.NonDefinito) },
            {0x39, new EgId.EInfoBase("A manual network selection was initiated", EventStartEnd.NonDefinito) },
            {0x3A, new EgId.EInfoBase("An automatic network selection was initiated", EventStartEnd.NonDefinito) },
            {0x3B, new EgId.EInfoBase("The current network has been selected to be used", EventStartEnd.NonDefinito) },
            {0x3C, new EgId.EInfoBase("The module failed to register or the current cell does not support GPRS", EventStartEnd.NonDefinito) },
            {0x3D, new EgId.EInfoBase("The module failed to register with any network successfully", EventStartEnd.NonDefinito) },
            {0x3E, new EgId.EInfoBase("The GSM network survey and selection has completed", EventStartEnd.NonDefinito) },
            {0x3F, new EgId.EInfoBase("A valid entry was added to the network survey data", EventStartEnd.NonDefinito) },
            {0x40, new EgId.EInfoBase("Local Network task started", EventStartEnd.NonDefinito) },
            {0x41, new EgId.EInfoBase("Local Network task shut down", EventStartEnd.NonDefinito) },
            {0x42, new EgId.EInfoBase("Local Network task idle timeout", EventStartEnd.NonDefinito) },
            {0x43, new EgId.EInfoBase("Local Network task failed to obtain configuration", EventStartEnd.NonDefinito) },
            {0x44, new EgId.EInfoBase("Local Network module failed to startup", EventStartEnd.NonDefinito) },
            {0x45, new EgId.EInfoBase("Remote Comms module failed to startup", EventStartEnd.NonDefinito) },
            {0x46, new EgId.EInfoBase("Remote Comms module was reset by the meter", EventStartEnd.NonDefinito) },
            {0x47, new EgId.EInfoBase("Active payment configuration could not be read from dataflash", EventStartEnd.NonDefinito) },
            {0x48, new EgId.EInfoBase("Local Network failure discovering the mirror", EventStartEnd.NonDefinito) },
            {0x49, new EgId.EInfoBase("Local Network timeout when requesting the mirror", EventStartEnd.NonDefinito) },
            {0x4A, new EgId.EInfoBase("Local Network failure when requesting the mirror", EventStartEnd.NonDefinito) },
            {0x4B, new EgId.EInfoBase("Local Network not configured", EventStartEnd.NonDefinito) },
            {0x4C, new EgId.EInfoBase("Local Network not available", EventStartEnd.NonDefinito) },
            {0x4D, new EgId.EInfoBase("Remote comms not configured", EventStartEnd.NonDefinito) },
            {0x4E, new EgId.EInfoBase("Local Network task not available", EventStartEnd.NonDefinito) },
            {0x4F, new EgId.EInfoBase("An invalid set of live payment data was discovered in the live payment data flash loop", EventStartEnd.NonDefinito) },
            {0x50, new EgId.EInfoBase("The live payment data has been set to initial values as the live payment data flash loop contains no valid data", EventStartEnd.NonDefinito) },
            {0x51, new EgId.EInfoBase("A passive configuration object was activated", EventStartEnd.NonDefinito) },
            {0x52, new EgId.EInfoBase("Local Network error", EventStartEnd.NonDefinito) },
            {0x53, new EgId.EInfoBase("The meter has been switched off as it was on too long", EventStartEnd.NonDefinito) },
            {0x54, new EgId.EInfoBase("A requested valve operation could not be carried out as another valve operation is ongoing", EventStartEnd.NonDefinito) },
            {0x55, new EgId.EInfoBase("A TOU rate has been activated", EventStartEnd.NonDefinito) },
            {0x56, new EgId.EInfoBase("A billing log capture has been carried out", EventStartEnd.NonDefinito) },
            {0x57, new EgId.EInfoBase("The gas temperature measured is above the valid range", EventStartEnd.NonDefinito) },
            {0x58, new EgId.EInfoBase("The gas temperature measured is below the valid range", EventStartEnd.NonDefinito) },
            {0x59, new EgId.EInfoBase("The gas temperature measurement failed", EventStartEnd.NonDefinito) },
            {0x5A, new EgId.EInfoBase("The gas temperature measurement was successful", EventStartEnd.NonDefinito) },
            {0x5B, new EgId.EInfoBase("The event log has been reset", EventStartEnd.NonDefinito) },
            {0x5C, new EgId.EInfoBase("A short code has been read", EventStartEnd.NonDefinito) },
            {0x5D, new EgId.EInfoBase("A short code has been written", EventStartEnd.NonDefinito) },
            {0x5E, new EgId.EInfoBase("The shadow configuration has been reset to be synchronised with the active configuration", EventStartEnd.NonDefinito) },
            {0x5F, new EgId.EInfoBase("The shadow configuration has been applied updating the active configuration", EventStartEnd.NonDefinito) },
            {0x60, new EgId.EInfoBase("An unsuccessful attempt to apply the shadow configuration has been made", EventStartEnd.NonDefinito) },
            {0x61, new EgId.EInfo("Clock synchronisation has been initiated", EventStartEnd.NonDefinito, EgId.SincroClockOK) },
            {0x62, new EgId.EInfo("The clock is synchronised and no adjustment to the RTC time is necessary", EventStartEnd.NonDefinito, EgId.SincroClockNonNecessaria) },
            {0x63, new EgId.EInfoBase("The meters balance has been adjusted", EventStartEnd.NonDefinito) },
            {0x64, new EgId.EInfoBase("The event log has been read", EventStartEnd.NonDefinito) },
            {0x65, new EgId.EInfoBase("The EFA log has been read", EventStartEnd.NonDefinito) },
            {0x66, new EgId.EInfoBase("The daily profile log has been read", EventStartEnd.NonDefinito) },
            {0x67, new EgId.EInfoBase("The billing log has been read", EventStartEnd.NonDefinito) },
            {0x68, new EgId.EInfoBase("The metrological event log has been read", EventStartEnd.NonDefinito) },
            {0x69, new EgId.EInfoBase("The load survey log has been read", EventStartEnd.NonDefinito) },
            {0x6A, new EgId.EInfoBase("A firmware update has been started", EventStartEnd.NonDefinito) },
            {0x6B, new EgId.EInfoBase("An error occurred during the enrolment process", EventStartEnd.NonDefinito) },
            {0x6C, new EgId.EInfoBase("An error occurred reading the encryption keys from flash", EventStartEnd.NonDefinito) }
        };

        /// <summary>
        /// EDMI_NBIOT
        /// </summary>
        public readonly static Dictionary<int, EgId.EInfoBase> Edmi_Nbiot_EventDescription = new Dictionary<int, EgId.EInfoBase>()
        {
            [1] = new EgId.EInfo("EFA_LOG_ERASED", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [2] = new EgId.EInfo("EFA_LATCHED_CLEARED", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [3] = new EgId.EInfo("CONFIG_INIT_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [4] = new EgId.EInfo("POWERMON_INIT_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [5] = new EgId.EInfo("POWERMON_UPDATE_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [6] = new EgId.EInfo("POWERMON_NEW_BATTERY_OK", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [7] = new EgId.EInfo("POWERMON_NEW_BATTERY_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [8] = new EgId.EInfo("HW_SELF_TEST", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [9] = new EgId.EInfo("SYSCTL_SYSTEM_WRITE_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [10] = new EgId.EInfo("SYSCTL_SYSTEM_READ_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [11] = new EgId.EInfo("SYSCTL_COMMISSIONING_WRITE_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [12] = new EgId.EInfo("SYSCTL_COMMISSIONING_READ_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [13] = new EgId.EInfo("SYSCTL_POWER_ON_RESET", EventStartEnd.NonDefinito, EgId.ResetApparato),
            [14] = new EgId.EInfo("SYSCTL_SOFTWARE_RESET", EventStartEnd.NonDefinito, EgId.ResetApparato),
            [15] = new EgId.EInfo("SYSCTL_WATCHDOG_RESET", EventStartEnd.NonDefinito, EgId.ResetApparato),
            [16] = new EgId.EInfo("SYSCTL_UNKNOWN_RESET", EventStartEnd.NonDefinito, EgId.ResetApparato),
            [17] = new EgId.EInfo("SYSCTL_FIRMWARE_UPGRADE_DONE", EventStartEnd.NonDefinito, EgId.FirmwareAggiornato),
            [18] = new EgId.EInfo("SYSCTL_RTC_ALARM_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [19] = new EgId.EInfo("SYSCTL_CONNECT_TIMER_START_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [20] = new EgId.EInfo("SYSCTL_CONNECT_TIMER_STOP_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [21] = new EgId.EInfo("SYSCTL_OK_TIMER_START_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [22] = new EgId.EInfo("SYSCTL_OK_TIMER_STOP_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [23] = new EgId.EInfo("SYSCTL_KEYPRESS_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [24] = new EgId.EInfo("SYSCTL_DATALOG_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [25] = new EgId.EInfo("MODULE_TAMPER_DETECTED", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
            [26] = new EgId.EInfo("MODULE_TAMPER_CLEARED", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),

            [27] = new EgId.EInfo("BATTERY_TAMPER_DETECTED", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
            [28] = new EgId.EInfo("BATTERY_TAMPER_CLEARED", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),

            [29] = new EgId.EInfo("SYSCTL_REVERT_TO_FACTORY_IMAGE", EventStartEnd.NonDefinito, EgId.ConfigurationChanged),
            [30] = new EgId.EInfo("SYSCTL_BOOTLOADER_DATA_READ_FAILED", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [31] = new EgId.EInfo("SYSCTL_BOOTLOADER_DATA_WRITE_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [32] = new EgId.EInfo("CONFIG_USING_DEFAULT_CONFIG", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [33] = new EgId.EInfo("MODULE_EVENT_FAILURE", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [34] = new EgId.EInfo("MODULE_START", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [35] = new EgId.EInfo("MODULE_STOP", EventStartEnd.NonDefinito, EgId.OperationAborted),
            [36] = new EgId.EInfo("MODULE_IDLE_TIMEOUT", EventStartEnd.NonDefinito, EgId.OperationTimeout),

            [37] = new EgId.EInfo("MODULE_NO_CONFIG", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [38] = new EgId.EInfo("PROTOCOL_NO_SERIAL", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [39] = new EgId.EInfo("PROTOCOL_NO_ADDRESS", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [40] = new EgId.EInfo("PROTOCOL_START", EventStartEnd.NonDefinito, EgId.ConfigurationStarted),
            [41] = new EgId.EInfo("PROTOCOL_STOP", EventStartEnd.NonDefinito, EgId.OperationAborted),
            [42] = new EgId.EInfo("PROTOCOL_EVENT_FAILURE", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [43] = new EgId.EInfo("VALVE_CLOSED", EventStartEnd.Fine, EgId.ValvolaChiusa),
            [44] = new EgId.EInfo("VALVE_PENDING_OPENING", EventStartEnd.NonDefinito, EgId.ValvolaProntaApertura),
            [45] = new EgId.EInfo("VALVE_PENDING_CANCELLED", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [46] = new EgId.EInfo("VALVE_OPENED", EventStartEnd.Inizio, EgId.ValveApertura),
            [47] = new EgId.EInfo("FIRMWARE_DOWNLOAD_FAIL_LOG_FULL", EventStartEnd.NonDefinito, EgId.FirmwareScaricamentoFallimento),
            [48] = new EgId.EInfo("FIRMWARE_DOWNLOAD_SUCCESS", EventStartEnd.NonDefinito, EgId.FirmwareScaricato),
            [49] = new EgId.EInfo("FIRMWARE_DOWNLOAD_BAD_IMAGE", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
            [50] = new EgId.EInfo("FIRMWARE_DOWNLOAD_LOG_FILLED", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [51] = new EgId.EInfo("FIRMWARE_APPLY_IMAGE_FAIL_LOG_FULL", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [52] = new EgId.EInfo("MODULE_MNO_REG", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [53] = new EgId.EInfo("GPRS_STATUS_REG", EventStartEnd.NonDefinito, EgId.NetworkError),
            [54] = new EgId.EInfo("SMALL_RTC_ADJUSTMENT", EventStartEnd.NonDefinito, EgId.ConfigurationChanged),
            [55] = new EgId.EInfo("LARGE_RTC_ADJUSTMENT", EventStartEnd.NonDefinito, EgId.ConfigurationChanged),
            [56] = new EgId.EInfo("GSM_NETWORK_START", EventStartEnd.NonDefinito, EgId.ConfigurationStarted),
            [57] = new EgId.EInfo("GSM_MANUAL_REG", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [58] = new EgId.EInfo("GSM_AUTO_REG", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [59] = new EgId.EInfo("GSM_NETWORK_SELECTED", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [60] = new EgId.EInfo("GSM_NO_GPRS", EventStartEnd.NonDefinito, EgId.Riservato),
            [61] = new EgId.EInfo("GSM_NO_NETWORKS", EventStartEnd.NonDefinito, EgId.Riservato),
            [62] = new EgId.EInfo("GSM_NETWORK_COMPLETED", EventStartEnd.NonDefinito, EgId.Riservato),
            [63] = new EgId.EInfo("GSM_SURVEY_DATA_ENTRY", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [64] = new EgId.EInfo("LOCAL_NET_START", EventStartEnd.NonDefinito, EgId.NetworkSuccess),
            [65] = new EgId.EInfo("LOCAL_NET_STOP", EventStartEnd.NonDefinito, EgId.NetworkError),
            [66] = new EgId.EInfo("LOCAL_NET_IDLE_TIMEOUT", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [67] = new EgId.EInfo("LOCAL_NET_NO_CONFIG", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [68] = new EgId.EInfo("LOCAL_NET_START_UP_ERROR", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [69] = new EgId.EInfo("MODULE_START_UP_ERROR", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [70] = new EgId.EInfo("MODULE_RESET_BY_METER", EventStartEnd.NonDefinito, EgId.ResetApparato),
            [71] = new EgId.EInfo("PAYMENT_ACTIVE_CONFIG_ERROR", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [72] = new EgId.EInfo("LOCAL_MIRROR_DISCOVERY_ERROR", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [73] = new EgId.EInfo("LOCAL_MIRROR_REQUEST_TIMEOUT_ERROR", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [74] = new EgId.EInfo("LOCAL_MIRROR_REQUEST_ERROR", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [75] = new EgId.EInfo("LOCAL_NET_NO_NETWORK_CONFIGURED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [76] = new EgId.EInfo("MODULE_NO_NETWORK_AVAILABLE", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [77] = new EgId.EInfo("MODULE_NO_NETWORK_CONFIGURED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [78] = new EgId.EInfo("LOCAL_NET_NO_NETWORK_AVAILABLE", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [79] = new EgId.EInfo("PAYMENT_INVALID_LIVE_DATA", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [80] = new EgId.EInfo("PAYMENT_INITIAL_LIVE_DATA", EventStartEnd.NonDefinito, EgId.ConfigurationStarted),
            [81] = new EgId.EInfo("PAYMENT_ACTIVATE_CONFIG", EventStartEnd.NonDefinito, EgId.ConfigurationStarted),
            [82] = new EgId.EInfo("LOCAL_NET_ERROR", EventStartEnd.NonDefinito, EgId.NetworkError),
            [83] = new EgId.EInfo("ON_TOO_LONG", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [84] = new EgId.EInfo("VALVE_BUSY", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [85] = new EgId.EInfo("PAYMENT_ACTIVATE_TOU_RATE", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [86] = new EgId.EInfo("BILLING_LOG_CAPTURE", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [87] = new EgId.EInfo("GAS_TEMP_HIGH", EventStartEnd.NonDefinito, EgId.TemperaturaGasSopraValoreMassimo),
            [88] = new EgId.EInfo("GAS_TEMP_LOW", EventStartEnd.NonDefinito, EgId.TemperaturaGasSottoValoreMinimo),
            [89] = new EgId.EInfo("GAS_TEMP_ERROR", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [90] = new EgId.EInfo("GAS_TEMP_OK", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [91] = new EgId.EInfo("EVENT_LOG_ERASED", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [92] = new EgId.EInfo("SHORT_CODE_READ", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [93] = new EgId.EInfo("SHORT_CODE_WRITE", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [94] = new EgId.EInfo("SHADOW_CONFIG_RESET", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [95] = new EgId.EInfo("SHADOW_CONFIG_APPLIED", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [96] = new EgId.EInfo("SHADOW_CONFIG_APPLICATION_FAILURE", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [97] = new EgId.EInfo("RTC_SYNCH_INITIATED", EventStartEnd.NonDefinito, EgId.PushStart),
            [98] = new EgId.EInfo("NO_RTC_ADJUSTMENT", EventStartEnd.NonDefinito, EgId.ConfigurationChanged),
            [99] = new EgId.EInfo("METER_BALANCE_ADJUSTMENT", EventStartEnd.NonDefinito, EgId.ConfigurationChanged),
            [100] = new EgId.EInfo("LOG_READ", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [101] = new EgId.EInfo("EFA_LOG_READ", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [102] = new EgId.EInfo("DAILY_PROFILE_LOG_READ", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [103] = new EgId.EInfo("BILLING_LOG_READ", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [104] = new EgId.EInfo("METROLOGICAL_LOG_READ", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [105] = new EgId.EInfo("LOAD_SURVEY_READ", EventStartEnd.NonDefinito, EgId.OperationPerformed),
            [106] = new EgId.EInfo("FIRMWARE_UPDATE_STARTED", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneInizio),
            [107] = new EgId.EInfo("MODULE_ENROLMENT_ERROR", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [108] = new EgId.EInfo("ENCRYPTION_KEYS_FLASH_READ_ERROR", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [109] = new EgId.EInfo("OK_KEY_STUCK", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [110] = new EgId.EInfo("STUCK_OK_KEY_RELEASED", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [111] = new EgId.EInfo("MODULE_INITIALISATION_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [112] = new EgId.EInfo("LOCAL_REQUEST_STATUS_ERROR", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [113] = new EgId.EInfo("PAYMENT_INVALID_HISTORY_DATA", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [114] = new EgId.EInfo("DST_ACTIVE", EventStartEnd.NonDefinito, EgId.DSTOraLegale),
            [115] = new EgId.EInfo("DST_INACTIVE", EventStartEnd.NonDefinito, EgId.DSTOraLegale),
            [116] = new EgId.EInfo("LOCAL_NET_INIT_FAILURE", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [117] = new EgId.EInfo("PASSIVE_CONFIG_SET_BASE", EventStartEnd.NonDefinito, EgId.ConfigurationChanged),
            //---
            [129] = new EgId.EInfo("NBIOT_NETWORK_START", EventStartEnd.NonDefinito, EgId.PushStart),
            [130] = new EgId.EInfo("NBIOT_MANUAL_REG", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [131] = new EgId.EInfo("NBIOT_AUTO_REG", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [132] = new EgId.EInfo("NBIOT_NETWORK_SELECTED", EventStartEnd.NonDefinito, EgId.NetworkSuccess),
            [133] = new EgId.EInfo("NBIOT_NO_GPRS", EventStartEnd.NonDefinito, EgId.NetworkError),
            [134] = new EgId.EInfo("NBIOT_NO_NETWORKS", EventStartEnd.NonDefinito, EgId.NetworkError),
            [135] = new EgId.EInfo("NBIOT_NETWORK_COMPLETED", EventStartEnd.NonDefinito, EgId.NetworkSuccess),
            [136] = new EgId.EInfo("NBIOT_SURVEY_DATA_ENTRY", EventStartEnd.NonDefinito, EgId.NetworkSuccess),
            //---
            [149] = new EgId.EInfo("PASSIVE_CONFIG_ACTIVE_BASE", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            //---
            [181] = new EgId.EInfo("BATTERY_LOW", EventStartEnd.NonDefinito, EgId.Riservato),
            [182] = new EgId.EInfo("BATTERY_CRITICAL", EventStartEnd.NonDefinito, EgId.Riservato),
            [183] = new EgId.EInfo("ALCS_ACTIVE_CONFIG_ERROR", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [184] = new EgId.EInfo("METER_BALANCE_RESET", EventStartEnd.NonDefinito, EgId.ConfigurationChanged),
            [185] = new EgId.EInfo("PREPAYMENT_INVALID_LIVE_DATA", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [186] = new EgId.EInfo("PREPAYMENT_INITIAL_LIVE_DATA", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [187] = new EgId.EInfo("VALVE_DISABLEMENT_OVERRIDE_ACTIVATED", EventStartEnd.NonDefinito, EgId.ConfigurationChange),
            [188] = new EgId.EInfo("VALVE_DISABLEMENT_OVERRIDE_DEACTIVATED", EventStartEnd.NonDefinito, EgId.ConfigurationChange),
            [189] = new EgId.EInfo("LID_TAMPER_DETECTED", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
            [190] = new EgId.EInfo("LID_TAMPER_CLEARED", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),
            [191] = new EgId.EInfo("TC_TAMPER_DETECTED", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
            [192] = new EgId.EInfo("TC_TAMPER_CLEARED", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),
            [193] = new EgId.EInfo("CONSUMPTION_DATA_MISMATCH", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [194] = new EgId.EInfo("MODULE_NOT_PRESENT", EventStartEnd.NonDefinito, EgId.ErroreModuloComunicazioneRemota),
            [195] = new EgId.EInfo("MAX_FLOW_EXCEEDED", EventStartEnd.NonDefinito, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),
            [196] = new EgId.EInfo("FLOW_VALVE_CLOSED", EventStartEnd.NonDefinito, EgId.ValveChiusaMaPerditePresenti),
            [197] = new EgId.EInfo("HW_SELF_TEST_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [198] = new EgId.EInfo("INCORRECT_PIN_VALVE", EventStartEnd.NonDefinito, EgId.PINWrong),
            [199] = new EgId.EInfo("NO_FLOW_VALVE_ERROR", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [200] = new EgId.EInfo("NO_NETWORK_VALVE_CLOSED", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [201] = new EgId.EInfo("BAD_PSM_TIMER", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [202] = new EgId.EInfo("PSM_WAKEUP_ERROR", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [203] = new EgId.EInfo("REG_DONE_STATE2", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [204] = new EgId.EInfo("4CODE_DISPLAYED_STATE3", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [205] = new EgId.EInfo("COMMISSION_START_STATE1", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [206] = new EgId.EInfo("COMMISSION_DONE_STATE7", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [207] = new EgId.EInfo("COMMISSION_FAILED", EventStartEnd.NonDefinito, EgId.Configurationfailed),
            [208] = new EgId.EInfo("COMMISSION_SKIP", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [209] = new EgId.EInfo("METER_DECOMMOSSIONED", EventStartEnd.NonDefinito, EgId.ConfigurationChange),
            [210] = new EgId.EInfo("HES_ACK", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [211] = new EgId.EInfo("PUSH_START", EventStartEnd.NonDefinito, EgId.PushStart),
            [212] = new EgId.EInfo("HW_SELF_TEST_OK", EventStartEnd.NonDefinito, EgId.Configurationsuccess),
            [255] = new EgId.EInfo("FATAL_ERROR", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
        };

        /// <summary>
        /// METERSIT_GSM_LLS, METERSIT_GSM_HLS, METERSIT_GSM_LLST  VF = O404 oppure < 0401
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> MetersitOld_EventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
           new Dictionary<int, EgId.EInfoBase>()
           {
               [1] = new EgId.EInfo("Battery missing", EventStartEnd.NonDefinito, EgId.MancanzaAlimentazionePrimaria),
               [2] = new EgId.EInfo("Battery very low", EventStartEnd.NonDefinito, EgId.BatteriaSottoLivelloCritico),
               [3] = new EgId.EInfo("Log register almost full (90%)", EventStartEnd.NonDefinito, EgId.RegistroEventi90),
               [4] = new EgId.EInfo("Generic alarm", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
               [5] = new EgId.EInfo("Log register full", EventStartEnd.Fine, EgId.RegistroEventiPieno),
               [6] = new EgId.EInfo("Invalid clock", EventStartEnd.Inizio, EgId.SincroClockFallita),
               [7] = new EgId.EInfo("Volume registers inconsistency", EventStartEnd.NonDefinito, EgId.AlgoritmoMisurainErrore),
               [8] = new EgId.EInfo("Invalid database", EventStartEnd.NonDefinito, EgId.DBCorrotto),
               [9] = new EgId.EInfo("Valve closing interception", EventStartEnd.NonDefinito, EgId.ValveTestClosingFailed),
               [10] = new EgId.EInfo("Valve opening interception", EventStartEnd.NonDefinito, EgId.ValveTestOpeningFailed),
               [11] = new EgId.EInfo("Database creation", EventStartEnd.NonDefinito, EgId.DBReset),
               [12] = new EgId.EInfo("Generic alarm 12", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
               [13] = new EgId.EInfo("Billing profile activated", EventStartEnd.NonDefinito, EgId.AttivazioneNuovoProfiloTariffario),
               [14] = new EgId.EInfo("Generic warning 14", EventStartEnd.NonDefinito, EgId.AvvisoGenerico),
               [15] = new EgId.EInfo("Generic warning 15", EventStartEnd.NonDefinito, EgId.AvvisoGenerico),
               [16] = new EgId.EInfo("Too different time synchronization", EventStartEnd.NonDefinito, EgId.SyncroClockTroppoGrande),
               [17] = new EgId.EInfo("Generic warning 17", EventStartEnd.NonDefinito, EgId.AvvisoGenerico),
               [18] = new EgId.EInfo("Reverse flow detected", EventStartEnd.NonDefinito, EgId.FlussoInversoGas),
               [19] = new EgId.EInfo("Overflow (flow above maximum failure)", EventStartEnd.NonDefinito, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),
               [20] = new EgId.EInfo("Metrological subsystem checksum error", EventStartEnd.Inizio, EgId.GuastoInterno),
               [21] = new EgId.EInfo("Metrological subsystem RTC error", EventStartEnd.Fine, EgId.GuastoInterno),
               [22] = new EgId.EInfo("Valve wrong move", EventStartEnd.Inizio, EgId.ValveInvalidAction),
               [23] = new EgId.EInfo("Generic warning 23", EventStartEnd.Fine, EgId.AvvisoGenerico),
               [24] = new EgId.EInfo("Status change", EventStartEnd.Inizio, EgId.StatoUNITSModificato),
               [25] = new EgId.EInfo("Possible RTC error", EventStartEnd.Fine, EgId.GuastoInterno),
               [26] = new EgId.EInfo("Unknown valve status", EventStartEnd.NonDefinito, EgId.StatoValvolaSconosciuto),
               [27] = new EgId.EInfo("Open valve", EventStartEnd.NonDefinito, EgId.ValveApertura),
               [28] = new EgId.EInfo("Close valve", EventStartEnd.Inizio, EgId.ValvolaChiusa),
               [29] = new EgId.EInfo("Time synchronized", EventStartEnd.Fine, EgId.SincroClockOK),
               [30] = new EgId.EInfo("Image downloaded", EventStartEnd.NonDefinito, EgId.FirmwareScaricato),
               [31] = new EgId.EInfo("Image activated", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
               [32] = new EgId.EInfo("RF comunication failure", EventStartEnd.Inizio, EgId.FallimentoComunicazioneDriverDiComunicazione),
               [33] = new EgId.EInfo("Generic warning 33", EventStartEnd.Fine, EgId.AvvisoGenerico),
               [34] = new EgId.EInfo("Generic warning 34", EventStartEnd.Inizio, EgId.AvvisoGenerico),
               [35] = new EgId.EInfo("Generic warning 35", EventStartEnd.Fine, EgId.AvvisoGenerico),
               [36] = new EgId.EInfo("Open valve enabled", EventStartEnd.Inizio, EgId.ValvolaProntaApertura),
               [37] = new EgId.EInfo("Temperature out of range", EventStartEnd.Fine, EgId.TemperaturaGasFuoriRange),
               [38] = new EgId.EInfo("Generic warning 38", EventStartEnd.Inizio, EgId.AvvisoGenerico),
               [39] = new EgId.EInfo("Battery very low (10%)", EventStartEnd.Fine, EgId.AlimentazioneLivelloBatteriaInferioreA10),
               [40] = new EgId.EInfo("Internal Battery Under Stress", EventStartEnd.Inizio, EgId.BatteriaSottoLivelloCritico),
               [41] = new EgId.EInfo("External Battery Under Stress", EventStartEnd.Fine, EgId.BatteriaSottoLivelloCritico),
               [42] = new EgId.EInfo("Billing Period End", EventStartEnd.Inizio, EgId.ChiusuraPeriodoFatturazione),
               [43] = new EgId.EInfo("Billing Period change", EventStartEnd.Fine, EgId.PeriodoFatturazioneAggiornato),
               [44] = new EgId.EInfo("Battery change", EventStartEnd.Inizio, EgId.CambioBatteria),
               [48] = new EgId.EInfo("External Battery Under Stress", EventStartEnd.Inizio, EgId.BatteriaSottoLivelloCritico),
               [50] = new EgId.EInfo("New Tarrif Plan Activated", EventStartEnd.Inizio, EgId.AttivazioneNuovoProfiloTariffario),

           });

        /// <summary>
        /// ITRON_GALLUS  VF >= 2.16  (R2_CELL) LogSource.metrological, LogSource.standard
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfo> GallusCIGEventDescription = new ReadOnlyDictionary<int, EgId.EInfo>(
           new Dictionary<int, EgId.EInfo>()
           {
               [1] = new EgId.EInfo("Reset counter > 0", EventStartEnd.NonDefinito, EgId.Unknown),
               [2] = new EgId.EInfo("Event log clear (Legally relevant -> MID)", EventStartEnd.NonDefinito, EgId.EventLogbookErase),
               [3] = new EgId.EInfo("NMID Event log cleared", EventStartEnd.Inizio, EgId.EventLogbookErase),
               [8] = new EgId.EInfo("Changing tariff program", EventStartEnd.NonDefinito, EgId.ProgPianoTariffario),
               [9] = new EgId.EInfo("New callendar programmede", EventStartEnd.NonDefinito, EgId.Unknown),
               [10] = new EgId.EInfo("Time sync", EventStartEnd.NonDefinito, EgId.SincroClockOK),
               [12] = new EgId.EInfo("Time sync was performed (event)", EventStartEnd.NonDefinito, EgId.SincroClockOK),
               [13] = new EgId.EInfo("HDLC communication", EventStartEnd.Inizio, EgId.Unknown),
               [14] = new EgId.EInfo("HDLC communication", EventStartEnd.Fine, EgId.Unknown),
               [15] = new EgId.EInfo("Not able to log a metrological param change", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
               [16] = new EgId.EInfo("Not able to log a non-metrological param changee", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
               [20] = new EgId.EInfo("Measurement algorithm failure", EventStartEnd.Inizio, EgId.AlgoritmoMisurainErrore),
               [21] = new EgId.EInfo("Measurement algorithm failure", EventStartEnd.Fine, EgId.AlgoritmoMisurainErrore),
               [22] = new EgId.EInfo("Device General Failure", EventStartEnd.Inizio, EgId.ErroreGenerico),
               [23] = new EgId.EInfo("Device General Failure", EventStartEnd.Fine, EgId.ErroreGenerico),
               [26] = new EgId.EInfo("CIG metrological logbook 100% full", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
               [27] = new EgId.EInfo("CIG metrological logbook 90% full", EventStartEnd.NonDefinito, EgId.RegistroEventi90),
               [31] = new EgId.EInfo("External Battery 90% empty", EventStartEnd.NonDefinito, EgId.AlimentazioneLivelloBatteriaInferioreA10),
               [34] = new EgId.EInfo("External Battery EOL", EventStartEnd.NonDefinito, EgId.CambioBatteria),
               [38] = new EgId.EInfo("Overflow 2", EventStartEnd.Inizio, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),
               [39] = new EgId.EInfo("Overflow 2", EventStartEnd.Fine, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),
               [40] = new EgId.EInfo("Overflow 1", EventStartEnd.Inizio, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
               [41] = new EgId.EInfo("Overflow 1", EventStartEnd.Fine, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
               [42] = new EgId.EInfo("Gas Flow-Rate Above Maximum Accepted Value", EventStartEnd.Inizio, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
               [43] = new EgId.EInfo("Gas Flow-Rate Above Maximum Accepted Value", EventStartEnd.Fine, EgId.PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro),
               [62] = new EgId.EInfo("Gas temperature out of range", EventStartEnd.Inizio, EgId.TemperaturaGasFuoriRange),
               [63] = new EgId.EInfo("Gas temperature out of range", EventStartEnd.Fine, EgId.TemperaturaGasFuoriRange),
               [66] = new EgId.EInfo("Memory failure", EventStartEnd.NonDefinito, EgId.ErroreMemoria),
               [67] = new EgId.EInfo("UNITS DEV STATUS MOD", EventStartEnd.NonDefinito, EgId.StatoUNITSModificato),
               [73] = new EgId.EInfo("Main Power Outage - Battery replaced", EventStartEnd.Fine, EgId.CambioBatteria),
               [74] = new EgId.EInfo("Internal battery 90% empty", EventStartEnd.Inizio, EgId.AlimentazioneLivelloBatteriaInferioreA10),
               [75] = new EgId.EInfo("Internal battery 90% empty", EventStartEnd.Fine, EgId.AlimentazioneLivelloBatteriaInferioreA10),
               [80] = new EgId.EInfo("Open Battery housing", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
               [81] = new EgId.EInfo("Open Battery housing", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),
               [84] = new EgId.EInfo("Could not reach System (offline) for too long", EventStartEnd.NonDefinito, EgId.ErroreModuloComunicazioneRemota),
               [85] = new EgId.EInfo("Stack Error", EventStartEnd.NonDefinito, EgId.Unknown),
               [86] = new EgId.EInfo("DST active", EventStartEnd.Inizio, EgId.DSTOraLegale),
               [87] = new EgId.EInfo("DST active", EventStartEnd.Fine, EgId.DSTOraLegale),
               [92] = new EgId.EInfo("Scripted valve closure with EOB Local", EventStartEnd.NonDefinito, EgId.ValvolaChiusa),
               [93] = new EgId.EInfo("Scripted valve closure with EOB Remote", EventStartEnd.NonDefinito, EgId.ValvolaChiusa),
               [94] = new EgId.EInfo("Internal Battery EOL", EventStartEnd.NonDefinito, EgId.CambioBatteria),
               [95] = new EgId.EInfo("same as FC_POW_INT_CRIT", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
               [96] = new EgId.EInfo("FW update started", EventStartEnd.NonDefinito, EgId.FirmwareInizioAggiornamento),
               [98] = new EgId.EInfo("FW update verification success", EventStartEnd.NonDefinito, EgId.FirmwareVerificaOK),
               [99] = new EgId.EInfo("FW update verification failed", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
               [100] = new EgId.EInfo("Update and restart of new FW version successful", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
               [101] = new EgId.EInfo("Update and restart of new FW version failed", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneFallita),
               [102] = new EgId.EInfo("Leak test failure", EventStartEnd.NonDefinito, EgId.ValveChiusaPerdite),
               [103] = new EgId.EInfo("Valve closure asked due to Non authorized battery change", EventStartEnd.NonDefinito, EgId.ValveChiusaBatteria),
               [104] = new EgId.EInfo("Valve closure asked due to Critical battery level", EventStartEnd.NonDefinito, EgId.ValveChiusaBatteria),
               [105] = new EgId.EInfo("Valve closure asked by System", EventStartEnd.NonDefinito, EgId.ValvolaChiusa),
               [106] = new EgId.EInfo("Invalid Valve pin entered", EventStartEnd.NonDefinito, EgId.ValvePWDNonValida),
               [107] = new EgId.EInfo("Valve closure asked due to being offline for too long", EventStartEnd.NonDefinito, EgId.ValveProbComunicazione),
               [108] = new EgId.EInfo("Valve pin code changed", EventStartEnd.NonDefinito, EgId.ValvePWDNuova),
               [109] = new EgId.EInfo("PIN OK", EventStartEnd.NonDefinito, EgId.Unknown),
               [110] = new EgId.EInfo("Valve Released", EventStartEnd.NonDefinito, EgId.ValveReadyComunicazione),
               [111] = new EgId.EInfo("Valve Released", EventStartEnd.NonDefinito, EgId.ValveFinestra),
               [112] = new EgId.EInfo("Valve Released expired", EventStartEnd.NonDefinito, EgId.ValveFinestra),
               [113] = new EgId.EInfo("Untight valve", EventStartEnd.NonDefinito, EgId.ValveChiusaMaPerditePresenti),
               [114] = new EgId.EInfo("Not able to move the valve", EventStartEnd.NonDefinito, EgId.ValveBloccata),
               [123] = new EgId.EInfo("Valve changed to close pos.", EventStartEnd.NonDefinito, EgId.ValvolaChiusa),
               [128] = new EgId.EInfo("Masterkey update", EventStartEnd.NonDefinito, EgId.ModificataMasterKey),
               [129] = new EgId.EInfo("Management key update", EventStartEnd.NonDefinito, EgId.ModificataManagementClientKey),
               [130] = new EgId.EInfo("I/M  key update", EventStartEnd.NonDefinito, EgId.ModificataInstallerMaintenanceClientKey),
               [131] = new EgId.EInfo("Guarantor key update", EventStartEnd.NonDefinito, EgId.ModificataGuarantorAuthorityClientKey),
               [152] = new EgId.EInfo("PGV modified", EventStartEnd.NonDefinito, EgId.ValveConfigModificata),
               [153] = new EgId.EInfo("Gas Hour modified", EventStartEnd.NonDefinito, EgId.OFGModificata),
               [154] = new EgId.EInfo("Billing period updated", EventStartEnd.NonDefinito, EgId.PeriodoFatturazioneAggiornato),
               [164] = new EgId.EInfo("I/M session OK", EventStartEnd.NonDefinito, EgId.Unknown),
               [165] = new EgId.EInfo("Frame counter Threshold modified", EventStartEnd.NonDefinito, EgId.Unknown),
               [166] = new EgId.EInfo("DST activation time modified / Timezone settings modified / DST mode modified", EventStartEnd.NonDefinito, EgId.DSTOraLegale),
               [168] = new EgId.EInfo("PDR changed", EventStartEnd.NonDefinito, EgId.MeteringPointIdentifierModificato),
               [169] = new EgId.EInfo("Base temperature modified", EventStartEnd.NonDefinito, EgId.TemperaturaBaseAggiornata),
               [170] = new EgId.EInfo("Fallback temperature modified", EventStartEnd.NonDefinito, EgId.TemperaturaRimpiazzoAggiornata),
               [179] = new EgId.EInfo("Valve closure requested due to tampering", EventStartEnd.NonDefinito, EgId.ValveChiusaMaxTentativiFrode),
               [181] = new EgId.EInfo(" I/M Association Disabled", EventStartEnd.NonDefinito, EgId.Unknown),
               [202] = new EgId.EInfo("No external battery", EventStartEnd.NonDefinito, EgId.MancanzaAlimentazioneEsterna),
               [206] = new EgId.EInfo("Battery change timeout", EventStartEnd.NonDefinito, EgId.CambioBatteria),
           });

        /// <summary>
        /// ITRON_GALLUS  VF < 2.16  (R1) LogSource.metrological, LogSource.standard,LogSource.communication
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> GallusEventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
          new Dictionary<int, EgId.EInfoBase>()
          {
              [0] = new EgId.EInfoBase("General Alarm", EventStartEnd.NonDefinito),
              [1] = new EgId.EInfoBase("Reset counter > 0", EventStartEnd.NonDefinito),
              [2] = new EgId.EInfoBase("Event log clear", EventStartEnd.NonDefinito),
              [3] = new EgId.EInfoBase("Time Synchronization in modem", EventStartEnd.NonDefinito),
              [4] = new EgId.EInfoBase("Oscillator failure in comm board", EventStartEnd.NonDefinito),
              [8] = new EgId.EInfoBase("Changing tariff program", EventStartEnd.NonDefinito),
              [9] = new EgId.EInfoBase("Program new tariff table", EventStartEnd.NonDefinito),
              [10] = new EgId.EInfoBase("Socket Opening Error", EventStartEnd.NonDefinito),
              [12] = new EgId.EInfoBase("Time sync or excess deviation", EventStartEnd.NonDefinito),
              [31] = new EgId.EInfoBase("Internal battery 10%", EventStartEnd.NonDefinito),
              [32] = new EgId.EInfoBase("battery change event", EventStartEnd.NonDefinito),
              [34] = new EgId.EInfoBase("No external power", EventStartEnd.NonDefinito),
              [39] = new EgId.EInfoBase("Database corruption", EventStartEnd.NonDefinito),
              [41] = new EgId.EInfo("Firmware update process start", EventStartEnd.NonDefinito, EgId.FirmwareInizioAggiornamento),
              [42] = new EgId.EInfo("Firmware update CRC wrong", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
              [43] = new EgId.EInfo("New firmware activation", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
              [44] = new EgId.EInfo("Firmware update started", EventStartEnd.NonDefinito, EgId.FirmwareInizioAggiornamento),
              [45] = new EgId.EInfo("Firmware non-legal CRC wrong", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
              [52] = new EgId.EInfoBase("Modem error register reset", EventStartEnd.NonDefinito),
              [53] = new EgId.EInfoBase("Modem diagnostic register reset", EventStartEnd.NonDefinito),
              [55] = new EgId.EInfoBase("Modem parameter structure CRC error", EventStartEnd.NonDefinito),
              [56] = new EgId.EInfoBase("Modem Parameter log 90%", EventStartEnd.NonDefinito),
              [57] = new EgId.EInfoBase("Modem parameter log full", EventStartEnd.NonDefinito),
              [58] = new EgId.EInfoBase("Modem parameter log clear", EventStartEnd.NonDefinito),
              [60] = new EgId.EInfoBase("Modem Event log 90%", EventStartEnd.NonDefinito),
              [61] = new EgId.EInfoBase("Modem event log full", EventStartEnd.NonDefinito),
              [62] = new EgId.EInfoBase("Modem event log clear", EventStartEnd.NonDefinito),
              [121] = new EgId.EInfo("Database was reset", EventStartEnd.NonDefinito, EgId.DBReset),
              [258] = new EgId.EInfo("Time synchronization applied", EventStartEnd.NonDefinito, EgId.SincroClockOK),
              [260] = new EgId.EInfoBase("Self Check (WDT)", EventStartEnd.NonDefinito),
              [261] = new EgId.EInfoBase("External memory error", EventStartEnd.NonDefinito),
              [262] = new EgId.EInfoBase("Option board alarm", EventStartEnd.NonDefinito),
              [263] = new EgId.EInfoBase("Root block restored from mirror", EventStartEnd.NonDefinito),
              [264] = new EgId.EInfoBase("Filesystem CRC wrong", EventStartEnd.NonDefinito),
              [265] = new EgId.EInfoBase("Volume corruption", EventStartEnd.NonDefinito),
              [266] = new EgId.EInfoBase("Gas compressibility out of range", EventStartEnd.NonDefinito),
              [267] = new EgId.EInfoBase("Gas temperature out of range", EventStartEnd.NonDefinito),
              [268] = new EgId.EInfoBase("Gas temperature sensor error", EventStartEnd.NonDefinito),
              [270] = new EgId.EInfoBase("Gas pressure out of range", EventStartEnd.NonDefinito),
              [271] = new EgId.EInfoBase("Gas pressure sensor error", EventStartEnd.NonDefinito),
              [273] = new EgId.EInfoBase("Ambient temperature out of range", EventStartEnd.NonDefinito),
              [274] = new EgId.EInfoBase("Ambient temperature sensor error", EventStartEnd.NonDefinito),
              [276] = new EgId.EInfoBase("Ambient pressure out of range", EventStartEnd.NonDefinito),
              [277] = new EgId.EInfoBase("Ambient pressure sensor error", EventStartEnd.NonDefinito),
              [278] = new EgId.EInfoBase("Unauthorized battery change event", EventStartEnd.NonDefinito),
              [279] = new EgId.EInfoBase("Battery Disconnection", EventStartEnd.NonDefinito),//
              [280] = new EgId.EInfoBase("Backflow", EventStartEnd.NonDefinito),
              [281] = new EgId.EInfoBase("Overflow 1", EventStartEnd.NonDefinito),
              [282] = new EgId.EInfoBase("Overflow 2", EventStartEnd.NonDefinito),
              [283] = new EgId.EInfoBase("Reset/changed battery", EventStartEnd.NonDefinito),
              [284] = new EgId.EInfoBase("30 minutes without external power", EventStartEnd.NonDefinito),
              [285] = new EgId.EInfoBase("Main Power failure", EventStartEnd.NonDefinito),
              [286] = new EgId.EInfoBase("Internal battery 90%", EventStartEnd.NonDefinito),
              [287] = new EgId.EInfoBase("Internal Battery EOL", EventStartEnd.NonDefinito),
              [288] = new EgId.EInfoBase("External battery EOL", EventStartEnd.NonDefinito),
              [290] = new EgId.EInfoBase("Opening programming mode", EventStartEnd.NonDefinito),
              [291] = new EgId.EInfoBase("Closing programming mode", EventStartEnd.NonDefinito),
              [292] = new EgId.EInfoBase("Change in operation status, except programming mode", EventStartEnd.NonDefinito),
              [293] = new EgId.EInfoBase("Volume database corrupt", EventStartEnd.NonDefinito),
              [295] = new EgId.EInfoBase("Legally FW CRC wrong", EventStartEnd.NonDefinito),
              [296] = new EgId.EInfoBase("Update FW Start", EventStartEnd.NonDefinito),
              [297] = new EgId.EInfoBase("Update FW CRC wrong", EventStartEnd.NonDefinito),
              [298] = new EgId.EInfo("New FW activate", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneInizio),
              [299] = new EgId.EInfo("Updated FW started", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
              [300] = new EgId.EInfo("Non Legally FW CRC wrong", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
              [301] = new EgId.EInfo("Update FW end", EventStartEnd.NonDefinito, EgId.FirmwareScaricato),
              [302] = new EgId.EInfo("Update and restart of new FW version successful", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
              [303] = new EgId.EInfo("Update and restart of new FW version failed", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneFallita),
              [305] = new EgId.EInfoBase("CRC legally parameter", EventStartEnd.NonDefinito),
              [306] = new EgId.EInfoBase("Log 90% legally parameter", EventStartEnd.NonDefinito),
              [307] = new EgId.EInfoBase("Log full legally parameter", EventStartEnd.NonDefinito),
              [308] = new EgId.EInfoBase("Clear log legally parameter", EventStartEnd.NonDefinito),
              [310] = new EgId.EInfoBase("CRC parameter", EventStartEnd.NonDefinito),
              [311] = new EgId.EInfoBase("Log 90% parameter", EventStartEnd.NonDefinito),
              [312] = new EgId.EInfoBase("Log full parameter", EventStartEnd.NonDefinito),
              [313] = new EgId.EInfoBase("Clear log parameter", EventStartEnd.NonDefinito),
              [315] = new EgId.EInfoBase("Event log 90%", EventStartEnd.NonDefinito),
              [316] = new EgId.EInfoBase("Event log full", EventStartEnd.NonDefinito),
              [319] = new EgId.EInfoBase("Magnetic tamper attempt", EventStartEnd.NonDefinito),
              [320] = new EgId.EInfoBase("Tamper metrological", EventStartEnd.NonDefinito),
              [321] = new EgId.EInfoBase("Open housing", EventStartEnd.NonDefinito),
              [322] = new EgId.EInfoBase("Meter was heaten up for tamper", EventStartEnd.NonDefinito),
              [323] = new EgId.EInfoBase("Meter was cooled down for tamper", EventStartEnd.NonDefinito),
              [326] = new EgId.EInfoBase("Non-MID event log 90%", EventStartEnd.NonDefinito),
              [327] = new EgId.EInfoBase("Non-MID event log full", EventStartEnd.NonDefinito),
              [328] = new EgId.EInfoBase("Non-MID event log cleared", EventStartEnd.NonDefinito),
              [331] = new EgId.EInfoBase("Valve changed to open pos.", EventStartEnd.NonDefinito),
              [332] = new EgId.EInfoBase("Valve changed to close pos.", EventStartEnd.NonDefinito),
              [333] = new EgId.EInfoBase("Valve moving", EventStartEnd.NonDefinito),
              [334] = new EgId.EInfo("Valve leak", EventStartEnd.NonDefinito, EgId.ValveChiusaMaPerditePresenti),
              [335] = new EgId.EInfoBase("Valve sticking", EventStartEnd.NonDefinito),
              [336] = new EgId.EInfoBase("Valve end of life", EventStartEnd.NonDefinito),
              [337] = new EgId.EInfoBase("valve close (non confirming opening test)", EventStartEnd.NonDefinito),
              [338] = new EgId.EInfoBase("valve open (non confirming closing test)", EventStartEnd.NonDefinito),
              [346] = new EgId.EInfoBase("iFlag tampering (More than 3 wrong iFlag frames received)", EventStartEnd.NonDefinito),
              [370] = new EgId.EInfoBase("Time synchronization status overflow", EventStartEnd.NonDefinito),//
              [371] = new EgId.EInfoBase("Meter Oscillator failure", EventStartEnd.NonDefinito),//
              [500] = new EgId.EInfoBase("’Saved alarms’ cleared", EventStartEnd.NonDefinito),
              [501] = new EgId.EInfoBase("’Saved errors’ cleared", EventStartEnd.NonDefinito),
              [502] = new EgId.EInfoBase("’Saved diagnostics’ cleared", EventStartEnd.NonDefinito),
              [505] = new EgId.EInfoBase("Non authorized metrological battery disconnection event", EventStartEnd.NonDefinito),
              [3003] = new EgId.EInfoBase("Modem parameter change", EventStartEnd.NonDefinito),
              [3276] = new EgId.EInfoBase("Metrological parameter change", EventStartEnd.NonDefinito),

          });

        /// <summary>
        /// ITRON_GALLUS  VF >= 2.16  (R2) LogSource.communication
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> GallusNEWEventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
          new Dictionary<int, EgId.EInfoBase>()
          {
              [0] = new EgId.EInfoBase("General Alarm", EventStartEnd.NonDefinito),
              [2] = new EgId.EInfoBase("Event log clear", EventStartEnd.NonDefinito),
              [8] = new EgId.EInfoBase("Changing tariff program", EventStartEnd.NonDefinito),
              [9] = new EgId.EInfoBase("New callendar programmed", EventStartEnd.NonDefinito),
              [10] = new EgId.EInfoBase("Socket Opening Error", EventStartEnd.NonDefinito),
              [12] = new EgId.EInfoBase("Time sync", EventStartEnd.NonDefinito),
              [31] = new EgId.EInfoBase("Internal battery 10%", EventStartEnd.NonDefinito),
              [34] = new EgId.EInfoBase("External Battery EOL", EventStartEnd.NonDefinito),
              [56] = new EgId.EInfoBase("GPRS parameter log 90% full", EventStartEnd.NonDefinito),
              [57] = new EgId.EInfoBase("GPRS parameter log 100% full", EventStartEnd.NonDefinito),
              [60] = new EgId.EInfoBase("GPRS logbook 90% full", EventStartEnd.NonDefinito),
              [61] = new EgId.EInfoBase("GPRS logbook 100% full", EventStartEnd.NonDefinito),
              [105] = new EgId.EInfoBase("Wrong SIM card pin", EventStartEnd.NonDefinito),
              [106] = new EgId.EInfoBase("SIM card locked due to bad SIM code (before PUK needs to be entered) 1 try remainingl", EventStartEnd.NonDefinito),
              [107] = new EgId.EInfoBase("SIM card locked due to bad SIM code  (PUK needed)", EventStartEnd.NonDefinito),
              [200] = new EgId.EInfoBase("GPRS flight mode workaround enabled", EventStartEnd.NonDefinito),
              [201] = new EgId.EInfoBase("GPRS flight mode workaround disabled", EventStartEnd.NonDefinito),
              [202] = new EgId.EInfoBase("Network registration rejected", EventStartEnd.NonDefinito),
              [257] = new EgId.EInfoBase("Reset counter > 0", EventStartEnd.NonDefinito),
              [258] = new EgId.EInfoBase("Time sync was performed (event)", EventStartEnd.NonDefinito),
              [259] = new EgId.EInfoBase("Stack Error", EventStartEnd.NonDefinito),
              [260] = new EgId.EInfoBase("Self Check (WDT)", EventStartEnd.NonDefinito),
              [263] = new EgId.EInfoBase("Filesystem fatal error", EventStartEnd.NonDefinito),
              [264] = new EgId.EInfoBase("Network registration rejected", EventStartEnd.NonDefinito),
              [265] = new EgId.EInfoBase("Volume corruption", EventStartEnd.NonDefinito),
              [267] = new EgId.EInfoBase("Gas temperature out of range", EventStartEnd.NonDefinito),
              [268] = new EgId.EInfoBase("Gas temperature sensor error", EventStartEnd.NonDefinito),
              [269] = new EgId.EInfoBase("Battery change timeout", EventStartEnd.NonDefinito),
              [270] = new EgId.EInfoBase("Pressure out of range", EventStartEnd.NonDefinito),
              [271] = new EgId.EInfoBase("Pressure sensor error", EventStartEnd.NonDefinito),
              [278] = new EgId.EInfoBase("Non authorised battery change", EventStartEnd.NonDefinito),
              [279] = new EgId.EInfoBase("No external battery", EventStartEnd.NonDefinito),
              [280] = new EgId.EInfoBase("Backflow", EventStartEnd.NonDefinito),
              [281] = new EgId.EInfoBase("Overflow 1", EventStartEnd.NonDefinito),
              [282] = new EgId.EInfoBase("Overflow 2", EventStartEnd.NonDefinito),
              [283] = new EgId.EInfoBase("Power reset", EventStartEnd.NonDefinito),
              [284] = new EgId.EInfoBase("Loss of power source", EventStartEnd.NonDefinito),
              [286] = new EgId.EInfoBase("Internal battery 90% empty", EventStartEnd.NonDefinito),
              [287] = new EgId.EInfoBase("Internal Battery EOL", EventStartEnd.NonDefinito),
              [288] = new EgId.EInfoBase("External Battery 90% empty", EventStartEnd.NonDefinito),
              [289] = new EgId.EInfoBase("External Battery EOL", EventStartEnd.NonDefinito),
              [290] = new EgId.EInfoBase("Entered Maintenance mode", EventStartEnd.NonDefinito),
              [291] = new EgId.EInfoBase("Exited Maintenance mode", EventStartEnd.NonDefinito),
              [296] = new EgId.EInfoBase("FW update started", EventStartEnd.NonDefinito),
              [302] = new EgId.EInfo("Update and restart of new FW version successful", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
              [303] = new EgId.EInfo("Update and restart of new FW version failed", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneFallita),
              [305] = new EgId.EInfoBase("CRC legally parameter", EventStartEnd.NonDefinito),
              [306] = new EgId.EInfoBase("Log 90% legally parameter", EventStartEnd.NonDefinito),
              [307] = new EgId.EInfoBase("Log full legally parameter", EventStartEnd.NonDefinito),
              [308] = new EgId.EInfoBase("Clear log legally parameter", EventStartEnd.NonDefinito),
              [315] = new EgId.EInfoBase("Event log 90%", EventStartEnd.NonDefinito),
              [316] = new EgId.EInfoBase("Event log full", EventStartEnd.NonDefinito),
              [319] = new EgId.EInfoBase("Magnetic tamper", EventStartEnd.NonDefinito),
              [320] = new EgId.EInfoBase("MID cover opening", EventStartEnd.NonDefinito),
              [321] = new EgId.EInfoBase("Open Battery housing", EventStartEnd.NonDefinito),
              [322] = new EgId.EInfoBase("High temperature tampering", EventStartEnd.NonDefinito),
              [323] = new EgId.EInfoBase("Low temperature tampering", EventStartEnd.NonDefinito),
              [328] = new EgId.EInfoBase("NMID Event log cleared", EventStartEnd.NonDefinito),
              [331] = new EgId.EInfoBase("Valve changed to open pos.", EventStartEnd.NonDefinito),
              [332] = new EgId.EInfoBase("Valve changed to close pos.", EventStartEnd.NonDefinito),
              [334] = new EgId.EInfoBase("Valve leak", EventStartEnd.NonDefinito),
              [336] = new EgId.EInfoBase("Valve end of life", EventStartEnd.NonDefinito),
              [337] = new EgId.EInfoBase("valve close (non confirming opening test)", EventStartEnd.NonDefinito),
              [338] = new EgId.EInfoBase("valve open (non confirming closing test)", EventStartEnd.NonDefinito),
              [344] = new EgId.EInfoBase("leak test failure", EventStartEnd.NonDefinito),
              [351] = new EgId.EInfoBase("Could not reach System (offline) for too long", EventStartEnd.NonDefinito),
              [379] = new EgId.EInfoBase("I/M Association Disabled", EventStartEnd.NonDefinito),
              [500] = new EgId.EInfoBase("All alarm flags cleared. The saved state is also cleared", EventStartEnd.NonDefinito),
              [501] = new EgId.EInfoBase("No answer from modem", EventStartEnd.NonDefinito),
              [502] = new EgId.EInfoBase("Not able to set parameters after factory reset", EventStartEnd.NonDefinito),
              [503] = new EgId.EInfoBase("Not able to set flow control parameters", EventStartEnd.NonDefinito),
              [504] = new EgId.EInfoBase("Not able to set GPRS service class", EventStartEnd.NonDefinito),
              [505] = new EgId.EInfoBase("Not able to set Multislot class", EventStartEnd.NonDefinito),
              [506] = new EgId.EInfoBase("Not able to set Modem Baudrate", EventStartEnd.NonDefinito),
              [507] = new EgId.EInfoBase("Not able to disable antenna detection", EventStartEnd.NonDefinito),
              [509] = new EgId.EInfoBase("Not able to store GPRS settings in modem", EventStartEnd.NonDefinito),
              [510] = new EgId.EInfoBase("No answer from modem", EventStartEnd.NonDefinito),
              [511] = new EgId.EInfoBase("Not able to set the modem sleepmode", EventStartEnd.NonDefinito),
              [513] = new EgId.EInfoBase("Missing sim card", EventStartEnd.NonDefinito),
              [514] = new EgId.EInfoBase("Bad Sim PIN code attempt", EventStartEnd.NonDefinito),
              [515] = new EgId.EInfoBase("Only one attempt left to enter pin code", EventStartEnd.NonDefinito),
              [516] = new EgId.EInfoBase("Not able to set PDP context Connection parameters", EventStartEnd.NonDefinito),
              [517] = new EgId.EInfoBase("Not able to set TCP connection parameters", EventStartEnd.NonDefinito),
              [518] = new EgId.EInfoBase("Not able to open TCP socket", EventStartEnd.NonDefinito),
              [519] = new EgId.EInfoBase("Not able to get IP adress", EventStartEnd.NonDefinito),
              [520] = new EgId.EInfoBase("TCP data read issue", EventStartEnd.NonDefinito),
              [521] = new EgId.EInfoBase("TCP data send issue", EventStartEnd.NonDefinito),
              [522] = new EgId.EInfoBase("Not able to close TCP session", EventStartEnd.NonDefinito),
              [523] = new EgId.EInfoBase("Not able to delete TCP session handler", EventStartEnd.NonDefinito),
              [524] = new EgId.EInfoBase("Received a KTCPNOTIF 0", EventStartEnd.NonDefinito),
              [525] = new EgId.EInfoBase("Received a KTCPNOTIF 1", EventStartEnd.NonDefinito),
              [526] = new EgId.EInfoBase("Received a KTCPNOTIF 2", EventStartEnd.NonDefinito),
              [527] = new EgId.EInfoBase("Received a KTCPNOTIF 3", EventStartEnd.NonDefinito),
              [528] = new EgId.EInfoBase("Received a KTCPNOTIF 4", EventStartEnd.NonDefinito),
              [529] = new EgId.EInfoBase("Received a KTCPNOTIF 5", EventStartEnd.NonDefinito),
              [530] = new EgId.EInfoBase("Received a KTCPNOTIF 6", EventStartEnd.NonDefinito),
              [531] = new EgId.EInfoBase("Received a KTCPNOTIF 7", EventStartEnd.NonDefinito),
              [532] = new EgId.EInfoBase("Received a KTCPNOTIF 8", EventStartEnd.NonDefinito),
              [533] = new EgId.EInfoBase("Received a KTCPNOTIF 9", EventStartEnd.NonDefinito),
              [534] = new EgId.EInfoBase("Received a KTCPNOTIF 10", EventStartEnd.NonDefinito),
              [535] = new EgId.EInfoBase("Received a KTCPNOTIF 11", EventStartEnd.NonDefinito),
              [537] = new EgId.EInfoBase("Not able to read RSSI value", EventStartEnd.NonDefinito),
              [538] = new EgId.EInfoBase("Not able to read operator name", EventStartEnd.NonDefinito),
              [539] = new EgId.EInfoBase("Not able to read IMEI", EventStartEnd.NonDefinito),
              [540] = new EgId.EInfoBase("Not able to read IMSI", EventStartEnd.NonDefinito),
              [541] = new EgId.EInfoBase("Not able to read ICCID", EventStartEnd.NonDefinito),
              [542] = new EgId.EInfoBase("Not abe to read Modem FW version", EventStartEnd.NonDefinito),
              [543] = new EgId.EInfoBase("Not able to get Power class", EventStartEnd.NonDefinito),
              [544] = new EgId.EInfoBase("Not able to change power class setting", EventStartEnd.NonDefinito),
              [545] = new EgId.EInfoBase("Not able to set power class setting", EventStartEnd.NonDefinito),
              [546] = new EgId.EInfoBase("FW update verification success", EventStartEnd.NonDefinito),
              [547] = new EgId.EInfoBase("FW update verification failed", EventStartEnd.NonDefinito),
              [548] = new EgId.EInfoBase("Not able to close connection", EventStartEnd.NonDefinito),
              [549] = new EgId.EInfoBase("Modem power on issue", EventStartEnd.NonDefinito),
              [550] = new EgId.EInfoBase("Modem power off issue", EventStartEnd.NonDefinito),
              [551] = new EgId.EInfoBase("Not able to register on the network", EventStartEnd.NonDefinito),
              [559] = new EgId.EInfoBase("Valve pin code changed", EventStartEnd.NonDefinito),
              [560] = new EgId.EInfoBase("HDLC communication", EventStartEnd.NonDefinito),
              [562] = new EgId.EInfoBase("DST active", EventStartEnd.NonDefinito),
              [563] = new EgId.EInfoBase("Invalid Valve pin entered", EventStartEnd.NonDefinito),
              [573] = new EgId.EInfoBase("Valve asked to close : Offline for too long", EventStartEnd.NonDefinito),
              [580] = new EgId.EInfoBase("Valve Released", EventStartEnd.NonDefinito),
              [600] = new EgId.EInfoBase("Not able to log a metrological param change", EventStartEnd.NonDefinito),
              [601] = new EgId.EInfoBase("CIG metrological logbook 90% full", EventStartEnd.NonDefinito),
              [602] = new EgId.EInfoBase("CIG metrological logbook 100% full", EventStartEnd.NonDefinito),
              [603] = new EgId.EInfoBase("CIG metrological logbook cleared", EventStartEnd.NonDefinito),
              [610] = new EgId.EInfoBase("Not able to log a non-metrological param change", EventStartEnd.NonDefinito),
              [611] = new EgId.EInfoBase("Measurement algorithm failure", EventStartEnd.NonDefinito),
              [612] = new EgId.EInfoBase("UNITS DEV STATUS MOD", EventStartEnd.NonDefinito),
              [613] = new EgId.EInfoBase("Scripted valve closure with EOB Local", EventStartEnd.NonDefinito),
              [614] = new EgId.EInfoBase("Scripted valve closure with EOB Remote", EventStartEnd.NonDefinito),
              [615] = new EgId.EInfoBase("same as FC_POW_INT_CRIT", EventStartEnd.NonDefinito),
              [616] = new EgId.EInfoBase("Valve closure asked due to Non authorized battery change", EventStartEnd.NonDefinito),
              [617] = new EgId.EInfoBase("Valve closure asked due to Critical battery level", EventStartEnd.NonDefinito),
              [618] = new EgId.EInfoBase("Valve closure asked by System", EventStartEnd.NonDefinito),
              [619] = new EgId.EInfoBase("Valve closure asked due to being offline for too long", EventStartEnd.NonDefinito),
              [620] = new EgId.EInfoBase("PIN OK", EventStartEnd.NonDefinito),
              [621] = new EgId.EInfoBase("Valve Released", EventStartEnd.NonDefinito),
              [622] = new EgId.EInfoBase("Valve Released expired", EventStartEnd.NonDefinito),
              [623] = new EgId.EInfoBase("Untight valve", EventStartEnd.NonDefinito),
              [624] = new EgId.EInfoBase("Not able to move the valve", EventStartEnd.NonDefinito),
              [625] = new EgId.EInfoBase("Masterkey update", EventStartEnd.NonDefinito),
              [626] = new EgId.EInfoBase("Management key update", EventStartEnd.NonDefinito),
              [627] = new EgId.EInfoBase("I/M  key update", EventStartEnd.NonDefinito),
              [628] = new EgId.EInfoBase("Guarantor key update", EventStartEnd.NonDefinito),
              [639] = new EgId.EInfoBase("PGV modified", EventStartEnd.NonDefinito),
              [640] = new EgId.EInfoBase("Gas Hour modified", EventStartEnd.NonDefinito),
              [641] = new EgId.EInfoBase("Billing period updated", EventStartEnd.NonDefinito),
              [651] = new EgId.EInfoBase("I/M session OK", EventStartEnd.NonDefinito),
              [652] = new EgId.EInfoBase("Frame counter Threshold modified", EventStartEnd.NonDefinito),
              [653] = new EgId.EInfoBase("DST activation time modified / Timezone settings modified / DST mode modified", EventStartEnd.NonDefinito),
              [655] = new EgId.EInfoBase("PDR changed", EventStartEnd.NonDefinito),
              [656] = new EgId.EInfoBase("Base temperature modified", EventStartEnd.NonDefinito),
              [657] = new EgId.EInfoBase("Fallback temperature modified", EventStartEnd.NonDefinito),
              [662] = new EgId.EInfoBase("Valve closure requested due to tampering", EventStartEnd.NonDefinito),
              [700] = new EgId.EInfoBase("Low voltage detector reset flag", EventStartEnd.NonDefinito),
              [701] = new EgId.EInfoBase("Illegal memory access reset flag", EventStartEnd.NonDefinito),
              [702] = new EgId.EInfoBase("RAM parity error reset flag", EventStartEnd.NonDefinito),
              [704] = new EgId.EInfoBase("Watchdog timer reset flag", EventStartEnd.NonDefinito),
              [707] = new EgId.EInfoBase("TRAP flag", EventStartEnd.NonDefinito),
              [708] = new EgId.EInfoBase("Bad mailbox CRC", EventStartEnd.NonDefinito),
              [709] = new EgId.EInfoBase("FS was rebuild", EventStartEnd.NonDefinito),

          });

        /// <summary>
        /// ITRON_ISMP LogSource.standard
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> IsmpEventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
        new Dictionary<int, EgId.EInfoBase>()
        {
            [0] = new EgId.EInfo("General Alarm", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
            [1] = new EgId.EInfoBase("Reset counter > 0", EventStartEnd.NonDefinito),
            [2] = new EgId.EInfo("Event log clear", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiNonMetrologici),
            [3] = new EgId.EInfo("Time Synchronization in modem", EventStartEnd.NonDefinito, EgId.SincroClockNonMetrologica),
            [4] = new EgId.EInfo("Oscillator failure in comm board", EventStartEnd.NonDefinito, EgId.MalfunzionamentoComponenteInterno),
            [8] = new EgId.EInfoBase("Changing tariff program", EventStartEnd.NonDefinito),
            [9] = new EgId.EInfo("Program new tariff table", EventStartEnd.NonDefinito, EgId.ProgPianoTariffario),
            [10] = new EgId.EInfoBase("Socket Opening Error", EventStartEnd.NonDefinito),
            [12] = new EgId.EInfoBase("Time sync or excess deviation", EventStartEnd.NonDefinito),
            [31] = new EgId.EInfoBase("Internal battery 10%", EventStartEnd.NonDefinito),
            [32] = new EgId.EInfo("battery change event", EventStartEnd.NonDefinito, EgId.CambioBatteria),
            [34] = new EgId.EInfoBase("No external power", EventStartEnd.NonDefinito),
            [39] = new EgId.EInfo("Database corruption", EventStartEnd.NonDefinito, EgId.DBCorrotto),
            [41] = new EgId.EInfo("Firmware update process start", EventStartEnd.NonDefinito, EgId.FirmwareInizioAggiornamento),
            [42] = new EgId.EInfo("Firmware update CRC wrong", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
            [43] = new EgId.EInfo("New firmware activation", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
            [44] = new EgId.EInfo("Firmware update started", EventStartEnd.NonDefinito, EgId.FirmwareInizioAggiornamento),
            [45] = new EgId.EInfo("Firmware non-legal CRC wrong", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
            [52] = new EgId.EInfoBase("Modem error register reset", EventStartEnd.NonDefinito),
            [53] = new EgId.EInfo("Modem diagnostic register reset", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiNonMetrologici),
            [55] = new EgId.EInfoBase("Modem parameter structure CRC error", EventStartEnd.NonDefinito),
            [56] = new EgId.EInfoBase("Modem Parameter log 90%", EventStartEnd.NonDefinito),
            [57] = new EgId.EInfoBase("Modem parameter log full", EventStartEnd.NonDefinito),
            [58] = new EgId.EInfoBase("Modem parameter log clear", EventStartEnd.NonDefinito),
            [60] = new EgId.EInfo("Modem Event log 90%", EventStartEnd.NonDefinito, EgId.RegistroEventi90),
            [61] = new EgId.EInfo("Modem event log full", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
            [62] = new EgId.EInfo("Modem event log clear", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiNonMetrologici),
            [109] = new EgId.EInfo("Modem update and restart of new FW version successful", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
            [110] = new EgId.EInfo("Modem update and restart of new FW version failed", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
            [111] = new EgId.EInfoBase("File transfer has started", EventStartEnd.NonDefinito),
            [112] = new EgId.EInfo("File transfer has succeed", EventStartEnd.NonDefinito, EgId.FirmwareScaricato),
            [113] = new EgId.EInfo("File transfer has failed", EventStartEnd.NonDefinito, EgId.FirmwareScaricamentoFallimento),
            [121] = new EgId.EInfo("Database was reset", EventStartEnd.NonDefinito, EgId.DBReset),
            [258] = new EgId.EInfo("Time synchronization applied", EventStartEnd.NonDefinito, EgId.SincroClockOK),
            [260] = new EgId.EInfoBase("Self Check (WDT)", EventStartEnd.NonDefinito),
            [261] = new EgId.EInfoBase("External memory error", EventStartEnd.NonDefinito),
            [262] = new EgId.EInfoBase("Option board alarm", EventStartEnd.NonDefinito),
            [263] = new EgId.EInfoBase("Root block restored from mirror", EventStartEnd.NonDefinito),
            [264] = new EgId.EInfoBase("Filesystem CRC wrong", EventStartEnd.NonDefinito),
            [265] = new EgId.EInfoBase("Volume corruption", EventStartEnd.NonDefinito),
            [266] = new EgId.EInfoBase("Gas compressibility out of range", EventStartEnd.NonDefinito),
            [267] = new EgId.EInfoBase("Gas temperature out of range", EventStartEnd.NonDefinito),
            [268] = new EgId.EInfoBase("Gas temperature sensor error", EventStartEnd.NonDefinito),
            [270] = new EgId.EInfoBase("Gas pressure out of range", EventStartEnd.NonDefinito),
            [271] = new EgId.EInfo("Gas pressure sensor error", EventStartEnd.NonDefinito, EgId.GuastoSensorePressione),
            [273] = new EgId.EInfoBase("Ambient temperature out of range", EventStartEnd.NonDefinito),
            [274] = new EgId.EInfoBase("Ambient temperature sensor error", EventStartEnd.NonDefinito),
            [276] = new EgId.EInfoBase("Ambient pressure out of range", EventStartEnd.NonDefinito),
            [277] = new EgId.EInfo("Ambient pressure sensor error", EventStartEnd.NonDefinito, EgId.GuastoSensorePressione),
            [278] = new EgId.EInfo("Unauthorized battery change event", EventStartEnd.NonDefinito, EgId.CambioBatteria),
            [279] = new EgId.EInfoBase("Battery Disconnection", EventStartEnd.NonDefinito),
            [280] = new EgId.EInfoBase("Backflow", EventStartEnd.NonDefinito),
            [281] = new EgId.EInfoBase("Overflow 1", EventStartEnd.NonDefinito),
            [282] = new EgId.EInfoBase("Overflow 2", EventStartEnd.NonDefinito),
            [283] = new EgId.EInfo("Reset/changed battery", EventStartEnd.NonDefinito, EgId.CambioBatteria),
            [284] = new EgId.EInfo("30 minutes without external power", EventStartEnd.NonDefinito, EgId.MancanzaAlimentazioneEsterna),
            [285] = new EgId.EInfoBase("Main Power failure", EventStartEnd.NonDefinito),
            [286] = new EgId.EInfoBase("Internal battery 90%", EventStartEnd.NonDefinito),
            [287] = new EgId.EInfoBase("Internal Battery EOL", EventStartEnd.NonDefinito),
            [288] = new EgId.EInfoBase("External battery EOL", EventStartEnd.NonDefinito),
            [290] = new EgId.EInfo("Programming mode", EventStartEnd.Inizio, EgId.ModificaParametro),
            [291] = new EgId.EInfo("Programming mode", EventStartEnd.Fine, EgId.ModificaParametro),
            [292] = new EgId.EInfoBase("Change in operation status, except programming mode", EventStartEnd.NonDefinito),
            [293] = new EgId.EInfo("Volume database corrupt", EventStartEnd.NonDefinito, EgId.DBCorrotto),
            [295] = new EgId.EInfo("Legally FW CRC wrong", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
            [296] = new EgId.EInfo("Update FW Start", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneInizio),
            [297] = new EgId.EInfo("Update FW CRC wrong", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
            [298] = new EgId.EInfo("New FW activate", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneInizio),
            [299] = new EgId.EInfo("Updated FW started", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
            [300] = new EgId.EInfo("Non Legally FW CRC wrong", EventStartEnd.NonDefinito, EgId.FirmwareVerificaFallita),
            [301] = new EgId.EInfoBase("Update FW end", EventStartEnd.NonDefinito),
            [302] = new EgId.EInfoBase("Update and restart of new FW version successful", EventStartEnd.NonDefinito),
            [303] = new EgId.EInfoBase("Update and restart of new FW version failed", EventStartEnd.NonDefinito),
            [305] = new EgId.EInfoBase("CRC legally parameter", EventStartEnd.NonDefinito),
            [306] = new EgId.EInfoBase("Log 90% legally parameter", EventStartEnd.NonDefinito),
            [307] = new EgId.EInfoBase("Log full legally parameter", EventStartEnd.NonDefinito),
            [308] = new EgId.EInfoBase("Clear log legally parameter", EventStartEnd.NonDefinito),
            [310] = new EgId.EInfoBase("CRC parameter", EventStartEnd.NonDefinito),
            [311] = new EgId.EInfoBase("Log 90% parameter", EventStartEnd.NonDefinito),
            [312] = new EgId.EInfoBase("Log full parameter", EventStartEnd.NonDefinito),
            [313] = new EgId.EInfoBase("Clear log parameter", EventStartEnd.NonDefinito),
            [315] = new EgId.EInfo("Event log 90%", EventStartEnd.NonDefinito, EgId.RegistroEventi90),
            [316] = new EgId.EInfo("Event log full", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
            [319] = new EgId.EInfoBase("Magnetic tamper attempt", EventStartEnd.NonDefinito),
            [320] = new EgId.EInfoBase("Tamper metrological", EventStartEnd.NonDefinito),
            [321] = new EgId.EInfoBase("Open housing", EventStartEnd.NonDefinito),
            [322] = new EgId.EInfoBase("Meter was heaten up for tamper", EventStartEnd.NonDefinito),
            [323] = new EgId.EInfoBase("Meter was cooled down for tamper", EventStartEnd.NonDefinito),
            [326] = new EgId.EInfo("Non-MID event log 90%", EventStartEnd.NonDefinito, EgId.RegistroEventi90),
            [327] = new EgId.EInfo("Non-MID event log full", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
            [328] = new EgId.EInfo("Non-MID event log cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiNonMetrologici),
            [331] = new EgId.EInfo("Valve changed to open pos.", EventStartEnd.NonDefinito, EgId.ValveApertura),
            [332] = new EgId.EInfo("Valve changed to close pos.", EventStartEnd.NonDefinito, EgId.ValveChiusaComando),
            [333] = new EgId.EInfoBase("Valve moving", EventStartEnd.NonDefinito),
            [334] = new EgId.EInfo("Valve leak", EventStartEnd.NonDefinito, EgId.ValveChiusaMaPerditePresenti),
            [335] = new EgId.EInfo("Valve sticking", EventStartEnd.NonDefinito, EgId.ValveBloccata),
            [336] = new EgId.EInfoBase("Valve end of life", EventStartEnd.NonDefinito),
            [337] = new EgId.EInfo("valve close (non confirming opening test)", EventStartEnd.NonDefinito, EgId.ValveChiusaComando),
            [338] = new EgId.EInfo("valve open (non confirming closing test)", EventStartEnd.NonDefinito, EgId.ValveApertura),
            [346] = new EgId.EInfoBase("iFlag tampering (More than 3 wrong iFlag frames received)", EventStartEnd.NonDefinito),
            [370] = new EgId.EInfo("Time synchronization status overflow", EventStartEnd.NonDefinito, EgId.SincroClockFallita),
            [371] = new EgId.EInfo("Meter Oscillator failure", EventStartEnd.NonDefinito, EgId.MalfunzionamentoComponenteInterno),
            [500] = new EgId.EInfoBase("Saved alarms cleared", EventStartEnd.NonDefinito),
            [501] = new EgId.EInfoBase("Saved errors cleared", EventStartEnd.NonDefinito),
            [502] = new EgId.EInfoBase("Saved diagnostics cleared", EventStartEnd.NonDefinito),
            [505] = new EgId.EInfoBase("Non authorized metrological battery disconnection event", EventStartEnd.NonDefinito),

        });

        /// <summary>
        /// ITRON_ISMP LogSource.metrological
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> IsmpParameterDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
            new Dictionary<int, EgId.EInfoBase>()
            {
                [0] = new EgId.EInfoBase("Vm", EventStartEnd.NonDefinito),
                [1] = new EgId.EInfoBase("Vb", EventStartEnd.NonDefinito),
                [2] = new EgId.EInfoBase("Vma", EventStartEnd.NonDefinito),
                [3] = new EgId.EInfoBase("Vba", EventStartEnd.NonDefinito),
                [4] = new EgId.EInfoBase("Current Active Tariff", EventStartEnd.NonDefinito),
                [5] = new EgId.EInfoBase("Tariff Registers Indexes", EventStartEnd.NonDefinito),
                [6] = new EgId.EInfoBase("Tariff Registers under Alarm", EventStartEnd.NonDefinito),
                [7] = new EgId.EInfoBase("Tariff Registers", EventStartEnd.NonDefinito),
                [9] = new EgId.EInfoBase("Tariff 1", EventStartEnd.NonDefinito),
                [10] = new EgId.EInfoBase("Tariff 1 alarm", EventStartEnd.NonDefinito),
                [11] = new EgId.EInfoBase("Tariff 2", EventStartEnd.NonDefinito),
                [12] = new EgId.EInfoBase("Tariff 2 alarm", EventStartEnd.NonDefinito),
                [13] = new EgId.EInfoBase("Tariff 3", EventStartEnd.NonDefinito),
                [14] = new EgId.EInfoBase("Tariff 3 alarm", EventStartEnd.NonDefinito),
                [16] = new EgId.EInfoBase("Used Z - Calc formula", EventStartEnd.NonDefinito),
                [17] = new EgId.EInfoBase("Alarm counting mode", EventStartEnd.NonDefinito),
                [18] = new EgId.EInfoBase("Conversion mode", EventStartEnd.NonDefinito),
                [19] = new EgId.EInfoBase("Molar CO2", EventStartEnd.NonDefinito),
                [21] = new EgId.EInfoBase("Molar N2", EventStartEnd.NonDefinito),
                [22] = new EgId.EInfoBase("Molar H2", EventStartEnd.NonDefinito),
                [24] = new EgId.EInfoBase("Calorific Value", EventStartEnd.NonDefinito),
                [25] = new EgId.EInfoBase("Pulse weight", EventStartEnd.NonDefinito),
                [26] = new EgId.EInfoBase("Relative Gas density", EventStartEnd.NonDefinito),
                [27] = new EgId.EInfoBase("Gas density", EventStartEnd.NonDefinito),
                [29] = new EgId.EInfoBase("Density Air", EventStartEnd.NonDefinito),
                [30] = new EgId.EInfoBase("Firmware version legal", EventStartEnd.NonDefinito),
                [34] = new EgId.EInfoBase("Measuring period", EventStartEnd.NonDefinito),
                [35] = new EgId.EInfoBase("Calculation period", EventStartEnd.NonDefinito),
                [36] = new EgId.EInfoBase("Pulse count period", EventStartEnd.NonDefinito),
                [37] = new EgId.EInfoBase("Volume logging period", EventStartEnd.NonDefinito),
                [38] = new EgId.EInfoBase("Tariff", EventStartEnd.NonDefinito),
                [39] = new EgId.EInfoBase("System save period", EventStartEnd.NonDefinito),
                [40] = new EgId.EInfoBase("Gashour", EventStartEnd.NonDefinito),
                [41] = new EgId.EInfoBase("Gasday", EventStartEnd.NonDefinito),
                [42] = new EgId.EInfoBase("Gasmonth", EventStartEnd.NonDefinito),
                [45] = new EgId.EInfoBase("Time", EventStartEnd.NonDefinito),
                [55] = new EgId.EInfoBase("Pressure sensor: serial number", EventStartEnd.NonDefinito),
                [56] = new EgId.EInfoBase("Pressure sensor: coefficients", EventStartEnd.NonDefinito),
                [57] = new EgId.EInfoBase("Pressure sensor: offset", EventStartEnd.NonDefinito),
                [58] = new EgId.EInfoBase("Pressure sensor: gain", EventStartEnd.NonDefinito),
                [59] = new EgId.EInfoBase("Temperature sensor: serial number", EventStartEnd.NonDefinito),
                [60] = new EgId.EInfoBase("Temperature sensor: Coefficients", EventStartEnd.NonDefinito),
                [61] = new EgId.EInfoBase("Temperature sensor: Offset", EventStartEnd.NonDefinito),
                [62] = new EgId.EInfoBase("Temperature sensor: Gain", EventStartEnd.NonDefinito),
                [64] = new EgId.EInfoBase("Temperature: Base", EventStartEnd.NonDefinito),
                [65] = new EgId.EInfoBase("Temperature: Default", EventStartEnd.NonDefinito),
                [66] = new EgId.EInfoBase("Temperature: Fallback", EventStartEnd.NonDefinito),
                [67] = new EgId.EInfoBase("Temperature: Threshold high", EventStartEnd.NonDefinito),
                [68] = new EgId.EInfoBase("Temperature: Threshold low", EventStartEnd.NonDefinito),
                [69] = new EgId.EInfoBase("Temperature: Reference AGA8", EventStartEnd.NonDefinito),
                [71] = new EgId.EInfoBase("Pressure: Base", EventStartEnd.NonDefinito),
                [72] = new EgId.EInfoBase("Pressure: Default", EventStartEnd.NonDefinito),
                [73] = new EgId.EInfoBase("Pressure: Fallback", EventStartEnd.NonDefinito),
                [74] = new EgId.EInfoBase("Pressure: Threshold high", EventStartEnd.NonDefinito),
                [75] = new EgId.EInfoBase("Pressure: Threshold low", EventStartEnd.NonDefinito),
                [76] = new EgId.EInfoBase("Pressure: Reference AGA8", EventStartEnd.NonDefinito),
                [80] = new EgId.EInfoBase("Compressibility: Ratio Default", EventStartEnd.NonDefinito),
                [81] = new EgId.EInfoBase("Compressibility: Ratio Fallback", EventStartEnd.NonDefinito),
                [82] = new EgId.EInfoBase("Compressibility: Threshold high", EventStartEnd.NonDefinito),
                [83] = new EgId.EInfoBase("Compressibility: Threshold high", EventStartEnd.NonDefinito),
                [85] = new EgId.EInfoBase("Active alarm", EventStartEnd.NonDefinito),
                [86] = new EgId.EInfoBase("Saved Alarm", EventStartEnd.NonDefinito),
                [88] = new EgId.EInfoBase("Output configuration [1]", EventStartEnd.NonDefinito),
                [89] = new EgId.EInfoBase("Output configuration [2]", EventStartEnd.NonDefinito),
                [90] = new EgId.EInfoBase("Alarm mask [1]", EventStartEnd.NonDefinito),
                [91] = new EgId.EInfoBase("Alarm mask [2]", EventStartEnd.NonDefinito),
                [96] = new EgId.EInfoBase("Pulse configuration [1]", EventStartEnd.NonDefinito),
                [97] = new EgId.EInfoBase("Pulse configuration [2]", EventStartEnd.NonDefinito),
                [99] = new EgId.EInfoBase("Default capacity", EventStartEnd.NonDefinito),
                [100] = new EgId.EInfoBase("Low battery threshold", EventStartEnd.NonDefinito),
                [101] = new EgId.EInfoBase("Pulse weight(μl config)", EventStartEnd.NonDefinito),
                [102] = new EgId.EInfoBase("Meter error at Qmin", EventStartEnd.NonDefinito),
                [103] = new EgId.EInfoBase("Meter error at 0,2Qmax", EventStartEnd.NonDefinito),
                [104] = new EgId.EInfoBase("Meter error at Qmax", EventStartEnd.NonDefinito),
                [105] = new EgId.EInfoBase("Meter type", EventStartEnd.NonDefinito),
                [106] = new EgId.EInfoBase("T-Gradient for error", EventStartEnd.NonDefinito),
                [107] = new EgId.EInfoBase("T-Offset for error", EventStartEnd.NonDefinito),

            });

        /// <summary>
        /// Itron CorusCompact ed Ecora
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> CorusCompactDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
        new Dictionary<int, EgId.EInfoBase>()
        {
            [0] = new EgId.EInfoBase("General Alarm", EventStartEnd.NonDefinito),
            [1] = new EgId.EInfoBase("Reset counter > 0", EventStartEnd.NonDefinito),
            [2] = new EgId.EInfoBase("Event log clear", EventStartEnd.NonDefinito),
            [3] = new EgId.EInfoBase("Time Synchronization in modem", EventStartEnd.NonDefinito),
            [8] = new EgId.EInfoBase("Changing tariff program", EventStartEnd.NonDefinito),
            [9] = new EgId.EInfoBase("Program new tariff table", EventStartEnd.NonDefinito),
            [10] = new EgId.EInfoBase("Socket Opening Error", EventStartEnd.NonDefinito),
            [12] = new EgId.EInfoBase("Time sync or excess deviation", EventStartEnd.NonDefinito),
            [31] = new EgId.EInfoBase("Internal battery 10%", EventStartEnd.NonDefinito),
            [32] = new EgId.EInfoBase("battery change event", EventStartEnd.NonDefinito),
            [34] = new EgId.EInfoBase("No external power", EventStartEnd.NonDefinito),
            [39] = new EgId.EInfoBase("Database corruption", EventStartEnd.NonDefinito),
            [41] = new EgId.EInfoBase("Firmware update process start", EventStartEnd.NonDefinito),
            [42] = new EgId.EInfoBase("Firmware update CRC wrong", EventStartEnd.NonDefinito),
            [43] = new EgId.EInfoBase("New firmware activation", EventStartEnd.NonDefinito),
            [44] = new EgId.EInfoBase("Firmware update started", EventStartEnd.NonDefinito),
            [45] = new EgId.EInfoBase("Firmware non-legal CRC wrong", EventStartEnd.NonDefinito),
            [52] = new EgId.EInfoBase("Modem error register reset", EventStartEnd.NonDefinito),
            [53] = new EgId.EInfoBase("Modem diagnostic register reset", EventStartEnd.NonDefinito),
            [55] = new EgId.EInfoBase("Modem parameter structure CRC error", EventStartEnd.NonDefinito),
            [56] = new EgId.EInfoBase("Modem Parameter log 90%", EventStartEnd.NonDefinito),
            [57] = new EgId.EInfoBase("Modem parameter log full", EventStartEnd.NonDefinito),
            [58] = new EgId.EInfoBase("Modem parameter log clear", EventStartEnd.NonDefinito),
            [60] = new EgId.EInfoBase("Modem Event log 90%", EventStartEnd.NonDefinito),
            [61] = new EgId.EInfoBase("Modem event log full", EventStartEnd.NonDefinito),
            [62] = new EgId.EInfoBase("Modem event log clear", EventStartEnd.NonDefinito),
            [121] = new EgId.EInfoBase("Database was reset", EventStartEnd.NonDefinito),
            [259] = new EgId.EInfoBase("Stack Error", EventStartEnd.NonDefinito),
            [260] = new EgId.EInfoBase("Self Check (WDT)", EventStartEnd.NonDefinito),
            [261] = new EgId.EInfoBase("External memory error", EventStartEnd.NonDefinito),
            [262] = new EgId.EInfoBase("Option board alarm", EventStartEnd.NonDefinito),
            [263] = new EgId.EInfoBase("Root block restored from mirror", EventStartEnd.NonDefinito),
            [264] = new EgId.EInfoBase("Filesystem CRC wrong", EventStartEnd.NonDefinito),
            [265] = new EgId.EInfoBase("Volume corruption", EventStartEnd.NonDefinito),
            [266] = new EgId.EInfoBase("Gas compressibility out of range", EventStartEnd.NonDefinito),
            [267] = new EgId.EInfoBase("Gas temperature out of range", EventStartEnd.NonDefinito),
            [268] = new EgId.EInfoBase("Gas temperature sensor error", EventStartEnd.NonDefinito),
            [270] = new EgId.EInfoBase("Gas pressure out of range", EventStartEnd.NonDefinito),
            [271] = new EgId.EInfoBase("Gas pressure sensor error", EventStartEnd.NonDefinito),
            [273] = new EgId.EInfoBase("Ambient temperature out of range", EventStartEnd.NonDefinito),
            [274] = new EgId.EInfoBase("Ambient temperature sensor error", EventStartEnd.NonDefinito),
            [276] = new EgId.EInfoBase("Ambient pressure out of range", EventStartEnd.NonDefinito),
            [277] = new EgId.EInfoBase("Ambient pressure sensor error", EventStartEnd.NonDefinito),
            [280] = new EgId.EInfoBase("Backflow", EventStartEnd.NonDefinito),
            [281] = new EgId.EInfoBase("Overflow 1", EventStartEnd.NonDefinito),
            [282] = new EgId.EInfoBase("Overflow 2", EventStartEnd.NonDefinito),
            [283] = new EgId.EInfoBase("Reset/changed battery", EventStartEnd.NonDefinito),
            [284] = new EgId.EInfoBase("30 minutes without external power", EventStartEnd.NonDefinito),
            [285] = new EgId.EInfoBase("Main Power failure", EventStartEnd.NonDefinito),
            [286] = new EgId.EInfoBase("Internal battery 90%", EventStartEnd.NonDefinito),
            [287] = new EgId.EInfoBase("Internal Battery EOL", EventStartEnd.NonDefinito),
            [288] = new EgId.EInfoBase("External battery EOL", EventStartEnd.NonDefinito),
            [290] = new EgId.EInfoBase("Opening programming mode", EventStartEnd.NonDefinito),
            [291] = new EgId.EInfoBase("Closing programming mode", EventStartEnd.NonDefinito),
            [292] = new EgId.EInfoBase("Change in operation status, except programming mode", EventStartEnd.NonDefinito),
            [293] = new EgId.EInfoBase("Volume database corrupt", EventStartEnd.NonDefinito),
            [295] = new EgId.EInfoBase("Legally FW CRC wrong", EventStartEnd.NonDefinito),
            [296] = new EgId.EInfoBase("Update FW Start", EventStartEnd.NonDefinito),
            [297] = new EgId.EInfoBase("Update FW CRC wrong", EventStartEnd.NonDefinito),
            [298] = new EgId.EInfoBase("New FW activate", EventStartEnd.NonDefinito),
            [299] = new EgId.EInfoBase("Updated FW started", EventStartEnd.NonDefinito),
            [300] = new EgId.EInfoBase("Non Legally FW CRC wrong", EventStartEnd.NonDefinito),
            [301] = new EgId.EInfoBase("Not described", EventStartEnd.NonDefinito),
            [302] = new EgId.EInfoBase("Update and restart of new FW version successful", EventStartEnd.NonDefinito),
            [303] = new EgId.EInfoBase("Update and restart of new FW version failed", EventStartEnd.NonDefinito),
            [305] = new EgId.EInfoBase("CRC legally parameter", EventStartEnd.NonDefinito),
            [306] = new EgId.EInfoBase("Log 90% legally parameter", EventStartEnd.NonDefinito),
            [307] = new EgId.EInfoBase("Log full legally parameter", EventStartEnd.NonDefinito),
            [308] = new EgId.EInfoBase("Clear log legally parameter", EventStartEnd.NonDefinito),
            [310] = new EgId.EInfoBase("CRC parameter", EventStartEnd.NonDefinito),
            [311] = new EgId.EInfoBase("Log 90% parameter", EventStartEnd.NonDefinito),
            [312] = new EgId.EInfoBase("Log full parameter", EventStartEnd.NonDefinito),
            [313] = new EgId.EInfoBase("Clear log parameter", EventStartEnd.NonDefinito),
            [315] = new EgId.EInfoBase("Event log 90%", EventStartEnd.NonDefinito),
            [316] = new EgId.EInfoBase("Event log full", EventStartEnd.NonDefinito),
            [319] = new EgId.EInfoBase("Magnetic tamper attempt", EventStartEnd.NonDefinito),
            [320] = new EgId.EInfoBase("Tamper metrological", EventStartEnd.NonDefinito),
            [321] = new EgId.EInfoBase("Open housing", EventStartEnd.NonDefinito),
            [322] = new EgId.EInfoBase("Meter was heaten up for tamper", EventStartEnd.NonDefinito),
            [323] = new EgId.EInfoBase("Meter was cooled down for tamper", EventStartEnd.NonDefinito),
            [330] = new EgId.EInfoBase("Valve problems", EventStartEnd.NonDefinito),
            [331] = new EgId.EInfoBase("Valve changed to open pos.", EventStartEnd.NonDefinito),
            [332] = new EgId.EInfoBase("Valve changed to close pos.", EventStartEnd.NonDefinito),
            [333] = new EgId.EInfoBase("Valve moving", EventStartEnd.NonDefinito),
            [334] = new EgId.EInfoBase("Valve leak", EventStartEnd.NonDefinito),
            [335] = new EgId.EInfoBase("Valve sticking", EventStartEnd.NonDefinito),
            [336] = new EgId.EInfoBase("Valve end of life", EventStartEnd.NonDefinito),
            [337] = new EgId.EInfoBase("valve close (non confirming opening test)", EventStartEnd.NonDefinito),
            [338] = new EgId.EInfoBase("vlave open (non confirming closing test)", EventStartEnd.NonDefinito),
            [339] = new EgId.EInfoBase("Not described", EventStartEnd.NonDefinito),
            [340] = new EgId.EInfoBase("BLinK@ Error", EventStartEnd.NonDefinito),
            [341] = new EgId.EInfoBase("BLinK@ authentication", EventStartEnd.NonDefinito),
            [342] = new EgId.EInfoBase("IFLAG user Incorrect password", EventStartEnd.NonDefinito),
            [346] = new EgId.EInfoBase("iFlag tampering (More than 3 wrong iFlag frames received)", EventStartEnd.NonDefinito),
            [500] = new EgId.EInfoBase("’Saved alarms’ cleared", EventStartEnd.NonDefinito),
            [501] = new EgId.EInfoBase("’Saved errors’ cleared", EventStartEnd.NonDefinito),
            [502] = new EgId.EInfoBase("’Saved diagnostics’ cleared", EventStartEnd.NonDefinito),
            [3003] = new EgId.EInfoBase("Modem parameter change", EventStartEnd.NonDefinito),
            [3276] = new EgId.EInfoBase("Metrological parameter change", EventStartEnd.NonDefinito),
        });

        /// <summary>
        /// Itron Corus  (Nota: ci sono alcuni buchi)
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> CorusDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
            new Dictionary<int, EgId.EInfoBase>()
            {
                [1] = new EgId.EInfo("Reset apparato", EventStartEnd.NonDefinito, EgId.ResetApparato),
                [2] = new EgId.EInfo("Reset registro eventi metrologici", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici),
                [3] = new EgId.EInfo("Reset eventi NON metrologici", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiNonMetrologici),
                [4] = new EgId.EInfoBase("Inizio All On/Off", EventStartEnd.Inizio),
                [5] = new EgId.EInfoBase("Fine All On/Off", EventStartEnd.Fine),
                [6] = new EgId.EInfo("Allarme Antifrode On", EventStartEnd.Inizio, EgId.RilevataManomissioneTamper),
                [7] = new EgId.EInfo("Allarme Antifrode Off", EventStartEnd.Fine, EgId.RilevataManomissioneTamper),
                [8] = new EgId.EInfo("Inizia nuova tariffa", EventStartEnd.NonDefinito, EgId.AttivazPianoTariffario),
                [9] = new EgId.EInfo("Nuova tariffa program.", EventStartEnd.NonDefinito, EgId.ProgPianoTariffario),
                [10] = new EgId.EInfoBase("Sincronizzazione maggiore di 2h (on)", EventStartEnd.Inizio),
                [11] = new EgId.EInfo("Sincronizzazione inferiore a 60s", EventStartEnd.NonDefinito, EgId.SincroClockNonNecessaria),
                [12] = new EgId.EInfo("Sincronizzazione compresa tra 60s e 2h", EventStartEnd.NonDefinito, EgId.SincroClockOK),
                [13] = new EgId.EInfo("Comunicazione Locale", EventStartEnd.NonDefinito, EgId.ConnessioneLocale),
                [14] = new EgId.EInfo("Comunicazione Remota", EventStartEnd.NonDefinito, EgId.ConnessioneRemota),
                [15] = new EgId.EInfo("Modifica parametri metrologici", EventStartEnd.NonDefinito, EgId.ConfigurazioneParametroMetrologico),
                [16] = new EgId.EInfo("Modifica parametri NON metrologici", EventStartEnd.NonDefinito, EgId.ConfigurazioneParametroNonMetrologico),
                [17] = new EgId.EInfo("Modalità Progr.", EventStartEnd.NonDefinito, EgId.ConfigurazioneIiniziSessioneProgrammazione),
                [18] = new EgId.EInfo("Fine Program. OK", EventStartEnd.NonDefinito, EgId.ConfigurazioneChiusuraSessioneProgrammazioneConSuccesso),
                [19] = new EgId.EInfo("Fine Program. KO", EventStartEnd.NonDefinito, EgId.ConfigurazioneChiusuraSessioneProgrammazioneFallita),

                [22] = new EgId.EInfoBase("Al M di sistema ON", EventStartEnd.Inizio),
                [23] = new EgId.EInfoBase("Al M di sistema OFF", EventStartEnd.Fine),

                [26] = new EgId.EInfo("Reg. Eventi Pieno On", EventStartEnd.Inizio, EgId.RegistroEventiPieno),
                [27] = new EgId.EInfo("Reg. Eventi 90% On", EventStartEnd.Inizio, EgId.RegistroEventi90),
                [28] = new EgId.EInfo("Inizio All. Metrol", EventStartEnd.NonDefinito, EgId.AttivazioneAllarme),
                [29] = new EgId.EInfo("Fine All. Metrol", EventStartEnd.NonDefinito, EgId.CessazioneAllarme),
                [30] = new EgId.EInfoBase("Module Download", EventStartEnd.NonDefinito),
                [31] = new EgId.EInfoBase("Module Upgrade", EventStartEnd.NonDefinito),
                [32] = new EgId.EInfoBase("Inizio All C HIGH", EventStartEnd.Inizio),
                [33] = new EgId.EInfoBase("Fine All C HIGH", EventStartEnd.Fine),
                [34] = new EgId.EInfoBase("Inizio All C LOW", EventStartEnd.Inizio),
                [35] = new EgId.EInfoBase("Fine All C LOW", EventStartEnd.Fine),
                [36] = new EgId.EInfoBase("Inizio All Qlorda LOW", EventStartEnd.Inizio),
                [37] = new EgId.EInfoBase("Fine All Qlorda LOW", EventStartEnd.Fine),
                [38] = new EgId.EInfoBase("Inizio All Qlorda HIGH", EventStartEnd.Inizio),
                [39] = new EgId.EInfoBase("Fine All Qlorda HIGH", EventStartEnd.Fine),

                //Per gli eventi di superamento soglia:
                //assegno gli eventi di soglia alta o bassa agli eventi "Avviso"
                //Assegno gli eventi di soglia Altaalta o BassaBassa per gli eventi di tipo "Soglia min" e "Soglia max"
                [44] = new EgId.EInfo("All avviso P alta ON", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneValleAlta),
                [45] = new EgId.EInfo("All avviso P alta OFF", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneValleAlta),
                [46] = new EgId.EInfo("All avviso P bassa ON", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneValleBassa),
                [47] = new EgId.EInfo("All avviso P bassa OFF", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneValleBassa),
                [48] = new EgId.EInfo("Soglia Max Temp. On.", EventStartEnd.Inizio, EgId.SuperamentoSogliaTemperaturaAltaAlta),
                [49] = new EgId.EInfo("Soglia Max Temp. Off", EventStartEnd.Fine, EgId.SuperamentoSogliaTemperaturaAltaAlta),
                [50] = new EgId.EInfo("Soglia Min. Temp. On", EventStartEnd.Inizio, EgId.SuperamentoSogliaTemperaturaBassaBassa),
                [51] = new EgId.EInfo("Soglia Min. Temp. Off", EventStartEnd.Fine, EgId.SuperamentoSogliaTemperaturaBassaBassa),
                [52] = new EgId.EInfo("Allarme Sens Temp. On", EventStartEnd.Inizio, EgId.GuastoSensoreTemperatura),
                [53] = new EgId.EInfo("Allarme Sens Temp. Off", EventStartEnd.Fine, EgId.GuastoSensoreTemperatura),
                [54] = new EgId.EInfo("All avviso T alta ON", EventStartEnd.Inizio, EgId.SuperamentoSogliaTemperaturaAlta),
                [55] = new EgId.EInfo("All avviso T alta OFF", EventStartEnd.Fine, EgId.SuperamentoSogliaTemperaturaAlta),
                [56] = new EgId.EInfo("All avviso T bassa ON", EventStartEnd.Inizio, EgId.SuperamentoSogliaTemperaturaBassa),
                [57] = new EgId.EInfo("All avviso T bassa OFF", EventStartEnd.Fine, EgId.SuperamentoSogliaTemperaturaBassa),
                [58] = new EgId.EInfo("Soglia Max Press. On", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneValleAltaAlta),
                [59] = new EgId.EInfo("Soglia Max Press. Off", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneValleAltaAlta),
                [60] = new EgId.EInfo("Soglia Min. Press. On", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneValleBassaBassa),
                [61] = new EgId.EInfo("Soglia Min. Press. Off", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneValleBassaBassa),
                [62] = new EgId.EInfo("Allarme Sens. Press. On", EventStartEnd.Inizio, EgId.GuastoSensorePressione),
                [63] = new EgId.EInfo("Allarme Sens. Press. Off", EventStartEnd.Fine, EgId.GuastoSensorePressione),

                [66] = new EgId.EInfoBase("Al P/I di sistema ON", EventStartEnd.Inizio),
                [67] = new EgId.EInfoBase("Cambio Modalità", EventStartEnd.NonDefinito),
                [68] = new EgId.EInfo("Modifica password", EventStartEnd.NonDefinito, EgId.PasswordModificata),
                [69] = new EgId.EInfo("Restore password", EventStartEnd.NonDefinito, EgId.PasswordModificata),

                [72] = new EgId.EInfo("Inizio All Alim.ext", EventStartEnd.Inizio, EgId.MancanzaAlimentazioneEsterna),
                [73] = new EgId.EInfo("Fine All Alim.ext", EventStartEnd.Fine, EgId.MancanzaAlimentazioneEsterna),
                [74] = new EgId.EInfo("Inizio All Batteria", EventStartEnd.Inizio, EgId.BatteriaSottoLivelloCritico),
                [75] = new EgId.EInfo("Fine All Batteria", EventStartEnd.Fine, EgId.BatteriaSottoLivelloCritico),
                [76] = new EgId.EInfo("Inizio All Alim.ext 30 minuti", EventStartEnd.Inizio, EgId.MancanzaAlimentazioneEsterna),
                [77] = new EgId.EInfo("Fine All Alim.ext 30 minuti", EventStartEnd.Fine, EgId.MancanzaAlimentazioneEsterna),

                [84] = new EgId.EInfoBase("Communicazione FC+", EventStartEnd.NonDefinito),
                [85] = new EgId.EInfoBase("Al K di sistema ON", EventStartEnd.Inizio),
                [86] = new EgId.EInfo("Da Inverno ad Estate", EventStartEnd.Inizio, EgId.DSTOraLegale),
                [87] = new EgId.EInfo("Da Estate ad Inverno", EventStartEnd.Fine, EgId.DSTOraLegale),
                [88] = new EgId.EInfoBase("Inizio All comunicazione", EventStartEnd.Inizio),
                [89] = new EgId.EInfoBase("Fine All comunicazione", EventStartEnd.Fine),
                [90] = new EgId.EInfoBase("Fine fatturazione programmato", EventStartEnd.NonDefinito),
                [91] = new EgId.EInfoBase("Fine fatturazione cambio tariffa", EventStartEnd.NonDefinito),
                [92] = new EgId.EInfoBase("Fine fatturazione locale", EventStartEnd.NonDefinito),
                [93] = new EgId.EInfoBase("Fine fatturazione remota", EventStartEnd.NonDefinito),

                [100] = new EgId.EInfoBase("Al P di sistema OFF", EventStartEnd.Fine),
                [101] = new EgId.EInfoBase("Al I di sistema OFF", EventStartEnd.Fine),
                [102] = new EgId.EInfoBase("Al K di sistema OFF", EventStartEnd.Fine),
                [103] = new EgId.EInfo("Reg. Eventi 90% Off", EventStartEnd.Fine, EgId.RegistroEventi90),
                [104] = new EgId.EInfo("Reg. Eventi Pieno Off", EventStartEnd.Fine, EgId.RegistroEventiPieno),
                [105] = new EgId.EInfoBase("Sincronizzazione maggiore di 2h (off)", EventStartEnd.Fine),
                [106] = new EgId.EInfoBase("Inizio All coerenza", EventStartEnd.Inizio),
                [107] = new EgId.EInfo("Inizio All Qconv LOW", EventStartEnd.Inizio, EgId.PortataGasSottoValoreSogliaMinimaProgrammataCutOff),
                [108] = new EgId.EInfo("Inizio All Qconv HIGH", EventStartEnd.Inizio, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),
                [109] = new EgId.EInfo("Inizio All Vol. Conv.", EventStartEnd.Inizio, EgId.AnalogueErrorStationNetVolumeTotalizer), //???
                [110] = new EgId.EInfoBase("Fine All coerenza", EventStartEnd.Fine),
                [111] = new EgId.EInfo("Fine All Qconv LOW", EventStartEnd.Fine, EgId.PortataGasSottoValoreSogliaMinimaProgrammataCutOff),
                [112] = new EgId.EInfo("Fine All Qconv HIGH", EventStartEnd.Fine, EgId.PortataGasSopraValoreSogliaMassimaProgrammataQmax),
                [113] = new EgId.EInfo("Fine All Vol. Corr.", EventStartEnd.Fine, EgId.AnalogueErrorStationNetVolumeTotalizer), //???
                [114] = new EgId.EInfoBase("Init Xemics", EventStartEnd.NonDefinito),
                [115] = new EgId.EInfo("Switch.Prog.ON", EventStartEnd.Inizio, EgId.Programmazione),  //???
                [116] = new EgId.EInfo("Switch.Prog.OFF", EventStartEnd.Fine, EgId.Programmazione),  //???
                [117] = new EgId.EInfoBase("Switch.utente ON", EventStartEnd.Inizio),
                [118] = new EgId.EInfoBase("Switch.utente OFF", EventStartEnd.Fine),
                [119] = new EgId.EInfoBase("Reset all. std", EventStartEnd.NonDefinito),
                [120] = new EgId.EInfoBase("Reset all. metr.", EventStartEnd.NonDefinito),
                [121] = new EgId.EInfo("Reset DBase", EventStartEnd.NonDefinito, EgId.DBReset),
                [122] = new EgId.EInfoBase("Inizio All Batteria F+", EventStartEnd.Inizio),
                [123] = new EgId.EInfoBase("Dbase On", EventStartEnd.Inizio),
                [124] = new EgId.EInfoBase("Dbase Off", EventStartEnd.Fine),
                [125] = new EgId.EInfo("Nuovo Kernel", EventStartEnd.NonDefinito, EgId.FirmwareAggiornato),
            });

        /// <summary>
        /// ELSTER_THEMISPLUS LogSource.standard
        /// N.B. La codifca degli eventi del Themis, riportata in questi 3 dizionari non varia al variare della versione firmware almeno fino alla 1.21.87
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> ThemisEventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
           new Dictionary<int, EgId.EInfoBase>()
           {
               [2] = new EgId.EInfoBase("Reset reg. eventi", EventStartEnd.NonDefinito),
               [8] = new EgId.EInfoBase("New Activity Calendar: Activation", EventStartEnd.NonDefinito),
               [9] = new EgId.EInfoBase("New Activity Calendar: Download", EventStartEnd.NonDefinito),
               [10] = new EgId.EInfoBase("Clock synchronization failed", EventStartEnd.NonDefinito),
               [11] = new EgId.EInfoBase("Clock synchronization non-regulatory-relevant", EventStartEnd.NonDefinito),
               [12] = new EgId.EInfoBase("Clock synchronization regulatory-relevant", EventStartEnd.NonDefinito),
               [20] = new EgId.EInfoBase("Conversion - Volume conversion algorithm failure: start", EventStartEnd.Inizio),
               [22] = new EgId.EInfoBase("Device general failure: start", EventStartEnd.Inizio),
               [26] = new EgId.EInfoBase("UNI-TS Event Log full", EventStartEnd.NonDefinito),
               [27] = new EgId.EInfoBase("UNI-TS Event Log ≥ 90% Full", EventStartEnd.NonDefinito),
               [40] = new EgId.EInfoBase("Gas flow-rate physical above maximum accepted value (out of physical working range): start", EventStartEnd.Inizio),
               [41] = new EgId.EInfoBase("Gas flow-rate physical above maximum accepted value (out of physical working range): end", EventStartEnd.Fine),
               [42] = new EgId.EInfoBase("Gas flow-rate physical below minimum accepted value (out of physical working range): start - Reverse flow detected", EventStartEnd.NonDefinito),
               [52] = new EgId.EInfoBase("Gas pressure broken : start", EventStartEnd.Inizio),
               [53] = new EgId.EInfoBase("Gas pressure broken : end", EventStartEnd.Fine),
               [62] = new EgId.EInfoBase("Gas temperature broken : start", EventStartEnd.Inizio),
               [63] = new EgId.EInfoBase("Gas temperature broken : end", EventStartEnd.Fine),
               [66] = new EgId.EInfoBase("Memory failure", EventStartEnd.NonDefinito),
               [67] = new EgId.EInfoBase("Mode - Device mode (normal, not_configured, maintenance) changed", EventStartEnd.NonDefinito),
               [72] = new EgId.EInfoBase("Power - Main power outage: start", EventStartEnd.Inizio),
               [73] = new EgId.EInfoBase("Power - Main power outage: end", EventStartEnd.Fine),
               [74] = new EgId.EInfoBase("Power - Battery level below 10%: start", EventStartEnd.Inizio),
               [85] = new EgId.EInfoBase("Software - Severe software error", EventStartEnd.NonDefinito),
               [93] = new EgId.EInfoBase("Billing period finished - async remote request", EventStartEnd.NonDefinito),
               [96] = new EgId.EInfoBase("New Firmware upgrade initiated", EventStartEnd.NonDefinito),
               [115] = new EgId.EInfoBase("Disconnection of one or more physical module", EventStartEnd.NonDefinito),
               [116] = new EgId.EInfoBase("Magnetic field application appearance", EventStartEnd.Inizio),
               [117] = new EgId.EInfoBase("Magnetic field application disappearance", EventStartEnd.Fine),
               [118] = new EgId.EInfoBase("Access to electronic part", EventStartEnd.NonDefinito),
               [119] = new EgId.EInfoBase("Decryption error", EventStartEnd.NonDefinito),
               [120] = new EgId.EInfoBase("Authentication error", EventStartEnd.NonDefinito),
               [121] = new EgId.EInfoBase("Unauthorized access", EventStartEnd.NonDefinito),
               [122] = new EgId.EInfoBase("Encryption keys programming", EventStartEnd.NonDefinito),
               [123] = new EgId.EInfoBase("Encryption keys application", EventStartEnd.NonDefinito),
               [124] = new EgId.EInfoBase("Unauthorized Battery Removal", EventStartEnd.NonDefinito),
               [125] = new EgId.EInfoBase("Database Reset", EventStartEnd.NonDefinito),
               [127] = new EgId.EInfoBase("Database Corrupted", EventStartEnd.NonDefinito),
           });

        /// <summary>
        /// ELSTER_THEMISPLUS LogSource.metrological
        /// Nel documento d119-Themisplus_IA_Manual_REV5_006-07-20150128 invece si scrive così:
        /// Following table shows all metrology and not - metrology events that may be logged by themisplus into the Event FIFO Logbook.
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> ThemisMetrologicalEventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
           new Dictionary<int, EgId.EInfoBase>()
           {
               [1] = new EgId.EInfoBase("Reverse Flow (1)", EventStartEnd.NonDefinito),
               [3] = new EgId.EInfoBase("Configuration Update", EventStartEnd.NonDefinito),
               [4] = new EgId.EInfoBase("Power", EventStartEnd.NonDefinito),
               [12] = new EgId.EInfoBase("Magnet On", EventStartEnd.NonDefinito),
               [13] = new EgId.EInfoBase("Magnet Off", EventStartEnd.NonDefinito),
               [15] = new EgId.EInfoBase("Software warning", EventStartEnd.NonDefinito), //Email di Gabriele lunedì 10/07/2017 10:26. Riporta una vecchia email di Manzoli.
               [17] = new EgId.EInfoBase("Optical Port active", EventStartEnd.NonDefinito),
               [18] = new EgId.EInfoBase("Clock Set", EventStartEnd.NonDefinito),
               [20] = new EgId.EInfoBase("High Flow Rate", EventStartEnd.NonDefinito),
               [21] = new EgId.EInfoBase("Environmental Conditions", EventStartEnd.NonDefinito),
               [22] = new EgId.EInfoBase("Device general failure: start", EventStartEnd.Inizio),
               [23] = new EgId.EInfoBase("Metrology Alarm (Permanent) Logbook Log 90% Full", EventStartEnd.NonDefinito),
               [24] = new EgId.EInfoBase("Event Erase", EventStartEnd.NonDefinito),
               [25] = new EgId.EInfoBase("Failed Authentication", EventStartEnd.NonDefinito),
               [28] = new EgId.EInfoBase("Loss of Communication Module", EventStartEnd.NonDefinito),
               [29] = new EgId.EInfoBase("Detection of Communication Module", EventStartEnd.NonDefinito)
           });

        /// <summary>
        /// ELSTER_THEMISPLUS LogSource.metrological_alarm
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> ThemisMetrologicalAlarmDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
           new Dictionary<int, EgId.EInfoBase>()
           {
               [0] = new EgId.EInfoBase("Verification Object Write", EventStartEnd.NonDefinito),
               [2] = new EgId.EInfoBase("Software Upgrade", EventStartEnd.NonDefinito),
               [9] = new EgId.EInfoBase("Metrological Battery Event", EventStartEnd.NonDefinito),
               [10] = new EgId.EInfoBase("Case Opened", EventStartEnd.NonDefinito),
               [11] = new EgId.EInfoBase("Case Closed", EventStartEnd.NonDefinito),
               [16] = new EgId.EInfoBase("Software Restart", EventStartEnd.NonDefinito),
               [27] = new EgId.EInfoBase("Self-Test Failure", EventStartEnd.NonDefinito),
           });

        /// <summary>
        /// ELSTER_EK280 LogSource.standard
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> Ek280EventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
           new Dictionary<int, EgId.EInfoBase>()
           {
               [36867] = new EgId.EInfoBase("Standard event log reset", EventStartEnd.NonDefinito),
               [36868] = new EgId.EInfoBase("Input status transition off to on", EventStartEnd.NonDefinito),
               [36869] = new EgId.EInfoBase("Input status transition on to off", EventStartEnd.NonDefinito),
               [36875] = new EgId.EInfoBase("Clock synchronisation non regulatory relevant", EventStartEnd.NonDefinito),
               [36877] = new EgId.EInfoBase("Local communication session started", EventStartEnd.NonDefinito),
               [36878] = new EgId.EInfoBase("Remote communication session started", EventStartEnd.NonDefinito),
               [36880] = new EgId.EInfoBase("Configuration of single non metrological parameter", EventStartEnd.NonDefinito),
               [36896] = new EgId.EInfoBase("Gas conversion factor above maximum threshold value start", EventStartEnd.Inizio),
               [36897] = new EgId.EInfoBase("Gas conversion factor above maximum threshold value end", EventStartEnd.Fine),
               [36898] = new EgId.EInfoBase("Gas conversion factor below minimum threshold value start", EventStartEnd.Inizio),
               [36899] = new EgId.EInfoBase("Gas conversion factor below minimum threshold value end", EventStartEnd.Fine),
               [36900] = new EgId.EInfoBase("Gas flowrate below minimum threshold value start", EventStartEnd.Inizio),
               [36901] = new EgId.EInfoBase("Gas flowrate below minimum threshold value end", EventStartEnd.Fine),
               [36902] = new EgId.EInfoBase("Gas flowrate above maximum threshold value start", EventStartEnd.Inizio),
               [36903] = new EgId.EInfoBase("Gas flowrate above maximum threshold value end", EventStartEnd.Fine),
               [36908] = new EgId.EInfoBase("Gas pressure limit above maximum threshold value start", EventStartEnd.Inizio),
               [36909] = new EgId.EInfoBase("Gas pressure limit above maximum threshold value end", EventStartEnd.Fine),
               [36910] = new EgId.EInfoBase("Gas pressure limit below minimum threshold value start", EventStartEnd.Inizio),
               [36911] = new EgId.EInfoBase("Gas pressure limit below minimum threshold value end", EventStartEnd.Fine),
               [36918] = new EgId.EInfoBase("Gas temperature limit above maximum threshold value start", EventStartEnd.Inizio),
               [36919] = new EgId.EInfoBase("Gas temperature limit above maximum threshold value end", EventStartEnd.Fine),
               [36920] = new EgId.EInfoBase("Gas temperature limit below minimum threshold value start", EventStartEnd.Inizio),
               [36921] = new EgId.EInfoBase("Gas temperature limit below minimum threshold value end", EventStartEnd.Fine),
               [36931] = new EgId.EInfoBase("Device mode changed", EventStartEnd.NonDefinito),
               [36932] = new EgId.EInfoBase("Password changed", EventStartEnd.NonDefinito),
               [36933] = new EgId.EInfoBase("Password default restored", EventStartEnd.NonDefinito),
               [36936] = new EgId.EInfoBase("Main power outage start", EventStartEnd.Inizio),
               [36937] = new EgId.EInfoBase("Main power outage end", EventStartEnd.Fine),
               [36938] = new EgId.EInfoBase("Battery power below10 percent start", EventStartEnd.Inizio),
               [36939] = new EgId.EInfoBase("Battery power below10 percent end", EventStartEnd.Fine),
               [36940] = new EgId.EInfoBase("Mains power failure for more than 30 minutes start", EventStartEnd.Inizio),
               [36941] = new EgId.EInfoBase("Mains power failure for more than 30 minutes end", EventStartEnd.Fine),
               [36948] = new EgId.EInfoBase("Remote communication failure", EventStartEnd.NonDefinito),
               [36950] = new EgId.EInfoBase("Daylight saving time start", EventStartEnd.Inizio),
               [36951] = new EgId.EInfoBase("Daylight saving time end", EventStartEnd.Fine),
               [36952] = new EgId.EInfoBase("General remote communication error start", EventStartEnd.Inizio),
               [36953] = new EgId.EInfoBase("General remote communication error end", EventStartEnd.Fine),
               [36954] = new EgId.EInfoBase("Billing period finished regular", EventStartEnd.NonDefinito),
               [36955] = new EgId.EInfoBase("Billing period finished change of tariff calendar", EventStartEnd.NonDefinito),
               [36956] = new EgId.EInfoBase("Billing period finished asynchron local request", EventStartEnd.NonDefinito),
               [36957] = new EgId.EInfoBase("Billing period finished asynchron remote request", EventStartEnd.NonDefinito),
           });

        /// <summary>
        /// ELSTER_EK280 LogSource.metrological
        /// </summary>
        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> Ek280MetrologicalEventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
           new Dictionary<int, EgId.EInfoBase>()
           {
               [36865] = new EgId.EInfoBase("Device reset", EventStartEnd.NonDefinito),
               [36866] = new EgId.EInfoBase("Metrological event log reset", EventStartEnd.NonDefinito),
               [36872] = new EgId.EInfoBase("New calendar activation", EventStartEnd.NonDefinito),
               [36873] = new EgId.EInfoBase("New calendar configuration", EventStartEnd.NonDefinito),
               [36874] = new EgId.EInfoBase("Clock synchronisation failed", EventStartEnd.NonDefinito),
               [36876] = new EgId.EInfoBase("Clock synchronisation regulatory relevant", EventStartEnd.NonDefinito),
               [36879] = new EgId.EInfoBase("Configuration of single metrological parameter", EventStartEnd.NonDefinito),
               [36881] = new EgId.EInfoBase("Configuration programming session started", EventStartEnd.NonDefinito),
               [36882] = new EgId.EInfoBase("Configuration programming session successful ended", EventStartEnd.NonDefinito),
               [36883] = new EgId.EInfoBase("Configuration programming sessionUn successful ended", EventStartEnd.NonDefinito),
               [36886] = new EgId.EInfoBase("Device general failure started", EventStartEnd.NonDefinito),
               [36887] = new EgId.EInfoBase("Device general failure ended", EventStartEnd.NonDefinito),
               [36890] = new EgId.EInfoBase("Metrological event logbook full", EventStartEnd.NonDefinito),
               [36891] = new EgId.EInfoBase("Metrological event logbook90 percent full", EventStartEnd.NonDefinito),
               [36894] = new EgId.EInfoBase("Firmware downloaded and ready forUpgrade", EventStartEnd.NonDefinito),
               [36895] = new EgId.EInfoBase("FirmwareUpdate executed", EventStartEnd.NonDefinito),
               [36912] = new EgId.EInfoBase("Gas pressure physical above maximum threshold value start", EventStartEnd.Inizio),
               [36913] = new EgId.EInfoBase("Gas pressure physical above maximum threshold value end", EventStartEnd.Fine),
               [36914] = new EgId.EInfoBase("Gas pressure physical below minimum threshold value start", EventStartEnd.Inizio),
               [36915] = new EgId.EInfoBase("Gas pressure physical below minimum threshold value end", EventStartEnd.Fine),
               [36922] = new EgId.EInfoBase("Gas temperature phys above maximum threshold value start", EventStartEnd.Inizio),
               [36923] = new EgId.EInfoBase("Gas temperature phys above maximum threshold value end", EventStartEnd.Fine),
               [36924] = new EgId.EInfoBase("Gas temperature phys below minimum threshold value start", EventStartEnd.Inizio),
               [36925] = new EgId.EInfoBase("Gas temperature phys below minimum threshold value end", EventStartEnd.Fine),
           });


    }
}