namespace SharedDataStore
{
    public static class EgId
    {
        public class EInfoBase
        {
            public string description;
            public EventStartEnd fase;
            public EInfoBase(string desc, EventStartEnd phase)
            {
                this.description = desc;
                this.fase = phase;
            }
            public virtual int? globalID { get { return null; } }
        }

        public class EInfo : EInfoBase
        {
            public override int? globalID { get { return globID; } }
            private int globID;
            public EInfo(string desc, EventStartEnd phase, int globID)
                : base(desc, phase)
            {
                this.globID = globID;
            }
        }

        public class EInfoFIO : EInfo
        {
            /// <summary>
            /// Contiene le informazioni che verranno scritte nel campo InfoAggiuntive1
            /// </summary>
            public string Info1;

            /// <summary>
            /// Se true la fase inizo-fine letta dal dispositivo viene sovrascritta da quella presente nel dizionario
            /// </summary>
            public bool ForcePhase;

            public EInfoFIO(string desc, string info1, EventStartEnd phase, int globID, bool Force_Phase)
                : base(desc, phase, globID)
            {
                Info1 = info1;
                ForcePhase = Force_Phase;
            }
        }

        public const int Unknown = 0;
        public const int ResetRegistroEventiNonMetrologici = 1;
        public const int ResetApparato = 2;
        public const int ResetRegistroEventiMetrologici = 3;
        public const int SincroClockOK = 4;
        public const int SincroClockNonNecessaria = 5;
        public const int SincroClockNonMetrologica = 6;
        public const int SincroClockFallita = 7;
        public const int RegistroEventi90 = 8;
        public const int RegistroEventiPieno = 9;
        public const int AttivazPianoTariffario = 10;
        public const int ProgPianoTariffario = 11;
        public const int ErroreGenerico = 12;
        public const int FirmwareAggiornato = 13;
        public const int FirmwareScaricato = 14;
        public const int FirmwareInizioAggiornamento = 15;
        public const int FirmwareVerificaOK = 16;
        public const int FirmwareVerificaFallita = 17;
        public const int FirmwareDataProg = 18;
        public const int FirmwareAttivazioneOK = 19;
        public const int FirmwareAttivazioneFallita = 20;
        public const int StatoUNITSModificato = 21;
        public const int OFGModificata = 22;
        public const int DBReset = 23;
        public const int DBResetAggFirmware = 24;
        public const int DBCorrotto = 25;
        public const int ValveConfigModificata = 26;
        public const int ValveChiusaPerdite = 27;
        public const int ValveChiusaBatteria = 28;
        public const int ValveChiusaSottoSoglia = 29;
        public const int ValveChiusaErroreMisura = 30;
        public const int ValvePWDNonValida = 31;
        public const int ValveProbComunicazione = 32;
        public const int ValvePWDNuova = 33;
        public const int ValveReadyPWD = 34;
        public const int ValveReadyComunicazione = 35;
        public const int ValveFinestra = 36;
        public const int ValveChiusaMaPerditePresenti = 37;
        public const int ValveBloccata = 38;
        public const int RichiestaRemota = 39;
        public const int TentativoComunicazioneSCADAPrimario = 40;
        public const int SuccessoComunicazioneSCADAPrimario = 41;
        public const int FallimentoComunicazioneSCADAPrimario = 42;
        public const int FineComunicazioneSCADAPrimario = 43;
        public const int SuccessoInvioAllarmeViaSMS = 44;
        public const int RicezioneSMSAvvio = 45;
        public const int RicezioneSMSModificaParametro = 46;
        public const int PresenzaOperatore = 47;
        public const int ModificaLocaleRitardoPresenzaOperatore = 48;
        public const int TermineManualePresenzaOperatore = 49;
        public const int TermineAutomaticoPresenzaOperatore = 50;
        public const int TentativoConnessioneLocale = 51;
        public const int ConnessioneLocale = 52;
        public const int FallimentoConnessioneLocale = 53;
        public const int ModoficaRemotaParametro = 54;
        public const int ModoficaLocaleParametro = 55;
        public const int CambioStatoIngressoDigitale1 = 56;
        public const int CambioStatoIngressoDigitale2 = 57;
        public const int CambioStatoIngressoDigitale3 = 58;
        public const int CambioStatoIngressoDigitale4 = 59;
        public const int CambioStatoIngressoDigitale5 = 60;
        public const int CambioStatoIngressoDigitale6 = 61;
        public const int CambioStatoIngressoDigitale7 = 62;
        public const int CambioStatoIngressoDigitale8 = 63;
        public const int SuperamentoSogliaPressioneMonteAlta = 64;
        public const int SuperamentoSogliaPressioneMonteBassa = 65;
        public const int SuperamentoSogliaPressioneValleAlta = 66;
        public const int SuperamentoSogliaPressioneValleBassa = 67;
        public const int TimeoutPresenzaOperatore = 68;
        public const int MancanzaAlimentazioneEsterna = 69;
        public const int MalfunzionamentoComponenteInterno = 70;
        public const int ErroreSensorePressioneMonte = 71;
        public const int ErroreSensorePressioneValle = 72;
        public const int FallimentoComunicazioneDriverDiComunicazione = 73;
        public const int FallimentoComunicazioneDriverDiAllarme = 74;
        public const int SuccessoComunicazioneDriverDiComunicazione = 75;
        public const int FirmwareScaricamentoFallimento = 76;
        public const int FirmwareAttivazioneInizio = 77;
        public const int RiavvioAFreddo = 78;
        public const int RiavvioACaldo = 79;
        public const int RiavvioModem = 80;
        public const int InizioComunicazioneSCADAPrimario = 81;
        public const int InvioAllarmeViaSMS = 82;
        public const int FallimentoInvioSMS = 83;
        public const int GuastoInterno = 84;
        public const int GuastoSensorePressione = 85;
        public const int CambioBatteria = 86;
        public const int CessazioneAllarme = 87;
        public const int AttivazioneAllarme = 88;
        public const int SegnaleMedioOrario = 89;
        public const int SegnaleIstantaneo = 90;
        public const int TentativoComunicazioneSCADASecondario = 91;
        public const int InizioComunicazioneSCADASecondario = 92;
        public const int SuccessoComunicazioneSCADASecondario = 93;
        public const int FallimentoComunicazioneSCADASecondario = 94;
        public const int FineComunicazioneSCADASecondario = 95;
        public const int EsecuzioneSnapshotPerChiusuraPeriodoDiFatturazione = 96;
        public const int ValveApertura = 97;
        public const int ValveChiusaScheduler = 98;
        public const int ValveChiusaMaxTentativiFrode = 99;
        public const int ValveChiusaComando = 100;
        public const int ValveChiusaTimeoutCambioBatteria = 101;
        public const int AllarmeIngressoDigitale1 = 102;
        public const int AllarmeIngressoDigitale2 = 103;
        public const int AllarmeIngressoDigitale3 = 104;
        public const int AllarmeIngressoDigitale4 = 105;
        public const int AllarmeIngressoDigitale5 = 106;
        public const int AllarmeIngressoDigitale6 = 107;
        public const int AllarmeIngressoDigitale7 = 108;
        public const int AllarmeIngressoDigitale8 = 109;
        public const int SuperamentoSoglia = 110;
        public const int RiavvioDaRemoto = 111;
        public const int RichiestaStoriciPressDaRemoto = 112;
        public const int RichiestaTuttiStoriciDaRemoto = 113;
        public const int RichiestaStoriciJournalDaRemoto = 114;
        public const int ModificaParametro = 115;
        public const int RichiestaAggiornamentoFirmwareDaRemoto = 116;
        public const int RicezioneSMSMalformato = 117;
        public const int AttivazioneManualeDellaConnessioneRemota = 118;
        public const int FinestraManutenzione = 119;
        public const int FinestraManutenzioneFallimentoGuastoHardware = 120;
        public const int FinestraManutenzioneFallimentoGuastoSoftware = 121;
        public const int ConnessioneRemota = 122;                                          //GW 6.4.14.6.2
        public const int TimeoutConnessioneRemota = 123;
        public const int MeteringPointIdentifierModificato = 124;
        public const int TemperaturaBaseAggiornata = 125;
        public const int TemperaturaRimpiazzoAggiornata = 126;
        public const int AlgoritmoSincronizzazioneModificato = 127;
        public const int PredisposizioniOrologioModificate = 128;
        public const int SoglieFrameCounterModificate = 129;
        public const int InstallerMaintainerAttivazione = 130;
        public const int InstallerMaintainerUtentiModificati = 131;
        public const int PeriodoFatturazioneAggiornato = 132;
        public const int PushScheduler1Modificato = 133;
        public const int PushSetup1Modificato = 134;
        public const int PushScheduler2Modificato = 135;
        public const int PushSetup2Modificato = 136;
        public const int PushScheduler3Modificato = 137;
        public const int PushSetup3Modificato = 138;
        public const int PushScheduler4Modificato = 139;
        public const int PushSetup4Modificato = 140;
        public const int PM1PowerLevelIncrementato = 141;
        public const int PM1PowerLevelDiminuito = 142;
        public const int PM1PowerLevelRaggiuntoMassimo = 143;
        public const int PM1PowerLevelRaggiuntoMinimo = 144;
        public const int PM1ChannelModificato = 145;
        public const int PM1ActiveMode = 146;


