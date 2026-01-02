using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class DlmsLegacyProtocol : DlmsProtocol
    {
        public DlmsLegacyProtocol(IBaseDevice device, WrapperConnector wc, DlmsNameReference nr)
            : base(device, wc, nr)
        {
        }

        //protected override string RequestLDN(string sHeaderLog, out MeterCommunicationResult commResult)
        //{
        //    commResult = MeterCommunicationResult.OK_OK;
        //    LoggerManager.Info("Device {0} - Request of Logical Device Name skipped", sHeaderLog);
        //    return string.Empty;
        //}

        protected override MeterCommunicationResult IdentificationRequest(IdentifyData identifData)
        {
            if ((OutboundMode == OutboundPolicyMode.NoOutbound))
                identifData.idtlt = _device.RemoteAddress; //Indirizzo IP del chiamante, utilizzato per determinare l'indirizzo degli eventuali 'disturbatori'
            else
            {
                // Se è un Outbound metto comunque l'IDTLT perchè l'ho chiamato io.
                identifData.idtlt = IDTLT;
            }
            MeterCommunicationResult commRes = MeterCommunicationResult.OK_OK;

            if (PublicAssociationRequiredForIdentification)
            {
                commRes = AssociationWithSecurityLevelNone();
                if (commRes != MeterCommunicationResult.OK_OK)
                {
                    LoggerManager.Warn("ID at {0} - Anonymous association failed: {1}", _device.RemoteAddress, commRes);
                    return commRes;
                }
            }
            else
                LoggerManager.Info("ID at {0} - Anonymous association skipped", _device.RemoteAddress);
            ReTry = 0;  // Inserito per evitare che un retry avvenuto durante l'AssociationWithSecurityLevelNone impedisca di andare avanti
                        // Serve per il problema dei Meteritalia che rispondono oltre i 20 secondi di timeout

            //string pdr = null;
            //Chiedo MN
            string mn = RequestManufacturingNumber(_device.RemoteAddress, out commRes);
            if ((commRes == MeterCommunicationResult.OK_OK) && (!string.IsNullOrEmpty(mn)))
            {
                //il meter ha risposto: c'è il manufactoring number.

                //Attenzione!! Il padding va bene solo per i Metersit. 
                //Se dovessimo identificare anche altri apparati per manufacturing number non 
                //è detto che anche in questo caso vengano usate le prime 8 cifre del seriale.
                mn = mn.PadLeft(8, '0');

                //Verifico che esista una anagrafica con IDTLT uguale al manufacturing number ricevuto
                identifData.idtlt = mn;
                IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();
                if (pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica))
                {
                    //Ho trovato l'anagrafica nel PDRCache: Metersit Bonificato
                    LoggerManager.Info("ID at {0} - MN:{1} presente in cache: Metersit bonificato", _device.RemoteAddress, mn);
                    return commRes;
                }
                else
                {
                    LoggerManager.Info("ID at {0} - MN:{1} NON presente in cache: cerco in censimento_mn", _device.RemoteAddress, mn);
                }

                //Se non trovo l'anagrafica in pdrCache la cerco il pdr su redis in censimento_mn.
                ISacRedis redis = SacApplication.Current.GetRedis();
                string pdrFromRedis = redis.GetPdrFromMN(mn);
                if (!string.IsNullOrEmpty(pdrFromRedis))
                {
                    //Ho trovato l'MN nel censimento: recupero il PDR e tento l'identificazione tramite il PDR
                    LoggerManager.Info("ID at {0} - MN:{1} presente in censimento_mn: Metersit non bonificato: tento identificazione per pdr:{2} ", _device.RemoteAddress, mn, pdrFromRedis);
                    identifData.idtlt = pdrFromRedis;
                    if (pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica))
                    {
                        LoggerManager.Info("ID at {0} - MN:{1} presente in censimento_mn: Metersit non bonificato. Identificato per pdr:{2} ", _device.RemoteAddress, mn, pdrFromRedis);
                        return commRes;
                    }
                    else
                    {
                        LoggerManager.Info("ID at {0} - MN:{1} presente in censimento_mn: Metersit non bonificato. NON identificato per pdr:{2} ", _device.RemoteAddress, mn, pdrFromRedis);
                    }
                }
                else
                {
                    LoggerManager.Info("ID at {0} - MN:{1} NON presente in censimento_mn", _device.RemoteAddress, mn);
                }
            }


            //Chiedo LDN
            commRes = MeterCommunicationResult.OK_OK;
            string converterType = RequestConverterType(_device.RemoteAddress, out commRes);
            if ((commRes == MeterCommunicationResult.OK_OK) && (!string.IsNullOrEmpty(converterType)))
            {
                //il meter ha risposto: c'è il logical device name.

                //Verifico che esista una anagrafica con IDTLT uguale all'ldn ricevuto
                identifData.idtlt = converterType;
                IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();
                if (pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica))
                {
                    //Ho trovato l'anagrafica nel PDRCache: Itron Bonificato
                    LoggerManager.Info("ID at {0} - ConverterType:{1} presente in cache: Itron bonificato", _device.RemoteAddress, converterType);
                    return commRes;
                }
                else
                {
                    LoggerManager.Info("ID at {0} - ConverterType:{1} no presente in cache: cerco in censimento_ldn", _device.RemoteAddress, converterType);
                }

                //Se non trovo l'anagrafica in pdrCache la cerco su redis in censimento_ldn
                ISacRedis redis = SacApplication.Current.GetRedis();
                string pdrFromRedis = redis.GetPdrFromLDN(converterType);
                if (!string.IsNullOrEmpty(pdrFromRedis))
                {
                    //Ho trovato l'LDN nel censimento: recupero il PDR e tento l'identificazione tramite il PDR
                    LoggerManager.Info("ID at {0} - ConverterType:{1} presente in censimento_ldn: Itron non bonificato: tento identificazione per pdr:{2}", _device.RemoteAddress, converterType, pdrFromRedis);
                    identifData.idtlt = pdrFromRedis;
                    if (pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica))
                    {

                        LoggerManager.Info("ID at {0} - ConverterType:{1} presente in censimento_ldn: Itron non bonificato. Identificato per pdr:{2}", _device.RemoteAddress, converterType, pdrFromRedis);
                        return commRes;
                    }
                    else
                    {
                        LoggerManager.Info("ID at {0} - ConverterType:{1} presente in censimento_ldn: Itron non bonificato. NON identificato per pdr:{2}", _device.RemoteAddress, converterType, pdrFromRedis);
                    }
                }
                else
                {
                    LoggerManager.Info("ID at {0} - ConverterType:{1} NON presente in censimento_ldn", _device.RemoteAddress, converterType);
                }
            }

            string pdr = GetPDRbyRead(_device.RemoteAddress, out commRes);
            if (pdr != null)
            {
                identifData.idtlt = pdr;
                if (!string.IsNullOrEmpty(converterType))
                {
                    LoggerManager.Info("Device {0} - PDR:{1}  converterType:{2}", _device.RemoteAddress, pdr, converterType);
                    ISacRedis redis = SacApplication.Current.GetRedis();
                    redis.AddPdrLdnCouple(pdr, converterType);
                }
                else
                {
                    LoggerManager.Info("Device {0} - PDR:{1}  converterType:Not present", _device.RemoteAddress, converterType);
                }

                if (!string.IsNullOrEmpty(mn))
                {
                    LoggerManager.Info("Device {0} - PDR:{1}  mn:{2}", _device.RemoteAddress, pdr, mn);
                    ISacRedis redis = SacApplication.Current.GetRedis();
                    redis.AddPdrManuCouple(pdr, mn);
                }
                else
                {
                    LoggerManager.Info("Device {0} - PDR:{1}  mn:Not present", _device.RemoteAddress, mn);
                }
            }
            return commRes;
        }
    }
}
