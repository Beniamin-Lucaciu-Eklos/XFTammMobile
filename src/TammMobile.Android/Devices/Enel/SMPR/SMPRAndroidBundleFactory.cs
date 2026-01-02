using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Droid.Devices.Enel.SMPR
{
    public class SMPRAndroidBundleFactory : ITrnBundleFactory
    {
        public string ReceiverKey => SMPRReceiverService.IntentFilterAction;

        public Func<ITrnBundle> CreateBundle => () => new TrnAndroidBundle();

        public Func<ITrnSerializableBundle> CreateSerializableBundle => () => new TrnAndroidBundleJavaDictionary();
    }
}