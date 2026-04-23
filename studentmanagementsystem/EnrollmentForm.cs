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
    public partial class EnrollmentForm : Form
    {
        public EnrollmentForm()
        {
            InitializeComponent();
            FillComboBoxes(); // دالة سحب الطلاب والمواد
            LoadEnrollments();

        }


        // 1. دالة سحب الأسماء من الداتا بيز للـ ComboBox
        private void FillComboBoxes()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                // سحب الطلاب
                SqlDataAdapter daStudents = new SqlDataAdapter("SELECT StudentId, Name FROM Students", conn);
                DataTable dtStudents = new DataTable();
                daStudents.Fill(dtStudents);
                cmbStudents.DataSource = dtStudents;
                cmbStudents.DisplayMember = "Name";    // الاسم اللي هيظهر لليوزر
                cmbStudents.ValueMember = "StudentId"; // الـ ID اللي هيتخزن في الداتا بيز

                // سحب المواد
                SqlDataAdapter daCourses = new SqlDataAdapter("SELECT CourseId, CourseName FROM Courses", conn);
                DataTable dtCourses = new DataTable();
                daCourses.Fill(dtCourses);
                cmbCourses.DataSource = dtCourses;
                cmbCourses.DisplayMember = "CourseName";
                cmbCourses.ValueMember = "CourseId";
            }
        }

        // 2. دالة العرض باستخدام JOIN (دي اللي هتبهر الدكتور)
        private void LoadEnrollments()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                // جملة JOIN عشان نجيب الأسامي بدل الـ IDs
                string query = @"SELECT e.EnrollmentId, s.Name AS [Student Name], c.CourseName AS [Course], e.Grade 
                         FROM Enrollments e
                         JOIN Students s ON e.StudentId = s.StudentId
                         JOIN Courses c ON e.CourseId = c.CourseId";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvEnrollments.DataSource = dt;
            }
        }
        private void btnEnroll_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "INSERT INTO Enrollments (StudentId, CourseId, Grade) VALUES (@sId, @cId, @grade)";
                SqlCommand cmd = new SqlCommand(query, conn);

                // بناخد القيمة المختارة من الـ ComboBox
                cmd.Parameters.AddWithValue("@sId", cmbStudents.SelectedValue);
                cmd.Parameters.AddWithValue("@cId", cmbCourses.SelectedValue);
                cmd.Parameters.AddWithValue("@grade", txtGrade.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("تم التسجيل بنجاح!");
                LoadEnrollments(); // تحديث الجدول فوراً
            }
        }

        private void btnEnroll_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "INSERT INTO Enrollments (StudentId, CourseId, Grade) VALUES (@sId, @cId, @grade)";
                SqlCommand cmd = new SqlCommand(query, conn);

                // هنا بناخد الـ SelectedValue اللي هو الـ ID
                cmd.Parameters.AddWithValue("@sId", cmbStudents.SelectedValue);
                cmd.Parameters.AddWithValue("@cId", cmbCourses.SelectedValue);
                cmd.Parameters.AddWithValue("@grade", txtGrade.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("تم تسجيل الطالب في المادة!");
                LoadEnrollments(); // دالة العرض العادية
            }
        }

        private void btnCalculateGPA_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                // جملة SQL عبقرية بتعمل JOIN وتحسب المعدل للطالب المختار حالياً
                string query = @"
            SELECT SUM(e.Grade * c.CreditHours) / SUM(c.CreditHours) as GPA
            FROM Enrollments e
            JOIN Courses c ON e.CourseId = c.CourseId
            WHERE e.StudentId = @sId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@sId", cmbStudents.SelectedValue);

                conn.Open();
                object result = cmd.ExecuteScalar(); // بنستخدم دي لما نكون مستنيين رقم واحد بس
                conn.Close();

                if (result != DBNull.Value && result != null)
                {
                    double gpa = Convert.ToDouble(result);
                    MessageBox.Show($"المعدل التراكمي للطالب {cmbStudents.Text} هو: {gpa:F2}");
                }
                else
                {
                    MessageBox.Show("هذا الطالب لم يسجل في أي مواد بعد.");
                }
            }
        }
    }
}
