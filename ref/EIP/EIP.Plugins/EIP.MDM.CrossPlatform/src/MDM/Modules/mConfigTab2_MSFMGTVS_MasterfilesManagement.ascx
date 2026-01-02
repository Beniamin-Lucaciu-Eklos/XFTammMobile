<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2_MSFMGTVS_MasterfilesManagement.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2_MSFMGTVS_MasterfilesManagement" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mBaseTaskVirtualServiceName.ascx" TagName="nameTask" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
  <div id="dvMSFMGT" runat="server" visible="true">
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("MasterfileSynchronization") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseMasterfileSynchronization" runat="server">
            <Contents>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <label><%= GetLocalResourceObject("SupplyPointSynchronization") %></label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <label><%= GetLocalResourceObject("TresholdInHours") %></label>
                        <asp:Label runat="server" ID="lblSupplyPointSynchronizationUpdateTresholdInHours"></asp:Label>                        
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <cc1:EIPTextBox ID="txtSupplyPointSynchronizationUpdateTresholdInHours" runat="server" Width="100%" CssClass="form-control" />
                        <asp:RangeValidator EnableClientScript="true" ID="rgSupplyPointSynchronization" runat="server" ControlToValidate="txtSupplyPointSynchronizationUpdateTresholdInHours" MinimumValue="1" MaximumValue="24" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
                    </div>
                </div>



                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <label><%= GetLocalResourceObject("SupplyPointMeterSynchronization") %></label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <label><%= GetLocalResourceObject("TresholdInHours") %></label>
                        <asp:Label runat="server" ID="lblSupplyPointMeterSynchronizationUpdateTresholdInHours"></asp:Label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <cc1:EIPTextBox ID="txtSupplyPointMeterSynchronizationUpdateTresholdInHours" runat="server" Width="100%" CssClass="form-control" />
                        <asp:RangeValidator EnableClientScript="true" ID="rgSupplyPointMeterSynchronization" runat="server" ControlToValidate="txtSupplyPointMeterSynchronizationUpdateTresholdInHours" MinimumValue="1" MaximumValue="24" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
                    </div>
                </div>




                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <label><%= GetLocalResourceObject("WarehouseDevicesSynchronization") %></label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <label><%= GetLocalResourceObject("TresholdInHours") %></label>
                        <asp:Label runat="server" ID="lblWarehouseDevicesSynchronizationUpdateTresholdInHours"></asp:Label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <cc1:EIPTextBox ID="txtWarehouseDevicesSynchronizationUpdateTresholdInHours" runat="server" Width="100%" CssClass="form-control" />
                        <asp:RangeValidator EnableClientScript="true" ID="rgWarehouseDevicesSynchronization" runat="server" ControlToValidate="txtWarehouseDevicesSynchronizationUpdateTresholdInHours" MinimumValue="1" MaximumValue="24" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
                    </div>
                </div>
            </Contents>
        </uc2:baseTask>
        <hr />

        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("TriggerHesConfiguration") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseMSFMGTTriggerHesConfiguration" runat="server"></uc2:baseTask>
        <hr />

        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label><%= GetLocalResourceObject("WorkforceSynchronization") %></label>
            </div>
        </div>
        <uc2:baseTask ID="BaseMSFMGTWorkforceSynchronization" runat="server">
            <Contents>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <label><%= GetLocalResourceObject("TresholdInHours") %></label>
                        <asp:Label runat="server" ID="lblWorkforceSynchronizationUpdateTresholdInHours"></asp:Label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <cc1:EIPTextBox ID="txtWorkforceSynchronizationUpdateTresholdInHours" runat="server" Width="100%" CssClass="form-control" />
                        <asp:RangeValidator EnableClientScript="true" ID="rgWorkforceSynchronizationUpdateTreshold" runat="server" ControlToValidate="txtWorkforceSynchronizationUpdateTresholdInHours" MinimumValue="1" MaximumValue="24" Type="Integer" ForeColor="red" Text='<%$Resources:OutOfRange%>' />
                    </div>
                </div>
            </Contents>
        </uc2:baseTask>
    </div>