        public const int PM1Orphanedmode = 149;
        public const int PM1PIBAggiornato = 150;
        public const int PM1MIBAggiornato = 151;
        public const int PM1AccessosincronoModificato = 152;
        public const int PM1PeriodosincronoModificato = 153;
        public const int PM1MaintenanceWindowModificata = 154;
        public const int PM1OrphanedmodeSogliamodificata = 155;
        public const int PM1parametriAffiliazioneModificati = 156;
        public const int RFModuleSecondaryAddressModificato = 157;
        public const int ModificataMasterKey = 158;
        public const int ModificataManagementClientKey = 159;
        public const int ModificataInstallerMaintenanceClientKey = 160;
        public const int ModificataGuarantorAuthorityClientKey = 161;
        public const int ModificataGatewayClientKey = 162;
        public const int ModificataBroadcastingClientKey = 163;
        public const int RimozioneNonAutorizzataBatteria = 164;
        public const int ProgrammazioneChiaviCrittografiche = 165;
        public const int AttivazioneChiaviCrittografiche = 166;
        public const int ChiusuraPeriodoFatturazione = 167;
        public const int ChiusuraPeriodoFatturazioneModificaPianoTariffario = 168;
        public const int FinePeriodoFatturazioneRichiestaLocaleAsincrona = 169;
        public const int FinePeriodoFatturazioneRichiestaRemotaAsincrona = 170;
        //public const int BatteriaSopraLivelloCritico = 171;   Non è un evento di per sè ma la fine dell'evento BatteriaSottoLivelloCritico
        public const int BatteriaSottoLivelloCritico = 172;
        public const int DisconnessioneDiUnoOPiùModuliFisici = 173;
        public const int RilevataInterferenzaCampiEsterni = 174;
        public const int AccessoParteElettronica = 175;
        public const int DecrittazioneErrore = 176;
        public const int AutenticazioneErrore = 177;
        public const int AccessoNonAutorizzato = 178;
        public const int AlimentazioneLivelloBatteriaInferioreA10 = 179;
        public const int AlimentazioneMancanzaRete = 180;
        public const int GuastoDispositivoMisuratorePrimario = 181;
        public const int RilevataManomissioneTamper = 182;
        public const int ErroreStampa = 183;
        public const int ErroreModuloComunicazioneRemota = 184;
        public const int GraveErroreSoftware = 185;
        public const int DSTOraLegale = 186;
        public const int ErroreGeneralePush = 187;
        public const int InputAusiliarioNAttivo = 188;
        public const int InputAusiliarioRilevazioneContinuitàCaviON = 189;

