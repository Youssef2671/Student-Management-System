namespace studentmanagementsystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnManageStudents_Click(object sender, EventArgs e)
        {
            StudentForm f = new StudentForm();
            f.Show();
        }

        private void btnManagecourse_Click(object sender, EventArgs e)
        {
            CourseForm cf = new CourseForm();
            cf.Show();
        }

        private void btnManageEnrollments_Click(object sender, EventArgs e)
        {
            EnrollmentForm ef = new EnrollmentForm();
            ef.Show();
        }
    }
}
