using TammMobile.Contracts.Devices;
using TammMobile.Contracts.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.WorkOrder
{
    public interface IWorkOrder
    {
        string Idn { get; }
        long Idt { get; }
        string IDTLL { get; }
        IDevice Device { get; }

        Exception Exception { get; set; }

        void UpdateIdentity(IDeviceIdentity identity);
        void UpdateKeys(IDeviceKeys keys);

        string ActivitiesDescriptionFormatted { get; }
        IOrganizerRows OdlValues { get; }
        bool CanComplete();
        bool CanExecuteActivity(DeviceActivityCauses activityCause);
        void Delete();
        bool ExistsActivity(DeviceActivityCauses activityCause);
        bool HasRequiredDataForCompletion();
        bool IsComplete();
        bool IsEditable { get; }
        bool IsFake { get; set; }
        bool IsNew { get; }
        bool IsPartial { get; }
        void MoveToProcessingIfNeeded(bool saveAlso);
        void MoveToComplete(bool saveAlso);
        void Reload();

        IDeviceActivity CreateActivityIfNeeded(DeviceActivityCauses activityCause);
        IDeviceActivity CreateTemporaryActivity(DeviceActivityCauses activityCause);

        IEnumerable<IDeviceActivity> Activities { get; }
        IDeviceActivity this[DeviceActivityCauses cau] { get; }
        void Save();
    }
}