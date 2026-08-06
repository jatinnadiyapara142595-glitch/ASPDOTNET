using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace prg4
{
    public partial class Employee : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
            }
        }

        // Display all employees in GridView
        private void LoadEmployees()
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Employee", con);

            SqlDataReader dr = cmd.ExecuteReader();

            GridView1.DataSource = dr;
            GridView1.DataBind();

            dr.Close();
            con.Close();
        }

        // ADD
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Employee VALUES(@i,@n,@d,@des,@s)", con);

            cmd.Parameters.AddWithValue("@i", txtId.Text);
            cmd.Parameters.AddWithValue("@n", txtName.Text);
            cmd.Parameters.AddWithValue("@d", txtDepartment.Text);
            cmd.Parameters.AddWithValue("@des", txtDesignation.Text);
            cmd.Parameters.AddWithValue("@s", txtSalary.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            LoadEmployees();

            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = "Employee Added Successfully";
        }

        // SEARCH
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Employee WHERE EmpId=@i", con);

            cmd.Parameters.AddWithValue("@i", txtId.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtName.Text = dr["EmpName"].ToString();
                txtDepartment.Text = dr["Department"].ToString();
                txtDesignation.Text = dr["Designation"].ToString();
                txtSalary.Text = dr["Salary"].ToString();

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Employee Found";
            }
            else
            {
                txtName.Text = "";
                txtDepartment.Text = "";
                txtDesignation.Text = "";
                txtSalary.Text = "";

                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Employee Not Found";
            }

            dr.Close();
            con.Close();

            LoadEmployees();
        }

        // UPDATE
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Employee SET EmpName=@n, Department=@d, Designation=@des, Salary=@s WHERE EmpId=@i", con);

            cmd.Parameters.AddWithValue("@i", txtId.Text);
            cmd.Parameters.AddWithValue("@n", txtName.Text);
            cmd.Parameters.AddWithValue("@d", txtDepartment.Text);
            cmd.Parameters.AddWithValue("@des", txtDesignation.Text);
            cmd.Parameters.AddWithValue("@s", txtSalary.Text);

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            LoadEmployees();

            if (rows > 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Employee Updated Successfully";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Employee ID Not Found";
            }
        }

        // DELETE
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Employee WHERE EmpId=@i", con);

            cmd.Parameters.AddWithValue("@i", txtId.Text);

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            LoadEmployees();

            if (rows > 0)
            {
                txtId.Text = "";
                txtName.Text = "";
                txtDepartment.Text = "";
                txtDesignation.Text = "";
                txtSalary.Text = "";

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Employee Deleted Successfully";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Employee ID Not Found";
            }
        }
    }
}