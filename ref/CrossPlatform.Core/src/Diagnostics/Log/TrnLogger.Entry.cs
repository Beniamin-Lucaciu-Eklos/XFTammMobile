using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public class TrnLogEntry : ITrnLogEntry
    {
        public TrnLogEntry()
        {
            Tags = new List<string>();
        }

        public virtual string Cat { get; protected set; }

        public virtual string Det { get; protected set; }

        public virtual TrnLogEntryResult? Res { get; protected set; }

        public virtual string Msg { get; protected set; }

        public List<string> Tags { get; protected set; }

        protected object _internalPaylòad;

        public object Pld => _internalPaylòad;

        public void SetPld(ITrnBundle payload)
        {
            if (payload is not null)
            {
                _internalPaylòad = payload.SerializeAsJson()
                                    .DeserializeJson<dynamic>(TrnJsonSettings.Default
                                    .With(x => x.NullValueHandling(NullValueHandling.Include)));
            }
            else
                _internalPaylòad = null;
        }

        public void SetPld(object payload)
        {
            if (payload is ITrnBundle bundle)
                SetPld(bundle);
            else
                _internalPaylòad = payload;
        }

        public string SerializeAsJson()
        {
            return this.SerializeAsJson(TrnJsonSettings.Default.With(x => x.NullValueHandling(NullValueHandling.Ignore)));
        }

        public override string ToString()
        {
            return new TrnStringBuilder(Cat).Add(Det).Add(Res).Add(Msg).Add(Tags).Add(Pld);
        }
    }
}