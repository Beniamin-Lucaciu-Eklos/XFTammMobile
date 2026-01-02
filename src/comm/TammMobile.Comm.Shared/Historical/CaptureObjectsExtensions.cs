using System.Collections.Generic;
using System.Linq;

namespace TammMobile.Comm.Shared.Historical;

public static class CaptureObjectsExtensions
{
    public static List<T> ApplyDescendingOrderByTimestamp<T>(this List<T> items)
    where T : CaptureObject
    {
        var orderedItems = items.OrderByDescending(x => x.LocalDateTime).ToList();
        return orderedItems;
    }
}
