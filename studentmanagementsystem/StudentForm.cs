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
using System.Xml.Linq;

namespace studentmanagementsystem
{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
            LoadStudents();
        }

        // تأكد إنك كاتب دي جوه الكلاس
        private void LoadStudents()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM dbo.Students";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvStudents.DataSource = dt;
            }

        }




        private void StudentForm_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                // جملة SQL عادية جداً الدكتور هيحب يشوفها
                string query = "SELECT * FROM Students";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvStudents.DataSource = dt; // dgvStudents هو اسم الجدول عندك
            }

        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                // جملة SQL للإضافة باستخدام Parameters عشان الأمان ومنع الـ SQL Injection
                string query = "INSERT INTO dbo.Students (Name, Email, Phone) VALUES (@name, @email, @phone)";
                SqlCommand cmd = new SqlCommand(query, conn);

                // ربط الـ TextBoxes بالـ Parameters في جملة الـ SQL
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text);

                conn.Open();
                cmd.ExecuteNonQuery(); // تنفيذ الأمر في SQL Server
                conn.Close();

                MessageBox.Show("student added successfully");

                LoadStudents(); // تحديث الجدول عشان تشوف الطالب الجديد فوراً
            }
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                // استخدام LIKE للبحث بجزء من الاسم
                string query = "SELECT * FROM Students WHERE Name LIKE @name";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@name", "%" + txtSearch.Text + "%");

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvStudents.DataSource = dt;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                // بناخد الـ ID بتاع الطالب اللي اخترناه من الجدول
                int studentId = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells["StudentId"].Value);

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "DELETE FROM Students WHERE StudentId = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", studentId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("student deleted successfully");
                    LoadStudents(); // تحديث الجدول
                }
            }
            else
            {
                MessageBox.Show("Please select a complete row to delete");
            }
        }
    }
}

