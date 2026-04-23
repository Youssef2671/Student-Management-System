using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace studentmanagementsystem
{
    public partial class CourseForm : Form
    {
        private void LoadCourses()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM dbo.Courses";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvCourses.DataSource = dt;
            }
        }
        public CourseForm()
        {

            InitializeComponent();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "INSERT INTO dbo.Courses (CourseName, CreditHours) VALUES (@name, @hours)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", txtCourseName.Text);
                cmd.Parameters.AddWithValue("@hours", txtCreditHours.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("تم إضافة المادة بنجاح!");
                LoadCourses(); // تحديث الجدول
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count > 0)
            {
                int courseId = Convert.ToInt32(dgvCourses.SelectedRows[0].Cells["CourseId"].Value);

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "DELETE FROM dbo.Courses WHERE CourseId = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", courseId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    LoadCourses();
                }
            }
        }
    }
}
