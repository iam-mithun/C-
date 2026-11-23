using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;


namespace DemoFormApp
{
    public partial class Form2 : Form
    {
        public Form2()
        {            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=localhost;Initial Catalog=DemoFormDB;Integrated Security=True;Encrypt=False");

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM FormDB", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataView.ReadOnly = true;
            dataView.DataSource = dt;

            dataView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            


        }

        private void dataView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void update_Click(object sender, EventArgs e)
        {
            
        }
    }
}
