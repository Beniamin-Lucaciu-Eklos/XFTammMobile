using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnLogicalOperation : IDisposable
    {
        object Id { get; }

        string ActivityId { get; }
    }

    [ExcludeFromCodeCoverage]
    public class TrnLogicalOperation : ITrnLogicalOperation
    {
        public TrnLogicalOperation(object id, string activityId)
        {
            Id = id;
            ActivityId = activityId;
        }

        public string ActivityId { get; private set; }

        public object Id { get; private set; }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                ActivityId = null;
                Id = null;
            }
        }
    }
}