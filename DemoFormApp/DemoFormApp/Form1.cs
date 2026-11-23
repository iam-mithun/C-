using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoFormApp
{
    public partial class mainWindow : Form
    {
        public mainWindow()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        static string constr = "Data Source=localhost;Initial Catalog=DemoFormDB;Integrated Security=True;Encrypt=False";

        private void changeColor_Click(object sender, EventArgs e)
        {


            SqlConnection conn = new SqlConnection(constr);
            {
                
                conn.Open();

                string name = getName.Text;
                string password = getPassword.Text;
                string regNo = getRegNo.Text;

                


                if(name == "" || password == "" || regNo == "")
                {
                    MessageBox.Show("Please Fill the Details!");
                    return;
                }


                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM FormDB WHERE regNo = @regNo", conn);

                cmd1.Parameters.AddWithValue("@regNo", regNo);

                int count = (int)cmd1.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Register Number already exist",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                SqlCommand cmd2 = new SqlCommand("INSERT INTO FormDB VALUES (@name,@password,@regNo)", conn);
                cmd2.Parameters.AddWithValue("@name", name);
                cmd2.Parameters.AddWithValue("@password", password);
                cmd2.Parameters.AddWithValue("@regNo", regNo);

                cmd2.ExecuteNonQuery();

                

                getName.Text = "";
                getPassword.Text = "";
                getRegNo.Text = "";

                submit.ForeColor = Color.Black;
                submit.BackColor = Color.Pink;

                conn.Close();

                Form2 form2 = new Form2();
                form2.Show();
            }

        }

        private void getName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
