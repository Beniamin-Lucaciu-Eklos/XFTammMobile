using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public class TemplateResourceManager : TrnResourceManager
    {
        private static readonly Lazy<TemplateResourceManager> _instance = new Lazy<TemplateResourceManager>(() => new TemplateResourceManager());

        private TemplateResourceManager() : base(() => new TrnLogMessageBuilder())
        {
            AddResourceSet("ClientResources", Terranova.CrossPlatform.Mobile.Template.Resx.AppResources.ResourceManager);
        }

        public static TemplateResourceManager Instance => _instance.Value;

        
    }
}
