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
    public partial class frmBookingView : Form
    {
       
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        public frmBookingView()
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
           
        }

        private void frmBookingView_Load(object sender, EventArgs e)
        {
            getcustomer();
            getCategory();
            getfloor();
            getNo();
            loadRecord();
        }

        public void getcustomer()
        {
            cn.Open();
            cm = new SqlCommand("select DISTINCT cname from tblBooking order by cname", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            cname.ValueMember = "cname";
            cname.DisplayMember = "cname";
            cname.DataSource = ds.Tables[0];
            cname.Enabled = true;
            this.cname.SelectedIndex = -1;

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
            category.ValueMember = "category";
            category.DisplayMember = "category";
            category.DataSource = ds.Tables[0];
            category.Enabled = true;

            this.category.SelectedIndex = -1;
        }

        public void getfloor()
        {
            cn.Open();
            cm = new SqlCommand("select floor from tblRecord group by floor", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            Floor.ValueMember = "floor";
            Floor.DisplayMember = "floor";
            Floor.DataSource = ds.Tables[0];
            Floor.Enabled = true;

            this.Floor.SelectedIndex = -1;
        }

        public void getfloor1()
        {
            cn.Open();
            cm = new SqlCommand("select floor from tblRecord where category = '"+category.Text+"' group by floor", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            Floor.ValueMember = "floor";
            Floor.DisplayMember = "floor";
            Floor.DataSource = ds.Tables[0];
            Floor.Enabled = true;

            this.Floor.SelectedIndex = -1;
        }
        public void getNo()
        {
            cn.Open();
            cm = new SqlCommand("select no from tblRecord where floor = '" + Floor.Text + "' group by no", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            noo.ValueMember = "no";
            noo.DisplayMember = "no";
            noo.DataSource = ds.Tables[0];
            noo.Enabled = true;

            this.noo.SelectedIndex = -1;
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
        private void cname_SelectedIndexChanged(object sender, EventArgs e)
        {
            getCategory();
        }

        private void category_SelectedIndexChanged(object sender, EventArgs e)
        {
            getfloor1();
        }

        private void Floor_SelectedIndexChanged(object sender, EventArgs e)
        {
            getNo();
        }

        private void btnloadfull_Click(object sender, EventArgs e)
        {
            loadRecord();
        }

        public void loadRecord()
        {
            int i = 0;
            record.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tblBooking where active is null order by cname ASC", cn);
            if(chkBox.Text == "Cancel")
            {
                cm = new SqlCommand("select * from tblBooking where active is not null order by cname ASC", cn);
            }
            else
            {
            }
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                record.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), string.Format("{0:n0}", double.Parse(dr[11].ToString())));
            }
            cn.Close();
        }
        private void btnload_Click(object sender, EventArgs e)
        {
            if(cname.Text != string.Empty)
            {
                int i = 0;
                record.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select * from tblBooking where active is null and cname = '" + cname.Text+"' order by cname ASC", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    record.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), string.Format("{0:n0}", double.Parse(dr[11].ToString())));
                }
                cn.Close();
            }

            if (cname.Text != string.Empty && category.Text != string.Empty)
            {
                int i = 0;
                record.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select * from tblBooking where cname = '" + cname.Text + "' and category = '"+category.Text+ "' and active is null order by cname ASC", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    record.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), string.Format("{0:n0}", double.Parse(dr[11].ToString())));
                }
                cn.Close();
            }

            if (cname.Text != string.Empty && category.Text != string.Empty && Floor.Text != string.Empty)
            {
                int i = 0;
                record.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select * from tblBooking where cname = '" + cname.Text + "' and category = '" + category.Text + "'  and floor = '" + Floor.Text + "' and active is null order by cname ASC", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    record.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), string.Format("{0:n0}", double.Parse(dr[11].ToString())));
                }
                cn.Close();
            }

            if (cname.Text != string.Empty && category.Text != string.Empty && Floor.Text != string.Empty && noo.Text != string.Empty)
            {
                int i = 0;
                record.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select * from tblBooking where cname = '" + cname.Text + "' and category = '" + category.Text + "'  and floor = '" + Floor.Text + "' and flatno = '" + noo.Text + "' and active is null order by cname ASC", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    record.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), string.Format("{0:n0}", double.Parse(dr[11].ToString())));
                }
                cn.Close();
            }

            if (category.Text != string.Empty && Floor.Text != string.Empty && noo.Text != string.Empty)
            {
                int i = 0;
                record.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select * from tblBooking where category = '" + category.Text + "'  and floor = '" + Floor.Text + "' and flatno = '" + noo.Text + "' and active is null order by cname ASC", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    record.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), string.Format("{0:n0}", double.Parse(dr[11].ToString())));
                }
                cn.Close();
            }
            if (Floor.Text != string.Empty)
            {
                int i = 0;
                record.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select * from tblBooking where floor = '" + Floor.Text + "'  and active is null order by cname ASC", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    record.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), string.Format("{0:n0}", double.Parse(dr[11].ToString())));
                }
                cn.Close();
            }

            if (Floor.Text != string.Empty && noo.Text != string.Empty)
            {
                int i = 0;
                record.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select * from tblBooking where floor = '" + Floor.Text + "' and flatno = '" + noo.Text + "' and active is null order by cname ASC", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    record.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), string.Format("{0:n0}", double.Parse(dr[11].ToString())));
                }
                cn.Close();
            }
        }

        private void record_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(chkBox.Text == "Cancel")
            {
                MessageBox.Show("Cancel Booking only for View Data.");
            }
            else
            {
            string colName = this.record.Columns[e.ColumnIndex].Name;
            if (colName == "View")
            {
                frmScheduleView f1 = new frmScheduleView();
                int i = 0;
                f1.view.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select * from tblSchudule where cname = '" + this.record.Rows[e.RowIndex].Cells[2].Value.ToString() + "' and plann = '" + record.Rows[e.RowIndex].Cells[7].Value.ToString() + "' and Floor = '" + record.Rows[e.RowIndex].Cells[8].Value.ToString() + "' and FlatNo = '" + record.Rows[e.RowIndex].Cells[9].Value.ToString() + "' order by date1", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    f1.view.Rows.Add(i,dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), String.Format("{0:n0}",double.Parse(dr[5].ToString())), DateTime.Parse(dr[6].ToString()).ToString("dd/MM/yyyy"), dr[7].ToString(), dr[8].ToString());
                }
                cn.Close();

                f1.ShowDialog();
            }

            if (colName == "Edit")
            {
                cn.Open();
                cm = new SqlCommand("Select * from tblBooking where id = '" + this.record.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cn.Close();
                
                frmNewBooking fcb = new frmNewBooking();

                fcb.id.Text = dt.Rows[0]["id"].ToString();
                fcb.cname.Text = dt.Rows[0]["cname"].ToString();
                fcb.caddress.Text = dt.Rows[0]["caddress"].ToString();
                fcb.ccnic.Text = dt.Rows[0]["cnic"].ToString();
                fcb.cptcl.Text = dt.Rows[0]["ptcl"].ToString();
                fcb.cmobile.Text = dt.Rows[0]["mobile"].ToString();
                fcb.ccat.Text = dt.Rows[0]["category"].ToString();
                fcb.cfloor.Text = dt.Rows[0]["floor"].ToString();
                fcb.cflat.Text = dt.Rows[0]["flatno"].ToString();
                fcb.cost.Text = dt.Rows[0]["cost"].ToString();
                fcb.discount.Text = dt.Rows[0]["discount"].ToString();
                fcb.total.Text = dt.Rows[0]["total"].ToString();
                fcb.btnSave.Enabled = false;
                fcb.checkBox1.Enabled = false;
                fcb.cname.Enabled = false;

                fcb.ShowDialog();
                loadRecord();
            }


                if (colName == "Delete")
                {
                    if (MessageBox.Show("Are you sure you want to Cancel the Booking?", "Cancel Booking?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {

                        cn.Open();
                        cm = new SqlCommand("Update tblBooking Set active = 0 where id = '" + record.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                        cm.ExecuteNonQuery();
                        cn.Close();


                        cn.Open();
                        cm = new SqlCommand("INSERT INTO tblRecipt(Date,vno,cname,despr,amount,vtype) VALUES (@Date,@vno,@cname,@despr,@amount,@vtype)", cn);
                        cm.Parameters.AddWithValue("@Date", DateTime.Now);
                        cm.Parameters.AddWithValue("@vno", record.Rows[e.RowIndex].Cells[9].Value.ToString());
                        cm.Parameters.AddWithValue("@cname", record.Rows[e.RowIndex].Cells[2].Value.ToString());
                        cm.Parameters.AddWithValue("@despr", "Booking Cancelation");
                        cm.Parameters.AddWithValue("@amount", record.Rows[e.RowIndex].Cells[10].Value.ToString().Replace(",", ""));
                        cm.Parameters.AddWithValue("@vtype", "REFUND");
                        cm.ExecuteNonQuery();
                        cn.Close();

                        cn.Open();
                        cm = new SqlCommand("Update tblRecord set status = 'Remaining' where category = '" + record.Rows[e.RowIndex].Cells[7].Value.ToString() + "' and floor = '" + record.Rows[e.RowIndex].Cells[8].Value.ToString() + "' and no = '" + record.Rows[e.RowIndex].Cells[9].Value.ToString() + "' ", cn);
                        cm.ExecuteNonQuery();
                        cn.Close();
                        MessageBox.Show("Successfully Cancel the Booking!");
                        loadRecord();


                        //cn.Open();
                        //cm = new SqlCommand("select * from tblSchudule where cname = '" + this.record.Rows[e.RowIndex].Cells[2].Value.ToString() + "' and plann = '" + record.Rows[e.RowIndex].Cells[7].Value.ToString() + "' and Floor = '" + record.Rows[e.RowIndex].Cells[8].Value.ToString() + "' and FlatNo = '" + record.Rows[e.RowIndex].Cells[9].Value.ToString() + "'", cn);
                        //DataTable dt = new DataTable();
                        //SqlDataAdapter da = new SqlDataAdapter(cm);
                        //da.Fill(dt);
                        //cn.Close();

                        //if (dt.Rows.Count > 0)
                        //{
                        //    MessageBox.Show("You can't delete this record");
                        //}
                        //else
                        //{
                        //    cn.Open();
                        //    cm = new SqlCommand("delete from tblBooking where id = '" + record.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                        //    cm.ExecuteNonQuery();
                        //    cn.Close();

                        //    cn.Open();
                        //    cm = new SqlCommand("delete from tblPayment where vtype = 'UNIT COST' and vno = '"+ record.Rows[e.RowIndex].Cells[9].Value.ToString() + "'", cn);
                        //    cm.ExecuteNonQuery();
                        //    cn.Close();

                        //    cn.Open();
                        //    cm = new SqlCommand("Update tblRecord set status = 'Remaining' where category = '" + record.Rows[e.RowIndex].Cells[7].Value.ToString() + "' and floor = '" + record.Rows[e.RowIndex].Cells[8].Value.ToString() + "' and no = '" + record.Rows[e.RowIndex].Cells[9].Value.ToString() + "' ", cn);
                        //    cm.ExecuteNonQuery();
                        //    cn.Close();
                        //    MessageBox.Show("Successfully Deleted !");
                        //    loadRecord();
                        //}


                    }
                }
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
        
                frmBookingDetail f1 = new frmBookingDetail();

                f1.recordRemain.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select * from tblRecord where status = 'Remaining' and category = 'Flat' ", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {

                f1.recordRemain.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[5].ToString());
                }
                cn.Close();

                f1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmBookingDetail f1 = new frmBookingDetail();

            f1.recordRemain.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tblRecord where status = 'Remaining' and category = 'Shop' ", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {

                f1.recordRemain.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[5].ToString());
            }
            cn.Close();

            f1.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmBookingDetail f1 = new frmBookingDetail();

            f1.recordRemain.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tblRecord where status = 'Remaining' and category = 'Basemant' ", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {

                f1.recordRemain.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[5].ToString());
            }
            cn.Close();

            f1.ShowDialog();
        }

        private void chkBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadRecord();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmReports f1 = new frmReports();
            frmReportViewer frv = new frmReportViewer(f1);
            frv.loadBookingSummaryReport();
            frv.ShowDialog();

        }

        private void penthouse_Click(object sender, EventArgs e)
        {
            frmBookingDetail f1 = new frmBookingDetail();

            f1.recordRemain.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tblRecord where status = 'Remaining' and category = 'Penthouse' ", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {

                f1.recordRemain.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[5].ToString());
            }
            cn.Close();

            f1.ShowDialog();
        }
    }
}
