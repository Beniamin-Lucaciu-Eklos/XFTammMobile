using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.GDF
{
    public static class GdfJournalEventManager
    {
        public const string _eventResourcePrefix = "EvId";

        static GdfJournalEventManager()
        {
            initLookupTable();
        }

        public static string GetEventDescription(MeterEvent meterEvent,  ResourceManager resourceManager)
        {
            string eventResuorceName = string.Empty;
            string eventDescription = string.Empty;
            if (meterEvent.GlobalID.HasValue)
            {
                eventResuorceName = _eventResourcePrefix + meterEvent.GlobalID.ToString();
                eventDescription = resourceManager.GetString(eventResuorceName);
                if (eventDescription == null)
                {
                    eventDescription = string.Empty;
                }
            }
            return eventDescription;
        }


        public static string GetEventStartEndResources(MeterEvent meterEvent, ResourceManager resourceManager)
        {
            return meterEvent.InizioFine.Translate(resourceManager);
        }


        public static void GetEventResources(MeterEvent meterEvent, out string eventDescription, ResourceManager resourceManager)
        {
            eventDescription = string.Empty;
            if (meterEvent.GlobalID.HasValue)
            {
                string eventResuorceName = _eventResourcePrefix + meterEvent.GlobalID.ToString();
                if ((meterEvent.GlobalID == EgId.ConnessioneLocale) || (meterEvent.GlobalID == EgId.PresenzaOperatore))
                {
                    if (meterEvent.InizioFine == EventStartEnd.Inizio)
                    {
                        eventDescription = resourceManager.GetString(eventResuorceName + "_I");
                    }
                    else if (meterEvent.InizioFine == EventStartEnd.Fine)
                    {
                        eventDescription = resourceManager.GetString(eventResuorceName + "_F");
                    }
                    if(string.IsNullOrEmpty(eventDescription))
                    {
                        eventDescription = resourceManager.GetString(eventResuorceName) + " " + meterEvent.InizioFine.Translate(resourceManager);
                    }
                }
                else
                {
                    eventDescription = resourceManager.GetString(eventResuorceName);
                    //if (string.IsNullOrEmpty(eventDescription))
                    //{
                    //    eventDescription = "Unmapped event";
                    //}
                }
            }
        }

        public static string[] getEventArguments(MeterEvent meterEvent, ResourceManager resourceManager)
        {
            string[] retVal = new string[3] { string.Empty, string.Empty, string.Empty };
            string[] values;
            byte byteValue;
            ushort usValue;
            uint uiValue;
            float fValue;

            try
            {
                switch (meterEvent.GlobalID)
                {
                    case EgId.ModoficaLocaleParametro:
                    case EgId.ModoficaRemotaParametro:
                    case EgId.RicezioneSMSModificaParametro:
                        values = meterEvent.InfoAggiuntive1.Split(';');
                        if ((values != null) && (values.Length == 2))
                        {
                            string val0 = resourceManager.GetString(values[0]);
                            string val1 = resourceManager.GetString(values[1]);
                            retVal[0] = string.IsNullOrEmpty(val0) ? values[0] : val0;
                            retVal[1] = string.IsNullOrEmpty(val1) ? values[1] : val1;
                        }
                        string val2 = resourceManager.GetString(meterEvent.InfoAggiuntive2);
                        retVal[2] = string.IsNullOrEmpty(val2) ? meterEvent.InfoAggiuntive2 : val2;
                        if (retVal[0] == "TBCONTIN")
                        {
                            //int index = int.Parse(retVal[1]);
                            retVal[0] = retVal[0] + retVal[1];
                            int level = int.Parse(retVal[2]);
                            retVal[1] = level == 0 ? resourceManager.GetString("Normally_open") : resourceManager.GetString("Normally_closed");
                            retVal[2] = string.Empty;
                        }
                        else if (retVal[0] == "ACTCMP")
                        {
                            //int oldval = int.Parse(retVal[1]);
                            int newval = int.Parse(retVal[2]);
                            //Devo mettere il nuovo valore in campo1 e lasciare vuoto campo2
                            retVal[1] = newval == 1 ? resourceManager.GetString("Counter") : resourceManager.GetString("DigitalInput");
                            retVal[2] = string.Empty;
                        }
                        else if (retVal[0] == "MODERTU")
                        {
                            int oldval = int.Parse(retVal[1]);
                            int newval = int.Parse(retVal[2]);

                            if ((oldval < 1) || (oldval > 2))
                                throw new ArgumentException("Old value out of range");

                            if ((newval < 1) || (newval > 2))
                                throw new ArgumentException("New value out of range");

                            retVal[1] = oldval == 1 ? "2G" : "3G";
                            retVal[2] = newval == 1 ? "2G" : "3G";
                        }
                        else if (retVal[0] == "LFTPSADD")
                        {
                            //Gestione evento di modifica da locale dei parametri ftp
                            string[] values2 = retVal[1].Split(':');
                            if ((values2 == null) || (values2.Count() != 2))
                                throw new ArgumentException("Invalid format for arguments in mlp event for ftp parameters");

                            //Estraggio il codice solo dal primo argomento (Vecchio valore)
                            switch (values2[0])
                            {
                                //Evento di modifica del solo indirizzo IP: non richiesto da GRDF
                                //case "IP":
                                //    retVal[0] = "IPFTP";
                                //    break;

                                case "PN":
                                    retVal[0] = "PNFTP";
                                    break;

                                case "LG":
                                    retVal[0] = "LGFTP";
                                    break;

                                case "PW":
                                    retVal[0] = "PWFTP";
                                    break;

                                //Evento di modifica del solo protocollo (ftp/ftps): non richiesto da GRDF
                                //case "FP":
                                //    retVal[0] = "FPFTP";
                                //    break;

                                default:
                                    throw new ArgumentException("Invalid format for arguments in mlp event for ftp parameters");
                                //break;
                            }

                            retVal[1] = values2[1];
                            retVal[2] = retVal[2].Substring(retVal[2].IndexOf(":") + 1);
                        }
                        break;

                    case EgId.FirmwareInizioAggiornamento:
                        //ftp://francesco:francesco1!@127.0.0.1;
                        int uNameStartPoint = meterEvent.InfoAggiuntive1.LastIndexOf('/') + 1;
                        int uNameEndPoint = meterEvent.InfoAggiuntive1.LastIndexOf(':');
                        int uNameLen = uNameEndPoint - uNameStartPoint;
                        string userName = meterEvent.InfoAggiuntive1.Substring(uNameStartPoint, uNameLen);

                        int pwdStartPoint = uNameEndPoint + 1;
                        int pdwEndPoint = meterEvent.InfoAggiuntive1.LastIndexOf('@');
                        int pwdLen = pdwEndPoint - pwdStartPoint;
                        string password = meterEvent.InfoAggiuntive1.Substring(pwdStartPoint, pwdLen);

                        string ipAddress = meterEvent.InfoAggiuntive1.Substring(pdwEndPoint + 1);

                        retVal[0] = ipAddress;
                        retVal[1] = userName;
                        retVal[2] = password;
                        break;

                    case EgId.FirmwareScaricato:
                        byte.TryParse(meterEvent.InfoAggiuntive1, out byteValue);
                        switch (byteValue)
                        {
                            case 1:
                                retVal[0] = resourceManager.GetString("Local");
                                break;

                            case 2:
                                retVal[0] = resourceManager.GetString("Remote");
                                break;
                        }
                        break;

                    case EgId.FirmwareScaricamentoFallimento:
                        values = meterEvent.InfoAggiuntive1.Split(';');
                        if ((values != null) && (values.Length == 2))
                        {
                            byte.TryParse(values[0], out byteValue);
                            switch (byteValue)
                            {
                                case 1:
                                    retVal[0] = resourceManager.GetString("Local");
                                    break;

                                case 2:
                                    retVal[0] = resourceManager.GetString("Remote");
                                    break;
                            }
                            retVal[1] = values[1];
                        }
                        break;

                    case EgId.ModificaLocaleRitardoPresenzaOperatore:
                        retVal[0] = meterEvent.InfoAggiuntive1;
                        break;

                    case EgId.GuastoSensorePressione:
                        values = meterEvent.InfoAggiuntive1.Split(';');
                        if ((values != null) && (values.Length == 2))
                        {
                            byte.TryParse(values[0], out byteValue);
                            ushort.TryParse(values[0], out usValue);
                            switch (byteValue)
                            {
                                case 1:
                                    retVal[0] = resourceManager.GetString("Pu");
                                    break;

                                case 2:
                                    retVal[0] = resourceManager.GetString("Pd");
                                    break;
                            }
                            switch (usValue)
                            {
                                case 0:
                                    retVal[1] = resourceManager.GetString("GenReason");
                                    break;

                                case 1:
                                    retVal[1] = resourceManager.GetString("NoComm");
                                    break;

                                case 2:
                                    retVal[1] = resourceManager.GetString("MeasFault");
                                    break;

                                case 3:
                                    retVal[1] = resourceManager.GetString("MeasOverRange");
                                    break;

                                default:
                                    retVal[1] = values[1];
                                    break;
                            }
                        }
                        break;

                    case EgId.GuastoInterno:
                        values = meterEvent.InfoAggiuntive1.Split(';');
                        if ((values != null) && (values.Length == 2))
                        {
                            byte.TryParse(values[0], out byteValue);
                            ushort.TryParse(values[1], out usValue);
                            if (usValue == 0)
                            {
                                //Questo vale per tutti i casi: Flash, Momdem GSM, Modem RTC, bluetooth
                                retVal[1] = resourceManager.GetString("GenReason");
                            }
                            switch (byteValue)
                            {
                                case 1:
                                    retVal[0] = resourceManager.GetString("Flash");
                                    break;

                                case 2:
                                    retVal[0] = resourceManager.GetString("ModemGSM");
                                    //Questi valgono solo per il caso Modem GSM
                                    switch (usValue)
                                    {
                                        case 1:
                                            retVal[1] = resourceManager.GetString("ErrorSIM");
                                            break;

                                        case 2:
                                            retVal[1] = resourceManager.GetString("ErrorPIN");
                                            break;

                                        case 3:
                                            retVal[1] = resourceManager.GetString("ErrorMaxAttempts");
                                            break;
                                    }
                                    break;

                                case 3:
                                    retVal[0] = resourceManager.GetString("ModemRTC");
                                    break;

                                case 4:
                                    retVal[0] = resourceManager.GetString("Bluetooth");
                                    break;
                            }
                        }
                        break;

                    case EgId.FallimentoComunicazioneSCADAPrimario:
                    case EgId.FallimentoComunicazioneSCADASecondario:
                        ushort.TryParse(meterEvent.InfoAggiuntive1, out usValue);
                        if ((usValue == 0x0001) || (usValue == 0x0100)) //0x0100 lo tengo finchè non modificano sullo smartlog
                        {
                            retVal[0] = resourceManager.GetString("Timeout");
                        }
                        else if ((usValue == 0x0010) || (usValue == 0x1000))  //0x1000 lo tengo finchè non modificano sullo smartlog
                        {
                            retVal[0] = resourceManager.GetString("Hung_up");
                        }
                        break;

                    case EgId.FineComunicazioneSCADAPrimario:
                    case EgId.FineComunicazioneSCADASecondario:
                        retVal[0] = meterEvent.InfoAggiuntive1;
                        float.TryParse(meterEvent.InfoAggiuntive2, out fValue);
                        fValue = fValue / 1024;
                        retVal[1] = fValue.ToString("F") + " " + resourceManager.GetString("Kb");
                        break;

                    case EgId.TentativoComunicazioneSCADAPrimario:
                    case EgId.TentativoComunicazioneSCADASecondario:
                        values = meterEvent.InfoAggiuntive1.Split(';');
                        if ((values != null) && (values.Length == 2))
                        {
                            ushort.TryParse(values[0], out usValue);
                            switch (usValue)
                            {
                                case 0:
                                case 1:
                                case 2:
                                    retVal[0] = "COM";
                                    break;
                                case 3:
                                case 4:
                                    retVal[0] = "ALM";
                                    break;
                            }
                            retVal[1] = values[1];
                            retVal[2] = meterEvent.InfoAggiuntive2;
                        }
                        break;

                    case EgId.RiavvioAFreddo:  //Evento 27
                        //Aggiornato alla mappa versione 20I
                        //(0=accensione normale, 1=comando spegnimento)
                        ushort.TryParse(meterEvent.InfoAggiuntive1, out usValue);
                        switch (usValue)
                        {
                            case 0:
                                retVal[0] = resourceManager.GetString("normalStart");
                                break;

                            case 1:
                                retVal[0] = resourceManager.GetString("switchOffCommand");
                                break;

                            default:
                                retVal[0] = resourceManager.GetString("invalidReason");
                                break;
                        }
                        break;

                    case EgId.RiavvioACaldo:  //Evento 28
                        //Aggiornato alla mappa versione 20I
                        //motivo 0=comando di reboot, 1=fwdwl)
                        ushort.TryParse(meterEvent.InfoAggiuntive1, out usValue);
                        switch (usValue)
                        {
                            case 0:
                                retVal[0] = resourceManager.GetString("rebootCommand");
                                break;

                            case 1:
                                retVal[0] = resourceManager.GetString("firmwareDownload");
                                break;

                            default:
                                retVal[0] = resourceManager.GetString("invalidReason");
                                break;
                        }
                        break;

                    case EgId.FallimentoInvioSMS: //Evento 8
                    case EgId.RiavvioDaRemoto:  //Evento 38
                    case EgId.FirmwareAttivazioneFallita: //Evento 26
                    case EgId.RiavvioModem:  //Evento 29
                        ushort.TryParse(meterEvent.InfoAggiuntive1, out usValue);
                        switch (usValue)
                        {
                            case 0:
                                retVal[0] = resourceManager.GetString("GenReason");
                                break;

                            default:
                                retVal[0] = resourceManager.GetString("invalidReason");
                                break;
                        }
                        break;

                    case EgId.FallimentoConnessioneLocale:
                        ushort.TryParse(meterEvent.InfoAggiuntive1, out usValue);
                        switch (usValue)
                        {
                            case 0:
                                retVal[0] = resourceManager.GetString("authenticationError");
                                break;

                            case 1:
                                retVal[0] = resourceManager.GetString("inactivityTimeout");
                                break;

                            default:
                                retVal[0] = resourceManager.GetString("invalidReason");
                                break;
                        }
                        break;

                    case EgId.RicezioneSMSMalformato:
                        retVal[0] = meterEvent.InfoAggiuntive1;
                        retVal[1] = meterEvent.InfoAggiuntive2;
                        bool parsed = uint.TryParse(meterEvent.InfoAggiuntive2, out uiValue);
                        if ((parsed) && (uiValue <= 9))
                        {
                            string reason = resourceManager.GetString("RSI" + uiValue.ToString());
                            if (!string.IsNullOrEmpty(reason))
                            {
                                retVal[1] = reason;
                            }
                        }
                        break;


                    default:
                        if (meterEvent.InfoAggiuntive1 != null)
                        {
                            retVal[0] = meterEvent.InfoAggiuntive1;
                        }
                        if (meterEvent.InfoAggiuntive2 != null)
                        {
                            retVal[1] = meterEvent.InfoAggiuntive2;
                        }
                        break;
                }
            }
            catch (Exception e)
            {
                LoggerManager.Error($"Error while parsing arguments of event: GlobalId={meterEvent.GlobalID} Info1={meterEvent.InfoAggiuntive1} Info2={meterEvent.InfoAggiuntive2} - {e.Message}");
                throw;
            }

            return retVal;
        }

        #region lookUpTable
       
        private static List<LookUpTableItem> lookUpTable;

        private static void initLookupTable()
        {
            //Aggiornato a mappa 10I
            if (lookUpTable == null)
            {
                lookUpTable = new List<LookUpTableItem>();

                lookUpTable.Add(new LookUpTableItem(0, 0, EventStartEnd.NonDefinito, EgId.RichiestaRemota, "RID"));  //"Réception d’une interrogation à distance (avec le numéro de téléphone de l’expéditeur)"
                /*err paramId*/
                lookUpTable.Add(new LookUpTableItem(1, 0, EventStartEnd.NonDefinito, EgId.TentativoComunicazioneSCADAPrimario, "TCS"));  //"Tentative de communication avec le SCADA (avec l’adresse ou le numéro de téléphone contacté)",
                lookUpTable.Add(new LookUpTableItem(1, 1, EventStartEnd.NonDefinito, EgId.TentativoComunicazioneSCADAPrimario, "TCS"));  //"Tentative de communication avec le SCADA (avec l’adresse ou le numéro de téléphone contacté)",
                lookUpTable.Add(new LookUpTableItem(1, 2, EventStartEnd.NonDefinito, EgId.TentativoComunicazioneSCADASecondario, "TCB"));  //"Tentative de communication avec le SCADA (avec l’adresse ou le numéro de téléphone contacté)",
                lookUpTable.Add(new LookUpTableItem(1, 3, EventStartEnd.NonDefinito, EgId.TentativoComunicazioneSCADAPrimario, "TCS"));  //"Tentative de communication avec le SCADA (avec l’adresse ou le numéro de téléphone contacté)",
                lookUpTable.Add(new LookUpTableItem(1, 4, EventStartEnd.NonDefinito, EgId.TentativoComunicazioneSCADASecondario, "TCB"));  //"Tentative de communication avec le SCADA (avec l’adresse ou le numéro de téléphone contacté)",
                /*err paramId*/
                lookUpTable.Add(new LookUpTableItem(2, 0, EventStartEnd.Inizio, EgId.InizioComunicazioneSCADAPrimario, "DCS"));  //Début d’une communication avec le SCADA
                lookUpTable.Add(new LookUpTableItem(2, 1, EventStartEnd.Inizio, EgId.InizioComunicazioneSCADAPrimario, "DCS"));  //Début d’une communication avec le SCADA
                lookUpTable.Add(new LookUpTableItem(2, 2, EventStartEnd.Inizio, EgId.InizioComunicazioneSCADASecondario, "DCB"));  //Début d’une communication avec le SCADA
                lookUpTable.Add(new LookUpTableItem(2, 3, EventStartEnd.Inizio, EgId.InizioComunicazioneSCADAPrimario, "DCS"));  //Début d’une communication avec le SCADA
                lookUpTable.Add(new LookUpTableItem(2, 4, EventStartEnd.Inizio, EgId.InizioComunicazioneSCADASecondario, "DCB"));  //Début d’une communication avec le SCADA
                /*err paramId*/
                lookUpTable.Add(new LookUpTableItem(3, 0, EventStartEnd.NonDefinito, EgId.SuccessoComunicazioneSCADAPrimario, "SCN"));  //"Succès d’une communication avec le SCADA",
                lookUpTable.Add(new LookUpTableItem(3, 1, EventStartEnd.NonDefinito, EgId.SuccessoComunicazioneSCADAPrimario, "SCN"));  //"Succès d’une communication avec le SCADA",
                lookUpTable.Add(new LookUpTableItem(3, 2, EventStartEnd.NonDefinito, EgId.SuccessoComunicazioneSCADASecondario, "SCS"));  //"Succès d’une communication avec le SCADA",
                lookUpTable.Add(new LookUpTableItem(3, 3, EventStartEnd.NonDefinito, EgId.SuccessoComunicazioneSCADAPrimario, "SCN"));  //"Succès d’une communication avec le SCADA",
                lookUpTable.Add(new LookUpTableItem(3, 4, EventStartEnd.NonDefinito, EgId.SuccessoComunicazioneSCADASecondario, "SCS"));  //"Succès d’une communication avec le SCADA",
                /*err paramId*/
                lookUpTable.Add(new LookUpTableItem(4, 0, EventStartEnd.NonDefinito, EgId.FallimentoComunicazioneSCADAPrimario, "ECS"));  //"Echec d’une communication avec le SCADA (avec le motif de l’échec)"
                lookUpTable.Add(new LookUpTableItem(4, 1, EventStartEnd.NonDefinito, EgId.FallimentoComunicazioneSCADAPrimario, "ECS"));  //"Echec d’une communication avec le SCADA (avec le motif de l’échec)"
                lookUpTable.Add(new LookUpTableItem(4, 2, EventStartEnd.NonDefinito, EgId.FallimentoComunicazioneSCADASecondario, "ECB"));  //"Echec d’une communication avec le SCADA (avec le motif de l’échec)"
                lookUpTable.Add(new LookUpTableItem(4, 3, EventStartEnd.NonDefinito, EgId.FallimentoComunicazioneSCADAPrimario, "ECS"));  //"Echec d’une communication avec le SCADA (avec le motif de l’échec)"
                lookUpTable.Add(new LookUpTableItem(4, 4, EventStartEnd.NonDefinito, EgId.FallimentoComunicazioneSCADASecondario, "ECB"));  //"Echec d’une communication avec le SCADA (avec le motif de l’échec)"

                lookUpTable.Add(new LookUpTableItem(5, 1, EventStartEnd.Fine, EgId.FineComunicazioneSCADAPrimario, "FCS"));  //"Fin d’une communication avec le SCADA"
                lookUpTable.Add(new LookUpTableItem(5, 2, EventStartEnd.Fine, EgId.FineComunicazioneSCADASecondario, "FCB"));  //"Fin d’une communication avec le SCADA"
                lookUpTable.Add(new LookUpTableItem(5, 3, EventStartEnd.Fine, EgId.FineComunicazioneSCADAPrimario, "FCS"));  //"Fin d’une communication avec le SCADA"
                lookUpTable.Add(new LookUpTableItem(5, 4, EventStartEnd.Fine, EgId.FineComunicazioneSCADASecondario, "FCB"));  //"Fin d’une communication avec le SCADA"

                lookUpTable.Add(new LookUpTableItem(6, 0, EventStartEnd.NonDefinito, EgId.InvioAllarmeViaSMS, "EAD"));  //Envoi d’une alarme par SMS en mode dégradé
                lookUpTable.Add(new LookUpTableItem(7, 0, EventStartEnd.NonDefinito, EgId.SuccessoInvioAllarmeViaSMS, "SAS"));  //"Succès d'un envoi d'alarme par SMS"
                lookUpTable.Add(new LookUpTableItem(8, 0, EventStartEnd.NonDefinito, EgId.FallimentoInvioSMS, "EAS"));  //Echec d'un envoi d'alarme par SMS
                lookUpTable.Add(new LookUpTableItem(9, 0, EventStartEnd.NonDefinito, EgId.RicezioneSMSAvvio, "ORS"));  //"(COM-GSM) Réception d’un ordre de redémarrage par SMS (avec le numéro de téléphone de l’expéditeur)"
                lookUpTable.Add(new LookUpTableItem(10, 0, EventStartEnd.NonDefinito, EgId.RicezioneSMSModificaParametro, "RPS"));  //"(COM-GSM) Réception d’un télé-paramétrage par SMS (avec le numéro de téléphone de l’expéditeur)"
                lookUpTable.Add(new LookUpTableItem(11, 0, EventStartEnd.Inizio, EgId.PresenzaOperatore, "EPO"));  //"Enclenchement de la présence opérateur",
                lookUpTable.Add(new LookUpTableItem(12, 0, EventStartEnd.NonDefinito, EgId.ModificaLocaleRitardoPresenzaOperatore, "RPO"));  //"Ajustement local du délai de présence opérateur (avec la valeur du délai de présence opérateur)"
                lookUpTable.Add(new LookUpTableItem(13, 0, EventStartEnd.NonDefinito, EgId.TermineManualePresenzaOperatore, "AMP"));  //"Arrêt manuel de la présence opérateur"
                lookUpTable.Add(new LookUpTableItem(14, 0, EventStartEnd.NonDefinito, EgId.TermineAutomaticoPresenzaOperatore, "AAP"));  //"Arrêt automatique de la présence opérateur"
                lookUpTable.Add(new LookUpTableItem(15, 0, EventStartEnd.NonDefinito, EgId.TentativoConnessioneLocale, "TCL"));  //"Tentative de connexion locale"
                lookUpTable.Add(new LookUpTableItem(16, 0, EventStartEnd.NonDefinito, EgId.FallimentoConnessioneLocale, "ECL"));  //"Echec d’une connexion locale (avec le motif de l’échec)"
                lookUpTable.Add(new LookUpTableItem(17, 0, EventStartEnd.Fine, EgId.ConnessioneLocale, "FCL"));  //"Fin d’une connexion locale"
                lookUpTable.Add(new LookUpTableItem(18, 0, EventStartEnd.NonDefinito, EgId.ModoficaLocaleParametro, "MLP"));  //"Modification locale d’un paramètre (avec l’ancienne et la nouvelle valeur duparamètre)"
                lookUpTable.Add(new LookUpTableItem(19, 0, EventStartEnd.NonDefinito, EgId.ModoficaRemotaParametro, "MDP"));  //"Modification à distance d’un paramètre (avec l’ancienne et la nouvelle valeur duparamètre)"
                lookUpTable.Add(new LookUpTableItem(20, 0, EventStartEnd.NonDefinito, EgId.SincroClockOK, "MAH"));  //"Mise à l’heure de l’horloge interne (avec l’ancienne et la nouvelle valeur de l’horloge)"
                lookUpTable.Add(new LookUpTableItem(21, 0, EventStartEnd.NonDefinito, EgId.FirmwareInizioAggiornamento, "FMT"));  //Tentative de téléchargement d'une mise-à-jour du firmware
                lookUpTable.Add(new LookUpTableItem(22, 0, EventStartEnd.NonDefinito, EgId.FirmwareScaricato, "FMS"));  //Succès du téléchargement d'une mise-à-jour du firmware
                lookUpTable.Add(new LookUpTableItem(23, 0, EventStartEnd.NonDefinito, EgId.FirmwareScaricamentoFallimento, "FME")); //Echec du téléchargement d'une mise-à-jour du firmware
                lookUpTable.Add(new LookUpTableItem(24, 0, EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneInizio, "MAF"));  //Mise-à-jour du firmware
                lookUpTable.Add(new LookUpTableItem(25, 0, EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK, "SMA"));  //Succès d'une mise-à-jour du firmware
                lookUpTable.Add(new LookUpTableItem(26, 0, EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneFallita, "EMA"));  //Echec d'une mise-à-jour du firmware
                lookUpTable.Add(new LookUpTableItem(27, 0, EventStartEnd.NonDefinito, EgId.RiavvioAFreddo, "RAF"));  //"Redémarrage à froid de la station"
                lookUpTable.Add(new LookUpTableItem(28, 0, EventStartEnd.NonDefinito, EgId.RiavvioACaldo, "RAC"));  //Redémarrage à chaud de la station
                lookUpTable.Add(new LookUpTableItem(29, 0, EventStartEnd.NonDefinito, EgId.RiavvioModem, "RMS"));  //Redémarrage du modem de la station
                lookUpTable.Add(new LookUpTableItem(30, 0, EventStartEnd.NonDefinito, EgId.GuastoInterno, "DYI"));  //Dysfonctionnement interne
                lookUpTable.Add(new LookUpTableItem(31, 0, EventStartEnd.NonDefinito, EgId.GuastoSensorePressione, "DYC"));  //Dysfonctionnement d'un capteur de pression
                lookUpTable.Add(new LookUpTableItem(32, 0, EventStartEnd.NonDefinito, EgId.CambioBatteria, "CAI"));  //Changement de la pile interne
                lookUpTable.Add(new LookUpTableItem(33, 0, EventStartEnd.NonDefinito, EgId.AttivazioneAllarme, "DAL"));  //Déclenchement d'une alarme
                lookUpTable.Add(new LookUpTableItem(34, 0, EventStartEnd.NonDefinito, EgId.CessazioneAllarme, "RAL"));  //Réinitialisation d'une alarme
                //lookUpTable.Add(new LookUpTableItem(35, 0,  EventStartEnd.NonDefinito, EventHelper.SegnaleMedioOrario, ""));  //Niveau de réception 2G/3G horaire moyen
                //lookUpTable.Add(new LookUpTableItem(36, 0,  EventStartEnd.NonDefinito, EventHelper.SegnaleIstantaneo, ""));  //Niveau de réception 2G/3G instantané
                lookUpTable.Add(new LookUpTableItem(37, 0, EventStartEnd.Inizio, EgId.ConnessioneLocale, "DCL"));  //Début d’une connexion locale
                lookUpTable.Add(new LookUpTableItem(38, 0, EventStartEnd.NonDefinito, EgId.RiavvioDaRemoto, "RAZ"));  //Télé-ordre de Redémarrage de la station
                lookUpTable.Add(new LookUpTableItem(41, 0, EventStartEnd.NonDefinito, EgId.RichiestaStoriciPressDaRemoto, "TOS"));  //Télé-ordre de transmission de l'historique des mesures de pression sur une profondeur donnée
                lookUpTable.Add(new LookUpTableItem(42, 0, EventStartEnd.NonDefinito, EgId.RichiestaTuttiStoriciDaRemoto, "TOM"));  //Télé-ordre de transmission de l'historique des statistiques de pression, de l'historique des états TOR, de l'historique des mesures de volume, de  l'historique des alarmes, de l'historique des défauts et de l'historique de la présence opérateur sur une profondeur donnée
                lookUpTable.Add(new LookUpTableItem(43, 0, EventStartEnd.NonDefinito, EgId.RichiestaStoriciJournalDaRemoto, "TOJ"));  //Télé-ordre de transmission du journal des événements sur une profondeur donnée
                lookUpTable.Add(new LookUpTableItem(44, 0, EventStartEnd.NonDefinito, EgId.RichiestaAggiornamentoFirmwareDaRemoto, "FMR"));  //Télé-ordre de mise à jour du firmware
                lookUpTable.Add(new LookUpTableItem(45, 0, EventStartEnd.NonDefinito, EgId.RicezioneSMSMalformato, "RSI"));  //Réception d’un SMS invalide}            
            }
        }

        //Lista degli eventi per cui il globalID varia anche in funzione del paramID
        private static ushort[] paramIDDependentevents = new ushort[] { 1, 2, 3, 4, 5 };
        public static LookUpTableItem getEventInfo(GdfJournalEvent journalEvent)
        {
            LookUpTableItem retVal = null;
            //Se il parameterID indica effettivamente il parametro che è stato modificato non devo includerlo nella ricerca perchè il globalID è sempre lo stesso.
            //Se invece è una informazione aggiuntiva, (communication primario, communication secondario, alarm primario, alarm secondario) allora lo aggiungo 
            //nella ricerca perchè l'il globalID cambia anche in funzione del parameterID.
            try
            {
                if (lookUpTable.Any(luti => luti.type == journalEvent.Type))
                {
                    if (paramIDDependentevents.Contains(journalEvent.Type))
                    {
                        retVal = lookUpTable.First(luti => luti.type == journalEvent.Type && luti.parameterID == journalEvent.ParameterID);
                    }
                    else
                    {
                        retVal = lookUpTable.First(luti => luti.type == journalEvent.Type);
                    }
                }
                else
                    LoggerManager.Debug("evento non trovato in luti {0}", journalEvent.ToString());
            }
            catch
            {
                LoggerManager.Error("Errore ricerca evento in lookup table: evento {0}", journalEvent.ToString());
            }
            return retVal;
        }


        public static LookUpTableItem getEventInfo(MeterEvent meterEvent)
        {
            LookUpTableItem retVal = lookUpTable.First(luti => luti.globalID == meterEvent.GlobalID);
            return retVal;
        }

        #endregion

    }


    public static class InizioFineTranslator
    {
        public static string Translate(this EventStartEnd se, ResourceManager resourceManager)
        {
            string retVal = string.Empty;
            switch (se)
            {
                case EventStartEnd.Inizio:
                    retVal = resourceManager.GetString("Start");
                    break;

                case EventStartEnd.Fine:
                    retVal = resourceManager.GetString("End");
                    break;

                case EventStartEnd.NonDefinito:
                    //GRDF vuole solo inizio e fine
                    //retVal = resourceManager.GetString("Undefined");
                    retVal = resourceManager.GetString("Start");
                    break;

                case EventStartEnd.Errore:
                    //GRDF vuole solo inizio e fine
                    //retVal = resourceManager.GetString("Error");
                    retVal = resourceManager.GetString("Start");
                    break;
            }
            return retVal;
        }

        public static string DinTranslate(this EventStartEnd se, ResourceManager resourceManager)
        {
            string retVal = string.Empty;
            switch (se)
            {
                case EventStartEnd.Inizio:
                    retVal = resourceManager.GetString("Open");
                    break;

                case EventStartEnd.Fine:
                    retVal = resourceManager.GetString("Closed");
                    break;

                case EventStartEnd.NonDefinito:
                    retVal = resourceManager.GetString("Undefined");
                    break;

                case EventStartEnd.Errore:
                    retVal = resourceManager.GetString("Error");
                    break;
            }
            return retVal;
        }
    }

    //Farla derivare da Einfo
    public class LookUpTableItem
    {
        public ushort type;
        public ushort parameterID;
        public EventStartEnd phase;
        public int? globalID;
        public string grdfCode;

        public LookUpTableItem(ushort type, ushort parameterID, EventStartEnd phase, int? globalID, string grdfCode)
        {
            this.type = type;
            this.parameterID = parameterID;
            this.phase = phase;
            this.globalID = globalID;
            this.grdfCode = grdfCode;
        }
    }
}
