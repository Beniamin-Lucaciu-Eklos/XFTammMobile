<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_RETIEVS_RetiEnergia.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_RETIEVS_RetiEnergia" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
  <div id="dvRETIE" runat="server" visible="true">
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("NotifyStandAloneCommandsOutcomeToErp") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseRETIENotifyStandAloneCommandsOutcomeToErp" runat="server"></uc2:baseTask>

        <hr />

        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("WorkOrdersNotifyOutcomeToErp") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseRETIEWorkOrdersNotifyOutcomeToErp" runat="server"></uc2:baseTask>

        <hr />

        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("SupplyPointMetersCommissioningAndNotifyToErp") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseRETIESupplyPointMetersApplyCommissioningAlghorithmAndNotifyToErp" runat="server"></uc2:baseTask>

        <hr />

        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("SupplyPointMeters2GEnablingAndNotifyToErp") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseRETIESupplyPointMetersApply2GEnablingAlghorithmAndNotifyToErp" runat="server"></uc2:baseTask>

        <hr />

        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("DataExportSendQuarterHourLoadProfileToErp") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseRETIEDataExportSendQuarterHourLoadProfileToErp" runat="server">
            
        </uc2:baseTask>

        <hr />

        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("WorkOrdersComputePerformanceAndNotifyForRetiEnergia") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseRETIEWorkOrdersComputePerformanceAndNotifyForRetiEnergia" runat="server"></uc2:baseTask>

        <hr />

        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("SendDeviceDataToRetiEnergia") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseRETIESendDeviceDataToRetiEnergia" runat="server"></uc2:baseTask>
    </div>