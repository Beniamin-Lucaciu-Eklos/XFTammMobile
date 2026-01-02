using SACObjects.Abstractions.Adapters;
using System.Collections.Generic;
using Terranova.Tamm.Abstractions.Devices;

namespace SharedDataStore
{
    public interface IStrategyResultLite
    {
        string AUX { get; set; }
        BookMarks? Bookmark { get; set; }
        List<CathodicRecord> CathodicRecords { get; set; }
        List<MeterCommandResult> CommandResults { get; set; }
        CommunicationMode CommMode { get; set; }
        MeterCommunicationResult CommunicationResult { get; set; }
        DeviceConfiguration CurrentDeviceConfiguration { get; set; }
        List<MeterDiag> DiagnosticInformation { get; set; }
        List<DinStatusInfo> DinStatusInfos { get; set; }
        List<MeterEvent> Events { get; set; }
        MeterInfo MeterInfo { get; set; }
        List<MeterReading> Readings { get; set; }
        List<SingleSample> SamplesList { get; set; }
        TMR TM { get; set; }
        List<MeterTrace> Trace { get; set; }

        List<KeyValuePair<string, string>> getAllAdditionalParameters();
        void MergeAdditionalParameters(List<KeyValuePair<string, string>> paramsToMerge);
        void StoreAdditionalParameter(string parName, MdmDeviceDataStorageKind storageKind, MdmDeviceDataCategory category, string unit, string value);
        bool StoreAdditionalParameterExt(string parName, ParamStorageKind storageKind, ParamCategory category, string unit, string value);
    }
}