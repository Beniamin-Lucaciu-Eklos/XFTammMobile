<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_TMOBVS_TAMMMobile.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_TMOBVS_TAMMMobile" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<div id="dvTMOB" runat="server" visible="true">
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("LicenseManagement") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseTMOBLicenseManagement" runat="server"></uc2:baseTask>

        <hr />

        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("WorkForceOrderWorkflowManagement") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseTMOBWorkForceOrderWorkflowManagement" runat="server" ShowMaxIterations="false"></uc2:baseTask>

    <hr />

        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("WorkForceDataReadingOrderWorkflowManagement") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseWorkForceDataReadingOrderWorkflowManagement" runat="server" ></uc2:baseTask>
    </div>