using System;
using System.Collections.Generic;
using System.Net;

namespace SACObjects.Abstractions
{
    public class AccessServerInfo
    {
        public IPEndPoint Addr { get; set; }
        public string Name { get; set; }
    }

    public class AccessServerHelper
    {

        private AccessServerHelper()
        {
            AS = new AccessServer();
        }

        private static readonly Lazy<AccessServerHelper> obj = new Lazy<AccessServerHelper>(() => new AccessServerHelper());

        public static AccessServerHelper Instance
        {
            get
            {
                return obj.Value;
            }
        }

        public AccessServer AS;

        public class AccessServer
        {
            private Dictionary<string, AccessServerInfo> Info;

            public AccessServer()
            {
                Info = new Dictionary<string, AccessServerInfo>();
                var AccessServerConfig = SacApplication.Current.AccessServerOptions;

                if (AccessServerConfig != null && AccessServerConfig.AccessServerMembers != null && AccessServerConfig.AccessServerMembers.Count > 0)
                {
                    for (int i = 0; i < AccessServerConfig.AccessServerMembers.Count; i++)
                    {
                        //Siccome verrà letto alla partenza voglio che un errore generi un'eccezione per evitare di procedere quindi non la gestisco qui
                        ParseHelper.TryParse(AccessServerConfig.AccessServerMembers[i].Addr, out IPEndPoint ip);
                        Info.Add(AccessServerConfig.AccessServerMembers[i].Disco, new AccessServerInfo() { Addr = ip, Name = AccessServerConfig.AccessServerMembers[i].Name });
                    }
                }
            }

            public AccessServerInfo GetInfo(string disco)
            {
                //Se non esiste il DISCO richiesto cerco quello di default
                if (Info.TryGetValue(disco, out AccessServerInfo InfoForDisco) || Info.TryGetValue("*", out InfoForDisco))
                    return InfoForDisco;
                else
                    return null;
            }

            /// <summary>
            /// Serve per forzare la creazione del Singletone alla partenza del servizio
            /// </summary>
            /// <returns></returns>
            public int Init()
            {
                return Info.Count;
            }

            //public override string ToString()
            //{
            //    //return string.Join("; ", Info.Select(kvp => $"{kvp.Value.Name}, {kvp.Value.Addr}, {kvp.Key}"));
            //    StringBuilder sb = new StringBuilder();
            //    foreach (KeyValuePair<string, AccessServerInfo> item in Info)
            //    {
            //        sb.Append($"{item.Value.Name}, {item.Value.Addr}, {item.Key}    ");
            //    }
            //    return sb.ToString();
            //}
        }
    }
}
