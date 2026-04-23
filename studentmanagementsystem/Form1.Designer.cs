namespace studentmanagementsystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnManageStudents = new Button();
            btnManagecourse = new Button();
            btnManageEnrollments = new Button();
            SuspendLayout();
            // 
            // btnManageStudents
            // 
            btnManageStudents.Location = new Point(304, 279);
            btnManageStudents.Name = "btnManageStudents";
            btnManageStudents.Size = new Size(201, 29);
            btnManageStudents.TabIndex = 0;
            btnManageStudents.Text = "student management";
            btnManageStudents.UseVisualStyleBackColor = true;
            btnManageStudents.Click += btnManageStudents_Click;
            // 
            // btnManagecourse
            // 
            btnManagecourse.Location = new Point(304, 200);
            btnManagecourse.Name = "btnManagecourse";
            btnManagecourse.Size = new Size(201, 29);
            btnManagecourse.TabIndex = 1;
            btnManagecourse.Text = " courses management";
            btnManagecourse.UseVisualStyleBackColor = true;
            btnManagecourse.Click += btnManagecourse_Click;
            // 
            // btnManageEnrollments
            // 
            btnManageEnrollments.Location = new Point(304, 137);
            btnManageEnrollments.Name = "btnManageEnrollments";
            btnManageEnrollments.Size = new Size(201, 29);
            btnManageEnrollments.TabIndex = 2;
            btnManageEnrollments.Text = "Enrollments";
            btnManageEnrollments.UseVisualStyleBackColor = true;
            btnManageEnrollments.Click += btnManageEnrollments_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnManageEnrollments);
            Controls.Add(btnManagecourse);
            Controls.Add(btnManageStudents);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnManageStudents;
        private Button btnManagecourse;
        private Button btnManageEnrollments;
    }
}
