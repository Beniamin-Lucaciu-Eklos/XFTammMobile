using System;
using System.Collections.Generic;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Core.Devices;
using TammMobile.Core.Comm;
using TammMobile.Core.Activities;

namespace TammMobile.Contracts.WorkOrder
{
    public interface IDeviceActivity
    {
        long Idt { get; }
        DeviceActivityCause CAU { get; }
        string Description { get; }
        DateTime? StartDate { get; set; }
        bool IsMandatory { get; set; }
        bool IsTemporary { get; set; }
        IDeviceKeys DeviceKeys { get; }
        ITMUnitOfWork UnitOfWork { get; }
        ITMDeviceData ValuesForWriting { get; }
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