        public const int ConfigurazioneParametroMetrologico = 191;
        public const int ConfigurazioneParametroNonMetrologico = 192;
        public const int ConfigurazioneIiniziSessioneProgrammazione = 193;
        public const int ConfigurazioneChiusuraSessioneProgrammazioneConSuccesso = 194;
        public const int ConfigurazioneChiusuraSessioneProgrammazioneFallita = 195;
        public const int AlgoritmoMisurainErrore = 196;
        public const int FattoreConversioneGasSopraValoreSogliaMaxProgrammata = 197;
        public const int FattoreConversioneGasSottoValoreSogliaMinimaProgrammata = 198;
        public const int PortataGasSottoValoreSogliaMinimaProgrammataCutOff = 199;
        public const int PortataGasSopraValoreSogliaMassimaProgrammataQmax = 200;
        public const int PortataSuperioreValoreMassimoConsentitoFuoriIntervalloLavoro = 201;
        public const int PressioneGasSopraValoreMassimoFisicoFuoriCampoLavoro = 202;
        public const int PressioneGasSottoValoreMinimofisicoafuoricampolavoro = 203;
        public const int LimitetemperaturaGassopraSogliaMassimaProgrammata = 204;
        public const int LimiteTemperaturaGasSottoSogliaMinimaProgrammata = 205;
        public const int TemperaturaGasSopraValoreMassimo = 206;
        public const int TemperaturaGasSottoValoreMinimo = 207;
        public const int NessunValoreUsabilePressionDifferenziale = 208;
        public const int ErroreUnitàMisuraeConversioneEsterna = 209;
        public const int FlussoInversoGas = 210;
        public const int TemperaturaGuasta = 211;
        public const int GuastoGascromatografo = 212;
        public const int ErroreMemoria = 213;
        public const int PasswordModificata = 214;
        public const int PasswordDefaultRipristinata = 215;
        public const int MancanzaAlimentazioneCritica = 216;
        public const int MancanzaAlimentazionePrimaria = 217;
        public const int AssociazioneInstallerMaintaner = 218;
        public const int AperturaFinestraGSM = 219;
        public const int AperturaFinestraIM = 220;
        public const int StatoValvolaSconosciuto = 221;
        public const int ValvolaChiusa = 222;
        public const int ValvolaProntaApertura = 223;
        public const int TemperaturaGasFuoriRange = 224;
        public const int AvvisoGenerico = 225;
        public const int AttivazioneNuovoProfiloTariffario = 226;
        public const int SyncroClockTroppoGrande = 227;        //Differenza troppo grande
        public const int ValveInvalidAction = 228;
        public const int AllarmeCanale1DC = 229;
        public const int AllarmeCanale2DC = 230;
        public const int AllarmeCanale3DC = 231;
        public const int AllarmeCanale4DC = 232;
        public const int AllarmeCanale1AC = 233;
        public const int AllarmeCanale2AC = 234;
        public const int AllarmeCanale3AC = 235;
        public const int AllarmeCanale4AC = 236;
        public const int AllarmeCanaleOFF = 237;
        public const int AllarmeCanaleFREQ = 238;
        public const int BatteriaGSMSottoLivelloCritico = 239;
        public const int AllarmeHardwareSalvataggioDati = 240;
        public const int DisallineamentoCalibrazione = 241;
        public const int AllarmeHardware = 242;
        public const int AllarmeDiagnostica = 243;
        public const int EventoNonPiùDisponibile = 244;
        public const int LastGasp = 245;
        public const int ValveTestOpeningFailed = 246;
        public const int ValveTestClosingFailed = 247;

