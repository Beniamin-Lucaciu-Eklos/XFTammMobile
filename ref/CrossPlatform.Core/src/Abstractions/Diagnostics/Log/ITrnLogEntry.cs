using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public enum TrnLogEntryResult
    {
        Unknown,
        Success,
        PartialSuccess,
        Fail
    }

    public interface ITrnLogEntry
    {
        string Cat { get; }
        string Det { get; }
        string Msg { get; }

        object Pld { get; }

        TrnLogEntryResult? Res { get; }

        List<string> Tags { get; }

        string SerializeAsJson();

        void SetPld(ITrnBundle payload);
        void SetPld(object payload);
    }
}