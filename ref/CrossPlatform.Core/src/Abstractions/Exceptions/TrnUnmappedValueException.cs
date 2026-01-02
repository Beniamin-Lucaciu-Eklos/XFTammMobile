using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnUnmappedValueException<TFrom, TTo> : TrnException
        where TFrom : Enum
        where TTo : Enum
    {
        public TrnUnmappedValueException()
            : this(default, (ITrnResourcesService)null)
        {
        }

        public TrnUnmappedValueException(TFrom fromValue, ITrnResourcesService resources)
            : base(null, resources, TrnErrorCode.UnmappedValue,
                    resources?.CreateLogMessageBuilder()
                                ?.FormatUnmappedValueMessage(fromValue.ToString(), typeof(TFrom).FullName, typeof(TTo).FullName, CultureInfo.CurrentCulture),
                    null, null)
        {
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnUnmappedValueException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