        public const int UpstreamPressureLine1_FaultThresholdLow = 248;
        public const int UpstreamPressureLine1_AlarmThresholdLowLow = 249;
        public const int UpstreamPressureLine1_AlarmThresholdLow = 250;
        public const int UpstreamPressureLine1_AlarmThresholdHigh = 251;
        public const int UpstreamPressureLine1_AlarmThresholdHighHigh = 252;
        public const int UpstreamPressureLine1_FaultThresholdHigh = 253;
        public const int UpstreamPressureLine1_ThresholdMaxRange = 254;

        public const int UpstreamPressureLine2_FaultThresholdLow = 255;
        public const int UpstreamPressureLine2_AlarmThresholdLowLow = 256;
        public const int UpstreamPressureLine2_AlarmThresholdLow = 257;
        public const int UpstreamPressureLine2_AlarmThresholdHigh = 258;
        public const int UpstreamPressureLine2_AlarmThresholdHighHigh = 259;
        public const int UpstreamPressureLine2_FaultThresholdHigh = 260;
        public const int UpstreamPressureLine2_ThresholdMaxRange = 261;

        public const int DownstreamPressure_FaultThresholdLow = 262;
        public const int DownstreamPressure_AlarmThresholdLowLow = 263;
        public const int DownstreamPressure_AlarmThresholdLow = 264;
        public const int DownstreamPressure_AlarmThresholdHigh = 265;
        public const int DownstreamPressure_AlarmThresholdHighHigh = 266;
        public const int DownstreamPressure_FaultThresholdHigh = 267;
        public const int DownstreamPressure_ThresholdMaxRange = 268;

        public const int GasTemperature_FaultThresholdLow = 269;
        public const int GasTemperature_AlarmThresholdLowLow = 270;
        public const int GasTemperature_AlarmThresholdLow = 271;
        public const int GasTemperature_AlarmThresholdHigh = 272;
        public const int GasTemperature_AlarmThresholdHighHigh = 273;
        public const int GasTemperature_FaultThresholdHigh = 274;
        public const int GasTemperature_ThresholdMaxRange = 275;

        public const int GrossFlowLine1_FaultThresholdLow = 276;
        public const int GrossFlowLine1_AlarmThresholdLowLow = 277;
        public const int GrossFlowLine1_AlarmThresholdLow = 278;
        public const int GrossFlowLine1_AlarmThresholdHigh = 279;
        public const int GrossFlowLine1_AlarmThresholdHighHigh = 280;
        public const int GrossFlowLine1_FaultThresholdHigh = 281;
        public const int GrossFlowLine1_ThresholdMaxRange = 282;

        public const int GrossFlowLine2_FaultThresholdLow = 283;
        public const int GrossFlowLine2_AlarmThresholdLowLow = 284;
        public const int GrossFlowLine2_AlarmThresholdLow = 285;
        public const int GrossFlowLine2_AlarmThresholdHigh = 286;
        public const int GrossFlowLine2_AlarmThresholdHighHigh = 287;
        public const int GrossFlowLine2_FaultThresholdHigh = 288;
        public const int GrossFlowLine2_ThresholdMaxRange = 289;

        public const int StationGrossFlow_FaultThresholdLow = 290;
        public const int StationGrossFlow_AlarmThresholdLowLow = 291;
        public const int StationGrossFlow_AlarmThresholdLow = 292;
        public const int StationGrossFlow_AlarmThresholdHigh = 293;
        public const int StationGrossFlow_AlarmThresholdHighHigh = 294;
        public const int StationGrossFlow_FaultThresholdHigh = 295;
        public const int StationGrossFlow_ThresholdMaxRange = 296;

