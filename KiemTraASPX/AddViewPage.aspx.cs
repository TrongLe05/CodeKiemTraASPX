using DataAccess;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace KiemTraASPX
{
    public partial class AddViewPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void saveUpload()
        {
            string[] pmr = new string[] {".jpg", ".png", ".jpeg" };
            if (fuHinhAnh.HasFile)
            {
                if (!pmr.Contains(Path.GetExtension(fuHinhAnh.FileName)))
                {
                    lblMassage.Text = "Dinh dang file khong phu hop";
                    return;
                }
                //string path = Server.MapPath("~/Images/" + fuHinhAnh.FileName);
                string path = Server.MapPath("~/Image/" + fuHinhAnh.FileName);
                fuHinhAnh.SaveAs(path);
            }
            else
            {
                lblMassage.Text = "Vui long chon file";
            }
        }
        protected void btnThem_Click(object sender, EventArgs e)
        {
            KiemTraASPXDataContext context = new KiemTraASPXDataContext();
            Product product = new Product();
            try {
                product.ProductID = (from p in context.Products select p.ProductID).Max() + 1;
                product.ProductName = txtTenHangHoa.Text;
                product.Price = decimal.Parse(txtGia.Text);
                product.Quantity = int.Parse(txtSoLuong.Text);
                product.Content = editorMota.Text;
                product.Image = fuHinhAnh.FileName;
                context.Products.InsertOnSubmit(product);
                context.SubmitChanges();
                saveUpload();
                lblMassage.Text = "Thêm hàng hoá thành công!";
                btnXoa_Click(null, null);
            }
            catch (Exception ex)
            {
                lblMassage.Text = ex.Message;
            }
        }

        protected void btnXoa_Click(object sender, EventArgs e)
        {
            txtTenHangHoa.Text = "";
            txtSoLuong.Text = "";
            txtGia.Text = "";
            editorMota.Text = "";
        }
    }
}