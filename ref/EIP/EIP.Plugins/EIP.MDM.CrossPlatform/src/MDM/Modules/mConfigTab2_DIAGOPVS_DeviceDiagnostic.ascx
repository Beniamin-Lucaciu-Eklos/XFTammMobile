<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_DIAGOPVS_DeviceDiagnostic.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_DIAGOPVS_DeviceDiagnostic" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<uc2:nameTask ID="NameTaskEventImport" runat="server"  TaskName="<%$Resources:DeviceEventsImport %>"></uc2:nameTask>
<uc2:baseTask ID="BaseDIAGOPEDeviceEventImport" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskEventProcessing" runat="server"  TaskName="<%$Resources:DeviceEventsProcessing%>"></uc2:nameTask>
<uc2:baseTask ID="BaseDIAGOPEDeviceEventProcessing" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskDeviceEventsCleanup" runat="server"  TaskName="<%$Resources:DeviceEventsCleanup %>"></uc2:nameTask>
<uc2:baseTask ID="BaseDIAGOPEDeviceEventsCleanup" runat="server">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("DeviceEventsCleanupDaysThreshold") %></label>
                <asp:Label runat="server" ID="lblDeviceEventsCleanupDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtDeviceEventsCleanupDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorDeviceEventsCleanupDays" runat="server" ControlToValidate="txtDeviceEventsCleanupDays" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskRejectedEventsVerification" runat="server"  TaskName="<%$Resources:DeviceEventsRejectedVerification%>"></uc2:nameTask>
<uc2:baseTask ID="BaseDIAGOPEDeviceEventRejectVerification" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTask1" runat="server"  TaskName="<%$Resources:DeviceDataImportForProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseDIAGOPEDeviceDataImportForProcessing" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskDeviceDataSequentialProcessing" runat="server" TaskName="<%$Resources:DeviceDataSequentialProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseDIAGOPEDeviceDataSequentialProcessing" OnEnableStatusChange="ChangeDeviceDataSequentialProcessingStatus" runat="server"></uc2:baseTask>

<hr />
<div style="padding: 0px 0px 0px 24px">
    <uc2:nameTask ID="NameTaskDeviceDataImportForReporting" runat="server"  TaskName="<%$Resources:DeviceDataImportForReporting %>"></uc2:nameTask>
    <uc2:baseTask ID="BaseDIAGOPEDeviceDataImportForReporting" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialDeviceDataImportForReporting"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTaskDeviceDataPrepareExport" runat="server" TaskName="<%$Resources:DeviceDataPrepareExport %>"></uc2:nameTask>
    <uc2:baseTask ID="BaseDIAGOPEDeviceDataPrepareExport" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialDeviceDataPrepareExport"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTaskDeviceDataAlarms" runat="server"  TaskName="<%$Resources:DeviceDataAlarms %>"></uc2:nameTask>
    <uc2:baseTask ID="BaseDIAGOPEDeviceDataAlarms" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialDeviceDataAlarms"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>
</div>

<hr />
<uc2:nameTask ID="NameTaskDeviceDataProcessedCleanup" runat="server"  TaskName="<%$Resources:DeviceProcessedDataCleanup %>"></uc2:nameTask>
<uc2:baseTask ID="BaseDIAGOPEDeviceDataProcessedCleanup" runat="server">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("CleanupProcessedDeviceDataDays") %></label>
                <asp:Label runat="server" ID="lblDeviceDataProcessedCleanupDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtDeviceDataProcessedCleanupDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidator11" runat="server" ControlToValidate="txtDeviceDataProcessedCleanupDays" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("CleanupProcessedDeviceDataExportDays") %></label>
                <asp:Label runat="server" ID="lblDeviceDataProcessedCleanupExportDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtDeviceDataProcessedCleanupExportDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorCleanupExportDays" runat="server" ControlToValidate="txtDeviceDataProcessedCleanupExportDays" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTask2" runat="server" TaskName="<%$Resources:DeviceCommunicationImportForProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseDIAGOPEDeviceCommunicationImportForProcessing" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskDeviceCommunicationsSequentialProcessing" runat="server" TaskName="<%$Resources:DeviceCommunicationSequentialProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseDIAGOPEDeviceCommunicationSequentialProcessing" OnEnableStatusChange = "ChangeDeviceCommunicationsSequentialProcessingStatus" runat="server">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("ThresholdDailyStatistics") %></label>
                <asp:Label runat="server" ID="lblDailyDeviceCommunicationStatisticsThresholdSequential"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtDailyDeviceCommunicationStatisticsThresholdSequential" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorDeviceCommStatsSeq" runat="server" ControlToValidate="txtDailyDeviceCommunicationStatisticsThresholdSequential" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>