        public const int NetFlowLine1_FaultThresholdLow = 297;
        public const int NetFlowLine1_AlarmThresholdLowLow = 298;
        public const int NetFlowLine1_AlarmThresholdLow = 299;
        public const int NetFlowLine1_AlarmThresholdHigh = 300;
        public const int NetFlowLine1_AlarmThresholdHighHigh = 301;
        public const int NetFlowLine1_FaultThresholdHigh = 302;
        public const int NetFlowLine1_ThresholdMaxRange = 303;

        public const int NetFlowLine2_FaultThresholdLow = 304;
        public const int NetFlowLine2_AlarmThresholdLowLow = 305;
        public const int NetFlowLine2_AlarmThresholdLow = 306;
        public const int NetFlowLine2_AlarmThresholdHigh = 307;
        public const int NetFlowLine2_AlarmThresholdHighHigh = 308;
        public const int NetFlowLine2_FaultThresholdHigh = 309;
        public const int NetFlowLine2_ThresholdMaxRange = 310;

        public const int StationNetFlow_FaultThresholdLow = 311;
        public const int StationNetFlow_AlarmThresholdLowLow = 312;
        public const int StationNetFlow_AlarmThresholdLow = 313;
        public const int StationNetFlow_AlarmThresholdHigh = 314;
        public const int StationNetFlow_AlarmThresholdHighHigh = 315;
        public const int StationNetFlow_FaultThresholdHigh = 316;
        public const int StationNetFlow_ThresholdMaxRange = 317;

        public const int GasVelocityLine1_FaultThresholdLow = 318;
        public const int GasVelocityLine1_AlarmThresholdLowLow = 319;
        public const int GasVelocityLine1_AlarmThresholdLow = 320;
        public const int GasVelocityLine1_AlarmThresholdHigh = 321;
        public const int GasVelocityLine1_AlarmThresholdHighHigh = 322;
        public const int GasVelocityLine1_FaultThresholdHigh = 323;
        public const int GasVelocityLine1_ThresholdMaxRange = 324;

        public const int GasVelocityLine2_FaultThresholdLow = 325;
        public const int GasVelocityLine2_AlarmThresholdLowLow = 326;
        public const int GasVelocityLine2_AlarmThresholdLow = 327;
        public const int GasVelocityLine2_AlarmThresholdHigh = 328;
        public const int GasVelocityLine2_AlarmThresholdHighHigh = 329;
        public const int GasVelocityLine2_FaultThresholdHigh = 330;
        public const int GasVelocityLine2_ThresholdMaxRange = 331;

        public const int TankPressure_FaultThresholdLow = 332;
        public const int TankPressure_AlarmThresholdLowLow = 333;
        public const int TankPressure_AlarmThresholdLow = 334;
        public const int TankPressure_AlarmThresholdHigh = 335;
        public const int TankPressure_AlarmThresholdHighHigh = 336;
        public const int TankPressure_FaultThresholdHigh = 337;
        public const int TankPressure_ThresholdMaxRange = 338;

        public const int GrossVolumeTotalizerLine1_FaultThresholdLow = 339;
        public const int GrossVolumeTotalizerLine1_AlarmThresholdLowLow = 340;
        public const int GrossVolumeTotalizerLine1_AlarmThresholdLow = 341;
        public const int GrossVolumeTotalizerLine1_AlarmThresholdHigh = 342;
        public const int GrossVolumeTotalizerLine1_AlarmThresholdHighHigh = 343;
        public const int GrossVolumeTotalizerLine1_FaultThresholdHigh = 344;


        public const int NetVolumeTotalizerLine1_FaultThresholdLow = 346;
        public const int NetVolumeTotalizerLine1_AlarmThresholdLowLow = 347;
        public const int NetVolumeTotalizerLine1_AlarmThresholdLow = 348;
        public const int NetVolumeTotalizerLine1_AlarmThresholdHigh = 349;
        public const int NetVolumeTotalizerLine1_AlarmThresholdHighHigh = 350;
        public const int NetVolumeTotalizerLine1_FaultThresholdHigh = 351;


        public const int ErrorGrossVolumeTotalizerLine1_FaultThresholdLow = 353;
        public const int ErrorGrossVolumeTotalizerLine1_AlarmThresholdLowLow = 354;
        public const int ErrorGrossVolumeTotalizerLine1_AlarmThresholdLow = 355;
        public const int ErrorGrossVolumeTotalizerLine1_AlarmThresholdHigh = 356;
        public const int ErrorGrossVolumeTotalizerLine1_AlarmThresholdHighHigh = 357;
        public const int ErrorGrossVolumeTotalizerLine1_FaultThresholdHigh = 358;


