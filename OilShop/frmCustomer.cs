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

namespace OilShop
{
    public partial class frmCustomer : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        string namee;
        public frmCustomer()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool fHandled = false;

            switch (keyData)
            {
                case Keys.Escape:
                    fHandled = true;
                    Close();
                    break;
                default:
                    break;
            }

            return (fHandled || base.ProcessCmdKey(ref msg, keyData));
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
                        ctcode.Text = ccode;
                    
                
                }
                else
                {
                        ctcode.Text = (int.Parse(dt.Rows[0]["ccode"].ToString()) + 1).ToString();
                   

                }  
               
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
         
        }

        private void cbtype_KeyPress(object sender, KeyPressEventArgs e)
        {

            e.Handled = true;
        }

        private void cbtype_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ctname.Focus();

            }
        }

        private void ctname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ctArea.Focus();

            }
        }

        private void ctArea_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ctPhone.Focus();
            }
        }

        private void ctPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
               ctDebit.Focus();
            }
        }

        private void ctDebit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ctCredit.Focus();
            }
        }

        private void ctCredit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave.Focus();
            }
        }

        private void ctPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!Char.IsDigit(ch) && ch != 8 && ch != 46 && ch != 44)
            {
                e.Handled = true;
            }
        }

        private void ctDebit_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!Char.IsDigit(ch) && ch != 8 && ch != 46)
            {
                e.Handled = true;
            }
        }

        private void ctCredit_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!Char.IsDigit(ch) && ch != 8 && ch != 46)
            {
                e.Handled = true;
            }
        }


        public void getcustomer()
        {
            cn.Open();
            cm = new SqlCommand("select cname from tblCustomer", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            crel.ValueMember = "cname";
            crel.DisplayMember = "cname";
            crel.DataSource = ds.Tables[0];
            crel.SelectedIndex = -1;
            cm.ExecuteNonQuery();
            cn.Close();
        }


        private void frmCustomer_Load(object sender, EventArgs e)
        {
            getcustomer();
            getCustomerid();
            LoadRecords();
        }

        private void cbtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            //getCustomerid();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ctname.Text != string.Empty)
                {
                    if (MessageBox.Show("Are you sure you want to add this Customer/Company?", "Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {

                        cn.Open();
                        cm = new SqlCommand("INSERT INTO tblCustomer(ctype,ccode,cname,carea,cphone,cdebit,ccredit,crelation) VALUES (@ctype,@ccode,@cname,@carea,@cphone,@cdebit,@ccredit,@crelation)", cn);
                        cm.Parameters.AddWithValue("@ctype", cbtype.Text);
                        cm.Parameters.AddWithValue("@ccode", ctcode.Text);
                        cm.Parameters.AddWithValue("@cname", ctname.Text);
                        cm.Parameters.AddWithValue("@carea", ctArea.Text);
                        cm.Parameters.AddWithValue("@cphone", ctPhone.Text);
                        cm.Parameters.AddWithValue("@cdebit", ctDebit.Text);
                        cm.Parameters.AddWithValue("@ccredit", ctCredit.Text);
                        cm.Parameters.AddWithValue("crelation", crel.Text);
                        cm.ExecuteNonQuery();
                        cn.Close();

                        if (ctDebit.Text != "0")
                        {
                            cn.Open();
                            cm = new SqlCommand("INSERT INTO tblPayment(Date,vno,cname,despr,amount,vtype) VALUES (@Date,@vno,@cname,@despr,@amount,@vtype)", cn);
                            cm.Parameters.AddWithValue("@date", DateTime.Now);
                            cm.Parameters.AddWithValue("@vno", ctcode.Text);
                            cm.Parameters.AddWithValue("@cname", ctname.Text);
                            cm.Parameters.AddWithValue("@despr", " ");
                            cm.Parameters.AddWithValue("@amount", ctDebit.Text);
                            cm.Parameters.AddWithValue("@vtype", "OB");
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }

                        if (ctCredit.Text != "0")
                        {
                            cn.Open();
                            cm = new SqlCommand("INSERT INTO tblRecipt(Date,vno,cname,despr,amount,vtype) VALUES (@Date,@vno,@cname,@despr,@amount,@vtype)", cn);
                            cm.Parameters.AddWithValue("@date", DateTime.Now);
                            cm.Parameters.AddWithValue("@vno", ctcode.Text);
                            cm.Parameters.AddWithValue("@cname", ctname.Text);
                            cm.Parameters.AddWithValue("@despr", " ");
                            cm.Parameters.AddWithValue("@amount",ctCredit.Text);
                            cm.Parameters.AddWithValue("@vtype", "OB");
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }
                        MessageBox.Show("Customer has been Successfully Saved. ");
                        clear();
                        LoadRecords();

                    }
                }
                else
                {
                    MessageBox.Show("PLEASE FILL ALL BLANKS");
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }
        public void LoadRecords()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tblCustomer where cname like '%" + txtSearch.Text + "%' order by cname ASC", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dataGridView1.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString());
            }
            cn.Close();
        }
        public void clear()
        {
            ctname.Clear();
            ctArea.Clear();
            ctPhone.Clear();
            ctDebit.Clear();
            ctCredit.Clear();
            ctCredit.Text = "0";
            ctDebit.Text = "0";
            getCustomerid();
            getcustomer();
            ctname.Focus();


        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            LoadRecords();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            crel.SelectedIndex = -1;
            cbtype.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            ctcode.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            ctname.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            ctArea.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            ctPhone.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            ctDebit.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            ctCredit.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
            crel.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();

            namee = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to Update?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    
                    cn.Open();
                    cm = new SqlCommand("UPDATE tblCustomer SET ctype=@ctype,cname=@cname,carea=@carea,cphone=@cphone,cdebit=@cdebit,ccredit=@ccredit,crelation=@crelation where ccode like '"+ctcode.Text+"'", cn);

                    string type = cbtype.Text.ToString();
                    cm.Parameters.AddWithValue("@ctype", type);
                    cm.Parameters.AddWithValue("@cname", ctname.Text);
                    cm.Parameters.AddWithValue("@carea", ctArea.Text);
                    cm.Parameters.AddWithValue("@cphone", ctPhone.Text);
                    cm.Parameters.AddWithValue("@cdebit", ctDebit.Text);
                    cm.Parameters.AddWithValue("@ccredit", ctCredit.Text);
                    cm.Parameters.AddWithValue("@crelation", crel.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                   
                    cn.Open();
                    cm = new SqlCommand("UPDATE tblRecipt Set amount=@amount where vtype = 'OB' and vno = '"+ctcode.Text+"' ", cn);
                    cm.Parameters.AddWithValue("@amount", ctCredit.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("UPDATE tblPayment Set amount=@amount where vtype = 'OB' and vno = '" + ctcode.Text + "' ", cn);
                    cm.Parameters.AddWithValue("@amount", ctDebit.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("UPDATE tblPayment SET cname=@cname where cname like '"+namee+"'", cn);
                    cm.Parameters.AddWithValue("@cname", ctname.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();


                    cn.Open();
                    cm = new SqlCommand("UPDATE tblRecipt SET cname=@cname where cname like '" + namee + "'", cn);
                    cm.Parameters.AddWithValue("@cname", ctname.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("UPDATE tblBank SET cname=@cname where cname like '" + namee + "'", cn);
                    cm.Parameters.AddWithValue("@cname", ctname.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("UPDATE tblBank SET cname1=@cname1 where cname1 like '" + namee + "'", cn);
                    cm.Parameters.AddWithValue("@cname1", ctname.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("UPDATE tblSchudule SET cname=@cname where cname like '" + namee + "'", cn);
                    cm.Parameters.AddWithValue("@cname", ctname.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("UPDATE tblBooking SET cname=@cname where cname like '" + namee + "'", cn);
                    cm.Parameters.AddWithValue("@cname", ctname.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("UPDATE tblEvidence SET cname=@cname where cname like '" + namee + "'", cn);
                    cm.Parameters.AddWithValue("@cname", ctname.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    
                    MessageBox.Show("Customer has been Successfully Update. ");
                    clear();
                    LoadRecords();

                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete>", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cn.Open();
                cm = new SqlCommand("select * from tblPayment where cname = '" + ctname.Text + "' and vtype != 'OB' ", cn);
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cm);
                da.Fill(dt);
                cn.Close();

                cn.Open();
                cm = new SqlCommand("select * from tblRecipt where cname = '" + ctname.Text + "' and vtype != 'OB' ", cn);
                DataTable dt1 = new DataTable();
                SqlDataAdapter da1 = new SqlDataAdapter(cm);
                da1.Fill(dt1);
                cn.Close();

                cn.Open();
                cm = new SqlCommand("select * from tblBank where cname = '" + ctname.Text + "'", cn);
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter(cm);
                da2.Fill(dt2);
                cn.Close();

                cn.Open();
                cm = new SqlCommand("select * from tblSchudule where cname = '" + ctname.Text + "'", cn);
                DataTable dt3 = new DataTable();
                SqlDataAdapter da3 = new SqlDataAdapter(cm);
                da3.Fill(dt3);
                cn.Close();

                if (dt.Rows.Count > 0 || dt1.Rows.Count > 0 || dt2.Rows.Count > 0 || dt3.Rows.Count > 0)
                {
                    MessageBox.Show("You can't delete this name because there are so many records depend on this.");
                }
                else
                {
                    cn.Open();
                    cm = new SqlCommand("delete from tblCustomer where ccode like '" + ctcode.Text + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("delete from tblRecipt where vtype = 'OB' and vno = '" + ctcode.Text + "' ", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("delete from tblPayment where vtype = 'OB' and vno = '" + ctcode.Text + "' ", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    clear();
                    LoadRecords();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void ctcode_TextChanged(object sender, EventArgs e)
        {

        }

        private void crel_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (ch != 8 && ch != 46)
            {
                e.Handled = true;
            }
        }
    }
}
