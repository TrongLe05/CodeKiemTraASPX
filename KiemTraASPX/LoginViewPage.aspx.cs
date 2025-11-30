using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;

namespace KiemTraASPX
{
    public partial class LoginViewPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == " ")
            {
                lblMasaage.Text = "Vui long nhap username";
                txtUsername.Focus();
            }
            else if (txtPassword.Text == " ")
            {
                lblMasaage.Text = "Vui long nhap password";
                txtPassword.Focus();
            }
            else
            {
                string username = txtUsername.Text;
                string password = MD5(txtPassword.Text);
                KiemTraASPXDataContext context = new KiemTraASPXDataContext();
                User us = context.Users.SingleOrDefault(a => a.Username == username && a.Password == password);
                if (us != null)
                {
                    Session.Add("username", username);
                    Session.Add("permission", us.Permission);
                    Response.Redirect("DashboardViewPage.aspx");
                }
                else
                {
                    lblMasaage.Text = "Username hoac matkhau khong chinh xac";
                    lblMasaage.ForeColor = System.Drawing.Color.Red;
                    //lblMasaage.Text = password;
                }
                
            }
        }

        private string MD5(string pas)
        {
            Byte[] pass = Encoding.UTF8.GetBytes(pas);
            MD5 md5 = new MD5CryptoServiceProvider();
            string strPassword = Encoding.UTF8.GetString(md5.ComputeHash(pass));
            return strPassword;
        }
    }
}