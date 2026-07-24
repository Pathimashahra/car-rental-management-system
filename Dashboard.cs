using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace car_rental_management
{
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Rental ds = new Rental();
            ds.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Login lg = new Login();
            lg.Show();
            this.Hide();
        }

        private void label20_Click(object sender, EventArgs e)
        {
            Employees ds = new Employees();
            ds.Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Cars ds = new Cars();
            ds.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Customer ds = new Customer();
            ds.Show();
            this.Hide();
       }

        private void label9_Click(object sender, EventArgs e)
        {
            Return ds = new Return();
            ds.Show();
            this.Hide();
        }

        private void lbldashboard_Click(object sender, EventArgs e)
        {
            DashBoard ds = new DashBoard();
            ds.Show();
            this.Hide();
        }


        

        

      

        

        

        

       

       
       

    }
}
