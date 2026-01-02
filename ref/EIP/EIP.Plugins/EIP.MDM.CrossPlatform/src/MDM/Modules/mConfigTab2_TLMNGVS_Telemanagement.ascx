<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_TLMNGVS_Telemanagement.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_TLMNGVS_Telemanagement" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
   <div id="dvTLMNG" runat="server" visible="true">
    <div class="row">
        <div class="col-sm-10 col-xs-12">
            <label><%= GetLocalResourceObject("WorkOrdersValidateAndProcessIncomingRequests") %></label>
        </div>
    </div>
    <uc2:baseTask ID="BaseTLMNGWorkOrdersValidateAndProcessIncomingRequests" runat="server"></uc2:baseTask>

    <hr />
    <div class="row">
        <div class="col-sm-10 col-xs-12">
            <label><%= GetLocalResourceObject("WorkOrdersWorkFlowManager") %></label>
        </div>
    </div>
    <uc2:baseTask ID="BaseTLMNGWorkOrdersWorkFlowManager" runat="server"></uc2:baseTask>

    <hr />

    <div class="row">
        <div class="col-sm-10 col-xs-12">
            <label><%= GetLocalResourceObject("WorkOrdersProcessExpired") %></label>
        </div>
    </div>
    <uc2:baseTask ID="BaseTLMNGWorkOrdersProcessExpired" runat="server"></uc2:baseTask>

    <hr />

    <div class="row">
        <div class="col-sm-10 col-xs-12">
            <label><%= GetLocalResourceObject("WorkOrdersApplyMassiveWorkOrdersUpdateProcedures") %></label>
        </div>
    </div>
    <uc2:baseTask ID="BaseTLMNGWorkOrdersApplyMassiveWorkOrdersUpdateProcedures" runat="server"></uc2:baseTask>

    <hr />

    <div class="row">
        <div class="col-sm-10 col-xs-12">
            <label><%= GetLocalResourceObject("WorkOrdersImportCommandsRawData") %></label>
        </div>
    </div>
    <uc2:baseTask ID="BaseTLMNGWorkOrdersImportCommandsRawData" runat="server"></uc2:baseTask>

    <hr />

    <div class="row">
        <div class="col-sm-10 col-xs-12">
            <label><%= GetLocalResourceObject("CommandsProcessStandAloneCommands") %></label>
        </div>
    </div>
    <uc2:baseTask ID="BaseTLMNGCommandsProcessStandAloneCommands" runat="server"></uc2:baseTask>                

    <div class="row">
        <div class="col-sm-10 col-xs-12">
            <label><%= GetLocalResourceObject("ProcessAutomaticMassiveWorkOrders") %></label>
        </div>
    </div>
    <uc2:baseTask ID="BaseTLMNGProcessAutomaticMassiveWorkOrders" runat="server" ShowMaxIterations ="false"></uc2:baseTask>                


       
</div>