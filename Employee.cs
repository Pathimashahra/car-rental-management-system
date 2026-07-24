using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace car_rental_management
{
    public partial class Employees : Form
    {
        public Employees()
        {
            InitializeComponent();
            populate();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mhdsa\Documents\carrent.mdf;Integrated Security=True;Connect Timeout=30");
        private void label5_Click(object sender, EventArgs e)
        {

        }


        private void X_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
        private void populate()
        {
            Con.Open();
            string query = "select * from EmployeeTbl";
            SqlDataAdapter da = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            EmployeeDT.DataSource = ds.Tables[0];
            Con.Close();
        }
                
        private void btnadd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtphone.Text == "" || RegDate.Text == ""||txtadrs.Text=="")
            {
                MessageBox.Show("Missing information");
            }
            else
            {
                try
                {

                    string query = "insert into EmployeeTbl values('" +txtName.Text + "','" + txtphone.Text + "','" + RegDate.Text +"','"+txtadrs.Text+"')";
                    Con.Open();
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User Successfully Added");
                    Con.Close();
                    populate();
                    txtName.Focus();
                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                }
            }
        }

        private void users_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void btndlt_Click(object sender, EventArgs e)
        {
            if(Keys==0)
            {
                MessageBox.Show("Missing information");
            }
            else
            {
                try
                {
                    
                    string query = "delete from EmployeeTbl where EmpId=" + Keys + ";";
                    Con.Open();
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Employee Deleted Successfully");
                    Con.Close();
                    populate();
                }    catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);

                }

            }
        }

        private void label11_Click(object sender, EventArgs e)
        {
            Login lg = new Login();
            lg.Show();
            this.Hide();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if ( txtName.Text == "" || txtphone.Text == "" || RegDate.Text == ""||txtadrs.Text=="")
            {
                MessageBox.Show("Select the Updating Employee Details");
            }
            else
            {
                try
                {
                    string query = "update EmployeeTbl set Name='" +txtName.Text+ "',Phone_Number ='" +txtphone.Text+ "',Reg_Date='" +RegDate.Text+ "',Address='"+txtadrs.Text+"' where EmpId=" +Keys+ ";";
                    Con.Open();
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Successfully Updated");

                    Con.Close();
                    populate();
                    txtName.Focus();
                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                    
                }
            } 

        }
        int Keys = 0;
        private void btnclear_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtphone.Text = "";
            RegDate.Text = "";
            txtadrs.Text = "";
            Keys = 0;
            txtName.Focus();
        }
        
        private void AdminDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //txtName.Text = EmployeeDT.SelectedRows[0].Cells[1].Value.ToString();
            //txtpass.Text = EmployeeDT.SelectedRows[0].Cells[2].Value.ToString();
            //RegDate.Text = EmployeeDT.SelectedRows[0].Cells[3].Value.ToString();

            //if (txtName.Text == "")
            //{
            //    Keys = 0;
            //}
            //else
            //{
            //    Keys = Convert.ToInt32(EmployeeDT.SelectedRows[0].Cells[0].Value.ToString());
            //}
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {
            DashBoard ds = new DashBoard();
            ds.Show();
            this.Hide();

        }

        private void label13_Click(object sender, EventArgs e)
        {
            Rental rnt = new Rental();
            rnt.Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Cars ds = new Cars();
            ds.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Customer cus = new Customer();
            cus.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Return rtrn = new Return();
            rtrn.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void EmployeeDT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtName.Text = EmployeeDT.SelectedRows[0].Cells[1].Value.ToString();
            txtphone.Text = EmployeeDT.SelectedRows[0].Cells[2].Value.ToString();
            RegDate.Text = EmployeeDT.SelectedRows[0].Cells[3].Value.ToString();
            txtadrs.Text = EmployeeDT.SelectedRows[0].Cells[4].Value.ToString();
            if (txtName.Text == "")
            {
                Keys = 0;
            }
            else
            {
                Keys = Convert.ToInt32(EmployeeDT.SelectedRows[0].Cells[0].Value.ToString());
            }

        }

             
    }
}
