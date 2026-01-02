using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnDuplicateKeyException : TrnDataException
    {
        public TrnDuplicateKeyException()
            : this(null, null, TrnDataOperation.Undefined, null, null, null) { }

        public TrnDuplicateKeyException(string message)
            : this(message, null, TrnDataOperation.Undefined, null, null, null) { }

        public TrnDuplicateKeyException(string message, Exception innerException)
            : this(message, null, TrnDataOperation.Undefined, null, null, innerException) { }

        public TrnDuplicateKeyException(ITrnResourcesService resources, TrnDataOperation operation,
                                            string additionalInformations, string detailsMessage,
                                            Exception innerException)
            : this(null, resources, operation, additionalInformations, detailsMessage, innerException) { }

        public TrnDuplicateKeyException(string message, ITrnResourcesService resources, TrnDataOperation operation,
                                            string additionalInformations, string detailsMessage, Exception innerException)
            : base(message, resources, TrnErrorCode.DuplicateKey, additionalInformations, detailsMessage, innerException)
        {
            Operation = operation;
        }

        public static TrnDuplicateKeyException Create<T>(TrnDataOperation operation, ITrnResourcesService resources)
        {
            return Create(operation, default(T), resources);
        }

        public static TrnDuplicateKeyException Create<T>(TrnDataOperation operation, T entity, ITrnResourcesService resources)
        {
            string fullMessage = resources.CreateLogMessageBuilder().GetDataOperationErrorMessage(operation, entity);
            return new TrnDuplicateKeyException(fullMessage, null, operation, null, null, null);
        }

        private const string OperationKeyName = "DbOperation";
        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnDuplicateKeyException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            Operation = (TrnDataOperation)Enum.Parse(typeof(TrnDataOperation), info.GetString(OperationKeyName));
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue(OperationKeyName, Operation.ToString());
            base.GetObjectData(info, context);
        }

        public TrnDataOperation Operation { get; protected set; }
    }
}