        public const int GrossVolumeTotalizerLine2_FaultThresholdLow = 360;
        public const int GrossVolumeTotalizerLine2_AlarmThresholdLowLow = 361;
        public const int GrossVolumeTotalizerLine2_AlarmThresholdLow = 362;
        public const int GrossVolumeTotalizerLine2_AlarmThresholdHigh = 363;
        public const int GrossVolumeTotalizerLine2_AlarmThresholdHighHigh = 364;
        public const int GrossVolumeTotalizerLine2_FaultThresholdHigh = 365;

        public const int NetVolumeTotalizerLine2_FaultThresholdLow = 367;
        public const int NetVolumeTotalizerLine2_AlarmThresholdLowLow = 368;
        public const int NetVolumeTotalizerLine2_AlarmThresholdLow = 369;
        public const int NetVolumeTotalizerLine2_AlarmThresholdHigh = 370;
        public const int NetVolumeTotalizerLine2_AlarmThresholdHighHigh = 371;
        public const int NetVolumeTotalizerLine2_FaultThresholdHigh = 372;

        public const int ErrorGrossVolumeTotalizerLine2_FaultThresholdLow = 374;
        public const int ErrorGrossVolumeTotalizerLine2_AlarmThresholdLowLow = 375;
        public const int ErrorGrossVolumeTotalizerLine2_AlarmThresholdLow = 376;
        public const int ErrorGrossVolumeTotalizerLine2_AlarmThresholdHigh = 377;
        public const int ErrorGrossVolumeTotalizerLine2_AlarmThresholdHighHigh = 378;
        public const int ErrorGrossVolumeTotalizerLine2_FaultThresholdHigh = 379;

        public const int StationGrossVolumeTotalizer_FaultThresholdLow = 381;
        public const int StationGrossVolumeTotalizer_AlarmThresholdLowLow = 382;
        public const int StationGrossVolumeTotalizer_AlarmThresholdLow = 383;
        public const int StationGrossVolumeTotalizer_AlarmThresholdHigh = 384;
        public const int StationGrossVolumeTotalizer_AlarmThresholdHighHigh = 385;
        public const int StationGrossVolumeTotalizer_FaultThresholdHigh = 386;

        public const int StationNetVolumeTotalizer_FaultThresholdLow = 388;
        public const int StationNetVolumeTotalizer_AlarmThresholdLowLow = 389;
        public const int StationNetVolumeTotalizer_AlarmThresholdLow = 390;
        public const int StationNetVolumeTotalizer_AlarmThresholdHigh = 391;
        public const int StationNetVolumeTotalizer_AlarmThresholdHighHigh = 392;
        public const int StationNetVolumeTotalizer_FaultThresholdHigh = 393;

        public const int StationErrorGrossVolumeTotalizer_FaultThresholdLow = 395;
        public const int StationErrorGrossVolumeTotalizer_AlarmThresholdLowLow = 396;
        public const int StationErrorGrossVolumeTotalizer_AlarmThresholdLow = 397;
        public const int StationErrorGrossVolumeTotalizer_AlarmThresholdHigh = 398;
        public const int StationErrorGrossVolumeTotalizer_AlarmThresholdHighHigh = 399;
        public const int StationErrorGrossVolumeTotalizer_FaultThresholdHigh = 400;

        public const int ConfigurationChange = 416;
        public const int StartCalibration = 417;
        public const int EndCalibration = 418;

        public const int SwitchOnFailure = 419;
        public const int SIMMissingOrNotWorking = 420;
        public const int SIMCCIDNotApproved = 421;
        public const int PINMissing = 422;
        public const int PINWrong = 423;
        public const int PUKRequired = 424;
        public const int RegistrationFailed = 425;
        public const int GSMNetworkSignalLow = 426;
        public const int OutgoingCallsTerminatedWithoutEOC = 427;
        public const int ConnectionLimited = 428;

        public const int EcuAnomaly = 430;

        public const int ECUOnMaintenance = 431;
        public const int EmergencyStatus = 432;
        public const int EUM = 433;
        public const int EUMFeedbackFail = 434;
        public const int BackPressure = 435;
        public const int TPMFail = 436;
        public const int TPMPtankRegulation = 437;
        public const int EmergencyEmptyTank = 438;

        public const int ExternalPower = 439;
        public const int BatteryRechargeFailure = 440;

