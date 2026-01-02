using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Readings.Events
{
    public class PM1LogbookCaptureObjectsForUniTSSamgas169WithAccessParameterAttribute : DLMSAttribute<List<DLMSPM1LogbookCaptureObjects>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_LOGBOOK_DOWNLOAD_RECORDS_SAMGAS_WITH_ACCESS_PARAMETER };

        public PM1LogbookCaptureObjectsForUniTSSamgas169WithAccessParameterAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 6, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            Value = new List<DLMSPM1LogbookCaptureObjects>();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1LogbookCaptureObjectsForUniTSSamgas169WithAccessParameterAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value.Clear();
            DLMSPM1LogbookCaptureObjects capture = new DLMSPM1LogbookCaptureObjects((object[])value);
            Value.Add(capture);
        }

        public override void SetValue(List<DLMSPM1LogbookCaptureObjects> value, TammDeviceValueException valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            //DLMS.AttributeAndSelector attributeAndSelector = (DLMS.AttributeAndSelector)this.TSMAttribute;

            /*
            const byte selector = 1; //TMBL [CR_EMANUELE] sostituire con const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;
            attributeAndSelector.Selector = selector;


            Tsm.Dlms.Type.DlmsData parameter = DLMS.TypedValue.CreateStruct(
                                            DLMS.TypedValue.CreateSimple((UInt32)1),
                                            DLMS.TypedValue.CreateSimple((UInt32)1),
                                            DLMS.TypedValue.CreateSimple((UInt16)1),
                                            DLMS.TypedValue.CreateSimple((UInt16)1));

            attributeAndSelector.Parameter = parameter;*/

            const byte selector = 1; //TMBL [CR_EMANUELE] sostituire con const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;
            //attributeAndSelector.Selector = selector;

            /*
            Tsm.Dlms.Type.DlmsData eventCounterDef = DLMS.TypedValue.CreateStruct(
                                                            new Tsm.Dlms.Type.DlmsUnsigned(1),
                                                            new Tsm.Dlms.Type.DlmsOctetString(new byte[] { (byte)0, (byte)0, (byte)96, (byte)15, (byte)3, (byte)255 }),
                                                            new Tsm.Dlms.Type.DlmsInteger((sbyte)2),
                                                            new Tsm.Dlms.Type.DlmsUnsigned(0));
                                                            
             Tsm.Dlms.Type.DlmsData parameter = DLMS.TypedValue.CreateStruct(
                                                unixTimeDef,
                                                new Tsm.Dlms.Type.DlmsUnsigned(0),
                                                new Tsm.Dlms.Type.DlmsUnsigned(ushort.MaxValue),
                                                new Tsm.Dlms.Type.DlmsArray());
             
             
             */

            Tsm.Dlms.Type.DlmsData unixTimeDef = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                            new Tsm.Dlms.Type.DlmsUnsigned(1),
                                            new Tsm.Dlms.Type.DlmsOctetString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)1, (byte)0, (byte)255 }),
                                            new Tsm.Dlms.Type.DlmsInteger((sbyte)2),
                                            new Tsm.Dlms.Type.DlmsUnsigned(0) });

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                           unixTimeDef,
                                           new Tsm.Dlms.Type.DlmsDoubleLongUnsigned((uint)0),
                                           new Tsm.Dlms.Type.DlmsDoubleLongUnsigned((uint)DateTime.Now.ToUnixSeconds()),
                                           new Tsm.Dlms.Type.DlmsArray() });


            TSMSelector = new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
        }


        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            //EX999            return value is not null ? string.Format(ClientResources.GetResourceString("PM1LogbookResultMask"), DLMSSystemTitle.ToLDN(value.PeerMacAddress), value.ReceivedRSSI.PowerdBm, value.PhyTransmittingERPower.PowerdBm) : string.Empty;
            return null;
        }

        public override List<DLMSPM1LogbookCaptureObjects> Value { get; protected set; }
    }
}