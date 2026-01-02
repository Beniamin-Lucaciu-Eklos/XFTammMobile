<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DiagnosticsMetricsConfigTab.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.DiagnosticsMetricsConfigTab" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>

<div class="row">
    <div class="col-sm-12 col-xs-12">
        <fieldset>
            <legend><%= GetLocalResourceObject("lblOpenTelemetry") %></legend>
            <div>
                <label><%= GetLocalResourceObject("ddlServer") %></label>
                <cc1:EIPDropDownList ID="ddlServers" runat="server" Width="100%" CssClass="form-control" Enabled="true" AutoPostBack="true" OnSelectedIndexChanged="ddlServers_SelectedIndexChanged" />
                <div style="display: <%= CustomConfigurationsNumber > 0 ? "block" : "none" %>">
                    <cc1:EIPLabel runat="server" style="display: inline-block; color: #ff6a00"><%= CustomConfigurationsNumber %> server con configurazione custom: </cc1:EIPLabel>
                    <cc1:EIPLabel runat="server" ID="lblCustomConfigsList" style="display: inline-block; color: #ff6a00"></cc1:EIPLabel>
                </div>
            </div>
            <div style="margin: 20px 0">
                <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelProcessingAndExportEnabled">
                    <cc1:EIPCheckBox runat="server" ID="ckProcessingAndExportEnabled" AutoPostBack="true" OnCheckedChanged="ProcessingAndExportEnabled_Changed" />
                    <asp:Label runat="server" ID="lblProcessingAndExportEnabled"><%= GetLocalResourceObject("lblProcessingAndExportEnabled") %></asp:Label>
                </asp:Panel>
            </div>
            <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelMetricsSettings">
                <fieldset style="margin: 20px 0">
                    <legend><%= GetLocalResourceObject("lblMetrics") %></legend>
                    <div class="row">
                        <div class="col-sm-10 col-xs-12">
                            <label> <%= GetLocalResourceObject("lblMetricsLoadProfiles") %> </label>
                        </div>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelEnelLoadProfileAcquiredMessagesMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckEnelLoadProfileAcquiredMessagesMetricEnabled" />
                            <asp:Label runat="server" ID="lblEnelMeterLoadProfileAcquiredMessagesMetricEnabled"><%= GetLocalResourceObject("lblEnelMeterLoadProfileAcquiredMessagesMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelEnelInsertedLoadProfilesMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckEnelInsertedLoadProfilesMetricEnabled" />
                            <asp:Label runat="server" ID="lblEnelMeterLoadProfileInsertedItemsMetricEnabled"><%= GetLocalResourceObject("lblEnelMeterLoadProfileInsertedItemsMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelMCDMProcessedLoadProfilesMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckMCDMProcessedLoadProfilesMetricEnabled" />
                            <asp:Label runat="server" ID="lblMCDMLoadProfileProcessedItemsMetricEnabled"><%= GetLocalResourceObject("lblMCDMLoadProfileProcessedItemsMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelGMELoadProfileAcquiredMessagesMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckGMELoadProfileAcquiredMessagesMetricEnabled" />
                            <asp:Label runat="server" ID="lblGMELoadProfileAcquiredMessagesMetricEnabled"><%= GetLocalResourceObject("lblGMELoadProfileAcquiredMessagesMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelGMELoadProfileInsertedMessagesMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckGMELoadProfileInsertedMessagesMetricEnabled" />
                            <asp:Label runat="server" ID="lblGMELoadProfileInsertedMessagesMetricEnabled"><%= GetLocalResourceObject("lblGMELoadProfileInsertedMessagesMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div class="row">
                        <div class="col-sm-10 col-xs-12">
                            <label> <%= GetLocalResourceObject("lblMetricsReading") %> </label>
                        </div>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelReadingAcquiredMessagesMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckReadingAcquiredMessagesMetricEnabled" />
                            <asp:Label runat="server" ID="lblEnelMeterReadingAcquiredMessagesMetricEnabled"><%= GetLocalResourceObject("lblEnelMeterReadingAcquiredMessagesMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelReadingInsertedItemsMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckReadingInsertedItemsMetricEnabled" />
                            <asp:Label runat="server" ID="lblEnelMeterReadingInsertedItemsMetricEnabled"><%= GetLocalResourceObject("lblEnelMeterReadingInsertedItemsMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelReadingProcessedItemsMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckReadingProcessedItemsMetricEnabled" />
                            <asp:Label runat="server" ID="lblMCDMReadingProcessedItemsMetricEnabled"><%= GetLocalResourceObject("lblMCDMReadingProcessedItemsMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelGMEReadingAcquiredMessagesMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckGMEReadingAcquiredMessagesMetricEnabled" />
                            <asp:Label runat="server" ID="lblGMEReadingAcquiredMessagesMetricEnabled"><%= GetLocalResourceObject("lblGMEReadingAcquiredMessagesMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelGMEReadingInsertedMessagesMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckGMEReadingInsertedMessagesMetricEnabled" />
                            <asp:Label runat="server" ID="lblGMEReadingInsertedMessagesMetricEnabled"><%= GetLocalResourceObject("lblGMEReadingInsertedMessagesMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div class="row">
                        <div class="col-sm-10 col-xs-12">
                            <label> <%= GetLocalResourceObject("lblMetricsWorkOrder") %> </label>
                        </div>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelWorkOrderSentRequestsMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckWorkOrderSentRequestsMetricEnabled" />
                            <asp:Label runat="server" ID="lblEnelMeterCmoSentRequestMessagesMetricEnabled"><%= GetLocalResourceObject("lblEnelMeterCmoSentRequestMessagesMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelWorkOrderReceivedResponsesMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckWorkOrderReceivedResponsesMetricEnabled" />
                            <asp:Label runat="server" ID="lblEnelMeterCmoAcquiredResponseMessagesMetricEnabled"><%= GetLocalResourceObject("lblEnelMeterCmoAcquiredResponseMessagesMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelWorkOrderReceivedPublishesMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckWorkOrderReceivedPublishesMetricEnabled" />
                            <asp:Label runat="server" ID="lblEnelMeterCmoAcquiredPublishMessagesMetricEnabled"><%= GetLocalResourceObject("lblEnelMeterCmoAcquiredPublishMessagesMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                    <div style="margin: 10px 0">
                        <asp:Panel Style="padding-bottom: 10px" runat="server" ID="panelWorkOrderSentItemsMetricEnabled">
                            <cc1:EIPCheckBox runat="server" ID="ckWorkOrderSentItemsMetricEnabled" />
                            <asp:Label runat="server" ID="lblMDMWCmoSentItemsMetricEnabled"><%= GetLocalResourceObject("lblMDMWCmoSentItemsMetricEnabled") %></asp:Label>
                        </asp:Panel>
                    </div>
                </fieldset>
                <fieldset style="margin: 20px 0">
                    <legend><%= GetLocalResourceObject("lblDataExport") %></legend>
                    <div class="row">
                        <div class="col-sm-12 col-xs-12" >
                            <label><%= GetLocalResourceObject("lblOpenTelemetryEndpoint") %></label>
                            <cc1:EIPTextBox  ID="txtOpenTelemetryEndpoint" runat="server" Width="100%" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-12 col-xs-12" >
                            <label><%= GetLocalResourceObject("lblOpenTelemetryProtocol") %></label>
                            <cc1:EIPDropDownList ID="ddlOpenTelemetryProtocol" runat="server" Width="100%" CssClass="form-control" Enabled="true" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-12 col-xs-12">
                            <label><%= GetLocalResourceObject("lblOpenTelemetryPeriodMs") %></label>
                            <cc1:EIPTextBox ID="txtOpenTelemetryPeriodMs" runat="server" Width="100%" CssClass="form-control" />
                            <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorOpenTelemetryPeriodMs" runat="server" ControlToValidate="txtOpenTelemetryPeriodMs" MinimumValue="0" MaximumValue="360000" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-12 col-xs-12">
                            <label><%= GetLocalResourceObject("lblOpenTelemetryTimeoutMs") %></label>
                            <cc1:EIPTextBox ID="txtOpenTelemetryTimeoutMs" runat="server" Width="100%" CssClass="form-control" />
                            <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorOpenTelemetryTimeoutMs" runat="server" ControlToValidate="txtOpenTelemetryTimeoutMs" MinimumValue="0" MaximumValue="120000" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
                        </div>
                    </div>
                </fieldset>
                <fieldset style="margin: 20px 0">
                    <legend><%= GetLocalResourceObject("lblOpenTelemetryAdditionalData") %></legend>
                    <div class="row">
                        <div class="col-sm-10 col-xs-12" >
                            <label><%= GetLocalResourceObject("lblDefaultCompany") %></label>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-12 col-xs-12" >
                            <cc1:EIPDropDownList  ID="ddlCompanies" runat="server" Width="100%" CssClass="form-control" AutoPostback="true" />
                        </div>                
                    </div>
                </fieldset>
<%--                <div class="col-sm-12 col-xs-12">
                    <cc1:EIPButton ID="btnTest" runat="server" CssClass="btn btn-success" Text="<%$ Resources: btnTest %>" OnClick="btnTest_Click" />
                </div>--%>
            </asp:Panel>
        </fieldset>
    </div>
</div>
<div class="row">
    <div class="col-sm-12 col-xs-12 ps-alignRight">
        <cc1:EIPButton ID="btnReset" runat="server" CssClass="btn btn-success" Text="<%$ Resources: btnReset %>" OnClick="btnReset_Click" />
        <cc1:EIPButton ID="btnSave" runat="server" CssClass="btn btn-success" Text="<%$ Resources: btnSave %>" OnClick="btnSave_Click" />
    </div>
</div>
