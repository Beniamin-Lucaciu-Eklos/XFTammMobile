using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.CAL
{
    public static partial class CALDB
    {
        private static void SearchWorkingDayForOracle(string idn, DateTime searchingDay, ITrnQueryBuilder qb)
        {
            qb.Append(
                    @$"select DTG
                        from CAL
                        where IDN = @IDN and substr(DTG, 0, 6) = @MONTH and CAL.FTG = 'L'");

            qb.AddParam("IDN", idn);
            qb.AddParam("MONTH", searchingDay.Year.ToString() + searchingDay.Month.ToString().PadLeft(2, '0'));
        }
    }
}