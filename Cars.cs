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
    public partial class Cars : Form
    {
        public Cars()
        {
            InitializeComponent();
            populate();
        }
        
        private void populate()
        {
            Con.Open();
            string query = "select * from CarTbl";
            SqlDataAdapter da = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            CarDT.DataSource = ds.Tables[0];
            Con.Close();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mhdsa\Documents\carrent.mdf;Integrated Security=True;Connect Timeout=30");


        private void btnadd_Click(object sender, EventArgs e)
        {
            if(txtRegNo.Text == "" || txtBrand.SelectedIndex == -1 || txtAvailable.SelectedIndex == -1 || txtKm.Text == "" || txtColor.Text == "" || txtFees.Text =="")
            {
                MessageBox.Show("Missing information");
            }
            else
            {
                try
                {
                     string query = "insert into CarTbl values('" + txtRegNo.Text + "','" + txtBrand.SelectedItem.ToString() + "','" + txtAvailable.SelectedItem.ToString() +"','" + txtKm.Text + "', '" + txtColor.Text + "', '" + txtFees.Text + "')";
                    Con.Open();
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User Successfully Added");
                    Con.Close();
                    populate();
                    txtRegNo.Focus();
                    
                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                }
            }
        }
        int Keys = 0;
        private void CarDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //txtRegNo.Text = CarDT.SelectedRows[0].Cells[1].Value.ToString();
            //txtBrand.SelectedItem = CarDT.SelectedRows[0].Cells[2].Value.ToString();
            //txtAvailable.SelectedItem = CarDT.SelectedRows[0].Cells[3].Value.ToString();
            //txtKm.Text = CarDT.SelectedRows[0].Cells[4].Value.ToString();
            //txtColor.Text = CarDT.SelectedRows[0].Cells[5].Value.ToString();
            //txtFees.Text = CarDT.SelectedRows[0].Cells[6].Value.ToString();
            //if (txtRegNo.Text == "")
            //{
            //    Keys = 0;
            //}
            //else
            //{
            //    Keys = Convert.ToInt32(CarDT.SelectedRows[0].Cells[0].Value.ToString());
            //}
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
             if(txtRegNo.Text == "" || txtBrand.SelectedIndex == -1 ||txtAvailable.SelectedIndex == -1 || txtKm.Text == "" || txtColor.Text == "" || txtFees.Text =="")
             {
                 MessageBox.Show("Select the Updating Employee Detail");
             }
            else
             {
                 try
                 {
                     string query = "update CarTbl set RegNo='" + txtRegNo.Text + "',Brand='" + txtBrand.SelectedItem.ToString() + "', Available = '" + txtAvailable.SelectedItem.ToString() + "',Color = '" + txtColor.Text + "',Fees = '" + txtFees.Text + "'  where CId=" + Keys+";";
                     Con.Open();
                     SqlCommand cmd = new SqlCommand(query, Con);
                     cmd.ExecuteNonQuery();
                     MessageBox.Show("Successfully Updated");

                     Con.Close();
                     populate();
                     txtRegNo.Focus();
                 }
                 catch (Exception Myex)
                 {
                     MessageBox.Show(Myex.Message);
                 }
             }
        }
      
        private void btndlt_Click(object sender, EventArgs e)
        {
            if (Keys == 0)
            {
                MessageBox.Show("Missing information");
            }
            else
            {
                try
                {

                    string query = "delete from CarTbl where CId =" + Keys+ ";";
                    Con.Open();
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User Deleted Successfully");
                    Con.Close();
                    populate();
                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                }
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtRegNo.Text = "";
            txtBrand.Text = "";
            txtAvailable.Text = "";
            txtKm.Text = "";
            txtColor.Text = "";
            txtFees.Text = "";
            Keys = 0;
            txtRegNo.Focus();
        }

        private void Cars_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void X_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            DashBoard ds = new DashBoard();
            ds.Show();
            this.Hide();
        }

        private void label15_Click(object sender, EventArgs e)
        {
            Employees emp = new Employees();
            emp.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Customer cs = new Customer();
            cs.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Rental rnt = new Rental();
            rnt.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Return rtr = new Return();
            rtr.Show();
            this.Hide();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            Login lg = new Login();
            lg.Show();
            this.Hide();
        }

        private void CarDT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtRegNo.Text = CarDT.SelectedRows[0].Cells[1].Value.ToString();
            txtBrand.SelectedItem = CarDT.SelectedRows[0].Cells[2].Value.ToString();
            txtAvailable.SelectedItem = CarDT.SelectedRows[0].Cells[3].Value.ToString();
            txtKm.Text = CarDT.SelectedRows[0].Cells[4].Value.ToString();
            txtColor.Text = CarDT.SelectedRows[0].Cells[5].Value.ToString();
            txtFees.Text = CarDT.SelectedRows[0].Cells[6].Value.ToString();
            if (txtRegNo.Text == "")
            {
                Keys = 0;
            }
            else
            {
                Keys = Convert.ToInt32(CarDT.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

       



      

       
      
    }
}
