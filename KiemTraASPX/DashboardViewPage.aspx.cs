using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace KiemTraASPX
{
    public partial class DashboardViewPage1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LoadTable();
        }
        private void LoadTable()
        {
            KiemTraASPXDataContext context = new KiemTraASPXDataContext();
            var product = from p in context.Products where p.Price > 50000 select p;
            int total = context.Products.Count();
            int QuantityPrice = context.Products.Count(p => p.Quantity > 5 && p.Price > 50000);
            lblTotalProduct.Text = total.ToString();
            lblQuantityPrice.Text = QuantityPrice.ToString();
            GridView1.DataSource = product.ToList();
            GridView1.DataBind();
        }
        protected void btnProductViewPage_Click(object sender, EventArgs e)
        {
            Response.Redirect("ProductViewPage.aspx");
        }
    }
}