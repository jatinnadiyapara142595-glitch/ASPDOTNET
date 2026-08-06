using System;

namespace StateDemo
{
    public partial class Default : System.Web.UI.Page
    {
        protected void btnViewState_Click(object sender, EventArgs e)
        {
            ViewState["Name"] = txtName.Text;
            lblResult.Text = "ViewState Value : " + ViewState["Name"].ToString();
        }

        protected void btnQueryString_Click(object sender, EventArgs e)
        {
            Response.Redirect("Second.aspx?Name=" + txtName.Text);
        }
    }
}