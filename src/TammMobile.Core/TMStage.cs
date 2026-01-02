using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.SoftwareOptions;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core;

public enum TMStageKind
{
    None,
    ElectricBTStandalone,
    ElectricBTBackOffice,
    GMEStandalone,
    GasStandalone,
    WaterConfigurator,
    WaterWalkByBackOffice,
    WaterWalkByStandalone,
}

public interface ITMStage
{
    TMStageKind Kind { get; }

    TammMobileHandHeldRequestSource RequestSource { get; }

    ITMDevice Device { get; }

    Exception Exception { get; set; }

    string ActivitiesDescriptionFormatted { get; }

    Organizer Organizer { get; }

    IOrganizerRows OdlValues { get; }
    bool CanComplete();
    //void Delete();
    bool ExistsActivity(DeviceActivityCode code);
    bool IsEditable { get; }
    void MoveToProcessingIfNeeded(bool saveAlso);
    void MoveToComplete(bool saveAlso);
    //void Reload();

    IDeviceActivity CreateActivityIfNeeded(DeviceActivityCode code);
    IDeviceActivity CreateTemporaryActivity(DeviceActivityCode code);

    IEnumerable<IDeviceActivity> Activities { get; }
    IDeviceActivity this[DeviceActivityCode cau] { get; }
    //void Save();

    ITrnLogger Logger { get; }
}

public class TMStage : ITMStage, ITrnAcquireService<TMStage>, ITrnClearService<TMStage>
{
    private List<IDeviceActivity> _activities;

    public TMStage(string id, ITrnMobileUser user, ITrnLogger logger)
        : this(id, CreateOrganizer(id, user.CompanyId, user.OperatorId, logger), new List<OrganizerRows>(), null, logger)
    {
    }

    private TMStage(string id, Organizer organizer, List<OrganizerRows> activitiesDB, OrganizerRows odlValues, ITrnLogger logger)
        : this(id, organizer, activitiesDB, logger)
    {
        if (odlValues is not null)
            OdlValues.Acquire(odlValues);
    }

    private TMStage(string id, Organizer organizer, List<OrganizerRows> activitiesDB, ITrnLogger logger)
    {
        Initialize(id, organizer, activitiesDB, logger);
    }

    private void Initialize(string id, Organizer organizer, List<OrganizerRows> activitiesDB, ITrnLogger logger)
    {
        Logger = logger;

        Organizer = organizer;
        OdlValues = new OrganizerRows();
        OdlValues.IDN = Organizer.IDN;
        OdlValues.KID = Organizer.IDT;

        Device = new TMDevice(id, new DeviceModel(), Logger);
        BuildActivitiesByDB(activitiesDB);
    }

    public TMStage Acquire(TMStage other)
    {
        if (other is not null && other != this)
        {
            Kind = other.Kind;
            RequestSource = other.RequestSource;
        }

        return this;
    }

    public TMStage Clear()
    {
        Device.Clear();

        return this;
    }

    private static Organizer CreateOrganizer(string id, string companyId, string operatorId, ITrnLogger logger)
    {
        Organizer organizer = new Organizer(id, logger);
        organizer.IDN = companyId;
        organizer.KOP = operatorId;
        organizer.RequestDate = DateTime.Now;
        organizer.RequestStatus = RequestStatusValue.OEStatusNew;
        return organizer;
    }

    public Organizer Organizer { get; set; }

    public IOrganizerRows OdlValues { get; protected set; }

    public ITMDevice Device { get; protected set; }

    public bool IsEditable
    {
        get
        {
            return Organizer.RequestStatus == RequestStatusValue.OEStatusNew
                || Organizer.RequestStatus == RequestStatusValue.OEStatusProcessing;
        }
    }

    public bool CanComplete()
    {
        return IsEditable
                && Activities.Count() > 0
                && AreAllMandatoryActivitiesCompleted;
    }

    public void MoveToProcessingIfNeeded(bool saveAlso)
    {
        if (Organizer.RequestStatus == RequestStatusValue.OEStatusNew)
        {
            Organizer.RequestStatus = RequestStatusValue.OEStatusProcessing;
            throw new NotImplementedException();
            //if (saveAlso)
            //    OrganizerDB.Save(Organizer);
        }
    }

    public virtual void MoveToComplete(bool saveAlso)
    {
        throw new NotImplementedException();
        //OrganizerDB.CompleteWorkOrder(Organizer, saveAlso);
    }

    internal void Switch(TMStageKind kind, TammMobileHandHeldRequestSource requestSource)
    {
        Kind = kind;
        RequestSource = requestSource;
    }

