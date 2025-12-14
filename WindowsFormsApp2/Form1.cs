using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        string Constr = @"Data Source=DESKTOP-OTEDRSM\SQLEXPRESS01;Initial Catalog=loginfrm;Integrated Security=True;Encrypt=False";


        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            if(username =="" || password=="")
            {
                MessageBox.Show("please enter the user name and password", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            try
            {
                using(SqlConnection con = new SqlConnection(Constr))
                {
                    string query = "select count(*) from users where username =@u and pass=@p";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    con.Open();

                    int count = (int)cmd.ExecuteScalar();
                    con.Close();
                    if(count == 1)
                    {
                        MessageBox.Show("Login Successfully");
                    }
                    else
                    {
                        MessageBox.Show("Invalid user", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);


                    }


                }
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
