using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions.Services;

namespace TammMobile.Core.Services
{
    public interface ITMService : ITrnService<ITMUnitOfWork>
    {
    }

    public abstract class TMService : TrnService<ITMUnitOfWork>, ITMService
    {
    }
}