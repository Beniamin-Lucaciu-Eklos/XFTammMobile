<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mConfigTab2.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.mConfigTab2" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>
<%@ Register Src="mBaseTaskVirtualServiceConfiguration.ascx" TagName="baseTask" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_MEASVS_Measurement.ascx" TagName="MEASVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_MASOPEVS_MassiveOperation.ascx" TagName="MASOPEVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_MCDOPEVS_SupplyPointDataOperation.ascx" TagName="MCDOPEVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_DIAGOPVS_DeviceDiagnostic.ascx" TagName="DIAGOPVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_COREVS_TriggerManagement.ascx" TagName="COREVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_RETIAMVS_TerranovaTammIntegration.ascx" TagName="RETIAMVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_HESMGTVS_TerranovaHesSACIntegration.ascx" TagName="HESMGTVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_MSFMGTVS_MasterfilesManagement.ascx" TagName="MSFMGTVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_TMOBVS_TAMMMobile.ascx" TagName="TMOBVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_RETIEVS_RetiEnergia.ascx" TagName="RETIEVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_TLMNGVS_Telemanagement.ascx" TagName="TLMNGVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_ALARMSVS_Alarms.ascx" TagName="ALARMSVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_ATLMFCVS_MasterfilesCommands.ascx" TagName="ATLMFCVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_QUEUEVS_Queues.ascx" TagName="QUEUEVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_ZECMFCVS_MasterfilesCommands.ascx" TagName="ZECMFCVS" TagPrefix="uc2" %>
<%@ Register Src="mConfigTab2_IBMMFCVS_MasterfilesCommands.ascx" TagName="IBMMFCVS" TagPrefix="uc2" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<style type="text/css">
    .hideExcededText {
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
    }


       fieldset {
           border: 1px solid #c0c0c0;
           margin: 0 2px;
           padding: 0.35em 0.625em 0.75em;
       }

       legend {
           width: inherit; /* Or auto */
           padding: 0 10px; /* To give a bit of padding on the left and right */
           border-bottom: none;
       }

       .card {
           position: relative;
           display: flex;
           flex-direction: column;
           min-width: 0;
           word-wrap: break-word;
           background-color: #fff;
           background-clip: border-box;
           border: 1px solid rgba(0,0,0,.125);
           margin-top: 5px;
       }

       .card-header {
           padding: .75rem 1.25rem;
           background-color: rgba(0,0,0,.03);
           border-bottom: 1px solid rgba(0,0,0,.125);
       }

       .btn-link {
           color: rgb(115, 135, 156);
       }

       .img {
           display: block;
           margin: 0 auto;
       }

       .badge-panel {
           float: right;
           margin-top: 6px;
           margin-right: 20px;
       }

       .badge-danger {
           background-color: #dc3545;
       }

       .badge-success {
           background-color: #28a745;
       }

       .badge-secondary {
           background-color: #6c757d;
       }

       .badge-warning {
           background-color: #ffc107;
       }

       .modal-header .close {
           margin-top: -20px;
       }

       .btn-custom {
           border: solid 3px #000000;
           padding: 2px 10px;
           color: #000000;
           font-weight: bold;
       }

       .modal-xl { width: 90%; }

       .badge { padding: 5px 10px; }
       
       .taskNameTitle {  text-decoration: underline; font-weight: bold; }

   </style>

    <div class="row">
        <div class="col-sm-6 col-xs-6" style="padding: 0 12px">
            <label><%= GetLocalResourceObject("ddlServices") %></label>
            <cc1:EIPDropDownList ID="ddlServices" runat="server" Width="100%" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlServices_SelectedIndexChanged" />
        </div>                        
    </div>
