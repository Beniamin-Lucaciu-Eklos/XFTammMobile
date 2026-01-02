<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_MASOPEVS_MassiveOperation.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_MASOPEVS_MassiveOperation" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
       
<uc2:nameTask ID="NameTask5" runat="server"  TaskName="<%$Resources:ManagePendingRequests %>"></uc2:nameTask>
<uc2:baseTask ID="BaseMASOPEManagePendingRequests" runat="server" ShowMaxIterations="false"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTask1" runat="server"  TaskName="<%$Resources:ProcessDataRequests %>"></uc2:nameTask>
<uc2:baseTask ID="BaseMASOPEProcessDataRequests" runat="server"></uc2:baseTask>
