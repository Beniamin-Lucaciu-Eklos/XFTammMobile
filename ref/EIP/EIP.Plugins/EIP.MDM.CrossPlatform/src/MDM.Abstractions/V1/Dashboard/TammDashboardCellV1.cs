using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Dashboard
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
	public class TammDashboardCellV1
	{
		public string FormattedValue { get; set; }
		//public string ResourceKeyName { get; set; }
		//public string Description { get; set; }
		public object Value { get; set; }
		public TammCellType CellType { get; set; }
	}

}