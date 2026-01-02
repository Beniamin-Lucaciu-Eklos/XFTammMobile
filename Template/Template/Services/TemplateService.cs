using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions.Services;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public interface ITemplateService : ITrnService<ITemplateUnitOfWork>
    {
    }

    public abstract class TemplateService : TrnService<ITemplateUnitOfWork>, ITemplateService
    {
    }
}