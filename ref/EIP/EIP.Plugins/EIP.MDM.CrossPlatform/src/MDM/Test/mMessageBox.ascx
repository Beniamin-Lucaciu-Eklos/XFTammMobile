<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="mMessageBox.ascx.cs" Inherits="Terranova.EIP.Plugin.MDM.Test.mMessageBox" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Button ID="btnShow" runat="server" Style="display: none" />
<cc1:ModalPopupExtender ID="mdlMBox" runat="server" PopupControlID="pMBox" TargetControlID="btnShow" BackgroundCssClass="ps-modal-back" />
<cc1:DragPanelExtender ID="dpeMBox" runat="server" DragHandleID="pnlCaption" TargetControlID="pMBox" />
<asp:Panel ID="pMBox" runat="server" Style="display: none;" CssClass="ps-modal">
    <div class="ps-content">
        <asp:Panel ID="pnlCaption" runat="server" CssClass="ps-caption">
            <asp:UpdatePanel ID="upTitle" runat="server" UpdateMode="Always">
                <ContentTemplate>
                    <b>
                        <asp:Literal ID="lblTitolo" runat="server" /></b>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
        <asp:UpdatePanel ID="upMBox" runat="server" UpdateMode="Always">
            <ContentTemplate>
                <div class="ps-body" style="min-width: 500px;">
                    <asp:Panel ID="pnlMessage" runat="server">
                        <p>
                            <asp:Literal ID="lblMessage" runat="server" />
                        </p>
                    </asp:Panel>
                </div>
                <div class="ps-cmd">
                    <asp:LinkButton ID="btnKO" runat="server" CssClass="btn btn-default" OnClick="btnKO_Click">
                        <asp:Literal ID="txtKO" runat="server" Text="KO"/>
                    </asp:LinkButton><asp:LinkButton ID="btnOK" runat="server" CssClass="btn btn-success" OnClick="btnOK_Click">
                        <asp:Literal ID="txtOK" runat="server" Text="OK"/>
                    </asp:LinkButton></div></ContentTemplate><Triggers>
                <asp:PostBackTrigger ControlID="btnOK" />
                <asp:PostBackTrigger ControlID="btnKO" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Panel>
