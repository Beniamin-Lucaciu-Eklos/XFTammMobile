using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Activities
{
    public abstract class DeviceActivityBase : IDeviceActivity
    {
        public DeviceActivityBase(ITMStage parent, IDeviceValues valuesForWriting)
        {
            Parent = parent;
            ValuesForWriting = valuesForWriting;
        }

        public void Attach(IDeviceAdapter adapter)
        {
            Adapter = adapter;
        }

        public IDeviceAdapter Adapter { get; private set; }

        public bool IsMandatory { get; set; }

        public bool IsTemporary { get; set; }

        public abstract long Idt { get; protected set; }

        public abstract DeviceActivityCode Code { get; protected set; }

        public abstract string Description { get; }

        public abstract DateTime? StartDate { get; set; }

        public abstract IOrganizerRows DB { get; }

        public virtual ITMStage Parent { get; protected set; }

        public ITMDevice Device { get { return Parent.Device; } }

        public IDeviceValues ValuesForWriting { get; private set; }

        public IDeviceSecurityKeys Keys { get { return Parent.Device.Keys; } }

        public abstract IDeviceSequence CreateTemporarySequence();

        public abstract IDeviceSequence CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam sequenceID);

        public abstract IDeviceSequence CreateSequenceIfNeeded(SequenceModelParam sequenceID);

        public abstract void MakeCurrent(SequenceModelParam sequenceID);

        public abstract IDeviceSequence CurrentSequence { get; protected set; }

        public abstract IEnumerable<IDeviceSequence> Sequences { get; }

        public virtual void ClearSequence(SequenceModelParam sequenceID, bool clearValuesForWritingToo)
        {
            IDeviceSequence sequence = Sequences.FirstOrDefault(x => x.Id == sequenceID);
            if (sequence is not null)
                sequence.RemoveAll();

            if (clearValuesForWritingToo)
                ((ITrnClearService<IDeviceValues>)ValuesForWriting).Clear();
        }

        public abstract void ReconciliateSequenceResult(SequenceModelParam sequenceID);

        public abstract IEnumerable<IDeviceOperation> LastPerformedOperations(SequenceModelParam sequenceID);

        public abstract void SaveWorkOrder();

        public abstract void SaveAll();

        public abstract bool Executed { get; }

        public override string ToString()
        {
            return string.Format("Activity:{0}, IsMandatory:{1}, IsTemporary:{2}, CurrentSequence: {3}", Code, IsMandatory, IsTemporary, CurrentSequence);
        }
    }
}
