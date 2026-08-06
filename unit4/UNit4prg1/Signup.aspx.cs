using System;
using System.Configuration;
using System.Data.SqlClient;

namespace prg1
{
    public partial class Signup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSignup_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["con"].ConnectionString);

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Users(Username,Email,Password) VALUES(@u,@e,@p)", con);

            cmd.Parameters.AddWithValue("@u", txtUsername.Text);
            cmd.Parameters.AddWithValue("@e", txtEmail.Text);
            cmd.Parameters.AddWithValue("@p", txtPassword.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            lblMessage.Text = "Registration Successful!";
        }
    }
}