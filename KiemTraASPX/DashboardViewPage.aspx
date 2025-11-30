<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashboardViewPage.aspx.cs" Inherits="KiemTraASPX.DashboardViewPage1" %>

<%@ Register assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" namespace="System.Web.UI.DataVisualization.Charting" tagprefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Dashboard View Page</h1>
        </div>
        <div>
            <p>Số lượng sản phẩm hiện tại: <asp:Label ID="lblTotalProduct" runat="server" Text=""></asp:Label></p>
            <p>Số lượng sản phẩm có Quantity > 5 và Price > 50.00: <asp:Label ID="lblQuantityPrice" runat="server" Text=""></asp:Label></p>
        </div>
        <div>
            <p>Danh sách sản phẩm có giá hơn 50.000</p>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ProductName" HeaderText="ProductName" />
                    <asp:BoundField DataField="Price" HeaderText="Price" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                </Columns>
            </asp:GridView>
        </div>
        <p>
        <asp:Button ID="btnProductViewPage" runat="server" Text="Product View Page" OnClick="btnProductViewPage_Click" />
        </p>
    </form>
</body>
</html>
