using SACObjects.Communications;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using SACObjects.Abstractions.SharedHelpers;
using System;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr;

public static class TMCtrExtensions
{
    public static ICtrBaseStrategy GetStrategy(this ICtrLayer layer, TimeZoneHelper.Zone? timezone = TimeZoneHelper.Zone.West_Europe_Standard_Time, int gasHod = Constants.DefaultStartOfConventionalDayHours)
    {
        var strategyRegistry = new StrategyRegistryEnhanced();
        strategyRegistry.Registry.DTI = DateTime.MinValue;
        strategyRegistry.Registry.TMZ = (byte)timezone;
        strategyRegistry.Registry.OFGC = gasHod;
        strategyRegistry.Profile = new ProfileEntry();
        strategyRegistry.Profile.KEY_MANAGEMENT = layer.Settings.KeyC;
        strategyRegistry.Profile.KEY_GARANTE = layer.Settings.KeyGarante;
        strategyRegistry.Profile.PSW0 = layer.Settings.Password;

        var commandsContainer = new CommandsContainer();

        ICtrBaseStrategy normalizeStrategy(ICtrBaseStrategy strategy)
        {
            if (layer.IdentityData.MeterInfo?.Value?.MeterInfo is not null)
            {
                strategy.DataManager.MeterInfo = layer.IdentityData.MeterInfo.Value.MeterInfo;
                strategy.DataManager.CCODE = layer.IdentityData.MeterInfo.Value.CCode;
                strategy.IndicativeNumberOfTraceRequests = 70;
            }

            return strategy;
        }

        if (layer.IdentityData.Model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V2))
        {
            var protocol = new CtrV2SocketProtocol(layer.Device);
            protocol.Anagrafica = strategyRegistry;
            if (layer.Settings.KeyC is not null)
                protocol.SetEncryptionKey(layer.Settings.KeyC.ParseHexStringAsByteArray());

            return normalizeStrategy(new CtrV2SocketPfRxStrategy((CtrV2PfSocketProtocol)protocol, strategyRegistry, commandsContainer));
        }
        else if (layer.IdentityData.Model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V2_PF))
        {
            var protocol = new CtrV2PfSocketProtocol(layer.Device);
            protocol.Anagrafica = strategyRegistry;
            if (layer.Settings.KeyC is not null)
                protocol.SetEncryptionKey(layer.Settings.KeyC.ParseHexStringAsByteArray());

            return normalizeStrategy(new CtrV2SocketPfRxStrategy(protocol, strategyRegistry, commandsContainer));
        }
        else if (layer.IdentityData.Model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V8))
        {
            var protocol = new CtrV8SocketProtocol(layer.Device);
            protocol.Anagrafica = strategyRegistry;
            if (layer.Settings.KeyC is not null)
                protocol.SetEncryptionKey(layer.Settings.KeyC.ParseHexStringAsByteArray());

            if (layer.IdentityData.Model.ManufacturerDescription == TMManufacturer.DED)
            {
                return normalizeStrategy(new CtrV8SocketElsterRxStrategy(protocol, strategyRegistry, commandsContainer));
            }
            else
            {
            return normalizeStrategy(new CtrV8SocketBaseRxStrategy(protocol, strategyRegistry, commandsContainer));
        }
        }
        else if (layer.IdentityData.Model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V8_PF))
        {
            var protocol = new CtrV8SocketProtocol(layer.Device);
            protocol.Anagrafica = strategyRegistry;
            if (layer.Settings.KeyC is not null)
                protocol.SetEncryptionKey(layer.Settings.KeyC.ParseHexStringAsByteArray());

            if (layer.IdentityData.Model.ManufacturerDescription == TMManufacturer.FAST)
            {
                return normalizeStrategy(new Ctrv8SocketIgsRxStrategy(protocol, strategyRegistry, commandsContainer));
            }
            else
            {
                return normalizeStrategy(new CtrV8SocketPfRxStrategy(protocol, strategyRegistry, commandsContainer));
            }
        }
        else if (layer.IdentityData.Model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V8_CPL))
        {
            var protocol = new CtrV8SocketProtocol(layer.Device);
            protocol.Anagrafica = strategyRegistry;
            if (layer.Settings.KeyC is not null)
                protocol.SetEncryptionKey(layer.Settings.KeyC.ParseHexStringAsByteArray());

            return normalizeStrategy(new CtrV8SocketCplRxStrategy(protocol, strategyRegistry, commandsContainer));
        }
        else if (layer.IdentityData.Model.ProtocolVersion.HasFlag(ProtocolVersion.CTR_V8_TS))
        {
            var protocol = new CtrV8SocketProtocol(layer.Device);
            protocol.Anagrafica = strategyRegistry;
            if (layer.Settings.KeyC is not null)
                protocol.SetEncryptionKey(layer.Settings.KeyC.ParseHexStringAsByteArray());

            return normalizeStrategy(new CtrV8SocketTecnosystemRxStrategy(protocol, strategyRegistry, commandsContainer));
        }
        else
            throw new NotSupportedException($"Unsupported ProtocolVersion: {layer.IdentityData.Model.ProtocolVersion}");
    }
}
