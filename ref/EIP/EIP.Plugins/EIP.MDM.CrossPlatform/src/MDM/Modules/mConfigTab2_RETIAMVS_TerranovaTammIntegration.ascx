<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_RETIAMVS_TerranovaTammIntegration.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_RETIAMVS_TerranovaTammIntegration" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<uc2:nameTask ID="NameTaskSendingDeviceEvents" runat="server"  TaskName="<%$Resources:SendingDeviceEvents %>"></uc2:nameTask>
<uc2:baseTask ID="BaseSendingDeviceEvents" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskSendingReadings" runat="server" ShowMaxIterations="false" TaskName="<%$Resources:SendingReadings %>"></uc2:nameTask>
<uc2:baseTask ID="BaseSendingReadings" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskSendingHourlyLoadProfiles" runat="server" TaskName="<%$Resources:SendingHourlyLoadProfiles %>"></uc2:nameTask>
<uc2:baseTask ID="BaseSendingHourlyLoadProfiles" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskHistoricalSendingEventsCleanUp" runat="server" TaskName="<%$Resources:HistoricalSendingDeviceEventsCleanUp %>"></uc2:nameTask>
<uc2:baseTask ID="BaseHistoricalSendingEventsCleanUp" runat="server" ShowMaxIterations="false">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("HistoricalSendingDeviceEventsCleanUpDays") %></label>
                <asp:Label runat="server" ID="lblHistoricalSendingEventsCleanUpDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtHistoricalSendingEventsCleanUpDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorHistoricalSendingEventsCleanUp" runat="server" 
                    ControlToValidate="txtHistoricalSendingEventsCleanUpDays" MinimumValue="0" MaximumValue="365" Type="Integer" 
                    ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskHistoricalSendingReadingsCleanUp" runat="server" TaskName="<%$Resources:HistoricalSendingReadingsCleanUp %>"></uc2:nameTask>
<uc2:baseTask ID="BaseHistoricalSendingReadingsCleanUp" runat="server" ShowMaxIterations="false">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("HistoricalSendingReadingsCleanUpDays") %></label>
                <asp:Label runat="server" ID="lblHistoricalSendingReadingsCleanUpDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtHistoricalSendingReadingsCleanUpDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorHistoricalSendingReadingsCleanUp" runat="server" 
                    ControlToValidate="txtHistoricalSendingReadingsCleanUpDays" MinimumValue="0" MaximumValue="365" Type="Integer" 
                    ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskHistoricalSendingHourlyLoadProfilesCleanUp" runat="server" TaskName="<%$Resources:HistoricalSendingHourlyLoadProfilesCleanUp %>"></uc2:nameTask>
<uc2:baseTask ID="BaseHistoricalSendingHourlyLoadProfilesCleanUp" runat="server" ShowMaxIterations="false">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("HistoricalSendingHourlyLoadProfilesCleanUpDays") %></label>
                <asp:Label runat="server" ID="lblHistoricalSendingHourlyLoadProfilesCleanUpDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtHistoricalSendingHourlyLoadProfilesCleanUpDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorHistoricalSendingHourlyLoadProfilesCleanUp" runat="server" 
                    ControlToValidate="txtHistoricalSendingHourlyLoadProfilesCleanUpDays" MinimumValue="0" MaximumValue="365" Type="Integer" 
                    ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>
