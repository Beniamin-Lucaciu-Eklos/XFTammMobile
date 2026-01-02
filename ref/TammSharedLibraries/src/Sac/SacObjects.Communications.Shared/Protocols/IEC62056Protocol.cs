using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class IEC62056Protocol : BaseProtocol
    {
        public string DeviceType { get; protected set; }

        const byte BAUD_ID = 0x35;  //ATTENZIONE la velocità (di una connessione via modem) non si può cambiare!

        /// <summary>
        /// Se true siamo entrati in program mode e quindi prima di chiedere il readout dobbiamo spedire il messaggio di break
        /// </summary>
        public bool bProgrammingModeActive = false;

        public const byte SOH = 1;
        public const byte STX = 2;
        public const byte ETX = 3;
        public const byte EOT = 4;
        public const byte ACK = 6;
        public const byte NAK = 21;

        // stringa da passare nella Request message 
        protected string deviceAddress = string.Empty;

        protected string secureAlgoSeed;

        public enum ParityCheckType
        {
            pcUnknown,
            pcNone,
            pcEven,
            pcOdd
        }

        /// <summary>
        /// Protocollo proprietario ISKRA necessario per comunicare con i loro modem in GPRS
        /// </summary>
        /// <remarks> 
        /// Il messaggio ha un header di 3 byte, il primo è sempre 0x03, gli altri sono il numero di byte che seguono. 
        /// Un messaggio IEC può essere spezzato in molti pacchetti Consereth
        /// Non c'è parità       
        /// </remarks>
        public bool Consereth = false;

        //Nel caso di fallimento alla prima richiesta viene impostato a false in modo da fare la richiesta senza l'IEC Physical Address
        protected bool RequestWithIECPhysicalAddress = true;

        //Numero di tentativi di lettura in caso di timeout, usata solo nelle richieste a blocchi degli eventi e load profile.7777
        //Durante l'identificazione non è usato (altrimenti non potremmo avviare l'uso del Consereth visto che ci aspettiamo di andare in timeout)
        public static readonly int TryesToRead = new Func<int>(() =>
        {
            //TMBL [SHARING ConfigurationManager]
            int? retry = SacApplication.Current.Options.IEC62056MaxRetry;

            if (retry is not null)
                return retry.Value + 1;
            else
                return 1;
        })();

        public ParityCheckType ParityCheck;

        public bool nackSent { get; protected set; }
        public void NackSentReset()
        {
            nackSent = false;
        }

        public IEC62056Protocol(IBaseDevice device) : base(device)
        {
            _device.sHeaderLog = _device.RemoteAddress;
            protoc = Protocolli.IEC62056;
            cmod = StrategyMode.GSM_Outbound;
        }

        public IEC62056Protocol(IBaseDevice device, StrategyMode SM, string idtlt) : this(device, idtlt)
        {
            cmod = SM;
        }

        // idtlt utilizzato nella request message, per i modelli con multidrop 
        public IEC62056Protocol(IBaseDevice device, string idtlt) : this(device)
        {
            deviceAddress = idtlt;
        }

        protected virtual int GetDelay()
        {
            return 1500;
        }

        //Con l'identificazione si entra anche in modalità command
        //È stato usato il FastSwitchCommandMode perchè i Siemens hanno 'furia' e se si aspetta la risposta non si fa poi in tempo ad entrare in command mode
        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);
            //Qui il costruttore puo' essere PAFAL SIEMENS o ISKRA_IEC62056

            ParityCheck = ParityCheckType.pcUnknown;
            //sResult = FastSwitchCommandMode('R', '6', "0.0.0", string.Empty, 1500);
            int delay = GetDelay();
            identifData.idtlt = FastSwitchCommandMode(delay);

            if (identifData.idtlt == null)
            {
                identifData.idtlt = TryAgain(delay);
            }

            if (identifData.idtlt != null)
            {
                LoggerManager.Info("ID {0} - Device reports to be {1}", _device.sHeaderLog, identifData.idtlt);
                _device.sHeaderLog = identifData.idtlt;
                return MeterCommunicationResult.OK_OK;
            }
            identifData.idtlt = PersistentStoreGlobals.UNKNOWN_IDENTIFIER;
            return (_device.ErrorCode == 10060 || _device.ErrorCode == -1) ? MeterCommunicationResult.NOK_HostNotResponding : MeterCommunicationResult.NOK_MalformedPacket;
        }


        protected virtual string TryAgain(int delay)
        {
            //Potrei non aver ricevuto risposta perchè questo device non vuole l'IEC Physical address (o non è conosciuto correttamente)
            //Provo a rifare la richiesta omettendolo
            if (RequestWithIECPhysicalAddress)
            {
                LoggerManager.Info("ID {0} - Request without IEC Physical address", _device.sHeaderLog);
                RequestWithIECPhysicalAddress = false;
                return FastSwitchCommandMode(delay);
            }
            else
                return null;
        }

        protected bool ExtractAuthSeed(string answer)
        {
            if (answer.Substring(1, 2) != "P0")
            {
                LoggerManager.Debug("ID {0} - Error Extracting Auth Seed", _device.sHeaderLog);
                return false;
            }
            char[] separators = new char[] { '(', ')' };
            secureAlgoSeed = answer.Split(separators)[1];
            return true;
        }

        public bool Login(string passwd, bool HLS)
        {
            if (HLS)
            {
                string token = SecureAlgorithm(passwd, secureAlgoSeed);
                return SendCommandReceiveACK((byte)'P', (byte)'2', "", token);
            }
            else
                return SendCommandReceiveACK((byte)'P', (byte)'1', "", passwd);
        }

        /// <summary>
        /// Effettua il login eseguendo il break e tornando in command mode. Se fallisce ripete break e command mode
        /// </summary>
        /// <param name="Passwd"></param>
        /// <returns></returns>
        public bool LoginWithStartAndRestart(string Passwd)
        {
            if (Restart(1500))
            {
                if (Login(Passwd, false))
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Login Ok");
                    return true;
                }
                else
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Login Failed");
                    Restart(1500);
                    return false;
                }
            }
            return false;
        }

        // This is meant to be override in subclasses with a proprietary secure algorithm
        public virtual string SecureAlgorithm(string passwd, string seed)
        {
            return passwd;
        }

        public bool SendCommandReceiveACK(byte operation, byte type, string address, string sData)
        {
            byte[] byAnswer;
            SendCommand(operation, type, Encoding.ASCII.GetBytes(address + "(" + sData + ")"));
            if (!ReceiveBytes(out byAnswer, 1, 8000))
                return false;

            return (byAnswer[0] == ACK);
        }

        public string ExecuteReadReceiveValue(IEC62056Command cAddress, string sData)
        {
            string sAnswer = ExecuteRead(cAddress, sData);
            return ExtractSimpleValue(sAnswer);
        }

        public override void EndSession(bool unused)
        {
            if (bProgrammingModeActive)
            {
                SendBreakMessage();
                bProgrammingModeActive = false;
            }
            return;
        }

        public MeterCommunicationResult SwitchToReadoutMode(string sHeaderLog, out string sReadout)
        {
            if (bProgrammingModeActive)
                SendBreakMessage();

            System.Threading.Thread.Sleep(3000);

            string sResult = string.Empty;

            // Si riparte da capo e quindi per funzionare bisogna riportare il ParityCheck allo stato di unKnown altrimenti poi sbaglia la detect della parità
            if (!Consereth)
                ParityCheck = ParityCheckType.pcUnknown;

            SendIdentificationMessage();
            //L'inserimento di un invio di risveglio nella SendIdentificationMessage rende superflua la seconda richiesta per l'ISKRA
            // SendIdentificationMessage();    //ISKRA 851 si addormenta e ci vogliono un paio di richieste

            //forse le istruzoni seguenti sono superflue
            sReadout = string.Empty;

            if (WaitForIdentificationReply() != MeterCommunicationResult.OK_OK)
                return MeterCommunicationResult.KO_HostDisconnected;

            //Identification(ref sResult);
            System.Threading.Thread.Sleep(GetDelay());

            byte[] byRequest = BuildOptionSelectMessage(ProtocolProcedure.normal_protocol_procedure, ModeProcedure.data_readout);
            SendBytes(byRequest);

            return WaitReadout(out sReadout, true);
        }

        protected MeterCommunicationResult WaitReadout(out string sReadout, bool Con)
        {
            if (Consereth)
                return WaitReadoutConsereth(out sReadout);
            else
                return WaitReadout(out sReadout);
        }

        protected MeterCommunicationResult WaitReadout(out string sReadout)
        {
            byte[] byAnswer;
            sReadout = null;
            if (!ReceiveBytes(out byAnswer, STX, ETX, 20000))
            {
                return MeterCommunicationResult.NOK_HostNotResponding;
            }

            byte[] bcc;
            if (!ReceiveBytes(out bcc, 1, 10000))
                return (bcc != null && bcc.Length == 1) ? MeterCommunicationResult.KO_MalformedPacket : MeterCommunicationResult.NOK_HostNotResponding;

            //Verifica BCC
            byte lrc = (byte)(LrcHelper.CalcolaXOR(byAnswer, 1));
            if (lrc != bcc[0])
                return MeterCommunicationResult.NOK_MalformedPacket;

            sReadout = Encoding.ASCII.GetString(byAnswer, 1, byAnswer.Length - 5);
            bProgrammingModeActive = false;    //Messo a false perchè se siamo qui sicuramente non siamo in program mode... ma serve?
            return MeterCommunicationResult.OK_OK;
        }

        protected MeterCommunicationResult WaitReadoutConsereth(out string sReadout)
        {
            byte[] byAnswer;
            sReadout = null;
            List<byte> lAnswere = new List<byte>();
            int i = 0;
            LoggerManager.Debug("ID {0} - Inizio readout", _device.sHeaderLog);
            while (true)
            {
                if (!ReceiveBytes(out byAnswer, STX, ETX, 20000))
                    return (byAnswer.Length == 0) ? MeterCommunicationResult.NOK_HostNotResponding : MeterCommunicationResult.KO_MalformedPacket;
                if (byAnswer[byAnswer.Length - 2] == 0x03)
                {
                    LoggerManager.Debug("ID {0} - Ultimo Pacchetto", _device.sHeaderLog);
                    lAnswere.AddRange(byAnswer);
                    byte bcc = byAnswer[byAnswer.Length - 1];
                    LoggerManager.Debug("ID {0} - BCC = {1}", _device.sHeaderLog, bcc);
                    lAnswere.RemoveAt(lAnswere.Count - 1);
                    //Verifica BCC

                    byte[] byTotalAnswere = lAnswere.ToArray();
                    byte lrc = (byte)(LrcHelper.CalcolaXOR(byTotalAnswere, 1));
                    if (lrc != bcc)
                        return MeterCommunicationResult.NOK_MalformedPacket;
                    LoggerManager.Debug("ID {0} - Verifica eseguita con successo", _device.sHeaderLog);

                    // In byTotalAnswere c'è: STX + dati utili + /rn + /lf +  ETX  
                    // /rn /lf farebbero parte dei dati utili ma li tolgo per uniformarlo al caso non Consereth
                    sReadout = Encoding.ASCII.GetString(byTotalAnswere, 1, byTotalAnswere.Length - 4);
                    return MeterCommunicationResult.OK_OK;
                }
                else
                {
                    i++;
                    LoggerManager.Debug("ID {0} - Pacchetto {1}", _device.sHeaderLog, i);
                    lAnswere.AddRange(byAnswer);
                }
            }
        }

        public string ExecuteRead(IEC62056Command cAddress, string sData)
        {
            byte[] bAnswer;
            //if (!ExecuteCommand((byte)'R', (byte)CommandValue, Encoding.ASCII.GetBytes(sAddress + "(" + sData + ")"), out bAnswer))
            if (!ExecuteCommand((byte)'R', (byte)cAddress.TypeValue, Encoding.ASCII.GetBytes(cAddress.Address + "(" + sData + ")"), out bAnswer))
            {
                return null;
            }
            return Encoding.ASCII.GetString(bAnswer);
        }

        /// <summary>
        /// Nuova versione della ExecuteWrite che aspetta come risposta solo un ACK o NAK
        /// </summary>
        /// <param name="cAddress"></param>
        /// <param name="sData"></param>
        /// <returns></returns>
        public string ExecuteWrite(IEC62056Command cAddress, string sData)
        {
            byte[] bAnswer;

            byte[] bComand = BuildCommand((byte)'W', (byte)cAddress.TypeValue, Encoding.ASCII.GetBytes(cAddress.Address + "(" + sData + ")"));
            SendBytes(bComand);
            ReceiveBytes(out bAnswer, 1, 30000);
            return Encoding.ASCII.GetString(bAnswer);
        }

        public string ExecuteCommand(char c, char d, string sAddress, string sData)
        {
            byte[] bAnswer;
            if (!ExecuteCommand((byte)c, (byte)d, Encoding.ASCII.GetBytes(sAddress + "(" + sData + ")"), out bAnswer))
            {
                return null;
            }
            return Encoding.ASCII.GetString(bAnswer);
        }

        protected bool ExecuteCommand(byte c, byte d, byte[] bData, out byte[] bAnswer)
        {
            return ExecuteCommand(c, d, bData, out bAnswer, 30000, TryesToRead);   //TimeOut e numero di tentativi di DEFAULT
        }

        protected bool ExecuteCommand(byte c, byte d, byte[] bData, out byte[] bAnswer, int iMsTimeOut, int nTries)
        {
            if (ExecuteCommand(c, d, bData, out bAnswer, iMsTimeOut))
                return true;
            nTries--;
            if (nTries > 0)
            {
                LoggerManager.Info($"ID {_device.sHeaderLog} - attempt failed for {sDescriptionError}, try again with {nTries} tries left");
                return ExecuteCommand(c, d, bData, out bAnswer, iMsTimeOut, nTries);
            }
            LoggerManager.Warn($"ID {_device.sHeaderLog} - give up trying, report error ({sDescriptionError})");
            bAnswer = null;
            //return false;

            //Anzichè tornare con false lancio un'eccezione perché non desidero continuare con la strategia
            throw new Iec62056ExecuteCommandException($"Execute failed for {sDescriptionError}");
        }

        protected bool ExecuteCommand(byte c, byte d, byte[] bData, out byte[] bAnswer, int iMsTimeOut)
        {
            byte[] bComand = BuildCommand(c, d, bData);
            SendBytes(bComand);
            bool res = ReceiveDataMessage2(out bAnswer, iMsTimeOut);

            if (res == true && !bComand.SequenceEqual(bAnswer))
                return true;
            return false;
        }

        protected void SendCommand(byte c, byte d, byte[] bData)
        {
            byte[] bComand = BuildCommand(c, d, bData);
            SendBytes(bComand);
        }

        protected void SendBreakMessage()
        {
            SendBytes(BuildCommand((byte)'B', (byte)'0', new byte[0]));
        }

        protected void SendIdentificationMessage()
        {
            //Inserito un invio 'dummy' per consentire l'eventuale risveglio di alcuni dispositivi.
            //Il ritardo di un secondo è richiesto per dar modo di completare il risveglio prima di inviare dati utili
            byte[] byWakeUp = { 0x00 };
            SendBytes(byWakeUp);
            System.Threading.Thread.Sleep(1000);


            byte[] byRequest = BuildRequestMessage();
            SendBytes(byRequest);
        }

        protected void SendOptionRequest(ProtocolProcedure pp, ModeProcedure mp)
        {
            byte[] byRequest = BuildOptionSelectMessage(pp, mp);
            SendBytes(byRequest);
        }

        protected virtual void GetCommandForIdentification(string DeviceType, out char CommandValue, out string serialEdis)
        {
            if (DeviceType.StartsWith("ISK") || DeviceType.StartsWith("BSM"))
                CommandValue = '1';         // ISKRA_IEC62056, DPEE, CEWE
            else
                CommandValue = '6';         // SIEMENS, PAFAL


            if (DeviceType.StartsWith("BSM"))
                serialEdis = "1-0:0.0.0()";   // DPEE
            else
                serialEdis = "0.0.0()";       // Others
        }

        //TODO Simone: da rivedere e riorganizzare un po' per migliorare leggibilità ed efficienza

        public bool IdentificationAndOptionRequest(int Delay)
        {
            //I seguenti comandi DEVONO seguire una tempistica particolare per cui non posso aspettare la risposta per spedire il successivo
            SendIdentificationMessage();
            System.Threading.Thread.Sleep(Delay);
            SendOptionRequest(ProtocolProcedure.normal_protocol_procedure, ModeProcedure.programming_mode);
            //System.Threading.Thread.Sleep(Delay);

            if (WaitForIdentificationReply() != MeterCommunicationResult.OK_OK)
                return false;

            byte[] byAnswer;
            if (WaitForDataMessage(out byAnswer) != MeterCommunicationResult.OK_OK)
                return false;
            LoggerManager.Debug("ID {0} - Entered programming mode", _device.sHeaderLog);

            return true;
        }

        /// <summary>
        /// Inizia una nuova connessione dopo una login fallita. Invia prima il break e poi entra in Command Mode
        /// </summary>
        /// <param name="Delay"></param>
        /// <returns></returns>
        public bool Restart(int Delay)
        {
            SendBreakMessage();
            Thread.Sleep(3000);
            ParityCheck = ParityCheckType.pcUnknown;
            return IdentificationAndOptionRequest(Delay);
        }

        public virtual string FastSwitchCommandMode(int Delay)
        {

            bProgrammingModeActive = IdentificationAndOptionRequest(Delay);
            if (!bProgrammingModeActive)
                return null;
            //Iskra talvolta è un po' lento, mentre Siemens molto pignolo nei tempi ... per recuperare molte chiamate all'iskra tento un recupero in caso di TimeOut
            byte[] byAnswer;
            GetCommandForIdentification(DeviceType, out char CommandValue, out string serialEdis);

            int nTries = 2;
            do
            {
                SendCommand((byte)'R', (byte)CommandValue, Encoding.ASCII.GetBytes(serialEdis));
                if (WaitForDataMessage(out byAnswer) == MeterCommunicationResult.OK_OK)
                    break;
                nTries--;
            } while (nTries > 0);
            if (nTries == 0)
                return null;

            string sResult;
            sResult = Encoding.ASCII.GetString(byAnswer, 1, byAnswer.Length - 2);
            LoggerManager.Debug("ID {0} - Received command result: {1}", _device.sHeaderLog, sResult);

            string sHeader;
            string[] sParts;
            IEC62056_DataManager.DecodeRow(sResult, out sHeader, out sParts);

            //Siemens e Pafal ritornano il valore 0.0.0(nnn)
            //Casistiche varie: ISK_MT851-2016 ritorna 0.0.0(ER08)
            //                  ISK_MT830-1061 ....... ER(06)
            if (sParts == null || sParts.Length != 1 || sParts[0].StartsWith("ER"))
                return null;

            return sParts[0];
        }

        protected string ExtractSimpleValue(string sTxt)
        {
            int i1, i2;
            i1 = sTxt.IndexOf('(');
            if (i1 == -1)
                return null;
            i2 = sTxt.IndexOf(')', i1);
            if (i2 == -1)
                return null;
            return sTxt.Substring(i1 + 1, (i2 - 1) - i1);
            //string sHeader;
            //string[] sParts;
            //IEC62056_DataManager.DecodeRow(sTxt, out sHeader, out sParts);

            ////if (sHeader != sAddress || sParts == null || sParts.Length < 1 || sParts[0] == "ERROR") ISKRA non fa l'eco dell'Address qunindi non va verificato
            //if (!string.IsNullOrEmpty(sHeader) && sHeader != sAddress)
            //    return null;
            //if (sParts == null || sParts.Length < 1 || sParts[0].StartsWith("ER")) //ISKRA ritorna ER; Siemens e Pafal ritornano ERROR
            //{   //Tentativo di recupero per ISKRA
            //    SendCommand((byte)cMessage, 0x31, Encoding.ASCII.GetBytes(sAddress + "(" + sData + ")"));
            //    return null;
            //}

            //return sParts[0];
        }

        #region LOW LEVEL communications ========================================================================================

        string sDescriptionError;

        protected void SendBytes(byte[] data)
        {
            if (!Consereth)
            {// Lascio il codice inalterato (anche se ha poco senso) perchè non è chiaro se il ParityCheck è corretto per tutti i dispositivi)
                if (ParityCheck != ParityCheckType.pcNone)
                    ParitySet(data, ParityCheck == ParityCheckType.pcEven);
                _device.Send(ParitySet(data, true));
                traficMeter.Tx.Increment(data.Length);
            }
            else
            {
                _device.Send(BuildConsereth(data));
                traficMeter.Tx.Increment(data.Length + 3);
            }
        }

        //Ricomposizione ricezione a blocchi
        protected bool ReceiveDataMessage2(out byte[] bResult, int iTimeout)
        {
            if (Consereth)
                return ReceiveDataMessageConsereth(out bResult, iTimeout);
            else
                return ReceiveDataMessage(out bResult, iTimeout);
        }

        #region Protocollo Consereth

        /// <summary>
        /// Inserisce l'intestazione Consereth al messaggio da spedire
        /// </summary>
        /// <param name="bData"></param>
        /// <returns></returns>
        protected byte[] BuildConsereth(byte[] bData)
        {
            byte[] len = BitConverter.GetBytes(bData.Length);
            List<byte> lResult = new List<byte>();
            lResult.Add(0x03);
            lResult.Add(len[1]);
            lResult.Add(len[0]);
            if (bData.Length > 0)
            {
                lResult.AddRange(bData);
            }
            byte[] bResult = lResult.ToArray();
            return bResult;
        }

        /// <summary>
        /// Riceve i dati con protocollo Iskra Consereth gestendo anche i messaggi IEC a blocchi
        /// </summary>
        /// <param name="bResult">Messaggio completo senza delimitatori</param>
        /// <param name="iTimeout"></param>
        /// <returns></returns>
        protected bool ReceiveDataMessageConsereth(out byte[] bResult, int iTimeout)
        {
            int MAX_RETRIES = 3;
            List<byte> lResult = new List<byte>();
            byte[] data;
            byte Tail = 0;
            // Se Tail è un EOT spedisco un ack ed aspetto altri blocchi da accodare se un ETX invece ho finito
            while (true)
            {
                if (!ReceiveConserethBlocks(out data, out Tail, iTimeout))
                {
                    LoggerManager.Debug("ID {0} - Dentro if", _device.sHeaderLog);
                    // Riprovo a chiedere spedendo un NAK?? Solo se c'è stato un errore di checksum (data!=null)
                    // Se è arrivato un messaggio incompleto no perchè non so se il Cosereth annulla i pacchetti precedenti che
                    // non è riuscito a spedire oppure mi arrivano in testa a quelli nuovi richiesti
                    if ((data != null) && (MAX_RETRIES != 0))
                    {
                        MAX_RETRIES--;
                        SendBytes(new byte[] { NAK });
                    }
                    else
                    {
                        bResult = null; // Annullo tutto quello che è arrivato fin'ora? Sì, tanto restituisco false
                        return false;
                    }
                }
                else
                {
                    // Sono qui se, dopo aver messo insieme tutti i pezzettini del Cosereth il messaggio IEC è valido
                    lResult.AddRange(data);
                    if (Tail == EOT)
                    {
                        //Spedisco Ack per avere il blocco successivo
                        SendBytes(new byte[] { ACK });
                        lResult.Add(0x0d);
                        lResult.Add(0x0a);
                    }
                    else
                    {
                        // Se non è EOT è ETX (non può essere altro perchè l'ho già controllato)
                        bResult = lResult.ToArray();
                        return true;
                    }
                }
            }
        }

        /// <summary>
        /// Riceve tutti i sottoblocchi Consereth aspettando o EOT o ETX, controlla il Checksum - Potrebbe essere un ACK o NAK
        /// </summary>
        /// <param name="data">Messaggio ricevuto privo di SOH, bcc e Tail</param>
        /// <param name="Tail">Il penultimo byte arrivato, può essere solo EOT o ETX.</param>
        /// <param name="iTimeout"></param>
        protected bool ReceiveConserethBlocks(out byte[] data, out byte Tail, int iTimeout)
        {
            byte[] ConserethBlock;
            List<byte> IEC_Message = new List<byte>();
            bool Esegui = true;
            while (Esegui)
            {
                if (ReceiveConsereth(out ConserethBlock, iTimeout))
                {
                    // Potrebbe essere arrivato un ACK o NAK oppure (forse) un blocco con pochissimi byte (uno o due...)
                    IEC_Message.AddRange(ConserethBlock);
                    Esegui = Decisore(ConserethBlock);
                }
                else
                {
                    sDescriptionError = "Timeout nella ricezione del blocco Consereth";
                    data = null;
                    Tail = 0;
                    return false;
                }
            }
            // Il blocco Consereth è completo e lo posso controllare
            return CheckData(IEC_Message.ToArray(), out data, out Tail);

        }

        /// <summary>
        /// Se non è un ACK, NAK o non sono presenti EOT e ETX continua ad aspettare blocchi Consereth
        /// </summary>
        /// <param name="ConserethBlock"></param>
        /// <returns></returns>
        protected bool Decisore(byte[] ConserethBlock)
        {
            if ((ConserethBlock.Length == 1) && ((ConserethBlock[0] == ACK) || (ConserethBlock[0] == NAK)))
                return false;
            if ((ConserethBlock.Contains(EOT)) || (ConserethBlock.Contains(ETX)))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Controlla il CheckSum tranne se è un ACK o NAK
        /// </summary>
        /// <param name="data">Messaggio ricevuto privo di SOH, bcc e Tail</param>
        /// <param name="Tail"></param>
        /// <returns></returns>
        protected bool CheckData(byte[] IEC_Message, out byte[] data, out byte Tail)
        {
            if (IEC_Message.Length > 1 || (IEC_Message[0] != ACK && IEC_Message[0] != NAK))
            {
                data = new byte[IEC_Message.Length - 3];
                System.Buffer.BlockCopy(IEC_Message, 1, data, 0, data.Length);
                Tail = IEC_Message[IEC_Message.Length - 2];
                byte lrc = (byte)((LrcHelper.CalcolaXOR(data) ^ Tail) & 0x7F);
                if (IEC_Message[IEC_Message.Length - 1] == lrc)
                    return true;
                else
                {   // Il CheckSum è fallito ma data non è null quindi proverò a richiedere il blocco
                    sDescriptionError = "Errore di checkSum";
                    return false;
                }
            }
            else
            {  // Sono qui con un NAK e ACK e quindi devo uscire con un false perchè non è un blocco 
                Tail = ETX;  // Serve per finire il ciclo di attesa dei blocchi successivi
                data = null;  //se messo a null riprova
                return false;
            }
        }

        #endregion

        protected bool ReceiveDataMessage(out byte[] bResult, int iTimeout)
        {
            //Se Tail è un EOT aspetto altri blocchi e li accodo
            byte bHead;
            byte[] bBody;
            byte bTail = 0;
            List<byte> lCompleteMessage = new List<byte>();
            nackSent = false;


            while (bTail != ETX)
            {
                if (bTail == EOT)
                {
                    SendBytes(new byte[] { ACK });
                    lCompleteMessage.Add(0x0d);
                    lCompleteMessage.Add(0x0a);
                }
                if (!ReceiveDataBlock(out bHead, out bBody, out bTail, iTimeout))
                {   // Arrivo qui anche in caso di NAK o ACK perchè non è un blocco             
                    bResult = lCompleteMessage.ToArray();
                    return false;
                }

                lCompleteMessage.AddRange(new List<byte>(bBody));
            }
            //if (lCompleteMessage[0] == SOH)
            //    lCompleteMessage[2] = 0x0D; //<CR>  //Simone ????????????????????????????????????????????????
            bResult = lCompleteMessage.ToArray();
            return true;
        }

        //Ricezione singolo blocco dati
        private bool ReceiveDataBlock(out byte bHead, out byte[] bBody, out byte bTail, int iTimeOut)
        {
            //Ripetizione richiesta in caso di errore, su timeout invece terminazione immediata
            int MAX_RETRIES = 3;
            byte[] bData;
            while (true)
            {
                //bool esito = _device.Receive(out bData, ParitySet(new byte[] { STX, SOH }, true), ParitySet( new byte[] { EOT, ETX }, true), iTimeOut);
                //if (esito == false)    //Timeout o eccezione nella receive del messaggio, abort!
                if (!ReceiveBytes(out bData, new byte[] { STX, SOH, ACK, NAK }, new byte[] { EOT, ETX, ACK, NAK }, iTimeOut))
                {
                    bHead = 0;
                    bBody = null;
                    bTail = 0;
                    sDescriptionError = "Timeout o eccezione nella receive del corpo del messaggio";
                    return false;
                }
                byte[] bcc = new byte[0];
                if (bData.Length > 1 || (bData[0] != ACK && bData[0] != NAK))
                {
                    // controlla il checksum eccetto il caso di ricezione ACK o NAK
                    if (!ReceiveBytes(out bcc, 1, iTimeOut))             //Timeout o eccezione nella receive del checksum, abort!
                    {
                        bHead = 0;
                        bBody = null;
                        bTail = 0;
                        sDescriptionError = "Timeout o eccezione nella receive del checksum";
                        return false;
                    }
                }
                traficMeter.Rx.Increment(bData.Length + 1);

                if (bData.Length == 1 && (bData[0] == ACK || bData[0] == NAK))
                {
                    bHead = bData[0];
                    bBody = new byte[1];
                    bBody[0] = bData[0];
                    bTail = ETX;      //in modo da forzare l'uscita dal ciclo di ricezione
                    return false;     //Se è arrivato un NAK devo buttare tutto 
                }

                bHead = bData[0];
                bBody = new byte[bData.Length - 2];
                System.Buffer.BlockCopy(bData, 1, bBody, 0, bBody.Length);
                bTail = bData[bData.Length - 1];
                byte lrc = (byte)((LrcHelper.CalcolaXOR(bBody) ^ bTail) & 0x7F);
                if (bcc[0] == lrc)
                    return true;

                MAX_RETRIES--;
                if (MAX_RETRIES == 0)
                {
                    bHead = 0;
                    bBody = null;
                    bTail = 0;
                    sDescriptionError = "Ricezione continuata di messaggio errato";
                    return false;
                }
                SendBytes(new byte[] { NAK });
                nackSent = true;
            }
        }

        //
        private bool VerifyParity(byte[] data, ParityCheckType pct)
        {
            if (pct == ParityCheckType.pcNone || pct == ParityCheckType.pcUnknown)
            {
                return true;
            }
            return VerifyParity(data, pct == ParityCheckType.pcEven);
        }

        //Verifica che in un array tutti i byte abbiano parità richieta e resetta l'ottavo bit
        private bool VerifyParity(byte[] data, bool bParityEven)
        {
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] != ParitySet(data[i], bParityEven))
                    return false;  //Invalid parity
                else
                    data[i] &= 0x7F;
            }
            return true;
        }

        //Ritorna un byte con l'ottavo bit settato o meno per soddisfare il citerio di parità richiesto
        private static byte ParitySet(byte p, bool bParityEven)
        {
            int v = (p & 127);
            v ^= v >> 4;
            v &= 0xf;
            if (((0x6996 >> v) & 1) != 0 ^ bParityEven)
                return (byte)(p & 127);
            return (byte)(p | 128);
        }
        private static byte[] ParitySet(byte[] p, bool bParityEven)
        {
            byte[] btResult = new byte[p.Length];
            for (int i = 0; i < p.Length; i++)
            {
                btResult[i] = ParitySet(p[i], bParityEven);
            }
            return btResult;
        }

        public static byte[] EvenParitySet(byte[] p)
        {
            return ParitySet(p, true);
        }

        public bool ReceiveBytes(out byte[] data, byte byStartDelimiter, byte byEndDelimiter, int timeout)
        {
            return ReceiveBytes(out data, new byte[] { byStartDelimiter }, new byte[] { byEndDelimiter }, timeout);
        }

        protected bool ReceiveBytes(out byte[] data, byte[] byStartDelimiters, byte[] byEndDelimiters, int timeout)
        {
            if (!Consereth)
            {
                if (ParityCheck == ParityCheckType.pcEven)      //TODO Anziché calcolarli ogni volta potrei prvedere delle stringhe preconfezionate
                {
                    byStartDelimiters = ParitySet(byStartDelimiters, true);
                    byEndDelimiters = ParitySet(byEndDelimiters, true);
                }
                if (ParityCheck == ParityCheckType.pcOdd)
                {
                    byStartDelimiters = ParitySet(byStartDelimiters, false);
                    byEndDelimiters = ParitySet(byEndDelimiters, false);
                }
                if (!_device.Receive(out data, byStartDelimiters, byEndDelimiters, timeout))
                    return false;
                traficMeter.Rx.Increment(data.Length);
                return VerifyParity(data, ParityCheck);
            }
            else
            {
                if (ReceiveConsereth(out data, timeout))
                    return true;
                else
                    return false;
            }
        }

        /// <summary>
        /// Ricezione di un messaggio Consereth
        /// </summary>
        /// <param name="data">Messaggio privo dell'intestazione Consereth</param>
        protected bool ReceiveConsereth(out byte[] data, int timeout)
        {
            // Leggo i primi tre byte 
            int result = _device.Receive(out data, 3, timeout);
            if (result != 3)
            {
                // Se non ho ricevuto niente (result=-1) pulisco l'array data che avevo precaricato con 3 
                //in modo da segnalare in sr il corretto errore di timeout
                data = new byte[0];
                return false;
            }

            else
            {
                // Controllo che sia arrivato effettivamente un blocco Consereth (mi fido che il primo carattere deve essere 0x03)
                if (data[0] != 0x03)
                {
                    LoggerManager.Warn("The protocol of device at {0} is not Consereth", _device.RemoteAddress);
                    return false;
                }
                data[0] = 0;  //cancello lo 0x03 del protocollo
                Array.Reverse(data);
                int i = BitConverter.ToInt16(data, 0);
                if (_device.Receive(out data, i, timeout) != i)
                {
                    if (data != null)
                        traficMeter.Rx.Increment(data.Length);
                    return false;
                }
                else
                {
                    traficMeter.Rx.Increment(data.Length);
                    return true;
                }
            }
        }

        public bool ReceiveBytes(out byte[] data, int iSize, int timeout)
        {
            if (!Consereth)
            {
                if (_device.Receive(out data, iSize, timeout) != iSize)
                    return false;
                traficMeter.Rx.Increment(data.Length);
                return VerifyParity(data, ParityCheck);
            }
            else
            {
                if (_device.Receive(out data, iSize + 3, timeout) != iSize + 3)
                    return false;
                else
                {
                    byte[] dataAppoggio = new byte[data.Length - 3];
                    System.Buffer.BlockCopy(data, 3, dataAppoggio, 0, dataAppoggio.Length);
                    data = dataAppoggio;
                    traficMeter.Rx.Increment(data.Length + 3);
                    return true;
                }

            }
        }

        /// <summary>
        /// Svuota il buffer di ricezione da tutti i dati ricevuti nei seguenti 2 secondi
        /// </summary>
        public void DiscardInBuffer(int Timeout)
        {
            _device.DiscardInBuffer(Timeout);
        }


        #endregion

        #region Message Builder =================================================================================================

        protected enum ProtocolProcedure
        {
            normal_protocol_procedure = '0',
            secondary_protocol_procedure = '1',
            HDLC_protocol_procedure = '2',
        }

        protected enum ModeProcedure
        {
            data_readout = '0',
            programming_mode = '1',
            binary_mode = '2',
            manufacturer_mode6 = '6',
        }

        protected byte[] BuildOptionSelectMessage(ProtocolProcedure pp, ModeProcedure mp)
        {
            return new byte[] { ACK, (byte)pp, BAUD_ID, (byte)mp, 0x0D, 0x0A };
        }

        protected byte[] BuildCommand(byte c, byte d, byte[] bData)
        {
            //int iSize = (bData.Length > 0) ? 6 + bData.Length : 5;
            List<byte> lResult = new List<byte>();
            lResult.Add(SOH);
            lResult.Add(c);
            lResult.Add(d);
            if (bData.Length > 0)
            {
                lResult.Add(STX);
                lResult.AddRange(bData);
            }
            lResult.Add(ETX);
            lResult.Add(SOH);   //<-- Attenzione workaround (prenoto un byte che conterrà il CRC inserendo il valore del primo byte che andrebbe escluso dal calcolo: il risultato non cambia)
            byte[] bResult = lResult.ToArray();
            byte bcc = LrcHelper.CalcolaXOR(bResult);
            bResult[bResult.Length - 1] = bcc;
            //return Encoding.ASCII.GetString(bResult);
            return bResult;
        }

        protected virtual byte[] BuildRequestMessage()
        {
            if (RequestWithIECPhysicalAddress)
                return Encoding.ASCII.GetBytes("/?" + deviceAddress + "!\r\n");
            else
                return Encoding.ASCII.GetBytes("/?!\r\n");
        }

        //Nota: il messaggio di Identificazione del Protocollo IEC62056 NON è quello del SAC!
        //protected MeterCommunicationResult WaitForIdentificationReply(out string sIdentification) //Iprimi 3 caratteri dell'identification sono il Manufacturer ID
        protected MeterCommunicationResult WaitForIdentificationReply() //Iprimi 3 caratteri dell'identification sono il Manufacturer ID
        {
            byte[] byRxBuffer;
            if (ReceiveBytes(out byRxBuffer, new byte[] { 0x2F, 0xAF }, new byte[] { 0x0A }, 12000))
            {
                ParityCheck = DetectParity(byRxBuffer);
                DeviceType = Encoding.ASCII.GetString(byRxBuffer, 1, 3) + "_"; //Manufacturer
                DeviceType += (byRxBuffer[5] == 0x5c) // '\'
                    ? Encoding.ASCII.GetString(byRxBuffer, 7, byRxBuffer.Length - 9)
                    : Encoding.ASCII.GetString(byRxBuffer, 5, byRxBuffer.Length - 7);
                //byBaudRateId = 0x35; // byRxBuffer[4]; //???? Questo non si può modificare dal modem!
                LoggerManager.Info("Device at {0} identified as '{1}'", _device.RemoteAddress, DeviceType);
                return MeterCommunicationResult.OK_OK;
            }
            LoggerManager.Warn("Device at {0} not identified", _device.RemoteAddress);
            //_device.sRemoteDeviceID = UnknownIdentification;
            //byBaudRateId = 0;
            return (byRxBuffer.Length == 0) ? MeterCommunicationResult.NOK_HostNotResponding : MeterCommunicationResult.NOK_MalformedPacket;
        }

        private ParityCheckType DetectParity(byte[] byRxBuffer)
        {
            if (VerifyParity(byRxBuffer, true))       //Usato da Siemens & Pafal
                return ParityCheckType.pcEven;
            //if (VerifyParity(byRxBuffer, false))    //Non è usato da nessuno
            //    return ParityCheckType.pcOdd;
            return ParityCheckType.pcNone;            //Usato da Iskra
        }

        //unused
        protected bool WaitForSelectAcknoledgement(ProtocolProcedure pp, ModeProcedure mp)
        {
            byte[] byRxBuffer;
            if (ReceiveBytes(out byRxBuffer, ACK, 0x0A, 5000))
            {
                if (byRxBuffer[1] == (byte)pp &&
                    byRxBuffer[2] == BAUD_ID &&
                    byRxBuffer[3] == (byte)mp)
                    return true;
            }
            return false;
        }

        //Rimuove STX ETX etc
        protected MeterCommunicationResult WaitForDataMessage(out byte[] byAnswer)
        {
            if (!ReceiveBytes(out byAnswer, new byte[] { SOH, STX }, new byte[] { ETX }, 8000))
            {
                LoggerManager.Warn("ID {0} - Error receiving answer: {1}", _device.sHeaderLog, _device.ErrorCode);
                return (_device.ErrorCode == -1) ? MeterCommunicationResult.NOK_HostNotResponding : MeterCommunicationResult.NOK_MalformedPacket;
            }
            if (!Consereth)
            {
                byte[] bcc;
                if (!ReceiveBytes(out bcc, 1, 5000))
                    return MeterCommunicationResult.NOK_HostNotResponding;
                if (LrcHelper.CalcolaXOR(byAnswer, 1) != bcc[0])
                {
                    return MeterCommunicationResult.NOK_MalformedPacket;
                }
                return MeterCommunicationResult.OK_OK;
            }
            else
            {
                byte[] bcc = new byte[1];
                bcc[0] = byAnswer[byAnswer.Length - 1];
                Array.Resize(ref byAnswer, byAnswer.Length - 1);
                if (LrcHelper.CalcolaXOR(byAnswer, 1) != bcc[0])
                {
                    return MeterCommunicationResult.NOK_MalformedPacket;
                }
                return MeterCommunicationResult.OK_OK;
            }
        }

        #endregion
    }

    [Serializable]
    public sealed class Iec62056ExecuteCommandException : Exception
    {
        public Iec62056ExecuteCommandException(string message) : base(message) { }

        private Iec62056ExecuteCommandException(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context) : base(info, context)
        {
            // ... Richiesta da SonarQube
        }
    }
}
