<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DiagnosticsTracesConfigTab.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Modules.DiagnosticsTracesConfigTab" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc1" %>

<div class="row">
    <div class="col-sm-12 col-xs-12">
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                <label> <%= GetLocalResourceObject("LoggingMessages") %> </label>
            </div>
        </div>
        <br />
        <div class="row">
            <div class="col-sm-10 col-xs-12">
                &nbsp;&nbsp;
                <cc1:EIPCheckBox runat="server" ID="ckDiagnosticsTracesConfigEnabled" AutoPostBack="true" OnCheckedChanged="ckDiagnosticsTracesConfigEnabled_Click"/>
                <asp:Label runat="server" ID="Label1"><%= GetLocalResourceObject("DiagnosticsTraceConfigEnabled") %></asp:Label>
            </div>
        </div>
        <br />
    </div>
    <div class="col-sm-12 col-xs-12">
        <asp:Panel ID="pnlDiagnosticsTraceConfig" runat="server" Visible="false">
            <fieldset>
                <legend><%= GetLocalResourceObject("Settings") %></legend>
                <asp:Panel ID="pnlDiagnosticsTracesConfigLoadError" runat="server">
                    <div class="row">
                        <div class="col-sm-10 col-xs-12">
                            <asp:Label runat="server" ID="lblDiagnosticsTracesConfigLodedError" Text="Errore nel caricamento" ForeColor="Red" > <%= GetLocalResourceObject("TabDiagnosticTraceConfError") %> </asp:Label>          
                        </div>
                    </div>
                    <div class="row">&nbsp;</div>
                </asp:Panel>         
                <div class="row">
                    <div class="col-sm-10 col-xs-12">                    
                        <cc1:EIPCheckBox runat="server" ID="ckSelectAll" AutoPostBack="true" OnCheckedChanged="ckSelectAll_Click"/>
                        <asp:Label runat="server" ID="lblSelectAll" Text="<%$ Resources: btnSelectAll %>" />
                    </div>
                </div>            
                <hr />

                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <label> <%= GetLocalResourceObject("ExternalSystem") %> </label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">       
                        <%-- <div class="row">
                            <div class="col-md-2 col-sm-3 col-xs-12">	
	                            <cc1:EIPCheckBox runat="server" ID="ckExternalSystemReti" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
	                            <asp:Label runat="server" ID="lblExternalSystemReti"> <%= GetLocalResourceObject("ExternalSystemReti") %> </asp:Label>
                            </div>
                            <div class="col-md-2 col-sm-3 col-xs-12">				
	                            <cc1:EIPCheckBox runat="server" ID="ckExternalSystemMDMW" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
	                            <asp:Label runat="server" ID="lblExternalSystemMDMW"> <%= GetLocalResourceObject("ExternalSystemMDMW") %> </asp:Label>
                            </div>
                            <div class="col-md-2 col-sm-3 col-xs-12">
	                            <cc1:EIPCheckBox runat="server" ID="ckExternalSystemMDMM" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
	                            <asp:Label runat="server" ID="lblExternalSystemMDMM"> <%= GetLocalResourceObject("ExternalSystemMDMM") %> </asp:Label>
                            </div>
                            <div class="col-md-2 col-sm-3 col-xs-12">
	                            <cc1:EIPCheckBox runat="server" ID="ckExternalSystemMCDM" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
	                            <asp:Label runat="server" ID="lblExternalSystemMCDM"> <%= GetLocalResourceObject("ExternalSystemMCDM") %> </asp:Label>
                            </div>
                        </div> --%>
                        <div class="row">
                            <div class="col-md-2 col-sm-3 col-xs-12">
	                            <cc1:EIPCheckBox runat="server" ID="ckExternalSystemTerranovaHes" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
	                            <asp:Label runat="server" ID="lblExternalSystemTerranovaHes"> <%= GetLocalResourceObject("ExternalSystemTerranovaHes") %> </asp:Label>
                            </div>
                            <div class="col-md-2 col-sm-3 col-xs-12">
	                            <cc1:EIPCheckBox runat="server" ID="ckExternalSystemAtlanticaHes" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
	                            <asp:Label runat="server" ID="lblExternalSystemAtlanticaHes"> <%= GetLocalResourceObject("ExternalSystemAtlanticaHes") %> </asp:Label>                  
                            </div>
                            <div class="col-md-2 col-sm-3 col-xs-12">						
	                            <cc1:EIPCheckBox runat="server" ID="ckExternalSystemEnelTwoBeatHes" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
	                            <asp:Label runat="server" ID="lblExternalSystemEnelTwoBeatHes"> <%= GetLocalResourceObject("ExternalSystemEnelTwoBeatHes") %> </asp:Label>
                            </div>
                            <div class="col-md-2 col-sm-3 col-xs-12">
	                            <cc1:EIPCheckBox runat="server" ID="ckExternalSystemZeccaHes" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
	                            <asp:Label runat="server" ID="lblExternalSystemZeccaHes"> <%= GetLocalResourceObject("ExternalSystemZeccaHes") %> </asp:Label>
                            </div>
                        </div>
                        <div class="row">                        
                            <div class="col-md-2 col-sm-3 col-xs-12">
	                            <cc1:EIPCheckBox runat="server" ID="ckExternalSystemTerranovaTamm20" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
	                            <asp:Label runat="server" ID="lblExternalSystemTerranovaTamm20"> <%= GetLocalResourceObject("ExternalSystemTerranovaTamm20") %> </asp:Label>
                            </div>
                            <div class="col-md-2 col-sm-3 col-xs-12">
	                            <cc1:EIPCheckBox runat="server" ID="ckExternalSystemIBMHes" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
	                            <asp:Label runat="server" ID="lblExternalSystemIBMHes"> <%= GetLocalResourceObject("ExternalSystemIBMHes") %> </asp:Label>
                            </div>
                        </div> 
                        <asp:Panel ID="pnlExternalSystemError" runat="server">
                            <div class="row">
                                <div class="col-md-2 col-sm-3 col-xs-12">
                                    <asp:Label runat="server" ID="lblExternalSystemError" ForeColor="Red"> <%= GetLocalResourceObject("SelectAtLeast1Item") %> </asp:Label>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>                
                </div>
                <br />
            
                <hr />
                <div class="row">
                    <div class="col-sm-10 col-xs-12">                    
                        <label> <%= GetLocalResourceObject("Technology") %> </label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <div class="row">
                            <div class="col-md-2 col-sm-3 col-xs-12">
                                <cc1:EIPCheckBox runat="server" ID="ckTechnologyQueue" AutoPostBack="true" OnCheckedChanged="ckTechnologyQueue_Changed"/>
                                <asp:Label runat="server" ID="lblTechnologyQueue"> <%= GetLocalResourceObject("TechnologyQueue") %> </asp:Label>
                            </div>
                            <%-- <div class="col-md-2 col-sm-3 col-xs-12">
                                <cc1:EIPCheckBox runat="server" ID="ckTechnologyWebApi" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
                                <asp:Label runat="server" ID="lblTechnologyWebApi"> <%= GetLocalResourceObject("TechnologyWebApi") %> </asp:Label>
                            </div> --%>
					        <div class="col-md-2 col-sm-3 col-xs-12">
                                <cc1:EIPCheckBox runat="server" ID="ckTechnologyWebService" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
                                <asp:Label runat="server" ID="lblTechnologyWebService"> <%= GetLocalResourceObject("TechnologyWebService") %> </asp:Label>
                            </div>
                        </div>
                        <asp:Panel ID="pnlExternalTechnologyError" runat="server">
                            <div class="row">
                                <div class="col-md-2 col-sm-3 col-xs-12">
                                    <asp:Label runat="server" ID="lblExternalTechnologyError" ForeColor="Red"> <%= GetLocalResourceObject("SelectAtLeast1Item") %> </asp:Label>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                </div>

                <br />
            
                <asp:Panel ID="pnlCommunicationTypeForQueueTechnology" runat="server">
                    <hr />
                    <div class="row">
                        <div class="col-sm-10 col-xs-12">                    
                            <label> <%= GetLocalResourceObject("CommunicationType") %> </label>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-10 col-xs-12">
                            <div class="row">
                                <div class="col-md-2 col-sm-3 col-xs-12">
                                    <cc1:EIPCheckBox runat="server" ID="ckCommTypeRequest" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
                                    <asp:Label runat="server" ID="lblCommTypeRequest"> <%= GetLocalResourceObject("CommTypeRequest") %> </asp:Label>
                                </div>
                                <div class="col-md-2 col-sm-3 col-xs-12">
                                    <cc1:EIPCheckBox runat="server" ID="ckCommTypeResponse" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
                                    <asp:Label runat="server" ID="lblCommTypeResponse"> <%= GetLocalResourceObject("CommTypeResponse") %> </asp:Label>
                                </div>
					            <div class="col-md-2 col-sm-3 col-xs-12">
                                    <cc1:EIPCheckBox runat="server" ID="ckCommTypePublish" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
                                    <asp:Label runat="server" ID="lblCommTypePublish"> <%= GetLocalResourceObject("CommTypePublish") %> </asp:Label>
                                </div>
                            </div>
                            <asp:Panel ID="pnlCommTypeError" runat="server">
                                <div class="row">
                                    <div class="col-md-2 col-sm-3 col-xs-12">
                                        <asp:Label runat="server" ID="lblCommTypeError" ForeColor="Red"> <%= GetLocalResourceObject("SelectAtLeast1Item") %> </asp:Label>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>
                    <br />
                </asp:Panel>
                        
                <hr />
                <div class="row">
                    <div class="col-sm-10 col-xs-12">                    
                        <label> <%= GetLocalResourceObject("Direction") %> </label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-10 col-xs-12">
                        <div class="row">
                            <div class="col-md-2 col-sm-3 col-xs-12">
                                <cc1:EIPCheckBox runat="server" ID="ckDirectionIncoming" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
                                <asp:Label runat="server" ID="lblDirectionIncoming"> <%= GetLocalResourceObject("DirectionIncoming") %> </asp:Label>
                            </div>
					        <div class="col-md-2 col-sm-3 col-xs-12">
                                <cc1:EIPCheckBox runat="server" ID="ckDirectionOutcoming" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
                                <asp:Label runat="server" ID="lblDirectionOutcoming"> <%= GetLocalResourceObject("DirectionOutcoming") %> </asp:Label>
                            </div>
                        </div>                    
                        <asp:Panel ID="pnlDirectionError" runat="server">
                            <div class="row">
                                <div class="col-md-2 col-sm-3 col-xs-12">
                                    <asp:Label runat="server" ID="lblDirectioneError" ForeColor="Red"> <%= GetLocalResourceObject("SelectAtLeast1Item") %> </asp:Label>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>                
                </div>
                <br />
            
                <hr />            
                <div class="row">
	                <div class="col-sm-10 col-xs-12">
		                <label> <%= GetLocalResourceObject("Status") %> </label>
	                </div>
                </div>
                <div class="row">
	                <div class="col-sm-10 col-xs-12">
		                <div class="row">
			                <div class="col-md-2 col-sm-3 col-xs-12">	
				                <cc1:EIPCheckBox runat="server" ID="ckStatusOk" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblStatusOk"> <%= GetLocalResourceObject("StatusOk") %> </asp:Label>
			                </div>
			                <div class="col-md-2 col-sm-3 col-xs-12">				
				                <cc1:EIPCheckBox runat="server" ID="ckStatusFailed" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblStatusFailed"> <%= GetLocalResourceObject("StatusFailed") %> </asp:Label>
			                </div>
		                </div>
                        <asp:Panel ID="pnlStatusError" runat="server">
                            <div class="row">
                                <div class="col-md-2 col-sm-3 col-xs-12">
                                    <asp:Label runat="server" ID="lblStatuseError" ForeColor="Red"> <%= GetLocalResourceObject("SelectAtLeast1Item") %> </asp:Label>
                                </div>
                            </div>
                        </asp:Panel>
	                </div>                
                </div>
                <br />	

                <hr />  
                <div class="row">
	                <div class="col-sm-10 col-xs-12">
		                <label> <%= GetLocalResourceObject("ContentType") %>  </label>
	                </div>
                </div>
                <div class="row">
	                <div class="col-sm-10 col-xs-12">
		                <div class="row">
			                <div class="col-md-2 col-sm-3 col-xs-12">	
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeCommissioning" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeCommissioning"> <%= GetLocalResourceObject("ContentTypeCommissioning") %> </asp:Label>
			                </div>
			                <div class="col-md-2 col-sm-3 col-xs-12">				
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeLowVoltageNetworkInventory" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeLowVoltageNetworkInventory"> <%= GetLocalResourceObject("ContentTypeLowVoltageNetworkInventory") %></asp:Label>
			                </div>
			                <div class="col-md-2 col-sm-3 col-xs-12">
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeCustomerManagementOrder" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeCustomerManagementOrder"> <%= GetLocalResourceObject("ContentTypeCustomerManagementOrder") %> </asp:Label>
			                </div>
			                <div class="col-md-2 col-sm-3 col-xs-12">
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeMasterfilesDevice" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeMasterfilesDevice"> <%= GetLocalResourceObject("ContentTypeMasterfilesDevice") %> </asp:Label>
			                </div>
		                </div>
		                <div class="row">
			                <div class="col-md-2 col-sm-3 col-xs-12">
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeMasterfilesSupplyPoint" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeMasterfilesSupplyPoint"> <%= GetLocalResourceObject("ContentTypeMasterfilesSupplyPoint") %> </asp:Label>
			                </div>
			                <div class="col-md-2 col-sm-3 col-xs-12">
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeMastefilesSupplyPointDevice" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeMastefilesSupplyPointDevice"> <%= GetLocalResourceObject("ContentTypeMastefilesSupplyPointDevice") %> </asp:Label>                  
			                </div>
			                <div class="col-md-2 col-sm-3 col-xs-12">						
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeMasterfilesOperationalUnit" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeMasterfilesOperationalUnit"> <%= GetLocalResourceObject("ContentTypeMasterfilesOperationalUnit") %> </asp:Label>
			                </div>
			                <div class="col-md-2 col-sm-3 col-xs-12">
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeMasterfilesOperator" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeMasterfilesOperator"> <%= GetLocalResourceObject("ContentTypeMasterfilesOperator") %> </asp:Label>
			                </div>
		                </div>
		                <div class="row">
			                <div class="col-md-2 col-sm-3 col-xs-12">
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeReading" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeReading"> <%= GetLocalResourceObject("ContentTypeReading") %> </asp:Label>
			                </div>
			                <div class="col-md-2 col-sm-3 col-xs-12">
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeLoadProfile" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeLoadProfile"> <%= GetLocalResourceObject("ContentTypeLoadProfile") %> </asp:Label>
			                </div>
			                <div class="col-md-2 col-sm-3 col-xs-12">
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeReadingOrder" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeReadingOrder"> <%= GetLocalResourceObject("ContentTypeReadingOrder") %> </asp:Label>
			                </div>
			                <div class="col-md-2 col-sm-3 col-xs-12">
				                <cc1:EIPCheckBox runat="server" ID="ckContentTypeUnplannedWorkOrder" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
				                <asp:Label runat="server" ID="lblContentTypeUnplannedWorkOrder"> <%= GetLocalResourceObject("ContentTypeUnplannedWorkOrder") %> </asp:Label>
			                </div>
		                </div>
					    <div class="row">
						    <div class="col-md-2 col-sm-3 col-xs-12">
							    <cc1:EIPCheckBox runat="server" ID="ckContentTypeVoltageInterruption" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
							    <asp:Label runat="server" ID="lblContentTypeVoltageinterruption"> <%= GetLocalResourceObject("ContentTypeVoltageinterruption") %> </asp:Label>
						    </div>
						    <div class="col-md-2 col-sm-3 col-xs-12">
							    <cc1:EIPCheckBox runat="server" ID="ckContentTypeVoltageVariation" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
							    <asp:Label runat="server" ID="lblContentTypeVoltageVariation"> <%= GetLocalResourceObject("ContentTypeVoltageVariation") %> </asp:Label>                  
						    </div>
						    <div class="col-md-2 col-sm-3 col-xs-12">						
							    <cc1:EIPCheckBox runat="server" ID="ckContentTypeDeviceKey" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
							    <asp:Label runat="server" ID="lblContentTypeDeviceKey"> <%= GetLocalResourceObject("ContentTypeDeviceKey") %> </asp:Label>
						    </div>
                            <div class="col-md-2 col-sm-3 col-xs-12">
							    <cc1:EIPCheckBox runat="server" ID="ckContentTypeHesProtocolsEnabled" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
							    <asp:Label runat="server" ID="lblContentTypeHesProtocolsEnabled"> <%= GetLocalResourceObject("ContentTypeHesProtocolsEnabled") %> </asp:Label>
						    </div>
					    </div>
					    <div class="row">
                            <div class="col-md-2 col-sm-3 col-xs-12">
							    <cc1:EIPCheckBox runat="server" ID="ckContentTypeFirmwareAlignment" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
							    <asp:Label runat="server" ID="lblContentTypeFirmwareAlignment"> <%= GetLocalResourceObject("ContentTypeFirmwareAlignment") %> </asp:Label>
						    </div>                          
                            <div class="col-md-2 col-sm-3 col-xs-12">
							    <cc1:EIPCheckBox runat="server" ID="ckContentTypeCommandRequest" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
							    <asp:Label runat="server" ID="lblContentTypeCommandRequest"> <%= GetLocalResourceObject("ContentTypeCommandRequest") %> </asp:Label>
						    </div>
                            <div class="col-md-2 col-sm-3 col-xs-12">
                                <cc1:EIPCheckBox runat="server" ID="ckContentTypeDeviceEvents" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
                                <asp:Label runat="server" ID="lblContentTypeDeviceEvents"> <%= GetLocalResourceObject("ContentTypeDeviceEvents") %> </asp:Label>
                            </div> 
                            <%--<div class="col-md-2 col-sm-3 col-xs-12">
							    <cc1:EIPCheckBox runat="server" ID="ckContentTypeCommandOutcome" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
							    <asp:Label runat="server" ID="lblContentTypeCommandOutcome"> <%= GetLocalResourceObject("ContentTypeCommandOutcome") %> </asp:Label>
						    </div>						
                            <div class="col-md-2 col-sm-3 col-xs-12">
							    <cc1:EIPCheckBox runat="server" ID="ckContentTypeWorkForceOrderOutcome" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
							    <asp:Label runat="server" ID="lblContentTypeWorkForceOrderOutcome"> <%= GetLocalResourceObject("ContentTypeWorkForceOrderOutcome") %> </asp:Label>
						    </div>--%>
                        <%--</div>
                        <div class="row">--%>
						    <div class="col-md-2 col-sm-3 col-xs-12">
							    <cc1:EIPCheckBox runat="server" ID="ckContentTypeOther" AutoPostBack="true" OnCheckedChanged="Checked_Changed"/>
							    <asp:Label runat="server" ID="lblContentTypeOther"> <%= GetLocalResourceObject("ContentTypeOther") %> </asp:Label>
						    </div>
                        </div>
                        <asp:Panel ID="pnlContentTypeError" runat="server">
                            <div class="row">
                                <div class="col-md-2 col-sm-3 col-xs-12">
                                    <asp:Label runat="server" ID="lblContentTypeeError" ForeColor="Red"> <%= GetLocalResourceObject("SelectAtLeast1Item") %> </asp:Label>
                                </div>
                            </div>
                        </asp:Panel>
	                </div>                
                </div>
                <br />	
            </fieldset>
        </asp:Panel>
    </div>
</div>
<div class="row">
    <div class="col-xs-12 ps-alignRight">
        <cc1:EIPButton ID="btnSave" runat="server" CssClass="btn btn-success" Text="<%$ Resources: btnSave %>" OnClick="btnSave_Click" />
    </div>
</div>
