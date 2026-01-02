using System;
using System.Collections.Generic;
using WebLogic.Messaging;

namespace JmsClient
{
    public static class jmsManager
    {
        private static IContext _context = null;
        private static IConnection _connection = null;
        private static IQueue _jRequestQueue = null;
        private static IQueue _jResponseQueue = null;
        private static IQueue _jPublishQueue = null;

        public static void CreateConnection(string providerUrl, string connectionFactory)
        {
            string pos = "start";

            try
            {
                pos = "make a network connection to WebLogic and login";

                IDictionary<string, Object> paramMap = new Dictionary<string, Object>();

                //for local WebLogic server
                paramMap[Constants.Context.PROVIDER_URL] = providerUrl;
                //paramMap[Constants.Context.SECURITY_PRINCIPAL] = "weblogic";
                //paramMap[Constants.Context.SECURITY_CREDENTIALS] = "weblogic";

                _context = ContextFactory.CreateContext(paramMap);

                pos = "look up for connection factory in the context";
                IConnectionFactory cf = _context.LookupConnectionFactory(connectionFactory);

                pos = "create a connection using the connection factory";
                _connection = cf.CreateConnection();

                pos = "start the connection in order to allow receivers to get messages";
                _connection.Start();
            }
            catch (Exception ex)
            {
                JmsClientApplication.Current.Logger.WriteError(ex, $"Error on creating connection during \"{pos}\"");
                throw;
            }
        }

        public static void CloseConnection()
        {
            try
            {
                // ------------------------------------------------------------------
                // Close the connection. Note that closing a connection also closes
                // its child sessions, consumers, and producers.
                // ------------------------------------------------------------------

                _connection.Close();
            }
            catch (Exception ex)
            {
                JmsClientApplication.Current.Logger.WriteError(ex, "Error on closing connection");
                throw;
            }
        }

        public static void CreateQueues(string requestQueue, string responseQueue, string publishEventQueue)
        {
            string pos = "start";
            try
            {
                if (!string.IsNullOrWhiteSpace(requestQueue))
                {
                    pos = "look up for requestQueue";
                    _jRequestQueue = (IQueue)_context.LookupDestination(requestQueue);
                }

                // ------------------------------------------
                // Create the asynchronous consumer delegate.   
                // ------------------------------------------
                // Create a session and a consumer; also designate a delegate 
                // that listens for messages that arrive asynchronously.  
                //
                // Unlike queue consumers, topic consumers must be created
                // *before* a message is sent in order to receive the message!
                //
                // IMPORTANT:  Sessions are not thread-safe.   We use multiple sessions 
                // in order to run the producer and async consumer concurrently.  The
                // consumer session and any of its producers and consumers 
                // can no longer be used outside of the OnMessage
                // callback once OnMessage is designated as its event handler, as
                // messages for the event handler may arrive in another thread.
                //
                if (!string.IsNullOrWhiteSpace(responseQueue))
                {
                    pos = "look up for responseQueue";
                    _jResponseQueue = (IQueue)_context.LookupDestination(responseQueue);
                    pos = "create responseQueue session";
                    ISession responseQueueSession = _connection.CreateSession(Constants.SessionMode.CLIENT_ACKNOWLEDGE); // TODO(Gabriele): change acknowledgement
                    pos = "create responseQueue consumer and assign delegate";
                    IMessageConsumer responseQueueConsumer = responseQueueSession.CreateConsumer(_jResponseQueue);
                    responseQueueConsumer.Message += new MessageEventHandler(OnResponseMessage);
                }
                // ------------------------------------------
                // Create the asynchronous consumer delegate.   
                // ------------------------------------------
                // Create a session and a consumer; also designate a delegate 
                // that listens for messages that arrive asynchronously.  
                //
                // Unlike queue consumers, topic consumers must be created
                // *before* a message is sent in order to receive the message!
                //
                // IMPORTANT:  Sessions are not thread-safe.   We use multiple sessions 
                // in order to run the producer and async consumer concurrently.  The
                // consumer session and any of its producers and consumers 
                // can no longer be used outside of the OnMessage
                // callback once OnMessage is designated as its event handler, as
                // messages for the event handler may arrive in another thread.
                //
                if (!string.IsNullOrWhiteSpace(publishEventQueue))
                {
                    pos = "look up for asyncResultQueue";
                    _jPublishQueue = (IQueue)_context.LookupDestination(publishEventQueue);
                    pos = "create publishQueue session";
                    ISession publishEventQueueSession = _connection.CreateSession(Constants.SessionMode.CLIENT_ACKNOWLEDGE); // TODO(Gabriele): change acknowledgement
                    pos = "create asyncResultQueue consumer and assign delegate";
                    IMessageConsumer publishEventQueueConsumer = publishEventQueueSession.CreateConsumer(_jPublishQueue);
                    publishEventQueueConsumer.Message += new MessageEventHandler(OnAsyncResultMessage);
                }
            }
            catch (Exception ex)
            {
                JmsClientApplication.Current.Logger.WriteError(ex, $"Error on creating queues during \"{pos}\"");
                throw;
            }
        }

