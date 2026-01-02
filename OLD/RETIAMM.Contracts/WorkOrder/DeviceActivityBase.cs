using TammMobile.Contracts.Devices;
using TammMobile.Contracts.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.WorkOrder
{
    public abstract class DeviceActivityBase : IDeviceActivity
    {
        public DeviceActivityBase(IWorkOrder parent, IDeviceValues valuesForWriting)
        {
            this.Parent = parent;
            this.ValuesForWriting = valuesForWriting;
        }

        public void Attach(IDeviceAdapter adapter)
        {
            this.Adapter = adapter;
        }

        public IDeviceAdapter Adapter { get; private set; }

        public bool IsMandatory { get; set; }

        public bool IsTemporary { get; set; }

        public abstract long Idt { get; protected set; }

        public abstract DeviceActivityCauses CAU { get; protected set; }

        public abstract string Description { get; }

        public abstract DateTime? StartDate { get; set; }

        public abstract IOrganizerRows DB { get; }

        public virtual IWorkOrder Parent { get; protected set; }

        IWorkOrder IDeviceActivity.Parent { get { return this.Parent; } }

        public IDevice Device { get { return this.Parent.Device; } }

        IDevice IDeviceActivity.Device { get { return this.Device; } }

        public IDeviceValues ValuesForWriting { get; private set; }

        public IDeviceKeys DeviceKeys { get { return this.Parent.Device.Keys; } }

        public abstract IDeviceSequence CreateTemporarySequence();

        public abstract IDeviceSequence CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam sequenceID);

        public abstract IDeviceSequence CreateSequenceIfNeeded(SequenceModelParam sequenceID);

        public abstract void MakeCurrent(SequenceModelParam sequenceID);

        public abstract IDeviceSequence CurrentSequence { get; protected set; }

        public abstract IEnumerable<IDeviceSequence> Sequences { get; }

        public virtual void ClearSequence(SequenceModelParam sequenceID, bool clearValuesForWritingToo)
        {
            IDeviceSequence sequence = Sequences.FirstOrDefault(x => x.ID == sequenceID);
            if (sequence != null)
                sequence.RemoveAll();

            if (clearValuesForWritingToo)
                ValuesForWriting.Clear();
        }

        public abstract void ReconciliateSequenceResult(SequenceModelParam sequenceID);

        public abstract IEnumerable<IDeviceOperation> LastPerformedOperations(SequenceModelParam sequenceID);

        public abstract void SaveWorkOrder();

        public abstract void SaveAll();

        public abstract bool Executed { get; }

        public override string ToString()
        {
            return string.Format("CAU:{0}, IsMandatory:{1}, IsTemporary:{2}, CurrentSequence: {3}", CAU, IsMandatory, IsTemporary, CurrentSequence);
        }
    }
}