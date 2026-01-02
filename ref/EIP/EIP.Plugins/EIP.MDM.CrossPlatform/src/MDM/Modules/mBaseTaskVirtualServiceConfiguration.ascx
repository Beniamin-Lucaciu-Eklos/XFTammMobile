<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mBaseTaskVirtualServiceConfiguration.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mBaseTaskVirtualServiceConfiguration" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>

<div class="row">
    <div class="col-sm-12 col-xs-12">

        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPCheckBox runat="server" ID="ckEnabled" AutoPostBack="true" OnCheckedChanged="ck_Changed" />
                <label><%= GetLocalResourceObject("Enabled") %></label><asp:Label runat="server" ID="lblckEnabled"></asp:Label>
            </div>
        </div>

        <div runat="server" id="dvImpo" style="padding-left: 20px;">
            <hr />
            <div class="row">
                <div class="col-sm-10 col-xs-12">
                    <label><%= GetLocalResourceObject("QueueCycleTimeInterval") %></label><asp:Label runat="server" ID="lblQueueCycleTimeInterval"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12">
                    <cc1:EIPTextBox ID="txtQueueCycleTimeInterval" runat="server" Width="100%" CssClass="form-control" />
                    <asp:RangeValidator EnableClientScript="true" ID="BRangeValidator8" runat="server" ControlToValidate="txtQueueCycleTimeInterval" MinimumValue="1" MaximumValue="9999999" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
                </div>
            </div>
            <div class="row" runat="server" id="dvHeaderMaxIterations">
                <div class="col-sm-10 col-xs-12">
                    <label><%= GetLocalResourceObject("MaxIteration") %></label><asp:Label runat="server" ID="lblMaxIterations"></asp:Label>
                </div>
            </div>
            <div class="row"  runat="server" id="dvItemMaxIterations">
                <div class="col-sm-10 col-xs-12">
                    <cc1:EIPTextBox ID="txtMaxIterations" runat="server" Width="100%" CssClass="form-control" />
                    <asp:RangeValidator EnableClientScript="true" ID="BRangeValidator9" runat="server" ControlToValidate="txtMaxIterations" MinimumValue="1" MaximumValue="10000" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12">
                    <label><%= GetLocalResourceObject("MaxItemsPerIteration") %></label><asp:Label runat="server" ID="lblMaxItemsPerIteration"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-10 col-xs-12">
                    <cc1:EIPTextBox ID="txtMaxItemsPerIteration" runat="server" Width="100%" CssClass="form-control" />
                    <asp:RangeValidator EnableClientScript="true" ID="BRangeValidator10" runat="server" ControlToValidate="txtMaxItemsPerIteration" MinimumValue="1" MaximumValue="10000" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
                </div>
            </div>
            <asp:Placeholder runat="server" ID="placeholder" />
        </div>
    </div>
</div>

