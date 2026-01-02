<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Configs.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.WebPages.Configs" %>
<%@ Register src="../Modules/mConfig.ascx" tagname="mConfig" tagprefix="uc1" %>

<div class="x_title">
    <h2><%= GetLocalResourceObject("Title") %></h2>
</div>
<div class="x_content">
    <uc1:mConfig ID="cConfig" runat="server" />
</div> 