<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewProduct.aspx.cs" Inherits="KiemTraASPX.ViewProduct" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2><asp:Label ID="lblTitle" runat="server" Text=""></asp:Label></h2>
        </div>
        <asp:Image ID="imgProduct" style="height: 100%; width: 500px" runat="server" />
        <br />
        <asp:Label ID="lblContent" runat="server" Text=""></asp:Label>
    </form>
</body>
</html>
