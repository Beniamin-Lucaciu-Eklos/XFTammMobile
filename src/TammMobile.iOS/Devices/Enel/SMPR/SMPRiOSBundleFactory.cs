using System;
using TammMobile.iOS.Data;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.iOS.Devices.Enel.SMPR;

	public class SMPRiOSBundleFactory : ITrnBundleFactory
{
    public string ReceiverKey => string.Empty;

    public Func<ITrnBundle> CreateBundle => () => new TrniOSBundle();

    public Func<ITrnSerializableBundle> CreateSerializableBundle => () => new TrniOSBundleDictionary();
}

