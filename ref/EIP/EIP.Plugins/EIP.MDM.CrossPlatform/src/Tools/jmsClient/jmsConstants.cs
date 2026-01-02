using System;

namespace JmsClient
{
    public class jmsConstants
    {
        public static string ProviderUrl = "t3://atwdlas01d.met.edyna.net:4201";

        public static string ConnectionFactoryName = "ConnectionFactory";
        public static string sampleQueueName = "jms/TestJMSQueue";
        public static string sampleTopicName = "jms/topic/TestTopic";

        public static string RequestQueue = "measures/readings/publishes"; // "jms/foreign/EnterLpRequestQueue";
        public static string loadProfileResponseQueueName = ""; // "jms/foreign/EnterLpResponseQueue";
        public static string loadProfilePublishEventQueueName = ""; // "jms/foreign/PublishLPEventQueue";

        public static string USAGE =
          "Usage: " + Environment.GetCommandLineArgs()[0] + Environment.NewLine +
          "          [-host <hostname>] [-port <portnum>] " + Environment.NewLine +
          "          [-cf <connection factory JNDI name>] " + Environment.NewLine +
          "          [-queue <queue JNDI name>] [-topic <topic JNDI name>]";
    }
}
