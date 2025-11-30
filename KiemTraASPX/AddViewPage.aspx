<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddViewPage.aspx.cs" Inherits="KiemTraASPX.AddViewPage" %>

<%@ Register assembly="RichTextEditor" namespace="RTE" tagprefix="RTE" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Add Product</h1>

        </div>
        <div>
            <table style="width:100%;">
                <tr>
                    <td class="auto-style1">
                        <asp:Label ID="Label1" runat="server" Text="Tên hàng hoá"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtTenHangHoa" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        <asp:Label ID="Label3" runat="server" Text="Giá"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtGia" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        <asp:Label ID="Label4" runat="server" Text="Số lượng"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtSoLuong" runat="server" TextMode="Number"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        <asp:Label ID="Label5" runat="server" Text="Hình ảnh"></asp:Label>
                    </td>
                    <td>
                        <asp:FileUpload ID="fuHinhAnh" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        <asp:Label ID="Label2" runat="server" Text="Mô tả"></asp:Label>
                    </td>
                    <td>
                        <RTE:Editor ID="editorMota" runat="server" ValidateRequestMode="Disabled" />
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">&nbsp;</td>
                    <td>
                        <div style="margin: 5 10">
                            <asp:Button ID="btnThem" runat="server" Text="Thêm" Width="70px" OnClick="btnThem_Click" />
                            <asp:Button ID="btnXoa" runat="server" Text="Xoá" Width="70px" OnClick="btnXoa_Click" />
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">&nbsp;</td>
                    <td>
                        <asp:Label ID="lblMassage" runat="server" Font-Bold="True"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </form>
    <script>
        CKEDITOR.replace('editorMota');
    </script>
</body>
</html>
