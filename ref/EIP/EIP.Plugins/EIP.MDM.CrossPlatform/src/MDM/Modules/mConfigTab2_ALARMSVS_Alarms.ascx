<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_ALARMSVS_Alarms.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_ALARMSVS_Alarms" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<uc2:nameTask ID="NameTaskElaborateAlarmTriggers" runat="server"  TaskName="<%$Resources:ElaborateAlarmTriggers %>"></uc2:nameTask>
<uc2:baseTask ID="BaseALARMSElaborateAlarmTriggers" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskEventAlarmProcessing" runat="server"  TaskName="<%$Resources:DeviceEventAlarmsProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseALARMSEventAlarmProcessing" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskCommunicationAlarmProcessing" runat="server"  TaskName="<%$Resources:CommunicationAlarmsProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseALARMSCommunicationAlarmProcessing" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskReadingAlarmsProcessing" runat="server"  TaskName="<%$Resources:ReadingAlarmsProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseALARMSReadingAlarmsProcessing" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskLoadProfileAlarmsProcessing" runat="server"  TaskName="<%$Resources:LoadProfileAlarmsProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseALARMSLoadProfileAlarmsProcessing" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskDeviceDataAlarmsProcessing" runat="server"  TaskName="<%$Resources:DeviceDataAlarmsProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseALARMSDeviceDataAlarmsProcessing" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskAlarmHistoryCleanup" runat="server"  TaskName="<%$Resources:AlarmsCleanup%>"></uc2:nameTask>
<uc2:baseTask ID="BaseALARMSAlarmHistoryCleanup" runat="server">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("AlarmsHistoryCleanupDays") %></label>
                <asp:Label runat="server" ID="lblAlarmsHistoryCleanupDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtAlarmsHistoryCleanupDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorAlarmsHistoryCleanup" runat="server" ControlToValidate="txtAlarmsHistoryCleanupDays" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("ManuallySolvedCleanupDays") %></label>
                <asp:Label runat="server" ID="lblManuallySolvedCleanupDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtManuallySolvedCleanupDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorManuallySolvedCleanup" runat="server" ControlToValidate="txtManuallySolvedCleanupDays" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskAlarmNeverCommunicating" runat="server"  TaskName="<%$Resources:NeverCommunicating %>"></uc2:nameTask>
<uc2:baseTask ID="BaseALARMSAlarmNeverCommunicating" runat="server" ShowMaxIterations="false"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskAlarmCommunicationStability" runat="server"  TaskName="<%$Resources:CommunicationStability %>"></uc2:nameTask>
<uc2:baseTask ID="BaseALARMSAlarmCommunicationStability" runat="server" ShowMaxIterations="false"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskAlarmMissingCommunications" runat="server"  TaskName="<%$Resources:MissingCommunications %>"></uc2:nameTask>
<uc2:baseTask ID="BaseALARMSAlarmMissingCommunications" runat="server" ShowMaxIterations="false"></uc2:baseTask>
