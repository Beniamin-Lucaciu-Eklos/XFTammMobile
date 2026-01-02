<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_COREVS_TriggerManagement.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_COREVS_TriggerManagement" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<uc2:nameTask ID="NameTRGMGTUnmarkForCleanup" runat="server"  TaskName="<%$Resources:UnmarkForCleanup %>"></uc2:nameTask>
<uc2:baseTask ID="BaseTRGMGTUnmarkForCleanup" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskReloadPluginConfiguration" runat="server"  TaskName="<%$Resources:ReloadPluginConfiguration %>"></uc2:nameTask>
<uc2:baseTask ID="BaseReloadPluginConfiguration" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskProcessBufferedCommunicationsTrace" runat="server" TaskName="<%$Resources:ProcessBufferedCommunicationsTrace %>"></uc2:nameTask>
<uc2:baseTask ID="BaseProcessBufferedCommunicationsTrace" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskCommunicationsTraceLoggedCleanUp" runat="server" TaskName="<%$Resources:CommunicationsTraceLoggedCleanUp %>"></uc2:nameTask>
<uc2:baseTask ID="BaseCommunicationsTraceLoggedCleanUp" runat="server">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("CommunicationsTraceLoggedCleanUpDays") %></label>
                <asp:Label runat="server" ID="lblTraceLoggedHistoryCleanupDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtTraceLoggedHistoryCleanupDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorTraceLoggedHistoryCleanup" runat="server" 
                    ControlToValidate="txtTraceLoggedHistoryCleanupDays" MinimumValue="0" MaximumValue="365" Type="Integer" 
                    ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskSendMetaMetrics" runat="server" TaskName="<%$Resources:SendMetaMetrics %>"></uc2:nameTask>
<uc2:baseTask ID="BaseSendMetaMetrics" runat="server" ShowMaxIterations="false"></uc2:baseTask>
