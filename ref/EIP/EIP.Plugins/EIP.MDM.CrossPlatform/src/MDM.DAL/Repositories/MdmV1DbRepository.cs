using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories
{
    public abstract class MdmV1DbRepository<TUnitOfWork> : MdmV1Repository<TUnitOfWork>
        where TUnitOfWork : class, IMdmUnitOfWork
    {
        private Lazy<MdmDbUserCapabilities> _userCapabilities;

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _userCapabilities = new Lazy<MdmDbUserCapabilities>(() => new MdmDbUserCapabilities(UnitOfWork.Context));
        }

        protected MdmDbUserCapabilities UserCapabilities => _userCapabilities.Value;

        private const int MaxUnmarkItems = 1000;

        protected int UnmarkItems(IEnumerable<string> markers, Func<List<string>, ITrnUnitOfWork, int> unmarkFunction)
        {
            int unmarkedItems = 0;
            if (!markers.IsNullOrEmpty() && unmarkFunction != null)
            {
                var markerGroups = markers.Partition(MaxUnmarkItems);
                foreach (var markerGroup in markerGroups)
                {
                    unmarkedItems += unmarkFunction.Invoke(markerGroup.ToList(), UnitOfWork);
                }
            }

            return unmarkedItems;
        }

        protected int UnmarkNumericItems(IEnumerable<long> markers, Func<List<long>, ITrnUnitOfWork, int> unmarkFunction)
        {
            int unmarkedItems = 0;
            if (!markers.IsNullOrEmpty() && unmarkFunction != null)
            {
                var markerGroups = markers.Partition(MaxUnmarkItems);
                foreach (var markerGroup in markerGroups)
                {
                    unmarkedItems += unmarkFunction.Invoke(markerGroup.ToList(), UnitOfWork);
                }
            }

            return unmarkedItems;
        }
    }
}
