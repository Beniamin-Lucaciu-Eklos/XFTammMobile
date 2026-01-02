<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_HESMGTVS_TerranovaHesSACIntegration.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_HESMGTVS_TerranovaHesSACIntegration" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<uc2:nameTask ID="NameTask5" runat="server" TaskName="<%$Resources:MasterfilesCreateAndUpdate %>"></uc2:nameTask>
<uc2:baseTask ID="BaseHESMGTMasterfilesCreateAndUpdate" runat="server"></uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTask2" runat="server" TaskName="<%$Resources:FirmwareAlignment %>"></uc2:nameTask>
<uc2:baseTask ID="BaseHESMGTFirmwareAlignOnHes" runat="server"></uc2:baseTask>

<hr />
<div class="row">
    <div class="col-sm-10 col-xs-12">
        <label><%= GetLocalResourceObject("SendCommands") %></label>
    </div>
</div>
<uc2:baseTask ID="BaseHESMGTSendCommands" runat="server"></uc2:baseTask>

