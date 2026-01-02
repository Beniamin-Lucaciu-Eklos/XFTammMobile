<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="Terranova.EIP.Plugin.MDM.Test.Index" %>
<%@ Register Assembly="EIP.Controls" Namespace="Terranova.EIP.Controls.Server" TagPrefix="cc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register src="../WebPages/Configs.ascx" tagname="Configs" tagprefix="uc1" %>
<%@ Register src="mMessageBox.ascx" tagname="mMessageBox" tagprefix="uc2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Enterprise Integration Platform</title>
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=0" />
</head>
<body>
    <form id="form1" runat="server">
        <div style="display: none;">
            <asp:ScriptManager ID="SManager" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" />
            <asp:UpdatePanel ID="upRuntime" runat="server" UpdateMode="Always">
                <ContentTemplate>
                    <asp:PlaceHolder ID="phRuntime" runat="server" />
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
        <div class="x_content">
            <uc1:Configs ID="Configs1" runat="server" />
        </div>
        <uc2:mMessageBox ID="cMessageBox" runat="server" />
    </form>
</body>
</html>