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
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
            Populate();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mhdsa\Documents\carrent.mdf;Integrated Security=True;Connect Timeout=30");


        private void Populate()
        {
            Con.Open();
            string query = "select * from CustTbl";
            SqlDataAdapter da = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            CustomerDT.DataSource = ds.Tables[0];
            Con.Close();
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

        private void label4_Click(object sender, EventArgs e)
        {
            Cars cr = new Cars();
            cr.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Customer cst = new Customer();
            cst.Show();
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
            Return rn = new Return();
            rn.Show();
            this.Hide();
        }

        
        private void btnadd_Click(object sender, EventArgs e)
        {
            if(txtcname.Text ==""||txtphone.Text == ""||txtnic.Text==""|| txtaddress.Text =="")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
               try
                {
                    string query = "insert into CustTbl Values('" + txtcname.Text + "','" + txtphone.Text + "','" + txtnic.Text + "','" + txtaddress.Text + "')";
                    Con.Open();
                   SqlCommand smd = new SqlCommand(query,Con);
                   smd.ExecuteNonQuery();
                   MessageBox.Show("Customer Details SuccessFully Added");
                   Con.Close();
                   Populate();
                  

                }catch(Exception Myex)
               {
                   MessageBox.Show(Myex.Message);
               }
            }
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            Populate();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (txtcname.Text == "" || txtphone.Text == "" ||txtnic.Text==""|| txtaddress.Text == "")
            {
                MessageBox.Show("   Select The Updating Details");
            }
            else
            {
                try
                {
                    string query = "update CustTbl set Customer_Name = '" + txtcname.Text + "', Phone_Nmbr = '" + txtphone.Text + "',NIC = '"+txtnic.Text+"' , Address = '" + txtaddress.Text + "' where CustomerId = "+ Keys + ";";
                    Con.Open();
                    SqlCommand smd = new SqlCommand(query, Con);
                    smd.ExecuteNonQuery();
                    MessageBox.Show("Customer Details Success Fully Updated");
                    Con.Close();
                    Populate();
                    txtcname.Focus();
                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                }
            }
        }
        int Keys = 0;
        private void btndlt_Click(object sender, EventArgs e)
        {
            if (Keys == 0)
            {
                MessageBox.Show("Select The Delete Details");
            }
            else
            {
                try
                {
                    string query = "delete from CustTbl where CustomerId =" + Keys + ";";
                    Con.Open();
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User Deleted Successfully");
                    Con.Close();
                    Populate();
                }
                catch  (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                }
            }

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtcname.Text = "";
            txtphone.Text = "";
            txtaddress.Text = "";
            txtnic.Text = "";
            Keys = 0; ;
            txtcname.Focus();
        }

        private void X_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CustomerDT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //txtcname.Text = CustomerDT.SelectedRows[0].Cells[1].Value.ToString();
            //txtphone.Text = CustomerDT.SelectedRows[0].Cells[2].Value.ToString();
            //txtnic.Text = CustomerDT.SelectedRows[0].Cells[3].Value.ToString();
            //txtaddress.Text = CustomerDT.SelectedRows[0].Cells[4].Value.ToString();
            //if(txtcname.Text =="")
            //{
            //    Keys = 0;
            //}
            //else
            //{
            //    Keys = Convert.ToInt32(CustomerDT.SelectedRows[0].Cells[0].Value.ToString());
            //}
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CustomerDT_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            txtcname.Text = CustomerDT.SelectedRows[0].Cells[1].Value.ToString();
            txtphone.Text = CustomerDT.SelectedRows[0].Cells[2].Value.ToString();
            txtnic.Text = CustomerDT.SelectedRows[0].Cells[3].Value.ToString();
            txtaddress.Text = CustomerDT.SelectedRows[0].Cells[4].Value.ToString();
            if (txtcname.Text == "")
            {
                Keys = 0;
            }
            else
            {
                Keys = Convert.ToInt32(CustomerDT.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Login lg = new Login();
            lg.Show();
            this.Hide();
        }
           
        

       
    }
}
