using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SACObjects.Communications.Protocols.EnigmaProtoStructs;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Tsm;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class EnigmaSmsProtocol : BaseProtocol, ISmsBaseProtocol, ILowerLayer
    {
        EnigmaProtocol sharedEnigmaProtocol;
        protected List<SmsToSendData> _messagesToSent;
        protected Feedback feedbackDelegate;

        public ILowerLayer LowerLayer
        {
            get
            {
                return null;
            }
        }

        public IEnumerable<IProtocolLayer> ProtocolStack
        {
            get
            {
                return new IProtocolLayer[] { this };
            }
        }

        public event EventHandler<DataEventArgs> DataReceived
        {
            add { }
            remove { }
        }

        public EnigmaSmsProtocol(ISMSDevice smsDev) : base(smsDev)
        {
            protoc = Protocolli.TECNOSYSTEM;
            if (smsDev == null)
            {
                cmod = StrategyMode.SMS_Outbound;       //Dubito esista questa possibilità d'uso
            }
            else
            {
                cmod = StrategyMode.SMS_Inbound;
                sharedEnigmaProtocol = new EnigmaProtocol(this, 150, 1, 0);
                _messagesToSent = new List<SmsToSendData>();
            }
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            MeterCommunicationResult commResult = MeterCommunicationResult.OK_OK;
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER, Costruttore.FIORENTINI_NEXT); //Come faccio a distinguere fra Next e Done?
            commResult = MeterCommunicationResult.OK_OK;
            LoggerManager.Debug("Begin identification SMS");

            try
            {
                //StrategyRegistry anagrafica = null;
                anagrafica = new StrategyRegistryEnhanced();
                DeviceRegistry Registry = PDRCache.CopyRegistryByNumTel(_device.RemoteAddress);
                if (Registry != null)
                {
                    //Probabilmente conviene recuperare le informazioni contenute nella srTMP StrategyRegistry
                    identifData.idtlt = Registry.IDTLT;
                    identifData.cost = Registry.COST;

                    commResult = MeterCommunicationResult.OK_OK;
                    LoggerManager.Warn("Identified SMS received from {1} with number {0}", _device.RemoteAddress, anagrafica.IDTLT);
                }
                else
                {
                    //Per un controllo fatto a monte, il protocollo EnigmaSMSProtocol su un SMS da device non gestito può essere chiamato in causa 
                    //solo se l'SMS contiene una struttura Syncro (cartolina) o una ActionChangeStatus (ACK). 
                    //Estraggo la struttura, creo la anagrafica di default e chiamo la strategia per scrivere la strategyResult.
                    //L'unico SMS che può essere gestito senza che l'apparato sia censito è quello di cartolina perchè contiene il numero di matricola 
                    //da cui è possibile ricavare il deviceType.
                    //Quando arriva un SMS di ack uso un numero di matricola fittizio che inizi per "DK" (Veramente brutto). 
                    //Per gestire gli altri SMS il device deve per forza essere già censito.
                    LoggerManager.Warn("Registry for device {0} not present in DB", _device.RemoteAddress, 0);
                    //Ricevo l'SMS (che in realtà ho già verificato a monte)
                    byte[] smsData;
                    int nRxBytes = _device.Receive(out smsData, 140, 10);
                    if (nRxBytes > 0)
                    {
                        IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.Drone);
                        EnigmaDatagram datagram = new EnigmaDatagram(smsData, EnigmaDeviceType.DK);  //USO IL DK per default
                        datagram.enigmaStruct.ReadFrom(datagram.datagramStream);

                        EnigmaDeviceType devType;
                        //Se l'SMS è una cartolina
                        if (datagram.enigmaStruct.structureID == EnigmaStructID.SyncroStruct)
                        {
                            //Leggo la matricola e vedo se è un DK o un NEXT
                            string serialNumber = ((SyncroStructure)datagram.enigmaStruct).SerialNumber;
                            if (EnigmaDataManager.GetDeviceTypeFromDeviceID(serialNumber, out devType))
                            {
                                sharedEnigmaProtocol.deviceType = devType;

                                //Ripeto la creazione del datagram, stavolta con il deviceType giusto
                                datagram = new EnigmaDatagram(smsData, devType);
                                datagram.enigmaStruct.ReadFrom(datagram.datagramStream);
                                datagram.enigmaStruct.ExtractData(sr);
                                AnagraficaDefaultSMS(out anagrafica, sr.BusinessCard.SerialNumber);
                                commResult = MeterCommunicationResult.OK_OK;
                            }
                            else
                            {
                                LoggerManager.Warn("ID {0} - Invalid serial number can not identify device");
                                commResult = MeterCommunicationResult.KO_UnknownDevice;
                            }
                        }
                        else if (datagram.enigmaStruct.structureID == EnigmaStructID.ActionChangeStatus)
                        {
                            AnagraficaDefaultSMS(out anagrafica, "DK00001");
                            commResult = MeterCommunicationResult.OK_OK;
                        }
                        else
                        {
                            LoggerManager.Warn("ID {0} - Invalid serial number can not identify device");
                            commResult = MeterCommunicationResult.KO_UnknownDevice;
                        }
                    }
                    return commResult;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", _device.RemoteAddress, ex.Message);
                identifData.idtlt = "N.D.";
                commResult = MeterCommunicationResult.KO_HostDisconnected;
            }
            return commResult;
        }

        public static bool isAnAcceptableEnigmaSMS(SMSPduInfo pduInfo)
        {
            if (pduInfo.bySMSData == null)
                return false;

            byte bFunction = pduInfo.bySMSData[0];
            byte bStructId = pduInfo.bySMSData[2];

            if (!Enum.IsDefined(typeof(EnigmaFunction), bFunction))
                return false;

            if (!Enum.IsDefined(typeof(EnigmaStructID), bStructId))
                return false;

            EnigmaFunction function = (EnigmaFunction)bFunction;
            EnigmaStructID structId = (EnigmaStructID)bStructId;

            //Se è una cartolina restituisco true
            //Nel drone ho visto anche inviare SMS con function Polling
            if (/*(controllo CRC) && */
                ((function == EnigmaFunction.Voluntary) || (function == EnigmaFunction.Polling)) &&
                (structId == EnigmaStructID.SyncroStruct) &&
                (pduInfo.bySMSData.Length == 95)) //3 + 87 + 3 + 2
                return true;

            //Se è un ack restituisco true
            if (/*(controllo CRC) && */
                (function == EnigmaFunction.Execute) && (structId == EnigmaStructID.ActionChangeStatus) &&
                (pduInfo.bySMSData.Length == 8)) //3 + 0 + 3 + 2
                return true;

            //In tutti gli altri casi restituisco false
            return false;
        }

        public byte[] GetReceivedSMS()
        {
            byte[] smsData = null;
            _device.Receive(out smsData, 140, 10);
            return smsData;
        }

        public SMSPduInfo GetReceivedSMSPduInfo()
        {
            return ((ISMSDevice)_device).getPduInfo();
        }

        public override void EndSession(bool waitForAnswer)
        {
            CloseCommunication();
        }

        private bool AnagraficaDefaultSMS(out StrategyRegistryEnhanced anagrafica, string matricola)
        {
            bool bRetVal = false;
            try
            {
                anagrafica = new StrategyRegistryEnhanced();
                anagrafica.Registry.KPDR = "DEFAULT";
                anagrafica.Registry.IDTLT = matricola;
                LoggerManager.Warn("ID {0} - Creating default device registry", anagrafica.IDTLT);
                //anagrafica.CODUTE = CURRENT_DEVICE_CONNECTED_ANAG.SerialNumber.ToString().ToUpper();

                //Imposto come codute l'indirizzo IP del chiamante come richiesto da Alberto 02/02/2017
                //Il CODUTE in caso di cartolina può non essere univoco
                //In tutti gli altri contesti invece il CODUTE deve essere univoco!
                //anagrafica.IDTLT = RemoteAddress;
                anagrafica.Registry.NFON = RemoteAddress;

                Costruttore cost;
                if (EnigmaSocketProtocol.GetCostruttoreFromDeviceID(matricola, out cost))
                {
                    anagrafica.Registry.COST = cost;
                }
                else
                {
                    LoggerManager.Warn("ID {0} - Invalid serial number can not identify device");
                    return bRetVal;
                }

                anagrafica.Registry.DISCO = "LIMBO";
                anagrafica.Profile = new ProfileEntry
                {
                    KEY_INSTALLER = "",
                    KEY_MANAGEMENT = "",
                    KEY_GARANTE = ""
                };
                anagrafica.ADDR = "0";
                bRetVal = true;
            }
            catch (Exception ex)
            {
                anagrafica = null;
                bRetVal = false;
                LoggerManager.Error("Error while creating default device registry\n Exception : {0}", ex.Message.ToString());
            }
            return bRetVal;
        }

        public EnigmaStructure ExecEnigmaAction(EnigmaStructure es, IStrategyResult sr)
        {
            return sharedEnigmaProtocol.ExecEnigmaAction(es, sr);
        }

        public List<SmsToSendData> GetSmsToSendList()
        {
            return _messagesToSent;
        }

        public void EnqueueSmsToSend(byte[] content)
        {
            SmsToSendData smsToEnqueue = new SmsToSendData();
            smsToEnqueue.byteArraySmsData = content.Clone() as byte[];
            smsToEnqueue.feedbackMethod += feedbackDelegate;
            _messagesToSent.Add(smsToEnqueue);
        }

        public void SetFeedbackDelegate(Feedback feedbackMethod)
        {
            throw new NotImplementedException();
        }

        //public int Send(Tsm.Buffer Buf)
        //{
        //    if (Buf.Position < Buf.Length)
        //    {
        //        byte[] data = Buf.ReadBytes((int)(Buf.Length - Buf.Position));
        //        EnqueueSmsToSend(data);
        //    }
        //    return 0;   // Success
        //}

        public int Send(Tsm.Buffer buf)
        {
            if (buf.Position < buf.Length)
            {
                byte[] data = new byte[buf.Length - buf.Position];
                int read = buf.Read(data, 0, data.Length);
                EnqueueSmsToSend(data);
            }
            return 0;   // Success
        }

        public Task<Result> SendAsync(Tsm.Buffer buf, CancellationToken ct)
        {
            return Task.Run(() => (Result)Send(buf), ct);
        }

        //public void Dispose()
        //{
        //    // TODO: Verificare cosa va disposto
        //}

        public ValueTask DisposeAsync()
        {
            throw new NotImplementedException();
        }
    }
}
