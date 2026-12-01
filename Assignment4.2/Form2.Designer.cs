namespace Assignment4._2
{
    partial class Form2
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            studentid = new Label();
            studentname = new Label();
            gpa = new Label();
            add = new Button();
            delete = new Button();
            printstar = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(478, 110);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(478, 204);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(478, 302);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 2;
            // 
            // studentid
            // 
            studentid.AutoSize = true;
            studentid.Location = new Point(478, 92);
            studentid.Name = "studentid";
            studentid.Size = new Size(61, 15);
            studentid.TabIndex = 3;
            studentid.Text = "Student Id";
            // 
            // studentname
            // 
            studentname.AutoSize = true;
            studentname.Location = new Point(478, 186);
            studentname.Name = "studentname";
            studentname.Size = new Size(83, 15);
            studentname.TabIndex = 4;
            studentname.Text = "Student Name";
            // 
            // gpa
            // 
            gpa.AutoSize = true;
            gpa.Location = new Point(478, 284);
            gpa.Name = "gpa";
            gpa.Size = new Size(29, 15);
            gpa.TabIndex = 5;
            gpa.Text = "GPA";
            // 
            // add
            // 
            add.Location = new Point(653, 119);
            add.Name = "add";
            add.Size = new Size(75, 23);
            add.TabIndex = 6;
            add.Text = "add";
            add.UseVisualStyleBackColor = true;
            add.Click += add_Click;
            // 
            // delete
            // 
            delete.Location = new Point(653, 204);
            delete.Name = "delete";
            delete.Size = new Size(75, 23);
            delete.TabIndex = 7;
            delete.Text = "delete";
            delete.UseVisualStyleBackColor = true;
            delete.Click += delete_Click;
            // 
            // printstar
            // 
            printstar.Location = new Point(641, 302);
            printstar.Name = "printstar";
            printstar.Size = new Size(102, 23);
            printstar.TabIndex = 8;
            printstar.Text = "top student";
            printstar.UseVisualStyleBackColor = true;
            printstar.Click += printstar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(377, 430);
            dataGridView1.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(623, 230);
            label1.Name = "label1";
            label1.Size = new Size(138, 15);
            label1.TabIndex = 10;
            label1.Text = "Type Student Id to delete";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(813, 454);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(printstar);
            Controls.Add(delete);
            Controls.Add(add);
            Controls.Add(gpa);
            Controls.Add(studentname);
            Controls.Add(studentid);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label studentid;
        private Label studentname;
        private Label gpa;
        private Button add;
        private Button delete;
        private Button printstar;
        private DataGridView dataGridView1;
        private Label label1;
    }
}