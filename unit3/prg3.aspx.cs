using System;

namespace unit3
{
    public partial class Default : System.Web.UI.Page
    {
        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Cookie
            Response.Cookies["UserName"].Value = txtName.Text;
            Response.Cookies["UserName"].Expires = DateTime.Now.AddDays(1);

            // Session
            Session["User"] = txtName.Text;

            // Application
            Application["User"] = txtName.Text;

            // Display Values
            lblCookie.Text = "Cookie : " + Request.Cookies["UserName"].Value;
            lblSession.Text = "Session : " + Session["User"].ToString();
            lblApplication.Text = "Application : " + Application["User"].ToString();
        }
    }
}