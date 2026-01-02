using System;
using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Web
{
    [Serializable]
    public class TrnHttpClientException : TrnException
    {
        /// <summary>
        /// TrnHttpClientException
        /// </summary>
        /// <param name="message">string message</param>
        public TrnHttpClientException(string message)
            : this(TrnErrorCode.CriticalClientError, message, null)
        {
        }

        /// <summary>
        /// TrnHttpClientException
        /// </summary>
        /// <param name="innerException">Exception innerException</param>
        public TrnHttpClientException(Exception innerException)
            : this(TrnErrorCode.CriticalClientError, null, innerException)
        {
        }

        /// <summary>
        /// TrnHttpClientException
        /// </summary>
        /// <param name="message">string message</param>
        /// <param name="innerException">Exception innerException</param>
        public TrnHttpClientException(string message, Exception innerException)
            : this(TrnErrorCode.CriticalClientError, message, innerException)
        {
        }

        /// <summary>
        /// TrnHttpClientException
        /// </summary>
        /// <param name="errorCode">string errorCode</param>
        /// <param name="message">string message</param>
        public TrnHttpClientException(string errorCode, string message)
            : this(errorCode, message, null)
        {
        }

        /// <summary>
        /// TrnHttpClientException
        /// </summary>
        /// <param name="errorCode">string errorCode</param>
        /// <param name="message">string message</param>
        /// <param name="innerException">Exception innerException</param>
        public TrnHttpClientException(string errorCode, string message, Exception innerException)
            : base(message, null, errorCode, null, null, innerException)
        {
        }

        /// <summary>
        /// TrnHttpClientException
        /// </summary>
        /// <param name="info">SerializationInfo info</param>
        /// <param name="context">StreamingContext context</param>
        public TrnHttpClientException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
