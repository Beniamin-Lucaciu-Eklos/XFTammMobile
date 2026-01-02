using System;
using TammMobile.Core.Devices;
using TammMobile.Core.IO;

namespace TammMobile.Core.App;

public interface ITMWdbManager
{
    void SetDevice(Func<ITMDevice> deviceFactory, ITMFileStorageOptionsService fileStorageOptions);

    void ResetDevice();

    byte IncrementAndSaveCounter();
}