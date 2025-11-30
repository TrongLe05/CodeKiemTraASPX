using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace KiemTraASPX
{
    public partial class ViewProduct : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int id = 0;
            if (Request.QueryString["idp"] != null)
            {
                id = Convert.ToInt32(Request.QueryString["idp"]);
                loadData(id);
            }
        }

        private void loadData(int id)
        {
            KiemTraASPXDataContext context = new KiemTraASPXDataContext();
            Product product = context.Products.SingleOrDefault(p => p.ProductID == id);
            if (product != null)
            {
                lblTitle.Text = product.ProductName;
                lblContent.Text = product.Content;
                imgProduct.ImageUrl = "~/Image/" + product.Image;
            }
        }
    }
}