    public TMStageKind Kind { get; private set; }

    public TammMobileHandHeldRequestSource RequestSource { get; private set; }

    public Exception Exception { get; set; }

    public IEnumerable<IDeviceActivity> Activities { get { return _activities; } }

    public IEnumerable<IDeviceActivity> MandatoryActivities { get { return Activities.Where(x => x.IsMandatory); } }

    IEnumerable<IDeviceActivity> ITMStage.Activities { get { return Activities; } }

    public string ActivitiesDescriptionFormatted { get { return string.Join(", ", _activities.Select(x => x.DB.ActivityCodeDescription).ToArray()); } }

    public bool AreAllMandatoryActivitiesCompleted
    {
        get
        {
            List<IDeviceActivity> mandatoryActivities = MandatoryActivities.ToList();
            bool areAllCompleted = mandatoryActivities.TrueForAll(x => x.DB.EsitoID is not null);
            return areAllCompleted;
        }
    }

    public int CompletedActivitiesCount { get { return Activities.Where(x => x.DB?.EsitoID is not null).Count(); } }

    public double CompletedActivitiesPercentage()
    {
        double percentage = Activities.Count() > 0 ? CompletedActivitiesCount * 100 / Activities.Count() : 0;
        return percentage;
    }

    public IDeviceActivity this[DeviceActivityCode cau] { get { return _activities.FirstOrDefault(x => x.DB.Code == cau); } }

    IDeviceActivity ITMStage.this[DeviceActivityCode cau] { get { return this[cau]; } }

    private void BuildActivitiesByDB(List<OrganizerRows> activitiesDB)
    {
        _activities = activitiesDB.Select(activityDB => CreateBLDeviceActivity(activityDB)).ToList();
    }

    public bool ExistsActivity(DeviceActivityCode code)
    {
        return this[code] is not null;
    }

    public virtual IDeviceActivity CreateActivityIfNeeded(DeviceActivityCode code)
    {
        IDeviceActivity activity;

        if (!ExistsActivity(code))
        {
            OrganizerRows activityDB = CreateActivityDB(code);
            activity = CreateBLDeviceActivity(activityDB);
            _activities.Add(activity);
        }
        else
            activity = this[code];

        return activity;
    }

    public virtual IDeviceActivity CreateTemporaryActivity(DeviceActivityCode code)
    {
        OrganizerRows activityDB = CreateActivityDB(code);
        var activity = CreateBLDeviceActivity(activityDB);
        activity.IsTemporary = true;
        return activity;
    }

    private OrganizerRows CreateActivityDB(DeviceActivityCode code)
    {
        OrganizerRows activityDB = new OrganizerRows();
        activityDB.Acquire(OdlValues);
        activityDB.KID = Organizer.IDT;
        activityDB.IDN = Organizer.IDN;
        activityDB.Code = code;
        return activityDB;
    }

    private IDeviceActivity CreateBLDeviceActivity(OrganizerRows activityDB)
    {
        switch (activityDB.Code)
        {
            case DeviceActivityCode.ReadDiagnostics:
            case DeviceActivityCode.Installation:
            case DeviceActivityCode.CommunicationManagement:
            case DeviceActivityCode.CommunicationTest:
            case DeviceActivityCode.ValveManagement:
            case DeviceActivityCode.ValveStateManagement:
            case DeviceActivityCode.LeakageTest:
            case DeviceActivityCode.DiagnosticsReset:
            case DeviceActivityCode.PushData:
            case DeviceActivityCode.PM1Affiliation:
            case DeviceActivityCode.FirmwareUpdate:
            case DeviceActivityCode.DataReadings:
            case DeviceActivityCode.AdvancedSettings:
            case DeviceActivityCode.CloneConfiguration:
            case DeviceActivityCode.BatteryChange:
            case DeviceActivityCode.CrossCall:
            case DeviceActivityCode.VolumesAlignment:
            case DeviceActivityCode.RealTime:
            case DeviceActivityCode.PostcardSMS:
            case DeviceActivityCode.ModemDiagnosticsRealTime:
            case DeviceActivityCode.ClockSynchronization:
            case DeviceActivityCode.AlarmManagement:
            case DeviceActivityCode.ForceLoraJoin:
            case DeviceActivityCode.ForceRadioOn:
            case DeviceActivityCode.TotalizersReadings:
                return new DeviceActivity(this, activityDB, Logger);

            default:
                throw new ArgumentException("Invalid cause", activityDB.Code.ToString());
        }
    }

    public ITrnLogger Logger { get; private set; }
}
