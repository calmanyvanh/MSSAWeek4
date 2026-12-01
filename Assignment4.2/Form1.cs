/*


Design a mini learning management for Teacher Role. Allow the Teacher to login. If the User id is “Teacher” and password “Admin” allow the user to get into the system and open another form. Allow teacher to add student with following fields:

Student Id

Student name

GPA

Use any suitable generic list to save students in it.

Save the details of the student with highest GPA in a text file.

Allow teacher to delete the student.

* Write class for Student and include necessary properties in them.

**If you want more properties in Student add them as needed.

*/




namespace Assignment4._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            

        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void submit_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Teacher" && textBox2.Text == "Admin")
            {
                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password");
            }

        }

    }

}
