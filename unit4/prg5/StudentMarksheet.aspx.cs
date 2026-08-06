using System;
using System.Configuration;
using System.Data.SqlClient;

namespace prg5
{
    public partial class StudentMarksheet : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudents();
            }
        }

        // Load all records in GridView
        private void LoadStudents()
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM StudentMarksheet", con);

            SqlDataReader dr = cmd.ExecuteReader();

            GridView1.DataSource = dr;
            GridView1.DataBind();

            dr.Close();
            con.Close();
        }

        // ADD
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            int total = Convert.ToInt32(txtSub1.Text)
                      + Convert.ToInt32(txtSub2.Text)
                      + Convert.ToInt32(txtSub3.Text);

            double per = total / 3.0;

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO StudentMarksheet VALUES(@r,@n,@c,@s1,@s2,@s3,@t,@p)", con);

            cmd.Parameters.AddWithValue("@r", txtRoll.Text);
            cmd.Parameters.AddWithValue("@n", txtName.Text);
            cmd.Parameters.AddWithValue("@c", txtCourse.Text);
            cmd.Parameters.AddWithValue("@s1", txtSub1.Text);
            cmd.Parameters.AddWithValue("@s2", txtSub2.Text);
            cmd.Parameters.AddWithValue("@s3", txtSub3.Text);
            cmd.Parameters.AddWithValue("@t", total);
            cmd.Parameters.AddWithValue("@p", per);

            cmd.ExecuteNonQuery();

            con.Close();

            LoadStudents();

            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = "Student Added Successfully";
        }

        // SEARCH
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM StudentMarksheet WHERE RollNo=@r", con);

            cmd.Parameters.AddWithValue("@r", txtRoll.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtName.Text = dr["StudentName"].ToString();
                txtCourse.Text = dr["Course"].ToString();
                txtSub1.Text = dr["Subject1"].ToString();
                txtSub2.Text = dr["Subject2"].ToString();
                txtSub3.Text = dr["Subject3"].ToString();

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Student Found";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Student Not Found";
            }

            dr.Close();
            con.Close();

            LoadStudents();
        }

        // UPDATE
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int total = Convert.ToInt32(txtSub1.Text)
                      + Convert.ToInt32(txtSub2.Text)
                      + Convert.ToInt32(txtSub3.Text);

            double per = total / 3.0;

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE StudentMarksheet SET StudentName=@n, Course=@c, Subject1=@s1, Subject2=@s2, Subject3=@s3, Total=@t, Percentage=@p WHERE RollNo=@r", con);

            cmd.Parameters.AddWithValue("@r", txtRoll.Text);
            cmd.Parameters.AddWithValue("@n", txtName.Text);
            cmd.Parameters.AddWithValue("@c", txtCourse.Text);
            cmd.Parameters.AddWithValue("@s1", txtSub1.Text);
            cmd.Parameters.AddWithValue("@s2", txtSub2.Text);
            cmd.Parameters.AddWithValue("@s3", txtSub3.Text);
            cmd.Parameters.AddWithValue("@t", total);
            cmd.Parameters.AddWithValue("@p", per);

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            LoadStudents();

            if (rows > 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Student Updated Successfully";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Student Not Found";
            }
        }

        // DELETE
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM StudentMarksheet WHERE RollNo=@r", con);

            cmd.Parameters.AddWithValue("@r", txtRoll.Text);

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            LoadStudents();

            if (rows > 0)
            {
                txtRoll.Text = "";
                txtName.Text = "";
                txtCourse.Text = "";
                txtSub1.Text = "";
                txtSub2.Text = "";
                txtSub3.Text = "";

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Student Deleted Successfully";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Student Not Found";
            }
        }
    }
}