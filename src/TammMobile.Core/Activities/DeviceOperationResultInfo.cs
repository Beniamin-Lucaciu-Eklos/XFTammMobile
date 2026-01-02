using DBEnum;

namespace TammMobile.Core.Activities
{
    public enum DeviceOperationResult
    {
        [DBValue("0")]
        Unsuccessful,
        [DBValue("1")]
        Successful,
        [DBValue("2")]
        Error,
        [DBValue("3")]
        NotPerformed,
        [DBValue("4")]
        Canceled,
        [DBValue("5")]
        Unapplicable,
    }

    public class DeviceOperationResultInfo
    {
        public string Title { get; set; }

        public string ActivityName { get; set; }

        public string Code { get; set; }

        public string Data { get; set; }

        public DeviceOperationResult OperationResult { get; set; }
    }
}
