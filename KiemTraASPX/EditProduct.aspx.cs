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
    public partial class EditProduct : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    Session.Add("id", Request.QueryString["id"]);
                    LoadPage();
                }
            }  
        }
        private void LoadPage()
        {
            KiemTraASPXDataContext context = new KiemTraASPXDataContext();
            int id = Convert.ToInt32(Session["id"]);
            Product product = context.Products.SingleOrDefault(p => p.ProductID == id);
            if (product != null)
            {
                txtProductName.Text = product.ProductName;
                txtPrice.Text = product.Price.ToString();
                txtQuantity.Text = product.Quantity.ToString();
                edtContent.Text = product.Content;
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtProductName.Text = "";
            txtPrice.Text = "";
            txtQuantity.Text = "";
            edtContent.Text = "";
        }
        protected void saveUpload()
        {
            string[] pmr = new string[] { ".jpg", ".png", ".jpeg" };
            if (fuImage.HasFile)
            {
                if (!pmr.Contains(Path.GetExtension(fuImage.FileName)))
                {
                    lblMassage.Text = "Dinh dang file khong phu hop";
                    return;
                }
                //string path = Server.MapPath("~/Images/" + fuHinhAnh.FileName);
                string path = Server.MapPath("~/Image/" + fuImage.FileName);
                fuImage.SaveAs(path);
            }
            else
            {
                lblMassage.Text = "Vui long chon file";
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                KiemTraASPXDataContext context = new KiemTraASPXDataContext();
                int id = Convert.ToInt32(Session["id"]);
                Product product = context.Products.SingleOrDefault(p => p.ProductID == id);
                if (product != null)
                {
                    product.ProductName = txtProductName.Text;
                    product.Price = Convert.ToDecimal(txtPrice.Text);
                    product.Quantity = Convert.ToInt32(txtQuantity.Text);
                    product.Content = edtContent.Text;
                    product.Image = fuImage.FileName;
                    saveUpload();
                    context.SubmitChanges();
                    lblMassage.Text = "Cập nhật sản phẩm thành công!";
                }
            }
            catch (Exception ex)
            {
                lblMassage.Text = ex.Message;
            }
        }
    }
}