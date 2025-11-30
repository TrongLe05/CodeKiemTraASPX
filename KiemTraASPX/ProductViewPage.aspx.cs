using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
namespace KiemTraASPX
{
    public partial class DashboardViewPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ShowPage();

        }

        public void ShowPage()
        {
            KiemTraASPXDataContext context = new KiemTraASPXDataContext();
            var products = from p in context.Products.OrderBy(p => p.ProductID).Take(10)
                           select p;
            //GridView1.DataSource = products.ToList();
            //GridView1.PageSize = 10;
            //GridView1.AllowPaging = true;
            //GridView1.PageIndex = index;
            //GridView1.DataBind();
            DataList1.DataSource = products; // Thay bằng method lấy dữ liệu của bạn
            DataList1.DataBind();
        }

        protected void btnThemSP_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddViewPage.aspx");
        }

        protected void btnSuaSP_Click(object sender, EventArgs e)
        {
            Response.Redirect("EditViewPage.aspx");
        }

        protected void btnXoaSP_Click(object sender, EventArgs e)
        {
            Response.Redirect("DeleteViewPage.aspx");
        }
    }
}