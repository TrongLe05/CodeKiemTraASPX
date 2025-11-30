<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LoginViewPage.aspx.cs" Inherits="KiemTraASPX.LoginViewPage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login Page</title>
    <link rel="stylesheet" type="text/css" href="Layout/LoginPageStyle.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="form-box login">
                <h1>LOGIN</h1>
                <div class="input-box">
                    <asp:TextBox ID="txtUsername" runat="server" placeholder="Username"></asp:TextBox>
                </div>
                <div class="input-box">
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" placeholder="Password"></asp:TextBox>
                </div>
                <asp:Label ID="lblMasaage" runat="server" Text=" " Font-Bold="True"></asp:Label>
                <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click"/>
            </div>
        </div>
    </form>
</body>
</html>
