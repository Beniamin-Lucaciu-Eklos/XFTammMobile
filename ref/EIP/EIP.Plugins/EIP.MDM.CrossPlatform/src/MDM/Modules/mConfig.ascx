<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfig.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfig" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="mConfigTab1.ascx" TagName="mConfigTab1" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2.ascx" TagName="mConfigTab2" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab3.ascx" TagName="mConfigTab3" TagPrefix="uc2" %>
<%@ Register Src="DiagnosticsTracesConfigTab.ascx" TagName="DiagnosticsTracesConfigTab" TagPrefix="uc2" %>
<%@ Register Src="DiagnosticsMetricsConfigTab.ascx" TagName="DiagnosticsMetricsConfigTab" TagPrefix="uc2" %>

<div class="row">
    <div class="col-sm-12 col-xs-12">
    </div>
</div>
<div class="row">
    <div class="col-sm-12 col-xs-12 ">
        <style>
            .ajax__tab_xp .ajax__tab_tab {
                height: 21px;
            }
        </style>
        <ajaxToolkit:TabContainer ID="tabAnagrafica" runat="server"  ActiveTabIndex="0">
            <ajaxToolkit:TabPanel ID="tab1" runat="server" HeaderText="Plugin esterni">
                <ContentTemplate>
                    <uc2:mConfigTab1 runat="server" ID="ucPlugins"></uc2:mConfigTab1>
                </ContentTemplate>
            </ajaxToolkit:TabPanel>
            <ajaxToolkit:TabPanel ID="tab2" runat="server" HeaderText="Servizi virtuali">
                <ContentTemplate>
                    <uc2:mConfigTab2 runat="server" ID="ucService"></uc2:mConfigTab2>
                </ContentTemplate>
            </ajaxToolkit:TabPanel>
            <ajaxToolkit:TabPanel ID="tab3" runat="server" HeaderText="Autenticazione EIP">
                <ContentTemplate>
                    <uc2:mConfigTab3 runat="server" ID="ucEipAuth"></uc2:mConfigTab3>
                </ContentTemplate>
            </ajaxToolkit:TabPanel>
            <ajaxToolkit:TabPanel ID="tabDiagnosticsTraces" runat="server" HeaderText="Diagnostica - Trace">
                <ContentTemplate>
                    <uc2:DiagnosticsTracesConfigTab runat="server" ID="ucDiagnosticsTraces"></uc2:DiagnosticsTracesConfigTab>
                </ContentTemplate>
            </ajaxToolkit:TabPanel>
            <ajaxToolkit:TabPanel ID="tabDiagnosticsMetrics" runat="server" HeaderText="Diagnostica - Metriche">
                <ContentTemplate>
                    <uc2:DiagnosticsMetricsConfigTab runat="server" ID="ucDiagnosticsMetrics"></uc2:DiagnosticsMetricsConfigTab>
                </ContentTemplate>
            </ajaxToolkit:TabPanel>

        </ajaxToolkit:TabContainer>
    </div>
</div>
