using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public class UIModelParamInfo
    {
        public UIModelParamInfo(UIModelParam uiParam)
        {
            this.UIParam = uiParam;
            this.UIParamMode = ModelParamMode.ReadWrite;
        }

        public UIModelParamInfo(UIModelParam uiParam, ModelParamMode uiParamMode)
        {
            this.UIParam = uiParam;
            this.UIParamMode = uiParamMode;
        }

        public UIModelParam UIParam { get; private set; }
        public ModelParamMode UIParamMode { get; private set; }

        public bool SupportsMode(ModelParamMode uiParamMode)
        {
            switch (uiParamMode)
            {
                case ModelParamMode.ReadWrite:
                    return this.UIParamMode == ModelParamMode.ReadWrite;

                case ModelParamMode.Read:
                    return this.UIParamMode == ModelParamMode.Read || this.UIParamMode == ModelParamMode.ReadWrite;

                case ModelParamMode.Write:
                    return this.UIParamMode == ModelParamMode.Write || this.UIParamMode == ModelParamMode.ReadWrite;

                default:
                    throw new ArgumentException();
            }
        }
    }
}