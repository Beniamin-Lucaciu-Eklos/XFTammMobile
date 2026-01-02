using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Core.Comm;

namespace TammMobile.Comm.Enel.SMPR;

public interface ISMPRLauncherServiceFactory
{
    ISMPRLauncherService Create();
}