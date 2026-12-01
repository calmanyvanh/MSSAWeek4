using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Assignment4._2
{
    public partial class Form2 : Form
    {
        List<Student> students = new List<Student>();




        public Form2()
        {
            InitializeComponent();
            dataGridView1.DataSource = students;
        }

        private void printstar_Click(object sender, EventArgs e)
        {
            string path = "C:\\Users\\calma\\source\\repos\\Assignment4.2\\students.txt";
            using (StreamWriter sw = new StreamWriter(path))

            {

                Student s = new Student();
                s.GPA = 0.0;
                foreach (Student student in students)
                {
                    if (student.GPA > s.GPA)
                    {
                        s = student;
                    }
                }
                sw.WriteLine($"{s.IdNumber},{s.Name},{s.GPA}");

                MessageBox.Show("The student with the highest GPA has been printed to a txt file.", "Print Success", MessageBoxButtons.OK);
                
            }



        }

        private void add_Click(object sender, EventArgs e)
        {
            
            Student s = new Student();
            s.IdNumber = int.Parse(textBox1.Text);
            s.Name = textBox2.Text;
            s.GPA = double.Parse(textBox3.Text);
            students.Add(s);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = students;
        }

        private void delete_Click(object sender, EventArgs e)
        {
            foreach (Student student in students)
            {
                if (student.IdNumber == int.Parse(textBox1.Text))
                {
                    students.Remove(student);
                    break;
                }
            }
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = students;
        }

    }

}
