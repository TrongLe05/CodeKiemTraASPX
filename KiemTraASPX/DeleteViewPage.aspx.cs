using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace KiemTraASPX
{
    public partial class DeleteViewPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            loadProducts();
        }

        private void loadProducts()
        {
            KiemTraASPXDataContext context = new KiemTraASPXDataContext();
            var products = from p in context.Products select p;
            GridView1.DataSource = products.ToList();
            GridView1.DataBind();
        }
        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            //int ID = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
            int ID = Convert.ToInt32(e.Keys[0].ToString());
            if (DeleteProduct(ID)) loadProducts();
        }

        private Boolean DeleteProduct(int productId)
        {
            try
            {
                KiemTraASPXDataContext context = new KiemTraASPXDataContext();
                Product product = context.Products.SingleOrDefault(p => p.ProductID == productId);
                if (product == null) return false;
                context.Products.DeleteOnSubmit(product);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
            
        }
    }
}