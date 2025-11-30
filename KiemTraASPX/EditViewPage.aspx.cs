using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
namespace KiemTraASPX
{
    public partial class EditViewPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                LoadPage();
            }
        }

        private void LoadPage()
        {
            KiemTraASPXDataContext context = new KiemTraASPXDataContext();
            var product = from p in context.Products select p;
            GridView1.DataSource = product;
            GridView1.DataBind();
        }
    }
}