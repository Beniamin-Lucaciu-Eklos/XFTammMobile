<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_MCDOPEVS_SupplyPointDataOperation.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_MCDOPEVS_SupplyPointDataOperation" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<uc2:nameTask ID="NameTask1" runat="server"  TaskName="<%$Resources:SendQuarterlyHourLoadProfiles %>"></uc2:nameTask>
<uc2:baseTask ID="BaseMCDOPESendQuarterlyHourLoadProfiles" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTask2" runat="server"  TaskName="<%$Resources:SendSupplyPointChange %>"></uc2:nameTask>
<uc2:baseTask ID="BaseMCDOPESendSupplyPointChange" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTask3" runat="server"  TaskName="<%$Resources:SendToValidationAndReconstructionModule %>"></uc2:nameTask>
<uc2:baseTask ID="BaseMCDOPESendReadings" runat="server"></uc2:baseTask>
