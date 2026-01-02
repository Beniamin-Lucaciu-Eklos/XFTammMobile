using System;
using System.Linq;
using System.Windows.Forms;

namespace JmsClient
{
    class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            if (args.ToList().Contains("-form"))
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new FormJmsClient());
                return;
            }
            else
            {
                RunConsoleVersion(args);
            }
        }

        public static void RunConsoleVersion(string[] args)
        {
            // override defaults with command line arguments
            if (Utils.ParseCommandLine(args) == false)
            {
                return;
            }

            MessagingSample ms = new MessagingSample();

            ms.DemoSyncQueueReceiveWithAutoAcknowledge();

            //ms.DemoAsyncQueueReceiveWithAutoAcknowledge();

            //ms.DemoAsyncNondurableTopicConsumerAutoAcknowledge();

            //ms.DemoSyncTopicDurableSubscriberClientAcknowledge();

            Console.WriteLine("Press any key to quit...");
            Console.Read();
        }
    }
}
