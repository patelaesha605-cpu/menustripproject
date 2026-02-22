using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace menustripproject
{
    public partial class Form2 : Form
    {
        string connectionstring = "User Id = system; Password = it4;Data Source = localhost:1521;";

        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fname = textBox1.Text;
            string email = textBox2.Text;
            string mobile = textBox3.Text;
            string username = textBox4.Text;
            string password = textBox5.Text;
            string confpassword = textBox6.Text;
            try
            {
                OracleConnection con = new OracleConnection(connectionstring);
                con.Open();
                string insertquery = $@"insert into register(fname,email,mobile,username,password,confpassword) values ('{fname}','{email}','{mobile}','{username}','{password}','{confpassword}')";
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
