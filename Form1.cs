using Oracle.ManagedDataAccess.Client;

namespace menustripproject
{
    public partial class Form1 : Form
    {
        string connectionstring = "User Id = system; Password = it4;Data Source = localhost:1521;";

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;
            try
            {
                OracleConnection con = new OracleConnection(connectionstring);
                con.Open();
                string insertquery = $@"insert into login (username,password) values ('{username}','{password}')";
                OracleCommand cmd = new OracleCommand(insertquery, con);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Data Inserted");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
