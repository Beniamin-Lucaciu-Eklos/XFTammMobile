using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.WorkForceActivities
{
    public interface IWorkForceActivityNoteInfo : ITrnAcquireService<IWorkForceActivityNoteInfo>, ITrnCloneService<IWorkForceActivityNoteInfo>
    {
        string NotesForOperator { get; }

        string OperatorNotes { get; }

        string ExternalId { get; }

        bool SaveRequested { get; set; }
    }

    public class WorkForceActivityNoteInfo : IWorkForceActivityNoteInfo
    {
        public virtual IWorkForceActivityNoteInfo Acquire(IWorkForceActivityNoteInfo other)
        {
            if (other is not null && other != this)
            {
                NotesForOperator = other.NotesForOperator;
                OperatorNotes = other.OperatorNotes;
                ExternalId = other.ExternalId;
                SaveRequested = other.SaveRequested;
            }

            return this;
        }

        public IWorkForceActivityNoteInfo Clone()
        {
            return new WorkForceActivityNoteInfo().Acquire(this);
        }

        public string NotesForOperator { get; set; }

        public string OperatorNotes { get; set; }

        public string ExternalId { get; set; }

        public bool SaveRequested { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(NotesForOperator)
                .Add(OperatorNotes)
                .Add(ExternalId)
                .Add(nameof(SaveRequested), SaveRequested);
        }
    }
}
