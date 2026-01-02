<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab3.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab3" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>

<div class="row">
    <div class="col-sm-12 col-xs-12">
        <fieldset>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblEipAuthCredentials") %></label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblEipAuthCredentialsUsername") %></label>
                    <cc1:EIPTextBox  ID="txtAuthUsername" runat="server" Width="100%" CssClass="form-control" />
                </div>                
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblEipAuthCredentialsPassword") %></label>
                    <cc1:EIPTextBox  ID="txtAuthPassword" runat="server" Width="100%" CssClass="form-control" />
                </div>                
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblEipAuthCredentialsPasswordConfirm") %></label>
                    <cc1:EIPTextBox  ID="txtAuthPasswordConfirm" runat="server" Width="100%" CssClass="form-control" />
                </div>                
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblEipAuthCredentialsType") %></label>
                    <cc1:EIPDropDownList  ID="ddlEipAuthType" runat="server" Width="100%" CssClass="form-control" />
                </div>
            </div>
            <hr />
            <div class="col-sm-12 col-xs-12">
                <cc1:EIPButton ID="btnTest" runat="server" CssClass="btn btn-success" Text="<%$ Resources: btnTest %>" OnClick="btnTest_Click" />
            </div>
        </fieldset>
    </div>
</div>
<div class="row">
    <div class="col-sm-12 col-xs-12 ps-alignRight">
        <cc1:EIPButton ID="btnSave" runat="server" CssClass="btn btn-success" Text="<%$ Resources: btnSave %>" OnClick="btnSave_Click" />
    </div>
</div>
