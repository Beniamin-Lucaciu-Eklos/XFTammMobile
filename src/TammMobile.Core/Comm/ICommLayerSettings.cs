using System;

namespace TammMobile.Core.Comm
{
    public interface ICommLayerSettings
    {
        int Retries { get; set; }

        TimeSpan OpenTimeout { get; set; }
        TimeSpan ResponseTimeout { get; set; }
        TimeSpan CloseTimeout { get; set; }

        bool KeepConnectionOpened { get; set; }
    }
}
