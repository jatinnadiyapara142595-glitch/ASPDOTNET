using System;

namespace StateDemo
{
    public partial class Second : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblName.Text = "QueryString Value : " + Request.QueryString["Name"];
        }
    }
}