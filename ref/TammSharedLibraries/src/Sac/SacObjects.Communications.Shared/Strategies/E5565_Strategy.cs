using System;
using System.Collections.Generic;
using System.Linq;
using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public abstract class E5565_Strategy : BaseStrategy
    {
        public E5565_Strategy(E5565_Protocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer unused) : base(protocol, anagrafica, unused)
        {
            BaseDataMan = new E5565_DataManager(anagrafica.OFGC, (TimeZoneHelper.Zone)anagrafica.TMZ);
        }

        public override void Terminate()
        {
            LoggerManager.Info("ID {0} - No special 'Terminate Action' to do", anagrafica.IDTLT);
        }

        protected E5565_Protocol protocol { get { return (E5565_Protocol)base.baseProtocol; } }

        protected E5565_Protocol.CommunicationResult Write(E5565_DataManager.Protocol_Object E5565object)
        {
            return protocol.Write(E5565object.odt, E5565object.address, E5565object.Write());
        }

        public E5565_Protocol.CommunicationResult Read(E5565_DataManager.Protocol_Object E5565object)
        {
            byte[] buffer;
            E5565_Protocol.CommunicationResult esito = protocol.Read(E5565object.odt, E5565object.address, E5565object.len, out buffer);
            if (esito != E5565_Protocol.CommunicationResult.OK)
                return esito;
            return E5565object.Read(buffer) ? E5565_Protocol.CommunicationResult.OK : E5565_Protocol.CommunicationResult.invalid_data;
        }

    }
}
