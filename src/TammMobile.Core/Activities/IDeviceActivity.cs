using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;

namespace TammMobile.Core.Activities
{
    public interface IDeviceActivity
    {
        long Idt { get; }

        DeviceActivityCode Code { get; }

        string Description { get; }

        IOrganizerRows DB { get; }

        DateTime? StartDate { get; set; }

        bool IsMandatory { get; set; }

        bool IsTemporary { get; set; }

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

        ITMDevice Device { get; }

        IDeviceValues ValuesForWriting { get; }
    }
}