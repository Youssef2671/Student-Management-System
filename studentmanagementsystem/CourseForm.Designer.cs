namespace studentmanagementsystem
{
    partial class CourseForm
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
            txtCourseName = new TextBox();
            txtCreditHours = new TextBox();
            btnadd = new Button();
            btndelete = new Button();
            dgvCourses = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            SuspendLayout();
            // 
            // txtCourseName
            // 
            txtCourseName.Location = new Point(114, 32);
            txtCourseName.Name = "txtCourseName";
            txtCourseName.Size = new Size(125, 27);
            txtCourseName.TabIndex = 0;
            // 
            // txtCreditHours
            // 
            txtCreditHours.Location = new Point(114, 78);
            txtCreditHours.Name = "txtCreditHours";
            txtCreditHours.Size = new Size(125, 27);
            txtCreditHours.TabIndex = 1;
            // 
            // btnadd
            // 
            btnadd.Location = new Point(283, 32);
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(94, 29);
            btnadd.TabIndex = 2;
            btnadd.Text = "add";
            btnadd.UseVisualStyleBackColor = true;
            btnadd.Click += btnadd_Click;
            // 
            // btndelete
            // 
            btndelete.Location = new Point(644, 269);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(94, 29);
            btndelete.TabIndex = 4;
            btndelete.Text = "delete";
            btndelete.UseVisualStyleBackColor = true;
            btndelete.Click += btndelete_Click;
            // 
            // dgvCourses
            // 
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourses.Location = new Point(438, 65);
            dgvCourses.Name = "dgvCourses";
            dgvCourses.RowHeadersWidth = 51;
            dgvCourses.Size = new Size(300, 188);
            dgvCourses.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 38);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 6;
            label1.Text = "CourseName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 85);
            label2.Name = "label2";
            label2.Size = new Size(88, 20);
            label2.TabIndex = 7;
            label2.Text = "CreditHours";
            // 
            // CourseForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvCourses);
            Controls.Add(btndelete);
            Controls.Add(btnadd);
            Controls.Add(txtCreditHours);
            Controls.Add(txtCourseName);
            Name = "CourseForm";
            Text = "CourseForm";
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCourseName;
        private TextBox txtCreditHours;
        private Button btnadd;
        private Button btndelete;
        private DataGridView dgvCourses;
        private Label label1;
        private Label label2;
    }
}