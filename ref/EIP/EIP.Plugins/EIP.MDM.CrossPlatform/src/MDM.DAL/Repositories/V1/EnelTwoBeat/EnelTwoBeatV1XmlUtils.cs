using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public static class EnelTwoBeatV1XmlUtils
    {
        public static EnelTwoBeatQueueInfo ValidateReceivedXml(string xmlMessage)
        {
            try
            {
                var queue = new EnelTwoBeatQueueRecognizer(xmlMessage).ReceivingQueue;

                if (queue == null || queue.Kind == EnelTwoBeatQueueKind.Unknown)
                    throw new Exception($"Cannot validate XML message: no queue found{Environment.NewLine}{xmlMessage}");

                StandardHesIntegrationV1XmlUtils.ValidateXml(queue.XsdFile, xmlMessage);

                return queue;
            }
            catch (XmlSchemaValidationException ex)
            {
                _ = ex;
                throw;
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public static EnelTwoBeatQueueInfo ValidateXmlToBeSent(string xmlMessage)
        {
            try
            {
                var queue = new EnelTwoBeatQueueRecognizer(xmlMessage).SendingQueue;

                if (queue.Kind == EnelTwoBeatQueueKind.Unknown)
                    throw new Exception($"Cannot validate XML message: no queue found{Environment.NewLine}{xmlMessage}");

                StandardHesIntegrationV1XmlUtils.ValidateXml(queue.XsdFile, xmlMessage);

                return queue;
            }
            catch (XmlSchemaValidationException ex)
            {
                _ = ex;
                throw;
            }
            catch (Exception ex)
            {
                _ = ex;

                throw;
            }
        }
    }
}

