namespace practical3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a course.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string selectedCourse = comboBox1.SelectedItem.ToString();

            MessageBox.Show("You Selected: " + selectedCourse, 
                "Selected Course", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
