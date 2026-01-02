using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.BL.Logic
{
    public abstract class BaseLogic
    {
        protected BaseLogic(ITrnContext context)
        {
            try
            {
                Context = context;
            }
            catch (Exception ex)
            {
                Context.Logger.WriteError(ex);
                throw;
            }
        }

        protected ITrnContext Context { get; private set; }
    }
}