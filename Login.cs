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

namespace car_rental_management
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Reset()
        {
            txtusername.Text = "";
            txtpassword.Text = "";
        }
        //SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\mhdsa\Documents\CARRENTMDB.mdf;Integrated Security=True;Connect Timeout=30");
        
        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void X_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
        private void loginbtn_Click(object sender, EventArgs e)
        {
           
            //Con.Open();
            //SqlDataAdapter sda = new SqlDataAdapter("select count (*) from EmployeeTbl where Name = '" + txtusername.Text + "'and Password ='" + txtpassword.Text + "'", Con);
            //DataTable dt = new DataTable();
            //sda.Fill(dt);
            //if (dt.Rows[0][0].ToString() == "1")
            //{
            //    DashBoard ds = new DashBoard();
            //    ds.Show();
            //    this.Hide();
            //}
            //else
            //{
            //    MessageBox.Show("wrong Employee Name or password");
            //}
            //Con.Close();
            String Name =Convert.ToString( txtusername.Text);
            String Password = Convert.ToString(txtpassword.Text);
            if(Name =="employee" && Password == "6474")
            {
                MessageBox.Show("Welcome To Car Rental","Greeting",MessageBoxButtons.OK,MessageBoxIcon.Information);

                DashBoard db = new DashBoard();
                db.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("UserName or Password Incorrect", "Greeting", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Reset();
        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
    }
}
