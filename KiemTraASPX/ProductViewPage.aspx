<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProductViewPage.aspx.cs" Inherits="KiemTraASPX.DashboardViewPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link  rel="stylesheet" type="text/css" href="Layout/DashboardPage.css"/>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Product View Page</h1>
        </div>
        <div class="product-container">
            <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" RepeatColumns="3">
                <ItemTemplate>
                    <div class="product-item">
                        <asp:ImageButton ID="ImageButton1" CssClass="image-btn" runat="server" 
                            ImageUrl='<%# "~/Image/" + Eval("image") %>' PostBackUrl='<%# "ViewProduct.aspx?idp=" + Eval("ProductID") %>' />
                        <div class="product-name">
                            <asp:HyperLink ID="HyperLink1" runat="server" 
                                Text='<%# Eval("ProductName") %>' NavigateUrl='<%# "ViewProduct.aspx?idp=" + Eval("ProductID") %>'></asp:HyperLink>
                        </div>
                        <div class="product-price">
                            <asp:Label ID="Label1" runat="server" 
                                Text='<%# Eval("Price") + " ₫" %>'></asp:Label>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:DataList>
        </div>
        <div>
            <asp:Button ID="btnThemSP" style="font-size: 16px; color: #fff; padding: 10px 20px; background-color: #ff0000; border: none; border-radius: 15px; margin: 0 20px;" runat="server" OnClick="btnThemSP_Click" Text="Thêm sản phẩm" />
            <asp:Button ID="btnSuaSP" style="font-size: 16px; color: #fff; padding: 10px 20px; background-color: #ff0000; border: none; border-radius: 15px; margin: 0 20px;" runat="server" Text="Sửa sản phẩm" OnClick="btnSuaSP_Click" />
            <asp:Button ID="btnXoaSP" style="font-size: 16px; color: #fff; padding: 10px 20px; background-color: #ff0000; border: none; border-radius: 15px; margin: 0 20px;" runat="server" Text="Xoá sản phẩm" OnClick="btnXoaSP_Click" />
        </div>
    </form>
</body>
</html>