        public static void SendRequest(string xmlMessage)
        {
            string pos = "start";

            try
            {
                // IMPORTANT:  Sessions are not thread-safe. Use multiple sessions 
                // if you need to run producers and/or consumers concurrently. For 
                // more information, see the asynchronous consumer example below.
                //
                pos = "create session";
                //ISession session = _connection.CreateSession(Constants.SessionMode.AUTO_ACKNOWLEDGE);
                ISession session = _connection.CreateSession(Constants.SessionMode.CLIENT_ACKNOWLEDGE);
                pos = "create requestProducer";
                IMessageProducer requestProducer = session.CreateProducer(_jRequestQueue);
                requestProducer.DeliveryMode = Constants.DeliveryMode.PERSISTENT;

                pos = "create message to be sent";
                ITextMessage sendMessage = session.CreateTextMessage(xmlMessage);
                sendMessage.JMSCorrelationID = Guid.NewGuid().ToString();

                pos = "send the persistent message";
                requestProducer.Send(sendMessage);

                JmsClientApplication.Current.Logger.WriteInfo(Utils.PrintMessage("Sent Message:", sendMessage));
            }
            catch (Exception ex)
            {
                JmsClientApplication.Current.Logger.WriteError(ex, $"Error on sending request during \"{pos}\": {ex.Message}");
                throw;
            }
        }

        // Implement a MessageEventHandler delegate. It will receive asynchronously delivered messages.
        public static void OnResponseMessage(IMessageConsumer consumer, MessageEventArgs args)
        {
            try
            {
                // -----------------------------------------------------------------
                // If the consumer's session is CLIENT_ACKNOWLEDGE, remember to
                // call args.Message.Acknowledge() to prevent the message from
                // getting redelivered, or consumer.Session.Recover() to force redelivery.
                // Similarly, if the consumer's session is TRANSACTED, remember to
                // call consumer.Session.Commit() to prevent the message from
                // getting redeliverd, or consumer.Session.Rollback() to force redeivery.

                IMessage recvMessage = args.Message;

                string msg = Utils.PrintMessage("Received Response Message:", recvMessage);

                JmsClientApplication.Current.Logger.WriteInfo(msg);
            }
            catch (Exception ex)
            {
                JmsClientApplication.Current.Logger.WriteError(ex, $"Error on consuming response");
                throw;
            }
        }

        // Implement a MessageEventHandler delegate. It will receive asynchronously delivered messages.
        public static void OnAsyncResultMessage(IMessageConsumer consumer, MessageEventArgs args)
        {
            try
            {
                // -----------------------------------------------------------------
                // If the consumer's session is CLIENT_ACKNOWLEDGE, remember to
                // call args.Message.Acknowledge() to prevent the message from
                // getting redelivered, or consumer.Session.Recover() to force redelivery.
                // Similarly, if the consumer's session is TRANSACTED, remember to
                // call consumer.Session.Commit() to prevent the message from
                // getting redeliverd, or consumer.Session.Rollback() to force redeivery.

                IMessage recvMessage = args.Message;

                string msg = Utils.PrintMessage("Received Async Result:", recvMessage);

                JmsClientApplication.Current.Logger.WriteInfo(msg);
            }
            catch (Exception ex)
            {
                JmsClientApplication.Current.Logger.WriteError(ex, "Error on consuming async result");
                throw;
            }
        }

        public static void CloseAll()
        {
            // ------------------------------------------------------------------
            // Close the context.  The CloseAll method closes the network
            // connection and all related open connections, sessions, producers,
            // and consumers.
            // ------------------------------------------------------------------
            _connection?.Close();
            _context?.CloseAll();
        }
    }
}