<hr />
<div style="padding: 0px 0px 0px 24px">
    <uc2:nameTask ID="NameTaskDeviceCommunicationsImportForReporting" runat="server" TaskName="<%$Resources:DeviceCommunicationsImportForReporting %>"></uc2:nameTask>
    <uc2:baseTask ID="BaseDIAGOPEDeviceCommunicationsImportForReporting" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialDeviceCommunicationsImportForReporting"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTaskDeviceCommunicationsAlarms" runat="server" TaskName="<%$Resources:DeviceCommunicationsAlarms %>"></uc2:nameTask>
    <uc2:baseTask ID="BaseDIAGOPEDeviceCommunicationsAlarms" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialDeviceCommunicationsAlarms"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTaskDailyDeviceCommunicationsStatistics" runat="server"  TaskName="<%$Resources:DailyDeviceCommunicationsStatistics %>"></uc2:nameTask>
    <uc2:baseTask ID="BaseDailyDeviceCommunicationsStatistics" runat="server">

        <Contents>
            <div class="row">
                <div class="col-sm-10 col-xs-12">
                    <label><%= GetLocalResourceObject("ThresholdDailyStatistics") %></label>
                    <asp:Label runat="server" ID="lblDailyDeviceCommunicationStatisticsThreshold"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12">
                    <cc1:EIPTextBox ID="txtDailyDeviceCommunicationStatisticsThreshold" runat="server" Width="100%" CssClass="form-control" />
                    <asp:RangeValidator EnableClientScript="true" ID="RangeValidator10" runat="server" ControlToValidate="txtDailyDeviceCommunicationStatisticsThreshold" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
                </div>
            </div>
        </Contents>
    </uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialDeviceCommunicationsStatistics"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>
</div>

<hr />
<uc2:nameTask ID="DeviceCommunicationsCleanupTask" runat="server"  TaskName="<%$Resources:DeviceCommunicationsCleanup %>"></uc2:nameTask>
<uc2:baseTask ID="BaseDIAGOPEDeviceCommunicationsCleanup" runat="server">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("CommunicationCleanupThresholdDays") %></label>
                <asp:Label runat="server" ID="lblCommunicationCleanupThresholdDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtCommunicationCleanupThresholdDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorCommCleanupThreshold" runat="server" ControlToValidate="txtCommunicationCleanupThresholdDays" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTask4" runat="server"  TaskName="<%$Resources:ElaborateTriggerDailyDeviceCommunication %>"></uc2:nameTask>
<uc2:baseTask ID="BaseDIAGOPEElaborateTriggerDailyDeviceCommunication" runat="server">
</uc2:baseTask>


<hr />
<uc2:nameTask ID="NameTask5" runat="server"  TaskName="<%$Resources:ExpectedDailyDeviceCommunications %>"></uc2:nameTask>
<uc2:baseTask ID="BaseExpectedDailyDeviceCommunications" runat="server">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("ExpectedDailyDeviceCommunicationsDayToGenerate") %></label>
                <asp:Label runat="server" ID="lblExpectedDailyDeviceCommunicationsDayToGenerate"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtExpectedDailyDeviceCommunicationsDayToGenerate" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="rangetxtExpectedDailyDeviceCommunicationsDayToGenerate" runat="server" ControlToValidate="txtExpectedDailyDeviceCommunicationsDayToGenerate" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>  


<hr />
<uc2:nameTask ID="NameTask6" runat="server"  TaskName="<%$Resources:PendingCommunicationTests %>"></uc2:nameTask>
<uc2:baseTask ID="BasePendingCommunicationTests" runat="server">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("PendingCommunicationTestsDaysThreshold") %></label>
                <asp:Label runat="server" ID="lblPendingCommunicationTestsDaysThreshold"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtPendingCommunicationTestsDaysThreshold" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="rangetxtPendingCommunicationTestsDaysThreshold" runat="server" ControlToValidate="txtPendingCommunicationTestsDaysThreshold" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>  

