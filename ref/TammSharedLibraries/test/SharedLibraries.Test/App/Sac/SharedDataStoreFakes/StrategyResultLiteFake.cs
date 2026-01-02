using ProtoBuf;
using SACObjects.Abstractions.Adapters;
using SharedDataStore;
using SharedDataStore.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.Tamm.SharedLibraries.Test.App;

[ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
[ProtoInclude(700, typeof(StrategyResultFake))]
[DataContract]
//(Simone) I seguenti KnownType nn dovrebbero essere a decoro della loro classe base?
[KnownType(typeof(FastLoggerConfiguration))]
[KnownType(typeof(EnigmaDeviceConfiguration))]
[KnownType(typeof(GasMeterConfiguration))]
[KnownType(typeof(FIOECUConf))]
[KnownType(typeof(WaterMeterConfiguration))]
public class StrategyResultLiteFake : IStrategyResultLite
{
    public StrategyResultLiteFake()
        : this(DeviceConfiguration.tExtension.BaseDevice)
    {
    }

    public StrategyResultLiteFake(DeviceConfiguration.tExtension eConf)
    {
        CommMode = CommunicationMode.Asynchronous;            //Perché questa assegnazione di default? Non dovrebbe essere la strategia a stabilre il CommunicationMode?
        CommandResults = new List<MeterCommandResult>();
        Readings = new List<MeterReading>();
        DiagnosticInformation = new List<MeterDiag>();
        MeterInfo = new MeterInfo();
        Events = new List<MeterEvent>();
        DinStatusInfos = new List<DinStatusInfo>();
        Trace = new List<MeterTrace>();
        SamplesList = new List<SingleSample>();
        CathodicRecords = new List<CathodicRecord>();
        TM = new TMR();
        AUX = string.Empty;
        //inizializzo ad OK l'esito della comunicazione. Verrà cambiato in caso di errore
        CommunicationResult = MeterCommunicationResult.OK_OK;
        switch (eConf)
        {
            case DeviceConfiguration.tExtension.GasMeter:
                CurrentDeviceConfiguration = new GasMeterConfiguration();
                break;

            case DeviceConfiguration.tExtension.FIOECU:
                CurrentDeviceConfiguration = new FIOECUConf();
                break;

            case DeviceConfiguration.tExtension.Smartlog:
                CurrentDeviceConfiguration = new SmartlogConfiguration();
                break;

            case DeviceConfiguration.tExtension.Drone:
                CurrentDeviceConfiguration = new EnigmaDeviceConfiguration();
                break;

            case DeviceConfiguration.tExtension.WaterMeter:
                CurrentDeviceConfiguration = new WaterMeterConfiguration();
                break;

            case DeviceConfiguration.tExtension.FastLogger:
                CurrentDeviceConfiguration = new FastLoggerConfiguration();
                break;

            default:
                CurrentDeviceConfiguration = new DeviceConfiguration();
                break;
        }
    }

    protected StrategyResultLiteFake(StrategyResultLiteFake srl)
    {
        CommMode = CommunicationMode.Asynchronous;      //Perché non viene assegnato il valore della srl?
        CommandResults = srl.CommandResults;
        Readings = srl.Readings;
        DiagnosticInformation = srl.DiagnosticInformation;
        MeterInfo = srl.MeterInfo;
        Events = srl.Events;
        Trace = srl.Trace;
        SamplesList = srl.SamplesList;
        //inizializzo ad OK l'esito della comunicazione. Verra' cambiato in caso di errore
        CommunicationResult = MeterCommunicationResult.OK_OK;
        CurrentDeviceConfiguration = srl.CurrentDeviceConfiguration;
    }

    /// <summary>
    /// List of MeterCommandResult.
    /// Contains the list of the results of the commands sent during the communication.
    /// Each MeterCommandResult stores some information about the result of a single command.
    /// </summary>
    public List<MeterCommandResult> CommandResults { get; set; }

    /// <summary>
    /// List of MeterReading
    /// Contains the list of single data read during the communication.
    /// Each MeterReading contains one sample of a physical quantity, its timestamp and an a field that specifies the physical quantity.
    /// </summary>
    public List<MeterReading> Readings { get; set; }

    /// <summary>
    /// List of SingleSample
    /// In each SingleSample contains one sample of a physical quantity, its timestamp and an a field that specifies the physical quantity.
    /// It is similar to a MeterReading ad is used to replace CTVs
    /// </summary>
    public List<SingleSample> SamplesList { get; set; }

    /// <summary>
    /// List of CathodicRecords
    /// In each CathodicRecords can be stored:
    /// Min value, Expectation Value, Max value, Standard deviation, High alarm threshold, Low alarm threshold, 
    /// Time over high threshold, Time below low threshold, Max time, Min time 
    /// It is a single CTV channel ad is used to replace CTVs
    /// </summary>
    public List<CathodicRecord> CathodicRecords { get; set; }

    /// <summary>
    /// List of MeterDiag
    /// The list is populated according to device’s diagnostic word. For each high bit in the diagnostic 
    /// word of the device the corresponding value of MeterDiag enumeration is added to the list.
    /// </summary>
    public List<MeterDiag> DiagnosticInformation { get; set; }

    /// <summary>
    /// Contains configuration variables of the device. 
    /// Configuration variables are those variables that can't be autonomously modified by the meter, 
    /// but can be modified by external intervention  only.
    /// </summary>
    public DeviceConfiguration CurrentDeviceConfiguration { get; set; }

    /// <summary>
    /// Contains some information about device. These are the variables that can autonomously modified by the meter.
    /// They can't be modified by the external intervention.
    /// </summary>
    public MeterInfo MeterInfo { get; set; }

    /// <summary>
    /// List of MeterTrace
    /// Each meterTrace contains an array of samples for a given data.
    /// Each array is related to a time period. 
    /// For example, a MeterTrace can contain all the hourly samples of a day.
    /// </summary>
    public List<MeterTrace> Trace { get; set; }

    /// <summary>
    /// List of MeterEvent
    /// Each MeterEvent contains the information of an Event from the meter.
    /// </summary>
    public List<MeterEvent> Events { get; set; }

    /// <summary>
    /// List of MeterEvent
    /// Each MeterEvent contains the information of an Event from the meter.
    /// </summary>
    public List<DinStatusInfo> DinStatusInfos { get; set; }

    /// <summary>
    /// Indicates the result of the communication with the meter.
    /// If all packets were correctly sent and received, or if there was some error.
    /// </summary>
    public MeterCommunicationResult CommunicationResult { get; set; }

    /// <summary>
    /// Indicates communication mode: Primary, Backup, DataRequest, Asynchronous, RealTime, Alarm.
    /// </summary>
    public CommunicationMode CommMode { get; set; }

    /// <summary>
    /// Indicates the step reached during communication.
    /// </summary>
    public BookMarks? Bookmark { get; set; }

    /// <summary>
    /// Contains TraceMeasure 
    /// </summary>
    public TMR TM { get; set; }

    /// <summary>
    /// Auxiliary field
    /// </summary>
    public string AUX { get; set; }

    //The dictionary is created only if additional parameters are present.
    public Dictionary<string, string> AdditionalParameters;

    private void createAdditionalParametersDictionary()
    {
        if (AdditionalParameters == null)
        {
            AdditionalParameters = new Dictionary<string, string>();
        }
    }

    /// <summary>
    /// Saves custom parameters.
    /// </summary>
    /// <param name="parName">Parameter name: can be maximum 6 characters long.</param>
    /// <param name="storageKind">To choose whether to save the parameter every time or only when it changes.</param>
    /// <param name="category">Indicates different categories for custom parameters.</param>
    /// <param name="unit">Unit of measure of the parameter. In the parameter hasn't a unit of measure "string.Empty" must be used.</param>
    /// <param name="value">A string representing the value of the parameter.</param>
    public void StoreAdditionalParameter(string parName, MdmDeviceDataStorageKind storageKind, MdmDeviceDataCategory category, string unit, string value)
    {
        string name = parName + ";" + storageKind.ToString() + ";" + category.ToString() + ";" + (string.IsNullOrEmpty(unit) ? string.Empty : unit);
        StoreAdditionalParameter(name, value);
    }

    private void StoreAdditionalParameter(string name, string value)
    {
        createAdditionalParametersDictionary();
        //AdditionalParameters.Add(name, value);
        AdditionalParameters[name] = value; // A differenza del metodo Add questo sovrascrive
    }

    public List<KeyValuePair<string, string>> getAllAdditionalParameters()
    {
        if (AdditionalParameters == null)
            return null;

        List<KeyValuePair<string, string>> retVal = new List<KeyValuePair<string, string>>();
        foreach (KeyValuePair<string, string> kvp in AdditionalParameters)
        {
            retVal.Add(kvp);
        }
        return retVal;
    }

    public void MergeAdditionalParameters(List<KeyValuePair<string, string>> paramsToMerge)
    {
        if (paramsToMerge != null)
        {
            foreach (KeyValuePair<string, string> kvp in paramsToMerge)
            {
                StoreAdditionalParameter(kvp.Key, kvp.Value);
            }
        }
    }

    #region Solo per la libreria esterna

    private static List<string> storageKindStrings;
    private static List<string> paramCategoryStrings;
    /// <summary>
    /// Saves custom parameters.
    /// </summary>
    /// <param name="parName">Parameter name: can be maximum 6 characters long.</param>
    /// <param name="storageKind">To choose whether to save the parameter every time or only when it changes.</param>
    /// <param name="category">Indicates different categories for custom parameters.</param>
    /// <param name="unit">Unit of measure of the parameter. In the parameter hasn't a unit of measure "string.Empty" must be used.</param>
    /// <param name="value">A string representing the value of the parameter.</param>
    public bool StoreAdditionalParameterExt(string parName, ParamStorageKind storageKind, ParamCategory category, string unit, string value)
    {
        if (storageKindStrings == null)
            storageKindStrings = Enum.GetNames(typeof(MdmDeviceDataStorageKind)).ToList();

        if (paramCategoryStrings == null)
            paramCategoryStrings = Enum.GetNames(typeof(MdmDeviceDataCategory)).ToList();

        if (!(storageKindStrings).Contains(storageKind.ToString()))
            return false;

        if (!(paramCategoryStrings).Contains(category.ToString()))
            return false;

        string name = parName + ";" + storageKind.ToString() + ";" + category.ToString() + ";" + (string.IsNullOrEmpty(unit) ? string.Empty : unit);
        StoreAdditionalParameter(name, value);
        return true;
    }

    #endregion Solo per la libreria esterna
}