using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpm1_AEM_Strategy : Dlms_UNITSpm1_Strategy
    {

        public Dlms_UNITSpm1_AEM_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica)
            : base(protocol, anagrafica)
        {
            //BaseDataMan = new Dlms_UNITSpm1_AEM_DataManager(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ);
            BaseDataMan = new Dlms_UNITSpm1_AEM_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            DeviceFirmwareVersion = new AemFirmwareVersion(anagrafica.VF);
            Option_MaintenanceWindow = MaintenanceWindowOptions.ConfigForV1FAQ;
        }

        /// <summary>
        /// Riprocessa la trama fallita sostituendo il primo carattere del System Title con 0xFF
        /// </summary>
        /// <param name="Packet"></param>
        /// <returns></returns>
        protected override string RetryDecode(byte[] Packet)
        {
            string result;
            byte OldRemoteSystemTitle_begin = sm.remoteSystemTitle[0];
            try
            {
                sm.remoteSystemTitle[0] = 0xFF;
                result = LogHelper.StripXmlText(DlmsProtocol.PduToXml(Packet, sm));
                LoggerManager.Debug("Id {0} - Received data (with bugged SysT): {1}", anagrafica.IDTLT, result);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Error redecoding crypted push: {1}", anagrafica.IDTLT, ex.Message);
                result = null;
            }
            sm.remoteSystemTitle[0] = OldRemoteSystemTitle_begin;
            return result;
        }


        #region Preprotetti

        // Non so perchè veniva fissato un filesize di 196608 mentre in realtà è di 281088 (Perchè in AEM sono delle leggere)
        protected override bool BuildPacketsFor_EnableFirmwareImageTransfer(PreProtected_EnableFWImageTransfer mcr)
        {
            // Ora la dimensione reale del firmware è ricavata dal campo CIA sul DB

            //uint file_size = mcr.FileSize;
            //const uint PACKET_SIZE = 183;
            //const uint OVERHEAD = 55;

            //uint image_size = (PACKET_SIZE - OVERHEAD) * (file_size / PACKET_SIZE);
            //uint resto = file_size % PACKET_SIZE;
            //if (resto > 0)
            //{
            //    if (resto > OVERHEAD)
            //        image_size += (resto - OVERHEAD);
            //    else
            //        throw new Exception("AEM ... bugiardi");
            //}
            //mcr.FileSize = image_size;
            base.BuildPacketsFor_EnableFirmwareImageTransfer(mcr);
            return true;
        }

        protected override bool BuildPacketsFor_DisconnectControl(PreProtected_DisconnectControl mcr)
        {
            AEM_NoStandard(mcr);
            //Se la versione firmware è < di 0x412 eseguo questa altrimenti (>=0x412) eseguo la BuildPacketsFor_DisconnectControl standard (base)
            if (DeviceFirmwareVersion.IsAtLeast(0x412))
            {
                return base.BuildPacketsFor_DisconnectControl(mcr);
            }
            else
            {
                // Sono qui anche quando la versione non è un numero valido (esempio ST). 
                // Siccome prima facevo comunque la disconnessione indipendentemente da VF mantengo questo comportamento 
                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                try
                {
                    switch (mcr.Operation.ToUpper())
                    {
                        case "CC":
                            //Comando Chiusura
                            //Date and time for valve disconnection
                            {
                                Dlms_UNITSpxx_DataManager.DlmsScript script = new Dlms_UNITSpxx_DataManager.DlmsScript("0.0.10.0.106.255", (UInt16)(mcr.ClosingWithSnapshot ? 3 : 1));  // Era sbagliata (1 : 3)
                                SendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList);

                                List<DlmsDataParameter> x = BuildParametersForActivationDate(mcr.ActivationDate);
                                SendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x);
                            }
                            break;
                        case "AR":
                            //Abilita riapertura
                            {
                                //Remote reconnection  of the valve
                                Dlms_UNITSpxx_DataManager.DlmsScript script = new Dlms_UNITSpxx_DataManager.DlmsScript("0.0.10.0.106.255", 2);
                                SendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList);

                                //Ending date and time for the time interval of the valve reconnection
                                DataParametersBuilder parametersList = new DataParametersBuilder();
                                parametersList.Add((UInt16)(mcr.OpenValidityTime == 0 ? 0xFFFE : mcr.OpenValidityTime));
                                SendSetRequest(DlmsObjectId.OpeningCommandDurationValidity, DlmsAttributeId.Attr2, parametersList.Lista);

                                List<DlmsDataParameter> x = BuildParametersForActivationDate(mcr.ActivationDate);
                                SendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x);
                            }
                            break;
                        default:
                            LoggerManager.Warn($"ID {mcr.IDTLT} - Command '{mcr.Operation.ToUpper()}' not implemented");
                            lRequests = null;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"ID {mcr.IDTLT} - Exception: {ex.Message}", ex);
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// Adegua alcuni valori della richiesta di disconnessione/connessione valvola ai valori fuori standard di AEM 
        /// </summary>
        /// <param name="mcr">Richiesta comando di disconnessione</param>
        private bool AEM_NoStandard(PreProtected_DisconnectControl mcr)
        {
            try
            {
                // AEM vuole l'ora di attivazione arrotondata all'ora
                DateTime dt = new DateTime(mcr.ActivationDate.Year, mcr.ActivationDate.Month, mcr.ActivationDate.Day, mcr.ActivationDate.Hour, 0, 0);
                // Arrotondo all'ora successiva
                if (mcr.ActivationDate.TimeOfDay > dt.TimeOfDay)
                    mcr.ActivationDate = dt.AddHours(1);
                else
                    mcr.ActivationDate = dt;
                // AEM non accetta come finestra di validità il valore 0xFFFF, provo a mettergli 0xFFFE, va verificato
                if (mcr.OpenValidityTime == 65535)
                    mcr.OpenValidityTime = 65534;
                // AEM versione 310 non accetta lo Script 3 (disconnessione con chiusura del periodo di fatturazione)
                // Non avendo informazioni in quali versioni è supportato lo applico anche ai firmware nuovi, poi vedremo
                mcr.ClosingWithSnapshot = false;
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Warn("ID {0} - ", mcr.IDTLT, ex.Message);
                return false;
            }
        }

        protected override byte[] GetSendDestination()
        {
            //Sembra che l'AEM non voglia la lunghezza dell'octetstring quindi invece di 020101
            // vuole solo 0101.  In questo caso mettendo solo 01 nel vettore la lunghezza viene 01 e quindi 
            //siamo fortunati perchè nella compact frame verrà 0101
            return new byte[] { 1 };
        }

        #endregion
    }
}
