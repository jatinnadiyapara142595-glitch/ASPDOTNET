using System;
using System.Configuration;
using System.Data.SqlClient;

namespace prg2
{
    public partial class StudentRegistration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string userId = txtEmail.Text;
            string password = "Stu123";

            SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["con"].ConnectionString);

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Students(Name,Email,Mobile,Course,UserId,Password) VALUES(@n,@e,@m,@c,@u,@p)", con);

            cmd.Parameters.AddWithValue("@n", txtName.Text);
            cmd.Parameters.AddWithValue("@e", txtEmail.Text);
            cmd.Parameters.AddWithValue("@m", txtMobile.Text);
            cmd.Parameters.AddWithValue("@c", txtCourse.Text);
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@p", password);

            cmd.ExecuteNonQuery();

            con.Close();

            lblMessage.Text = "Registration Successful";
            lblMessage.Text += "<br/>User ID : " + userId;
            lblMessage.Text += "<br/>Password : " + password;
        }
    }
}