<br /><hr /><br />
<div class="row">
    <div class="col-sm-6 col-xs-6">
        <fieldset>
            <legend><%= GetLocalResourceObject("ConfigurazioniMemorizzate") %></legend>
            <div>
                <label><%= GetLocalResourceObject("ddlServer") %></label>
                <cc1:EIPDropDownList ID="ddlServers" runat="server" Width="100%" CssClass="form-control" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlServers_SelectedIndexChanged" />
                <div style="display: <%= CustomConfigurationsNumber > 0 ? "block" : "none" %>">
                    <cc1:EIPLabel runat="server" style="display: inline-block; color: #ff6a00"><%= CustomConfigurationsNumber %> server con configurazione custom: </cc1:EIPLabel>
                    <cc1:EIPLabel runat="server" ID="lblCustomConfigsList" style="display: inline-block; color: #ff6a00"></cc1:EIPLabel>
                </div>
            </div>
            <div style="margin: 20px 0">
                <asp:Panel Style="padding-bottom: 10px" runat="server" ID="IsActiveDefaultConfiguration">
                    <cc1:EIPCheckBox runat="server" ID="ckCustomConfigurationEnabled" AutoPostBack="true" OnCheckedChanged="CustomConfiguration_Changed" />
                    <asp:Label runat="server" ID="lblCustomConfiguration"><%= GetLocalResourceObject("lblCustomConfiguration") %></asp:Label>
                </asp:Panel>
            </div>
            <asp:Panel runat="server" ID="dvCustomConfiguration">
                <hr />
                <%--SwMassiveOperationVirtualService--%>
                        <uc2:MASOPEVS id="USMASOPEVS" runat="server" visible="true"/>
                <%--MCDM Integration--%>
                        <uc2:MCDOPEVS id="USMCDOPEVS" runat="server" visible="true"/>
                <%--Device event Service--%>
                        <uc2:DIAGOPVS id="USDIAGOPVS" runat="server" visible="true"/>
                <%--Trigger Management Service--%>
                        <uc2:COREVS id="USCOREVS" runat="server" visible="true"/>
                <%--Terranova Tamm (MDM) Integration Service--%>
                        <uc2:RETIAMVS id="USRETIAMVS" runat="server" visible="true"/> 
                <%--Terranova Hes (SAC) Integration Service--%>
                        <uc2:HESMGTVS id="USHESMGTVS" runat="server" visible="true"/>
                <%--Masterfiles Management (MSFMGT) Service--%>
                        <uc2:MSFMGTVS id="USMSFMGTVS" runat="server" visible="true"/>
                <%--Measurements--%>
                        <uc2:MEASVS id="USMEASVS" runat="server" visible="true"/>
                <%--TAMM Mobile (TMOB) Service--%>
                        <uc2:TMOBVS id="USTMOBVS" runat="server" visible="true"/>
                <%--Reti Energia (RETIE) Service--%>
                        <uc2:RETIEVS id="USRETIEVS" runat="server" visible="true"/>
                <%--Telemanagement (TLMNG) Service --%>
                        <uc2:TLMNGVS id="USTLMNGVS" runat="server" visible="true"/>
                <%--Atlantica Mastefiles Commands (ATLMFC) Service --%>
                        <uc2:ATLMFCVS id="USATLMFCVS" runat="server" visible="true"/>
                <%--Zecca Mastefiles Commands (ZECMFC) Service --%>
                        <uc2:ZECMFCVS id="USZECMFCVS" runat="server" visible="true"/>
                <%--IBM Mastefiles Commands (IBMMFC) Service --%>
                        <uc2:IBMMFCVS id="USIBMMFCVS" runat="server" visible="true"/>
                <%--Alarms (ALARMS) Service --%>
                        <uc2:ALARMSVS id="ALARMSVS" runat="server" visible="true"/>
                <%--Queues (QUEUES) Service --%>
                        <uc2:QUEUEVS id="QUEUEVS" runat="server" visible="true"/>
            </asp:Panel>
        </fieldset>
    </div>
    <div class="col-sm-6 col-xs-6">
        <fieldset>
            <legend><%= GetLocalResourceObject("ConfigurazioniCorrenti") %></legend>     

               <asp:UpdatePanel ID="tableUpdatePanel" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                        <Triggers>
                            <asp:AsyncPostBackTrigger  ControlID="gridTimer" />
                        </Triggers>
                        <ContentTemplate>
                            <asp:Timer ID="gridTimer" runat="server" OnTick="gridTimer_Tick" Interval="120000"></asp:Timer>

                            <div id="accordion">
                                <asp:Repeater ID="repData" runat="server" OnItemDataBound="repData_ItemDataBound">
                                    <ItemTemplate>                                                                       
                                        <div class="card">
                                            <div class="card-header" id="heading_<%#Convert.ToString(Eval("Timestamp"))%>">
                                              <h5 class="mb-0">
                                                <button class="btn btn-link" data-toggle="collapse" data-target="#collapse_<%#Convert.ToString(Eval("Timestamp"))%>" aria-expanded="true" aria-controls="collapse_<%#Convert.ToString(Eval("Timestamp"))%>">
                                                   <%#Convert.ToString(Eval("Server"))%>
                                                </button>

                                                <button type="button" class="btn btn-custom" data-toggle="modal" data-target=".modal_<%#Convert.ToString(Eval("Timestamp"))%>">i</button>

                                                <div class="badge-panel">
                                                    <span class="badge badge-danger"><%# Convert.ToString(Eval("CountError")) %></span>
                                                    <span class="badge badge-success"><%# Convert.ToString(Eval("CountRunning")) %></span>
                                                    <span class="badge badge-warning"><%# Convert.ToString(Eval("CountDelay")) %></span>
                                                    <span class="badge badge-secondary"><%# Convert.ToString(Eval("CountDisabled")) %></span>
                                                </div>
                                              </h5>
                                            </div>

                                            <div class="modal fade modal_<%#Convert.ToString(Eval("Timestamp"))%>" tabindex="-1" role="dialog" aria-hidden="true">
                                              <div class="modal-dialog modal-xl">
                                                  <div class="modal-content">
                                                      <div class="modal-header">
                                                        <h5 class="modal-title"><%= GetLocalResourceObject("Informazioni") %></h5>
                                                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                          <span aria-hidden="true">&times;</span>
                                                        </button>
                                                      </div>
                                                      <div class="modal-body">
                                                            <table class="table" cellspacing="0" rules="all" border="1" " style="border-collapse:collapse;">
                                                                <tr>
                                                                    <th scope="col" style="width: 70px"><%= GetLocalResourceObject("Status") %></th>
                                                                    <th scope="col" style="min-width: 150px"><%= GetLocalResourceObject("LastUpdate") %></th>
                                                                    <th scope="col" style="width: 100%"><%= GetLocalResourceObject("Settings") %></th>
                                                                </tr>                                                        
                                                                <tr>
                                                                    <td>
                                                                        <asp:Image ID="imgStatus" runat="server" CssClass="img" ImageUrl='<%# "../Images/" + Convert.ToString(Eval("StatusIcon")) + ".png" %>' 
                                                                        AlternateText='<%# Convert.ToString(Eval("Status")) %>' ToolTip='<%# Convert.ToString(Eval("Status")) %>' ImageAlign="AbsMiddle" />
                                                                    </td>
                                                                    <td>
                                                                        <%# Convert.ToString(Eval("LastUpdate")) %>
                                                                    </td>
                                                                    <td>
                                                                        <asp:Label ID="lblSettings" style="word-break: break-word" runat="server" Text='<%# Convert.ToString(Eval("Settings")) %>' />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                      </div>
                                                  </div>
                                              </div>
                                            </div>

                                            <div id="collapse_<%#Convert.ToString(Eval("Timestamp"))%>" class="collapse" aria-labelledby="heading_<%#Convert.ToString(Eval("Timestamp"))%>" data-parent="#accordion">                                              
                                              <div class="card-body">
                                                

                                                      <table class="table" cellspacing="0" rules="all" border="1" " style="border-collapse:collapse;">
                                                        <tr>
                                                            <th scope="col" style="width: 70px"><%= GetLocalResourceObject("Status") %></th>
                                                            <th scope="col" style="min-width: 150px"><%= GetLocalResourceObject("LastUpdate") %></th>
                                                            <th scope="col" style="width: 100%"><%= GetLocalResourceObject("TaskName") %></th>
                                                        </tr>
                                                        <asp:Repeater ID="repTasks" runat="server">
                                                           <ItemTemplate>
                                                               <tr>
                                                                  <td>
                                                                    <asp:Image ID="imgStatus" runat="server" CssClass="img" ImageUrl='<%# "../Images/" + Convert.ToString(Eval("StatusIcon")) + ".png" %>' 
                                                                        AlternateText='<%# Convert.ToString(Eval("Status")) %>' ToolTip='<%# Convert.ToString(Eval("Status")) %>' ImageAlign="AbsMiddle" />
                                                                  </td>
                                                                   <td>
                                                                       <%# Convert.ToString(Eval("LastUpdate")) %>
                                                                   </td>
                                                                    <td>
                                                                      <asp:Label ID="lblTaskName" style="word-break: break-word" runat="server" Text='<%# GetTaskName(Convert.ToString(Eval("TaskName"))) %>' />
                                                                   </td>
                                                                </tr>
                                                             </ItemTemplate>
                                                        </asp:Repeater>
                                                   </table>
                                              </div>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>  
                            </div>
                                    
                        </ContentTemplate>
                     </asp:UpdatePanel>
        </fieldset>
    </div>
</div>
<div class="row" style="margin-top: 10px;">
    <div class="col-sm-6 col-xs-6 ps-alignLeft">
        <cc1:EIPButton ID="btnCleanHealth" runat="server" CssClass="btn btn-info" Visible="false" CausesValidation="true" Text="<%$ Resources: btnCleanHealth %>" OnClick="CleanupHealth_Click" />
    </div>
    <div class="col-sm-6 col-xs-6 ps-alignRight">        
        <cc1:EIPButton ID="btnRemove" runat="server" CssClass="btn btn-warning" CausesValidation="true" Text="<%$ Resources: btnRemove %>" OnClick="btnRemoveConfiguration_Click" />
        <cc1:EIPButton ID="btnSave" runat="server" CssClass="btn btn-success" CausesValidation="true" Text="<%$ Resources: btnSave %>" OnClick="btnSave_Click" />
    </div>
</div>

