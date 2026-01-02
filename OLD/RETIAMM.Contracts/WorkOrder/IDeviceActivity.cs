using TammMobile.Contracts.Devices;
using TammMobile.Contracts.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.WorkOrder
{
    public interface IDeviceActivity
    {
        long Idt { get; }
        DeviceActivityCauses CAU { get; }
        string Description { get; }
        IOrganizerRows DB { get; }
        DateTime? StartDate { get; set; }
        bool IsMandatory { get; set; }
        bool IsTemporary { get; set; }
        IWorkOrder Parent { get; }
        IDeviceKeys DeviceKeys { get; }
        IDevice Device { get; }
        IDeviceValues ValuesForWriting { get; }
        IDeviceSequence CreateTemporarySequence();
        IDeviceSequence CreateSequenceIfNeeded(SequenceModelParam sequenceID);
        IDeviceSequence CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam sequenceID);
        void MakeCurrent(SequenceModelParam sequenceID);
        IDeviceSequence CurrentSequence { get; }
        IEnumerable<IDeviceSequence> Sequences { get; }
        void ClearSequence(SequenceModelParam sequenceID, bool clearValuesForWritingToo);
        void ReconciliateSequenceResult(SequenceModelParam sequenceID);
        IEnumerable<IDeviceOperation> LastPerformedOperations(SequenceModelParam sequenceID);
        void SaveWorkOrder();
        void SaveAll();
        bool Executed { get; }
        IDeviceAdapter Adapter { get; }
        void Attach(IDeviceAdapter adapter);
    }
}