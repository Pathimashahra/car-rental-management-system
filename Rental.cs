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
    public partial class Rental : Form
    {
        public Rental()
        {
            InitializeComponent();
            Populate();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mhdsa\Documents\carrent.mdf;Integrated Security=True;Connect Timeout=30");



        private void fillCustomer()
        {
            Con.Open();
            string query = "Select CustomerId from CustTbl ";
            SqlCommand smd = new SqlCommand(query, Con);
            SqlDataReader sdr;
            sdr = smd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("CustomerId", typeof(int));
            dt.Load(sdr);
            txtcustid.ValueMember = "CustomerId";
            txtcustid.DataSource = dt;
            Con.Close();
        }
        private void Fillcombo()
        {
            Con.Open();
            string query = "select  RegNo from CarTbl Where Available='" + "Yes" + "'";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("RegNo", typeof(string));
            dt.Load(rdr);
            txtreg.ValueMember = "RegNo";
            txtreg.DataSource = dt;
            Con.Close();
        }
        private void FatchCustomerName()
        {
            Con.Open();
            string query = "select * from CustTbl where CustomerId ='" +txtcustid.SelectedValue.ToString()+ "'";
            SqlCommand smd = new SqlCommand(query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(smd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                txtcustname.Text = dr["Customer_Name"].ToString();
            }
            Con.Close();
        }
        private void FillKm()
        {
            Con.Open();
            string query = "Select RegNo from CarTbl ";
            SqlCommand smd = new SqlCommand(query, Con);
            SqlDataReader sdr;
            sdr = smd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("RegNo", typeof(string));
            dt.Load(sdr);
            txtreg.ValueMember = "RegNo";
            txtreg.DataSource = dt;
            Con.Close();
        }
        private void FatchKm()
        {
            Con.Open(); 
            string query = "select * from CarTbl where RegNo ='" + txtreg.SelectedValue.ToString()+ "'";
            SqlCommand smd = new SqlCommand(query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(smd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                txtkm.Text = dr["Km"].ToString();
                txtfees.Text = dr["Fees"].ToString();
            }
            Con.Close();
        }
        private void Populate()
        {
            Con.Open();
            string query = "select * from RentTbl";
            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            RentDT.DataSource = ds.Tables[0];
            Con.Close();
        }
        
        private void UpdateonRent()
        {
            Con.Open();
            string query = "update CarTbl set Available='" + "No" + "'  where RegNo='" + txtreg.SelectedValue.ToString()+ "';";

            SqlCommand smd = new SqlCommand(query, Con);
            smd.ExecuteNonQuery();
            //MessageBox.Show("Successfully Updated");
            Con.Close();
        }
        private void UpdateonRentDelete()
        {
            Con.Open();
            string query = "update CarTbl set Available='" + "Yes" + "'  where RegNo ='" + txtreg.SelectedValue.ToString() + "';";

            SqlCommand smd = new SqlCommand(query, Con);
            smd.ExecuteNonQuery();
           // MessageBox.Show("Successfully Updated");
            Con.Close();
        }
       
        private void X_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label14_Click(object sender, EventArgs e)
        {
            Login lg = new Login();
            lg.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Return rn = new Return();
            rn.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            DashBoard ds = new DashBoard();
            ds.Show();
            this.Hide();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Employees emp = new Employees();
            emp.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Customer cs = new Customer();
            cs.Show();
            this.Hide();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            Cars cr = new Cars();
            cr.Show();
            this.Hide();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            Rental rnt = new Rental();
            rnt.Show();
            this.Hide();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (txtreg.SelectedIndex == -1 || txtkm.Text == "" || txtcustid.SelectedIndex ==-1|| txtcustname.Text == "" || Rntdate.Text == "" || Rtrndate.Text == ""||txtfees.Text =="")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    string query ="Insert Into RentTbl values('"+txtreg.SelectedValue.ToString()+"','"+txtkm.Text+"','"+txtcustid.SelectedValue.ToString()+"','"+txtcustname.Text+"','"+Rntdate.Value.Date+"','"+Rtrndate.Value.Date+"',"+txtfees.Text+")";
                    Con.Open();
                    SqlCommand smd = new SqlCommand(query,Con);
                    smd.ExecuteNonQuery();
                    MessageBox.Show("Car Successfully Rented");

                    Con.Close();
                    UpdateonRent();
                    Populate();
                   

                }
                catch(Exception myex)
                {
                    MessageBox.Show(myex.Message);
                }
            }
        }

        private void Rental_Load(object sender, EventArgs e)
        {
            fillCustomer();
            Fillcombo();
            FillKm();
            Populate();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtreg.Text="";
            txtkm.Text = "";
            txtcustid.Text = "";
            txtcustname.Text = "";
            Rntdate.Text = "";
            Rtrndate.Text = "";
            txtfees.Text = "";
        }

        

        private void RegNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            FatchKm();
        }

        private void CustId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            FatchCustomerName();
        }

        private void Panel1_paint(object sender, PaintEventArgs e)
        {

        }

        private void RentDT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


    }
}
