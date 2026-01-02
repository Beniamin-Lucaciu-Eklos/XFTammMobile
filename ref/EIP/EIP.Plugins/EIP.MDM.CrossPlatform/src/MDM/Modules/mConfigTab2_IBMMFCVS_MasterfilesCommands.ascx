<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_IBMMFCVS_MasterfilesCommands.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_IBMMFCVS_MasterfilesCommands" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
   <div id="dvIBMMFC" runat="server" visible="true">
    <div class="row">
        <div class="col-sm-10 col-xs-12">
            <label><%= GetLocalResourceObject("IBMMasterfileCommands") %></label>
        </div>
    </div>
    <uc2:baseTask ID="BaseIBMMFCIBMMasterfilesCommands" runat="server"></uc2:baseTask>
</div>