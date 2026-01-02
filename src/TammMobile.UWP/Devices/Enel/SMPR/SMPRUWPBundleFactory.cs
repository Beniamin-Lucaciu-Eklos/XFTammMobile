using System;
using TammMobile.UWP.Data;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.UWP.Devices.Enel.SMPR;

public class SMPRUWPBundleFactory : ITrnBundleFactory
{
    public string ReceiverKey => "UWPSMPRReceiver.IntentFilterAction";

    public Func<ITrnBundle> CreateBundle => () => new TrnUWPBundle();

    public Func<ITrnSerializableBundle> CreateSerializableBundle => () => new TrnUWPBundle();
}
