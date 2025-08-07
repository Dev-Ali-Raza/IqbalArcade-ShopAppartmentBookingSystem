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
using System.Globalization;

namespace OilShop
{
    public partial class frmNewBooking : Form
    {

        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        string code;

        public frmNewBooking()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmCustomer fc = new frmCustomer();
            fc.ShowDialog();
            getcustomer();

        }

        public void getcustomer()
        {
            cn.Open();
            cm = new SqlCommand("select cname from tblCustomer order by cname", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            cname.ValueMember = "cname";
            cname.DisplayMember = "cname";
            cname.DataSource = ds.Tables[0];
            cname.Enabled = true;
        
        }

        public void getCategory()
        {
            cn.Open();
            cm = new SqlCommand("select category from tblRecord group by category", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            ccat.ValueMember = "category";
            ccat.DisplayMember = "category";
            ccat.DataSource = ds.Tables[0];
            ccat.Enabled = true;
          
        }

        public void getfloor()
        {
            cn.Open();
            cm = new SqlCommand("select floor from tblRecord where category = '"+ccat.Text+ "' group by floor", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            cfloor.ValueMember = "floor";
            cfloor.DisplayMember = "floor";
            cfloor.DataSource = ds.Tables[0];
            cfloor.Enabled = true;
           
        }

        public void getNo()
        {
            cn.Open();
            cm = new SqlCommand("select no from tblRecord where floor = '" + cfloor.Text + "' and status = 'Remaining' group by no", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            cflat.ValueMember = "no";
            cflat.DisplayMember = "no";
            cflat.DataSource = ds.Tables[0];
            cflat.Enabled = true;
           
        }


        public void getcost()
        {
            cn.Open();
            cm = new SqlCommand("select cost from tblRecord where floor = '" + cfloor.Text + "' and category = '" + ccat.Text + "' and no = '"+cflat.Text+"' ", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable ds = new DataTable();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            if (ds.Rows.Count > 0)
            {
                cost.Text = ds.Rows[0][0].ToString();

                total.Text = ds.Rows[0][0].ToString();
            }

        }

        private void frmNewBooking_Load(object sender, EventArgs e)
        {


            getCategory();
            textBox1.Enabled = false;
            cname.Focus();
            if (btnSave.Enabled == true)
            {
                getcustomer();
                getCategory();
                this.cname.Text = " ";
                this.ccat.Text = " ";
                this.cfloor.Text = " ";
                this.cflat.Text = " ";
                cost.Text = "";
                total.Text = "";
            }
            else
            {
                data();
            }
        }

        public void data()
        {
            cn.Open();
            cm = new SqlCommand("Select * from tblBooking where id = '" + id.Text + "' ", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cn.Close();

            string day = DateTime.Parse(dt.Rows[0]["date"].ToString()).ToString("dd");
            string month = DateTime.Parse(dt.Rows[0]["date"].ToString()).ToString("MM");
            string year = DateTime.Parse(dt.Rows[0]["date"].ToString()).ToString("yyyy");

            DateTime date = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day));
            date1.Value = date;

            ccat.Text = dt.Rows[0]["category"].ToString();
            cfloor.Text = dt.Rows[0]["floor"].ToString();
            cflat.Text = dt.Rows[0]["flatno"].ToString();
            cost.Text = dt.Rows[0]["cost"].ToString();
            discount.Text = dt.Rows[0]["discount"].ToString();
            total.Text = dt.Rows[0]["total"].ToString();

          

            //DateTime date11 = DateTime.Parse(dt.Rows[0]["date"].ToString());
            //CultureInfo culture1 = new CultureInfo("pt-PT");
            //date1.Value = DateTime.ParseExact(date11.ToString("dd/MM/yyyy"), "dd/MM/yyyy",
            //                        culture1, System.Globalization.DateTimeStyles.None);

        }

        public void getCustomerid()
        {
            try
            {
                string ccode;
                

                cn.Open();

                cm = new SqlCommand("Select top 1  REPLACE(STR(MAX(CAST(Right(ccode, 4) as INT)), 4), SPACE(0), '0') as ccode  from tblCustomer group by ccode order by ccode desc  ", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count < 1)
                {
                    ccode = "1";
                    code = ccode;


                }
                else
                {
                    code = (int.Parse(dt.Rows[0]["ccode"].ToString()) + 1).ToString();


                }

                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

            if ((cname.Text != string.Empty || textBox1.Text != string.Empty) && ccat.Text != string.Empty && cfloor.Text != string.Empty && cflat.Text != string.Empty && cost.Text != string.Empty )
            {
                if (textBox1.Text != string.Empty)
                {
                    getCustomerid();
                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tblCustomer(ctype,ccode,cname,carea,cphone,cdebit,ccredit,crelation) VALUES (@ctype,@ccode,@cname,@carea,@cphone,@cdebit,@ccredit,@crelation)", cn);
                    cm.Parameters.AddWithValue("@ctype", "Client");
                    cm.Parameters.AddWithValue("@ccode", code);
                    cm.Parameters.AddWithValue("@cname", textBox1.Text);
                    cm.Parameters.AddWithValue("@carea", caddress.Text);
                    cm.Parameters.AddWithValue("@cphone", cmobile.Text);
                    cm.Parameters.AddWithValue("@cdebit", "0");
                    cm.Parameters.AddWithValue("@ccredit", "0");
                    cm.Parameters.AddWithValue("crelation", "");
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tblBooking(date,cname,caddress,cnic,mobile,ptcl,category,floor,flatno,cost,discount,total) VALUES (@date,@cname,@caddress,@cnic,@mobile,@ptcl,@category,@floor,@flatno,@cost,@discount,@total)", cn);
                    cm.Parameters.AddWithValue("@date", date1.Value);
                    cm.Parameters.AddWithValue("@cname", textBox1.Text);
                    cm.Parameters.AddWithValue("@caddress", caddress.Text);
                    cm.Parameters.AddWithValue("@cnic", ccnic.Text);
                    cm.Parameters.AddWithValue("@mobile", cmobile.Text);
                    cm.Parameters.AddWithValue("@ptcl", cptcl.Text);
                    cm.Parameters.AddWithValue("@category", ccat.Text);
                    cm.Parameters.AddWithValue("@floor", cfloor.Text);
                    cm.Parameters.AddWithValue("@flatno", cflat.Text);
                    cm.Parameters.AddWithValue("@cost", cost.Text);
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.Parameters.AddWithValue("@total", total.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tblPayment(Date,vno,cname,despr,amount,vtype) VALUES (@Date,@vno,@cname,@despr,@amount,@vtype)", cn);
                    cm.Parameters.AddWithValue("@Date", date1.Value);
                    cm.Parameters.AddWithValue("@vno", cflat.Text);
                    cm.Parameters.AddWithValue("@cname", textBox1.Text);
                    cm.Parameters.AddWithValue("@despr", "Total Cost of " + ccat.Text);
                    cm.Parameters.AddWithValue("@amount", total.Text);
                    cm.Parameters.AddWithValue("@vtype", "UNIT COST");
                    cm.ExecuteNonQuery();
                    cn.Close();
                }
                else
                {
                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tblBooking(date,cname,caddress,cnic,mobile,ptcl,category,floor,flatno,cost,discount,total) VALUES (@date,@cname,@caddress,@cnic,@mobile,@ptcl,@category,@floor,@flatno,@cost,@discount,@total)", cn);
                    cm.Parameters.AddWithValue("@date", date1.Value);
                    cm.Parameters.AddWithValue("@cname", cname.Text);
                    cm.Parameters.AddWithValue("@caddress", caddress.Text);
                    cm.Parameters.AddWithValue("@cnic", ccnic.Text);
                    cm.Parameters.AddWithValue("@mobile", cmobile.Text);
                    cm.Parameters.AddWithValue("@ptcl", cptcl.Text);
                    cm.Parameters.AddWithValue("@category", ccat.Text);
                    cm.Parameters.AddWithValue("@floor", cfloor.Text);
                    cm.Parameters.AddWithValue("@flatno", cflat.Text);
                    cm.Parameters.AddWithValue("@cost", cost.Text);
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.Parameters.AddWithValue("@total", total.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tblPayment(Date,vno,cname,despr,amount,vtype) VALUES (@Date,@vno,@cname,@despr,@amount,@vtype)", cn);
                    cm.Parameters.AddWithValue("@Date", date1.Value);
                    cm.Parameters.AddWithValue("@vno", cflat.Text);
                    cm.Parameters.AddWithValue("@cname", cname.Text);
                    cm.Parameters.AddWithValue("@despr", "Total Cost of " + ccat.Text);
                    cm.Parameters.AddWithValue("@amount", total.Text);
                    cm.Parameters.AddWithValue("@vtype", "UNIT COST");
                    cm.ExecuteNonQuery();
                    cn.Close();

                }
                cn.Open();
                cm = new SqlCommand("Update tblRecord set status = 'Sold' where category = '"+ccat.Text+ "' and floor = '" + cfloor.Text + "' and no = '" + cflat.Text + "' ", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                
                MessageBox.Show("Successfully Added Record ! ");
                clear();
            }
            else
            {
                MessageBox.Show("Please Fill The Blanks!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            clear();
        }

        public void clear()
        {
            cname.Text = "";
            caddress.Clear();
            ccnic.Clear();
            cmobile.Clear();
            cptcl.Clear();
            ccat.Text = "";
            cfloor.Text = "";
            cflat.Text = "";
            cost.Clear();
            discount.Clear();
            total.Clear();
            textBox1.Enabled = false;
            checkBox1.Checked = false;
            cname.Enabled = true;
            cname.Focus();
            getCategory();

        } 
           
        private void ccat_SelectedIndexChanged(object sender, EventArgs e)
        {
            getfloor();
        }

        private void cfloor_SelectedIndexChanged(object sender, EventArgs e)
        {
            getNo();
        }

        private void cflat_SelectedIndexChanged(object sender, EventArgs e)
        {
            getcost();
            discounttt();
        }

        private void discount_TextChanged(object sender, EventArgs e)
        {
            discounttt();  
        }

        public void discounttt()
        {
            long amount = 0;
            if(cost.Text != string.Empty)
            {
                if (discount.Text != string.Empty)
                {
                    amount = long.Parse(cost.Text) - long.Parse(discount.Text);

                    total.Text = amount.ToString();
                }
                else
                {
                    total.Text = cost.Text;
                }
            } 
            else
            {
                total.Text = "0";
            }
        }

        private void cname_KeyPress(object sender, KeyPressEventArgs e)
        {

            e.Handled = true;
        }

        private void ccat_KeyPress(object sender, KeyPressEventArgs e)
        {

            e.Handled = true;
        }

        private void cfloor_KeyPress(object sender, KeyPressEventArgs e)
        {

            e.Handled = true;
        }

        private void cflat_KeyPress(object sender, KeyPressEventArgs e)
        {

            e.Handled = true;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked == true)
            {
                cname.Enabled = false;
                textBox1.Enabled = true;
            }
            else
            {
                cname.Enabled = true;
                textBox1.Enabled = false;
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void cname_SelectedIndexChanged(object sender, EventArgs e)
        {
            cn.Open();
            cm = new SqlCommand("Select * from tblCustomer where cname = '" + cname.Text + "'", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cn.Close();

            cmobile.Text = dt.Rows[0]["cphone"].ToString();
            caddress.Text = dt.Rows[0]["carea"].ToString();
            
        }

        private void UPDATE_Click(object sender, EventArgs e)
        {
            if (cname.Text != string.Empty && ccat.Text != string.Empty && cfloor.Text != string.Empty && cflat.Text != string.Empty && cost.Text != string.Empty)
            {
                cn.Open();
                cm = new SqlCommand("select * from tblBooking where id = '" + id.Text + "' ", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cn.Close();

                cn.Open();
                cm = new SqlCommand("Update tblRecord set status = 'Remaining' where category = '" + dt.Rows[0]["category"].ToString() + "' and floor = '" + dt.Rows[0]["floor"].ToString() + "' and no = '" + dt.Rows[0]["flatno"].ToString() + "' ", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                string temp = "Total Cost of " + ccat.Text;
                cn.Open();
                cm = new SqlCommand("select * from tblPayment where vno = '" + dt.Rows[0]["flatno"].ToString() + "' and vtype = 'UNIT COST' and despr = '" + temp +"' ", cn);
                SqlDataAdapter da1 = new SqlDataAdapter(cm);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                cn.Close();

                cn.Open();
                cm = new SqlCommand("Update tblBooking set date=@date,cname=@cname,caddress=@caddress,cnic=@cnic,mobile=@mobile,ptcl=@ptcl,category=@category,floor=@floor,flatno=@flatno,cost=@cost,discount=@discount,total=@total where id = '" + id.Text + "' ", cn);
                cm.Parameters.AddWithValue("@date", date1.Value);
                cm.Parameters.AddWithValue("@cname", cname.Text);
                cm.Parameters.AddWithValue("@caddress", caddress.Text);
                cm.Parameters.AddWithValue("@cnic", ccnic.Text);
                cm.Parameters.AddWithValue("@mobile", cmobile.Text);
                cm.Parameters.AddWithValue("@ptcl", cptcl.Text);
                cm.Parameters.AddWithValue("@category", ccat.Text);
                cm.Parameters.AddWithValue("@floor", cfloor.Text);
                cm.Parameters.AddWithValue("@flatno", cflat.Text);
                cm.Parameters.AddWithValue("@cost", cost.Text);
                cm.Parameters.AddWithValue("@discount", discount.Text);
                cm.Parameters.AddWithValue("@total", total.Text);
                cm.ExecuteNonQuery();
                cn.Close();

                

                cn.Open();
                cm = new SqlCommand("Update tblPayment set Date=@Date,vno=@vno,cname=@cname,amount=@amount,vtype=@vtype where id = '"+dt1.Rows[0]["id"].ToString()+"' ", cn);
                cm.Parameters.AddWithValue("@Date", date1.Value);
                cm.Parameters.AddWithValue("@vno", cflat.Text);
                cm.Parameters.AddWithValue("@cname", cname.Text);
                cm.Parameters.AddWithValue("@amount", total.Text);
                cm.Parameters.AddWithValue("@vtype", "UNIT COST");
                cm.ExecuteNonQuery();
                cn.Close();


                cn.Open();
                cm = new SqlCommand("Update tblRecord set status = 'Sold' where category = '" + ccat.Text + "' and floor = '" + cfloor.Text + "' and no = '" + cflat.Text + "' ", cn);
                cm.ExecuteNonQuery();
                cn.Close();
                
                cn.Open();
                cm = new SqlCommand("Update tblSchudule set cname=@cname,plann=@plann,Floor=@Floor,FlatNo=@FlatNo where cname=@cname", cn);
                cm.Parameters.AddWithValue("@cname", cname.Text);
                cm.Parameters.AddWithValue("@plann", ccat.Text);
                cm.Parameters.AddWithValue("@Floor", cfloor.Text);
                cm.Parameters.AddWithValue("@FlatNo", cflat.Text);
                cm.ExecuteNonQuery();
                cn.Close();

                MessageBox.Show("Successfully UPDATED Record ! ");
                clear();
                this.Dispose();
            }
            else
            {
                MessageBox.Show("Please Fill The Blanks!");
            }
        }

        private void discount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 46)
            {

            }
            else if (e.KeyChar == 8)
            {

            }
            else if ((e.KeyChar < 48) || (e.KeyChar > 57))
            {
                e.Handled = true;
            }
        }

        private void cost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 46)
            {

            }
            else if (e.KeyChar == 8)
            {

            }
            else if ((e.KeyChar < 48) || (e.KeyChar > 57))
            {
                e.Handled = true;
            }
        }

        private void cost_TextChanged(object sender, EventArgs e)
        {
            discounttt();
        }
        
    }
}
