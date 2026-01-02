using SACObjects.Abstractions.Adapters;
using System;
using System.Collections.Generic;

namespace SharedDataStore
{
    public interface IStrategyResult : IStrategyResultLite, IIdentifiable
    {
        List<MeterEvent> AlarmEvent { get; set; }

        BusinessCardInfo BusinessCard { get; set; }

        string CNCID { get; set; }

        DateTime CommunicationEndTime { get; set; }

        DateTime CommunicationStartTime { get; set; }

        ComInfo ComunicInfo { get; set; }

        List<CTC> CTCList { get; }

        string IDTLT { get; set; }

        IInnerResultsAdapter InnerResultsAdapter { get; }

        ExtraInfo InternalInfo { get; set; }

        uint NackTraceAnswers { get; set; }

        DeviceConfiguration PreviousDeviceConfiguration { get; set; }

        string Tkt { get; set; }
    }
}