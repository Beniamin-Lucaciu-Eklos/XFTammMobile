<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_ATLMFCVS_MasterfilesCommands.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_ATLMFCVS_MasterfilesCommands" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
   <div id="dvATLMFC" runat="server" visible="true">
    <div class="row">
        <div class="col-sm-10 col-xs-12">
            <label><%= GetLocalResourceObject("AtlMasterfileCommands") %></label>
        </div>
    </div>
    <uc2:baseTask ID="BaseATLMFCAtlanticaMastefilesCommands" runat="server"></uc2:baseTask>
</div>