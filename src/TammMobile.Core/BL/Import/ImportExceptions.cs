using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace TammMobile.Core.BL.Import
{
    [Serializable]
    internal class ImportException : Exception
    {
        public string PathFileName { get; protected set; }

        public ImportException() : base() { }

        public ImportException(string message) : base(message) { }

        public ImportException(string message, Exception innerException) : base(message, innerException) { }

        public ImportException(string pathFileName, string message)
            : base(message)
        {
            this.PathFileName = pathFileName;
        }

        public ImportException(string pathFileName, string message, Exception innerException)
            : this(message, innerException)
        {
            this.PathFileName = pathFileName;
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected ImportException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            this.PathFileName = info.GetString("PathFileName");
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("PathFileName", PathFileName);
            base.GetObjectData(info, context);
        }
    }

    [Serializable]
    internal class ImportVersionException : ImportException
    {
        public ImportVersionException()
            : this(string.Format(CultureInfo.InvariantCulture, TammMobile.Resources.BL.Resources.MessageImportErrorInvalidVersionMask, string.Empty, string.Empty))
        {
        }

        public ImportVersionException(string message) : base(message) { }

        public ImportVersionException(string message, Exception innerException) : base(message, innerException) { }

        public ImportVersionException(string pathFileName, string version) : base(pathFileName, string.Format(CultureInfo.InvariantCulture, TammMobile.Resources.BL.Resources.MessageImportErrorInvalidVersionMask, version, pathFileName)) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected ImportVersionException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }

    [Serializable]
    internal class ImportContentException : ImportException
    {
        public ImportContentException() : base(string.Format(CultureInfo.InvariantCulture, TammMobile.Resources.BL.Resources.MessageImportInvalidContentMask, string.Empty)) { }

        public ImportContentException(string message) : base(message) { }

        public ImportContentException(Exception innerException) : base(string.Format(CultureInfo.InvariantCulture, TammMobile.Resources.BL.Resources.MessageImportInvalidContentMask, string.Empty), innerException) { }

        public ImportContentException(string pathFileName, Exception innerException) : base(pathFileName, BuildMessage(pathFileName, innerException), innerException) { }

        private static string BuildMessage(string pathFileName, Exception ex)
        {
            string message;

            if (ex is not null)
            {
                Exception exBase = ex.GetBaseException() ?? ex;
                message = exBase.Message;
            }
            else
            {
                message = string.Format(CultureInfo.InvariantCulture, TammMobile.Resources.BL.Resources.MessageImportInvalidContentMask, pathFileName);
            }

            return message;
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected ImportContentException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }
}