        public const int AnalogueErrorUpstreamPressureLine1 = 429;
        public const int AnalogueErrorUpstreamPressureLine2 = 441;
        public const int AnalogueErrorDownstreamPressure = 442;
        public const int AnalogueErrorGasTemperature = 443;
        public const int AnalogueErrorGrossVolumeTotalizerLine1 = 444;
        public const int AnalogueErrorNetVolumeTotalizerLine1 = 445;
        public const int AnalogueErrorErrorGrossVolumeTotalizerLine1 = 446;
        public const int AnalogueErrorGrossVolumeTotalizerLine2 = 447;
        public const int AnalogueErrorNetVolumeTotalizerLine2 = 448;
        public const int AnalogueErrorErrorGrossVolumeTotalizerLine2 = 449;
        public const int AnalogueErrorStationGrossVolumeTotalizer = 450;
        public const int AnalogueErrorStationNetVolumeTotalizer = 451;
        public const int AnalogueErrorStationErrorGrossVolumeTotalizer = 452;
        public const int AnalogueErrorGrossFlowLine1 = 453;
        public const int AnalogueErrorGrossFlowLine2 = 454;
        public const int AnalogueErrorStationGrossFlow = 455;

        public const int AnalogueErrorNetFlowLine1 = 456;
        public const int AnalogueErrorNetFlowLine2 = 457;
        public const int AnalogueErrorStationNetFlow = 458;
        public const int AnalogueErrorPeriodGrossVolumeLine1 = 459;
        public const int AnalogueErrorPeriodGrossVolumeLine2 = 460;
        public const int AnalogueErrorStationPeriodGrossVolume = 461;
        public const int AnalogueErrorPeriodNetVolumeLine1 = 462;
        public const int AnalogueErrorPeriodNetVolumeLine2 = 463;
        public const int AnalogueErrorStationPeriodNetVolume = 464;
        public const int AnalogueErrorPeriodErrorGrossVolumeLine1 = 465;
        public const int AnalogueErrorPeriodErrorGrossVolumeLine2 = 466;
        public const int AnalogueErrorStationPeriodErrorGrossVolume = 467;
        public const int AnalogueErrorGasVelocityLine1 = 468;
        public const int AnalogueErrorGasVelocityLine2 = 469;
        public const int AnalogueErrorDiagnosticsStationLine1Line2 = 470;
        public const int AnalogueErrorTankPressure = 471;
        public const int AnalogueErrorDisplacementLine1 = 472;
        public const int AnalogueErrorDisplacementLine2 = 473;
        public const int AnalogueErrorAtmosphericPressure = 474;
        public const int AnalogueErrorEnvironmentTemperature = 475;

        public const int Input1_FaultThresholdLow = 476;
        public const int Input1_AlarmThresholdLowLow = 477;
        public const int Input1_AlarmThresholdLow = 478;
        public const int Input1_AlarmThresholdHigh = 479;
        public const int Input1_AlarmThresholdHighHigh = 480;
        public const int Input1_FaultThresholdHigh = 481;
        public const int Input1_ThresholdMaxRange = 482;

        public const int Input2_FaultThresholdLow = 483;
        public const int Input2_AlarmThresholdLowLow = 484;
        public const int Input2_AlarmThresholdLow = 485;
        public const int Input2_AlarmThresholdHigh = 486;
        public const int Input2_AlarmThresholdHighHigh = 487;
        public const int Input2_FaultThresholdHigh = 488;
        public const int Input2_ThresholdMaxRange = 489;

        public const int NormalOperatingStatusON = 490;
        public const int RTCError = 491;  //(time difference > 10 minutes)
        public const int AnalogueErrorInput1 = 492;
        public const int AnalogueErrorInput2 = 493;
        public const int EventLogbookErase = 494;
        public const int SetDateAndTime = 495;
        public const int ConfigurationDataModified = 496;
        public const int MaintenanceStatus = 497;
        public const int NewFwReceived = 498;
        public const int NewFwActivated = 499;
        public const int PowerOff = 500;
        public const int ProgKeyActivation = 501;
        public const int ResetHistoricalData = 502;
        public const int BatterySubstitution = 503;
        public const int WarmRestart = 504;
        public const int ColdRestart = 505;
        public const int OperatorIntervention = 506;
        public const int CypheringDisable = 507;
        public const int CypheringEnable = 508;

        public const int GuastoSensoreTemperatura = 509;

        public const int TentativodiFrode = 510;
        public const int ChiusuraPeriodoPerSwitch = 511;
        public const int CambioDiStato = 512;
        public const int ProgrammazioneFallita = 513;
        public const int ProgrammazioneOraLegale = 514;
        public const int SigilloDisattivato = 515;
        public const int Programmazione = 516;
        public const int FuoriRangeMetrologico = 517;
        public const int FuoriSoglie = 518;
        public const int Riservato = 519;
        public const int CutOffPortata = 520;
        public const int CutOffPressione = 521;
        public const int StopCalcoloVolumiAlleCondizDiRif = 522;
        public const int ModificaDiUnParametroDiSicurezza = 523;
        public const int RicevutoComandoValvola = 524;
        public const int AttuatoComandoValvola = 525;
        public const int DiagnosticaValvola = 526;
        public const int BloccatoCodiceDiAperturaValvola = 527;

