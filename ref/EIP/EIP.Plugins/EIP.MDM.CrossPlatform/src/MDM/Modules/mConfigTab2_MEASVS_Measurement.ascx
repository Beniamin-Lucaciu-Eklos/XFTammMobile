<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_MEASVS_Measurement.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_MEASVS_Measurement" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<%--Measurements--%>

<uc2:nameTask ID="NameTask3" runat="server"  TaskName="<%$Resources:ReadingsImport %>"></uc2:nameTask>
<uc2:baseTask ID="BaseMEASReadingsImport" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTask6" runat="server"  TaskName="<%$Resources:ReadingSequentialProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseReadingSequentialProcessing" OnEnableStatusChange="ChangeReadingSequentialProcessingStatus" runat="server"></uc2:baseTask>

<hr />
<div style="padding: 0px 0px 0px 24px">
    <uc2:nameTask ID="NameTask1" runat="server"  TaskName="<%$Resources:PerformPrevalidationReadingElaborated %>"></uc2:nameTask>
    <uc2:baseTask ID="BasePerformPrevalidationReadingElaborated" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialPrevalidationReading"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTask7" runat="server"  TaskName="<%$Resources:PerformImportReadingElaborated %>"></uc2:nameTask>
    <uc2:baseTask ID="BasePerformImportReadingElaborated" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialImportReading"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTask8" runat="server"  TaskName="<%$Resources:PerformExportReadingElaborated %>"></uc2:nameTask>
    <uc2:baseTask ID="BasePerformExportReadingElaborated" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialExportReading"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTask9" runat="server"  TaskName="<%$Resources:PerformFinalizeReadingProcessedItems %>"></uc2:nameTask>
    <uc2:baseTask ID="BasePerformFinalizeProcessedItems" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialFinalizeProcessedReading"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTask10" runat="server"  TaskName="<%$Resources:PerformDeleteReadingProcessedItems %>"></uc2:nameTask>
    <uc2:baseTask ID="BasePerformDeleteProcessedItems" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialDeleteProcessedReading"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>
</div>

<hr />
<uc2:nameTask ID="NameTaskPerfomCleanupReadingHistoryItems" runat="server"  TaskName="<%$Resources:PerfomCleanupReadingHistoryItems %>"></uc2:nameTask>
<uc2:baseTask ID="BasePerfomCleanupReadingHistoryItems" runat="server">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("PerfomCleanupReadingHistoryItemsDays") %></label>
                <asp:Label runat="server" ID="lblCleanupReadingHistoryDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtCleanupReadingHistoryDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorCleanupReadingHistoryDays" runat="server" ControlToValidate="txtCleanupReadingHistoryDays" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTask2" runat="server"  TaskName="<%$Resources:InsertIntoQuarterHourLoadProfilesProcessingTable%>"></uc2:nameTask>
<uc2:baseTask ID="BaseInsertIntoQuarterHourLoadProfilesProcessingTable" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTask14" runat="server"  TaskName="<%$Resources:LoadProfileSequentialProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseLoadProfileSequentialProcessing" OnEnableStatusChange="ChangeLoadProfileSequentialProcessingStatus" runat="server"></uc2:baseTask>

