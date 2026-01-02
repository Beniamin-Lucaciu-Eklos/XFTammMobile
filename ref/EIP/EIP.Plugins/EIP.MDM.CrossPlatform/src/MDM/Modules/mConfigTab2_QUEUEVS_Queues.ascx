<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_QUEUEVS_Queues.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_QUEUEVS_Queues" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<uc2:nameTask ID="NameTaskQueueProcessing" runat="server"  TaskName="<%$Resources:QueueProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseQUEUEQueueProcessing" runat="server">
    <Contents>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("MaxThresholdForMessagesDequeue") %></label>
                <asp:Label runat="server" ID="lblMaxThresholdForMessagesDequeue"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtMaxThresholdForMessagesDequeue" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorMaxThreshold" runat="server" ControlToValidate="txtMaxThresholdForMessagesDequeue" MinimumValue="10" MaximumValue="5000" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("DelayWithoutMessagesToDisconnectMSec") %></label>
                <asp:Label runat="server" ID="lblDelayWithoutMessagesToDisconnectMSec"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <cc1:EIPTextBox ID="txtDelayWithoutMessagesToDisconnectMSec" runat="server" Width="100%" CssClass="form-control" />
                <asp:RangeValidator EnableClientScript="true" ID="RangeValidatorDelayToDisconnect" runat="server" ControlToValidate="txtDelayWithoutMessagesToDisconnectMSec" MinimumValue="60000" MaximumValue="3600000" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
            </div>
        </div>
    </Contents>
</uc2:baseTask>

<hr />
<uc2:nameTask ID="NameTaskMessageProcessing" runat="server"  TaskName="<%$Resources:MessageProcessing %>"></uc2:nameTask>
<uc2:baseTask ID="BaseQUEUEMessageProcessing" runat="server"></uc2:baseTask>
