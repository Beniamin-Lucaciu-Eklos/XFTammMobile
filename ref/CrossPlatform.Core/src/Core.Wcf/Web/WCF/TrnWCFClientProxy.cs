using System;
using System.ServiceModel;

namespace Terranova.CrossPlatform.Core.Web
{
    public abstract class TrnWCFClientProxy<TClient, TChannel, TSettings> : IDisposable
        where TClient : ClientBase<TChannel>, new()
        where TChannel : class
        where TSettings : TrnWCFClientSettings
    {
        protected TSettings Settings { get; }

        private readonly Lazy<TClient> _client;

        protected TClient Client => _client.Value;

        protected TrnWCFClientProxy(TSettings settings)
        {
            Settings = settings;
            _client = new Lazy<TClient>(() => OnCreateClient(Settings));
        }

        protected abstract TClient OnCreateClient(TSettings settings);

        /// <summary>
        /// Dispose is primarily for releasing unmanaged resources      
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    try
                    {
                        if (_client.IsValueCreated)
                        {
                            if (Client.State != CommunicationState.Faulted)
                            {
                                Client.Close();
                            }
                            else
                            {
                                Client.Abort();
                            }
                        }
                    }
                    catch (CommunicationException)
                    {
                        Client.Abort();
                    }
                    catch (TimeoutException)
                    {
                        Client.Abort();
                    }
                    catch
                    {
                        Client.Abort();
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    _ = ex;
                    //intentionally not rethrown
                }
            }
        }
    }
}