using System;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using WebLogic.Messaging;

namespace JmsClient
{
    public static class Utils
    {
        public static string PrintMessage(string header, IMessage msg)
        {
            var msgtext = new StringBuilder();

            if (msg is ITextMessage)
                msgtext.AppendLine("Message type is ITextMessage");
            else if (msg is IBytesMessage)
                msgtext.AppendLine("Message type is IBytesMessage");
            else if (msg is IMapMessage)
                msgtext.AppendLine("Message type is IMapMessage");
            else if (msg is IStreamMessage)
                msgtext.AppendLine("Message type is IStreamMessage");
            else if (msg is IObjectMessage)
                msgtext.AppendLine("Message type is IObjectMessage");
            else
                msgtext.AppendLine("Message type not recognized");

            if (msg is ITextMessage)
                msgtext.AppendLine("Text =" + Environment.NewLine + PrettyPrintXML(((ITextMessage)msg).Text) + Environment.NewLine);
            else
                msgtext.AppendLine("Text = Not available for non-ITextMessage types");

            string dcProp = Constants.MessagePropertyNames.DELIVERY_COUNT_PROPERTY_NAME;

            return header + Environment.NewLine +
              " JMSMessageID=" + msg.JMSMessageID + Environment.NewLine +
              " JMSRedelivered=" + msg.JMSRedelivered + Environment.NewLine +
              " " + dcProp + "=" + msg.GetObjectProperty(dcProp) + Environment.NewLine +
              msgtext;
        }

        public static bool ParseCommandLine(string[] args)
        {
            int i = 0;
            try
            {
                for (i = 0; i < args.Length; i++)
                {
                    if (args[i].Equals("-providerUrl"))
                    {
                        jmsConstants.ProviderUrl = args[++i];
                        continue;
                    }
                    if (args[i].Equals("-cf"))
                    {
                        jmsConstants.ConnectionFactoryName = args[++i];
                        continue;
                    }
                    if (args[i].Equals("-queue"))
                    {
                        jmsConstants.sampleQueueName = args[++i];
                        continue;
                    }
                    if (args[i].Equals("-topic"))
                    {
                        jmsConstants.sampleTopicName = args[++i];
                        continue;
                    }
                    if (args[i].Equals("-help") || args[i].Equals("-?"))
                    {
                        Console.WriteLine(jmsConstants.USAGE);
                        return false;
                    }
                    Console.WriteLine("Unrecognized parameter '" + args[i] + "'.");
                    Console.WriteLine(jmsConstants.USAGE);
                    Console.WriteLine("Press any key to quit");
                    Console.Read();
                    return false;
                }
            }
            catch (System.IndexOutOfRangeException)
            {
                Console.WriteLine(
                  "Missing argument for " + args[i - 1] + "."
                );
                Console.WriteLine(jmsConstants.USAGE);
                return false;
            }
            catch (FormatException)
            {
                Console.WriteLine(
                  "Invalid argument '" + args[i] + "' for " + args[i - 1] + "."
                );
                Console.WriteLine(jmsConstants.USAGE);
                return false;
            }
            Console.WriteLine(
              "WebLogic JMS .NET Client Demo " + Environment.NewLine +
              Environment.NewLine +
              "Settings: " + Environment.NewLine +
              "  providerUrl     = " + jmsConstants.ProviderUrl + Environment.NewLine +
              "  cf       = " + jmsConstants.ConnectionFactoryName + Environment.NewLine +
              "  queue    = " + jmsConstants.sampleQueueName + Environment.NewLine +
              "  topic    = " + jmsConstants.sampleTopicName + Environment.NewLine
            );
            return true;
        }

        public static string PrettyPrintXML(string xml)
        {
            try
            {
                var stringBuilder = new StringBuilder();

                var element = XElement.Parse(xml);

                var settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                settings.Indent = true;
                settings.NewLineOnAttributes = true;

                using (var xmlWriter = XmlWriter.Create(stringBuilder, settings))
                {
                    element.Save(xmlWriter);
                }

                return stringBuilder.ToString();
            }
            catch
            {
                return xml;
            }
        }
    }
}