<hr />
<div style="padding: 0px 0px 0px 24px">
    <uc2:nameTask ID="NameTask11" runat="server"  TaskName="<%$Resources:QuarterHourLoadProfilesPrevalidation %>"></uc2:nameTask>
    <uc2:baseTask ID="BaseQuarterHourLoadProfilesPrevalidation" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialLoadProfilePrevalidation"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTask12" runat="server"  TaskName="<%$Resources:ImportQuarterHourLoadProfileElaborated %>"></uc2:nameTask>
    <uc2:baseTask ID="BaseImportQuarterHourLoadProfileElaborated" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialLoadProfileImport"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTask13" runat="server"  TaskName="<%$Resources:ExportQuarterHourLoadProfileElaborated %>"></uc2:nameTask>
    <uc2:baseTask ID="BaseExportQuarterHourLoadProfileElaborated" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialLoadProfileExport"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTask16" runat="server"  TaskName="<%$Resources:FinalizeQuarterHourLoadProfileProcessedItems %>"></uc2:nameTask>
    <uc2:baseTask ID="BaseFinalizeQuarterHourLoadProfileProcessedItems" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialLoadProfileFinalize"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>

    <hr />
    <uc2:nameTask ID="NameTask4" runat="server"  TaskName="<%$Resources:DeleteQuarterHourLoadProfileProcessedItems %>"></uc2:nameTask>
    <uc2:baseTask ID="BaseDeleteQuarterHourLoadProfileProcessedItems" runat="server"></uc2:baseTask>
    <asp:Label runat="server" ID="IncludedSequentialLoadProfileDelete"><%= GetLocalResourceObject("IncludedInSequentialProcessing") %></asp:Label>
</div>

<hr />
<uc2:nameTask ID="NameTaskCleanupQuarterHourLoadProfileHistory" runat="server"  TaskName="<%$Resources:CleanupQuarterHourLoadProfileHistory %>"></uc2:nameTask>
<uc2:baseTask ID="BaseCleanupQuarterHourLoadProfileHistory" runat="server">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("CleanupQuarterHourLoadProfileHistoryDays") %></label>
                <asp:Label runat="server" ID="lblCleanupQuarterHourLoadProfileHistoryDays"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtCleanupQuarterHourLoadProfileHistoryDays" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorCleanupQuarterHourLoadProfileHistoryDays" runat="server" ControlToValidate="txtCleanupQuarterHourLoadProfileHistoryDays" MinimumValue="0" MaximumValue="365" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTask5" runat="server"  TaskName="<%$Resources:CommonFields %>"></uc2:nameTask>
<div style="padding-left: 20px;">
    <div class="row">
        <div class="col-sm-10 col-xs-12">
            <label><%= GetLocalResourceObject("QuarterHourLoadProfilesCutOff") %></label>
            <asp:Label runat="server" ID="lblQuarterHourLoadProfilesCutOffDefault"></asp:Label>
        </div>
        <div class="col-sm-10 col-xs-12">
            <cc1:EIPTextBox ID="txtQuarterHourLoadProfilesCutOff" runat="server" Width="100%" CssClass="form-control" />
            <asp:RangeValidator EnableClientScript="true" ID="RangeQuarterHourLoadProfilesCutOff" runat="server"
                ControlToValidate="txtQuarterHourLoadProfilesCutOff" MinimumValue="1" MaximumValue="100000" Type="Integer" ForeColor="red"
                Text='<%$Resources:OutOfRange%>' />
        </div>
    </div>

    <div class="row">
        <div class="col-sm-10 col-xs-12">
            <label><%= GetLocalResourceObject("DataExportMonthsBackward") %></label>
            <asp:Label runat="server" ID="lblDataExportSendQuarterHourLoadProfileToErpMonthsBackward"></asp:Label>
        </div>
        <div class="col-sm-10 col-xs-12">
            <cc1:EIPTextBox ID="txtDataExportSendQuarterHourLoadProfileToErpMonthsBackward" runat="server" Width="100%" CssClass="form-control" />
            <asp:RangeValidator EnableClientScript="true" ID="RangeValidator1" runat="server"
                ControlToValidate="txtDataExportSendQuarterHourLoadProfileToErpMonthsBackward" MinimumValue="1" MaximumValue="100000" Type="Integer" ForeColor="red"
                Text='<%$Resources:OutOfRange%>' />
        </div>
    </div>
</div>

<hr />
<uc2:nameTask ID="NameTaskRejectedDataVerification" runat="server"  TaskName="<%$Resources:RejectedDataVerification %>"></uc2:nameTask>
<uc2:baseTask ID="BaseTaskRejectedDataVerification" runat="server"></uc2:baseTask>
