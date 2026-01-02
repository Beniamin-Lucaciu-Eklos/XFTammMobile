<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Debug.aspx.cs" Inherits="Terranova.EIP.Plugin.MDM.Test.Debug" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>
                <img alt="" src="../Images/Mdm-logo-symbol.png" width="100" />MDM   
                <asp:Literal runat="server" ID="lblDebugMode"></asp:Literal>
            </h1>
        </div>
        <div>
            <asp:LinkButton runat="server" ID="lbSwagger"></asp:LinkButton>
        </div>
    </form>
</body>
</html>
