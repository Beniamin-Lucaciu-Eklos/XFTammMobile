//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

using System;
using System.Collections.Generic;
using System.Text;

namespace ICube.XmlPdu.Infra
{
#if(TRIAL)

    internal static class TrialWatch
    {
        const long TicksToMilliSeconds = 10000L; // a tick is expressed in 100-nanosocond units
        const long MaxTrialTickCount = 15 * 60 * 1000 * TicksToMilliSeconds; // 15 min 

        private static long initialTick_ = DateTime.Now.Ticks;

        internal static int MaxSequenceCount = 10;

        internal static void CheckTimeover()
        {
            bool _timeOver = ((DateTime.Now.Ticks - initialTick_) > MaxTrialTickCount);
            if (_timeOver)
                throw (new XmlPduException("XmlPdu - TRIAL version timeout"));

        }

    }

#endif
}