        public const int SuperamentoSogliaPressioneMonteAltaAlta = 528;
        public const int SuperamentoSogliaPressioneMonteBassaBassa = 529;
        public const int SuperamentoSogliaPressioneValleAltaAlta = 530;
        public const int SuperamentoSogliaPressioneValleBassaBassa = 531;
        public const int SuperamentoSogliaTemperaturaAltaAlta = 532;
        public const int SuperamentoSogliaTemperaturaAlta = 533;
        public const int SuperamentoSogliaTemperaturaBassa = 534;
        public const int SuperamentoSogliaTemperaturaBassaBassa = 535;

        public const int RientroSuperamentoSogliaPressioneMonteAltaAlta = 536;
        public const int RientroSuperamentoSogliaPressioneMonteAlta = 537;
        public const int RientroSuperamentoSogliaPressioneMonteBassa = 538;
        public const int RientroSuperamentoSogliaPressioneMonteBassaBassa = 539;

        public const int RientroSuperamentoSogliaPressioneValleAltaAlta = 540;
        public const int RientroSuperamentoSogliaPressioneValleAlta = 541;
        public const int RientroSuperamentoSogliaPressioneValleBassa = 542;
        public const int RientroSuperamentoSogliaPressioneValleBassaBassa = 543;

        public const int RientroSuperamentoSogliaTemperaturaAltaAlta = 544;
        public const int RientroSuperamentoSogliaTemperaturaAlta = 545;
        public const int RientroSuperamentoSogliaTemperaturaBassa = 546;
        public const int RientroSuperamentoSogliaTemperaturaBassaBassa = 547;

        public const int IntasamentoFiltro = 548;
        public const int AperturaPorta = 549;

        public const int PressioneMonte_IngressoInFasciaBassaBassa = 550;
        public const int PressioneMonte_IngressoInFasciaBassa = 551;
        public const int PressioneMonte_IngressoInFasciaNormale = 552;
        public const int PressioneMonte_IngressoInFasciaAlta = 553;
        public const int PressioneMonte_IngressoInFasciaAltaAlta = 554;

        public const int PressioneValle_IngressoInFasciaBassaBassa = 555;
        public const int PressioneValle_IngressoInFasciaBassa = 556;
        public const int PressioneValle_IngressoInFasciaNormale = 557;
        public const int PressioneValle_IngressoInFasciaAlta = 558;
        public const int PressioneValle_IngressoInFasciaAltaAlta = 559;

        public const int Temperatura_IngressoInFasciaBassaBassa = 560;
        public const int Temperatura_IngressoInFasciaBassa = 561;
        public const int Temperatura_IngressoInFasciaNormale = 562;
        public const int Temperatura_IngressoInFasciaAlta = 563;
        public const int Temperatura_IngressoInFasciaAltaAlta = 564;

        public const int AttivazioneSigillo = 565;
        public const int ModificaAttributoAccess = 566;
        public const int ErroreValvolaInApertura = 567;
        public const int ErroreValvolaInChiusura = 568;
        public const int ErroreValvolaInRiapertura = 569;
        public const int ValvolaInMovimento = 570;
        public const int RilevamentoTerremoto = 571;
        public const int ErroreMetrologico = 572;
        public const int RilevamentoAria = 573;
        public const int ClockInvalido = 574;
        public const int ErroreSensore = 576;

        public const int DiagnosticRegisterReset = 579;

        public const int GasPressureAboveMidHighThreshold = 700;
        public const int GasPressureBelowMidLowThreshold = 701;
        public const int CommunicationModuleReplacement = 702;
        public const int AmbientalTemperatureOutOfRange = 703;

        public const int NetworkError = 704;
        public const int NetworkSuccess = 705;
        public const int Configurationfailed = 706;
        public const int Configurationsuccess = 707;
        public const int PushStart = 708;
        public const int ConfigurationStarted = 709;
        public const int ConfigurationChanged = 710;
        public const int OperationAborted = 711;
        public const int OperationPerformed = 712;
        public const int OperationTimeout = 713;

        public const int Pressure1OutOfRange = 715;
        public const int FlowRateOutOfRange = 716;
        public const int ValueOutOfRange = 717;
        public const int MaximumCounterReached = 718;
        public const int Pressure2OutOfRange = 719;
        public const int HourlyConsumptionOutOfRange = 720;
        public const int HourlyEnergyOutOfRange = 721;
        public const int FirmwareReset = 722;
        public const int LeakageDetected = 726;
        public const int NoConsumptionDetected = 727;
    }
}
