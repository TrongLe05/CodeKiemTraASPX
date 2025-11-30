<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditProduct.aspx.cs" Inherits="KiemTraASPX.EditProduct" %>

<%@ Register assembly="RichTextEditor" namespace="RTE" tagprefix="RTE" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 99px;
        }
        .auto-style2 {
            width: 100px;
            height: 23px;
        }
        .auto-style3 {
            height: 23px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        
        <table style="width:100%;">
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="Label1" runat="server" Text="ProductName"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtProductName" runat="server" Width="150px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style1">Price</td>
                <td>
                    <asp:TextBox ID="txtPrice" runat="server" TextMode="Number" Width="100px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style1">Quantity</td>
                <td>
                    <asp:TextBox ID="txtQuantity" runat="server" TextMode="Number" Width="100px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Image</td>
                <td class="auto-style3">
                    <asp:FileUpload ID="fuImage" runat="server" BorderStyle="Groove" />
                </td>
            </tr>
            <tr>
                <td class="auto-style1">Content</td>
                <td class="auto-style1">
                    <RTE:Editor ID="edtContent" runat="server" ValidateRequestMode="Disabled" />
                </td>
            </tr>
            <tr>
                <td class="auto-style1">&nbsp;</td>
                <td class="auto-style1">
                    <asp:Label ID="lblMassage" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2"></td>
                <td class="auto-style2">
                    <div style="width: 1077px">
                        <asp:Button ID="btnSave" runat="server" Text="Save" Width="80px" OnClick="btnSave_Click" />
                        <asp:Button ID="btnClear" runat="server" style="margin-left: 0px" Text="Clear" Width="80px" OnClick="btnClear_Click" />
                    </div>
                </td>
            </tr>
        </table>
        
    </form>
</body>
</html>
