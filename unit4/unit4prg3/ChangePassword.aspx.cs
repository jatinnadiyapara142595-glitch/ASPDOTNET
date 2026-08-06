using System;
using System.Configuration;
using System.Data.SqlClient;

namespace prg2
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnChange_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["con"].ConnectionString);

            con.Open();

            // Check User ID and Current Password
            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Students WHERE UserId=@u AND Password=@p", con);

            cmd.Parameters.AddWithValue("@u", txtUserId.Text);
            cmd.Parameters.AddWithValue("@p", txtOldPassword.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                dr.Close();

                SqlCommand cmd2 = new SqlCommand(
                    "UPDATE Students SET Password=@newpass WHERE UserId=@u", con);

                cmd2.Parameters.AddWithValue("@newpass", txtNewPassword.Text);
                cmd2.Parameters.AddWithValue("@u", txtUserId.Text);

                cmd2.ExecuteNonQuery();

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Password Changed Successfully";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Invalid User ID or Password";
            }

            con.Close();
        }
    }
}