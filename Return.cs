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
    public partial class Return : Form
    {
        public Return()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mhdsa\Documents\carrent.mdf;Integrated Security=True;Connect Timeout=30");


        private void populateRent()
        {
            Con.Open();
            string Query = "select * from RentTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            RentDT.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void populateReturn()
        {
            Con.Open();
            string Query = "select * from ReturnTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            ReturnDT.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void DeleteonReturn()
        {
            int RntId;
            RntId = Convert.ToInt32(RentDT.SelectedRows[0].Cells[0].Value.ToString());
            string query = "Delete from RentTbl  where RntId=" + RntId + ";";
            Con.Open();
            SqlCommand cmd = new SqlCommand(query, Con);
            cmd.ExecuteNonQuery();
            //MessageBox.Show("Rental Deleted Successfully ");

            Con.Close();
            populateRent();
            //UpdateonRentDelete();
            txtreg.Text = "";
            txtcname.Text = "";
            RtrnDate.Text = "";
            txtkm.Text = "";
            txtrtrnkm.Text = "";
            txtfees.Text = "";
            txtdelay.Text = "";
            txtfine.Text = "";
            txttotal.Text = "";

        }

        private void label9_Click(object sender, EventArgs e)
        {
            DashBoard ds = new DashBoard();
            ds.Show();
            this.Hide();
        }

        private void label19_Click(object sender, EventArgs e)
        {
            Employees emp = new Employees();
            emp.Show();
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
        {
            Cars cr = new Cars();
            cr.Show();
            this.Hide();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            Customer cmr = new Customer();
            cmr.Show();
            this.Hide();
        }

        private void label16_Click(object sender, EventArgs e)
        {
            Rental rnt = new Rental();
            rnt.Show();
            this.Hide();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            Return rn = new Return();
            rn.Show();
            this.Hide();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Login lg = new Login();
            lg.Show();
            this.Hide();
        }

        private void RentDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //txtreg.Text = RentDT.SelectedRows[0].Cells[1].Value.ToString();
            //txtkm.Text = RentDT.SelectedRows[0].Cells[2].Value.ToString();
            //txtcname.Text = RentDT.SelectedRows[0].Cells[4].Value.ToString();
            //RtrnDate.Text = RentDT.SelectedRows[0].Cells[6].Value.ToString();
            //txtfees.Text = RentDT.SelectedRows[0].Cells[7].Value.ToString();
           
            //DateTime dt1 = RtrnDate.Value.Date;
            //DateTime dt2 = DateTime.Now;
            //TimeSpan t = dt2 - dt1;
            //int nmbrofdays = Convert.ToInt32(t.TotalDays);
            //if(nmbrofdays<=0)
            //{
            //    txtdelay.Text = "No Delay";
            //    txtfine.Text = "0";
            //}
            //else
            //{

            //    txtdelay.Text = "" + nmbrofdays;
            //    txtfine.Text = "" + (nmbrofdays * 1000);
            //}
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (txtreg.Text == "" || txtcname.Text == "" || RtrnDate.Text == "" || txtkm.Text == "" || txtrtrnkm.Text == "" || txtfees.Text == "" || txtdelay.Text == "" || txtfine.Text == "" || txttotal.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    string query = "insert into ReturnTbl values('" + txtreg.Text + "','" + txtcname.Text + "','" + RtrnDate.Text + "','" + txtfees.Text + "','" + txtkm.Text + "','" + txtrtrnkm.Text + "','" + txtdelay.Text + "','" + txtfine.Text + "','" + txttotal.Text+ "')";

                    Con.Open();
                    SqlCommand smd = new SqlCommand(query, Con);
                    smd.ExecuteNonQuery();
                    MessageBox.Show("Car Dully Returned");

                    Con.Close();
                    DeleteonReturn();
                    populateReturn();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Return_Load(object sender, EventArgs e)
        {
            populateRent();
            populateReturn();

        }

        private void ReturnDT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtreg.Text = "";
            txtcname.Text = "";
            RtrnDate.Text = "";
            txtkm.Text = "";
            txtrtrnkm.Text ="";
            txtfees.Text="";
            txtdelay.Text = "";
            txtfine.Text = "";
            txttotal.Text = "";
        }

        private void X_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void RentDT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtreg.Text = RentDT.SelectedRows[0].Cells[1].Value.ToString();
            txtkm.Text = RentDT.SelectedRows[0].Cells[2].Value.ToString();
            txtcname.Text = RentDT.SelectedRows[0].Cells[4].Value.ToString();
            RtrnDate.Text = RentDT.SelectedRows[0].Cells[6].Value.ToString();
            txtfees.Text = RentDT.SelectedRows[0].Cells[7].Value.ToString();
   
            DateTime dt1 = RtrnDate.Value.Date;
            DateTime dt2 = DateTime.Now;
            TimeSpan t = dt2 - dt1;
            int nmbrofdays = Convert.ToInt32(t.TotalDays);
            if (nmbrofdays <= 0)
            {
                txtdelay.Text = "No Delay";
                txtfine.Text = "0";
            }
            else
            {

                txtdelay.Text = "" + nmbrofdays;
                txtfine.Text = "" + (nmbrofdays * 1000);
            }
        }

        private void ReturnDT_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txttotal.Text= ((Int32.Parse(txtrtrnkm.Text) - Int32.Parse(txtkm.Text)) * Int32.Parse(txtfees.Text) + Int32.Parse(txtfine.Text)).ToString();
        }

            
    }
}
