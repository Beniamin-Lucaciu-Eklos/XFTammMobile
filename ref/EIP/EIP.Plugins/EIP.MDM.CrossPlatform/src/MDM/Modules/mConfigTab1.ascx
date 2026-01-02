<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab1.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab1" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>

<div class="row">
    <div class="col-sm-12 col-xs-12">
        <fieldset>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblCompany") %></label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <cc1:EIPDropDownList  ID="ddlCompanies" runat="server" Width="100%" CssClass="form-control" AutoPostback="true" OnSelectedIndexChanged="ddlCompanies_SelectedIndexChanged" />                    
                </div>                
            </div>
            <hr />
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblMetricsMode") %></label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <cc1:EIPTextBox  ID="txtMetricsMode" runat="server" Width="100%" CssClass="form-control" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblMMAU") %></label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <cc1:EIPTextBox  ID="txtMMAU" runat="server" Width="100%" CssClass="form-control" />                    
                </div>                
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblMMMD") %></label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <cc1:EIPTextBox  ID="txtMMMD" runat="server" Width="100%" CssClass="form-control" />                    
                </div>                
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblMWAU") %></label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <cc1:EIPTextBox  ID="txtMWAU" runat="server" Width="100%" CssClass="form-control" />                    
                </div>                
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblMWMD") %></label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <cc1:EIPTextBox  ID="txtMWMD" runat="server" Width="100%" CssClass="form-control" />                    
                </div>                
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblSRAU") %></label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <cc1:EIPTextBox  ID="txtSRAU" runat="server" Width="100%" CssClass="form-control" />                    
                </div>                
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <label><%= GetLocalResourceObject("lblSRMD") %></label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12" >
                    <cc1:EIPTextBox  ID="txtSRMD" runat="server" Width="100%" CssClass="form-control" />                    
                </div>                
            </div>
        </fieldset>
    </div>
</div>
<div class="row">
    <div class="col-sm-12 col-xs-12 ps-alignRight">
        <cc1:EIPButton ID="btnSave" runat="server" CssClass="btn btn-success" Text="<%$ Resources: btnSave %>" OnClick="btnSave_Click" />
    </div>
</div>
