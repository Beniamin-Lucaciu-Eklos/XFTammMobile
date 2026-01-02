using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Activities
{
    public class DeviceActivity : DeviceActivityBase
    {
        private OrganizerRows _activityDB;
        private Dictionary<SequenceModelParam, IDeviceSequence> _sequences;
        private Dictionary<SequenceModelParam, List<DeviceOperation>> _lastPerformedOperations;

        public DeviceActivity(ITMStage parent, OrganizerRows activityDB, ITrnLogger logger)
            : base(parent, new DeviceValues(nameof(DeviceActivity), parent.Device.Model, logger))
        {
            _activityDB = activityDB;
            _sequences = new Dictionary<SequenceModelParam, IDeviceSequence>();
            _lastPerformedOperations = new Dictionary<SequenceModelParam, List<DeviceOperation>>();
        }

        public override long Idt
        {
            get { return DB.IDT; }
            protected set { DB.IDT = value; }
        }

        public override DeviceActivityCode Code
        {
            get { return DB.Code; }
            protected set { DB.Code = value; }
        }

        public override string Description { get { return DB.ActivityCodeDescription; } }

        public override DateTime? StartDate
        {
            get { return DB.SDATE; }
            set { DB.SDATE = value; }
        }

        public override IOrganizerRows DB
        {
            get { return _activityDB; }
        }

        private List<DeviceOperation> EnsureLastPerformedOperations(SequenceModelParam sequenceID)
        {
            if (!_lastPerformedOperations.ContainsKey(sequenceID))
                _lastPerformedOperations.Add(sequenceID, new List<DeviceOperation>());
            return _lastPerformedOperations[sequenceID];
        }

        public override IEnumerable<IDeviceOperation> LastPerformedOperations(SequenceModelParam sequenceID)
        {
            return EnsureLastPerformedOperations(sequenceID);
        }

        public override bool Executed { get { return DB.EDATE is not null; } }

        public override void SaveWorkOrder()
        {
            //DB.IDN = Parent.Organizer.IDN;
            //DB.KID = Parent.Organizer.IDT;
            //OrganizerRowsDB.Save(_activityDB);
        }

        public override IDeviceSequence CreateTemporarySequence()
        {
            return new DeviceSequence(this, SequenceModelParam.SEQUENCE_DEFAULT);
        }

        public override IDeviceSequence CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam sequenceID)
        {
            IDeviceSequence sequence = CreateSequenceIfNeeded(sequenceID);
            MakeCurrent(sequenceID);
            return sequence;
        }

        public override IDeviceSequence CreateSequenceIfNeeded(SequenceModelParam sequenceID)
        {
            if (!_sequences.ContainsKey(sequenceID))
                _sequences.Add(sequenceID, new DeviceSequence(this, sequenceID));
            return _sequences[sequenceID];
        }

        public override void MakeCurrent(SequenceModelParam sequenceID)
        {
            CurrentSequence = _sequences[sequenceID];
        }

        public override IDeviceSequence CurrentSequence { get; protected set; }

        public override IEnumerable<IDeviceSequence> Sequences { get { return _sequences.Values; } }

        private void SaveSequences()
        {
            //foreach (var sequence in Sequences)
            //{
            //    foreach (DeviceOperation ope in sequence)
            //    {
            //        ope.AttachParent(sequence);
            //        DeviceOperationDB.Insert(ope);
            //    }
            //}
        }

        public override void ReconciliateSequenceResult(SequenceModelParam sequenceID)
        {
            //List<BLDeviceOperation> lastPerformedOperations = EnsureLastPerformedOperations(sequenceID);
            //lastPerformedOperations.Clear();

            //IDeviceSequence performedSequence = _sequences[sequenceID];

            //foreach (BLDeviceOperation ope in performedSequence)
            //{
            //    ope.AttachParent(performedSequence);
            //    lastPerformedOperations.Add(ope);
            //}

            //DB.EDATE = DateTime.Now;

            //bool allSequencesSucceeded = true;

            //foreach (var sequence in _sequences.Values)
            //{
            //    if (!sequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
            //    {
            //        allSequencesSucceeded = false;
            //        break;
            //    }
            //}

            //DB.EsitoID = allSequencesSucceeded ? ActivityOutcome.Positive : ActivityOutcome.Negative;
        }

        public override void SaveAll()
        {
            SaveWorkOrder();
            SaveSequences();
        }
    }
}
