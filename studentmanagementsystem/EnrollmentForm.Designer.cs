namespace studentmanagementsystem
{
    partial class EnrollmentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbStudents = new ComboBox();
            cmbCourses = new ComboBox();
            txtGrade = new TextBox();
            btnEnroll = new Button();
            dgvEnrollments = new DataGridView();
            btnCalculateGPA = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).BeginInit();
            SuspendLayout();
            // 
            // cmbStudents
            // 
            cmbStudents.FormattingEnabled = true;
            cmbStudents.Location = new Point(12, 41);
            cmbStudents.Name = "cmbStudents";
            cmbStudents.Size = new Size(151, 28);
            cmbStudents.TabIndex = 0;
            // 
            // cmbCourses
            // 
            cmbCourses.FormattingEnabled = true;
            cmbCourses.Location = new Point(12, 84);
            cmbCourses.Name = "cmbCourses";
            cmbCourses.Size = new Size(151, 28);
            cmbCourses.TabIndex = 1;
            // 
            // txtGrade
            // 
            txtGrade.Location = new Point(12, 136);
            txtGrade.Name = "txtGrade";
            txtGrade.Size = new Size(151, 27);
            txtGrade.TabIndex = 2;
            // 
            // btnEnroll
            // 
            btnEnroll.Location = new Point(12, 207);
            btnEnroll.Name = "btnEnroll";
            btnEnroll.Size = new Size(151, 29);
            btnEnroll.TabIndex = 3;
            btnEnroll.Text = "Enroll";
            btnEnroll.UseVisualStyleBackColor = true;
            btnEnroll.Click += btnEnroll_Click_1;
            // 
            // dgvEnrollments
            // 
            dgvEnrollments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEnrollments.Location = new Point(446, 32);
            dgvEnrollments.Name = "dgvEnrollments";
            dgvEnrollments.RowHeadersWidth = 51;
            dgvEnrollments.Size = new Size(300, 188);
            dgvEnrollments.TabIndex = 4;
            // 
            // btnCalculateGPA
            // 
            btnCalculateGPA.Location = new Point(12, 255);
            btnCalculateGPA.Name = "btnCalculateGPA";
            btnCalculateGPA.Size = new Size(151, 29);
            btnCalculateGPA.TabIndex = 5;
            btnCalculateGPA.Text = "calcoulate gpa";
            btnCalculateGPA.UseVisualStyleBackColor = true;
            btnCalculateGPA.Click += btnCalculateGPA_Click;
            // 
            // EnrollmentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCalculateGPA);
            Controls.Add(dgvEnrollments);
            Controls.Add(btnEnroll);
            Controls.Add(txtGrade);
            Controls.Add(cmbCourses);
            Controls.Add(cmbStudents);
            Name = "EnrollmentForm";
            Text = "EnrollmentForm";
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbStudents;
        private ComboBox cmbCourses;
        private TextBox txtGrade;
        private Button btnEnroll;
        private DataGridView dgvEnrollments;
        private Button btnCalculateGPA;
    }
}