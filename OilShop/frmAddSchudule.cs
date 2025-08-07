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
    public partial class frmAddSchudule : Form
    {

        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        DateTime datee;
        public frmAddSchudule()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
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
        public void getcustomer()
        {
            cn.Open();
            cm = new SqlCommand("select cname from tblBooking order by cname", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            cname.ValueMember = "cname";
            cname.DisplayMember = "cname";
            cname.DataSource = ds.Tables[0];
            cname.SelectedIndex = -1;
            cname.Text = " ";
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cname.Text != string.Empty)
            {
                if (MessageBox.Show("Are you sure you want to add?", "Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (amount1.Text != string.Empty)
                    {
                        cn.Open();
                        cm = new SqlCommand("INSERT INTO tblSchudule(cname,plann,Floor,FlatNo,amount1,date1,date2,status) VALUES (@cname,@plann,@Floor,@FlatNo,@amount1,@date1,@date2,@status)", cn);
                        cm.Parameters.AddWithValue("@cname", cname.Text);
                        cm.Parameters.AddWithValue("@plann", plan.Text);
                        cm.Parameters.AddWithValue("@Floor", floor.Text);
                        cm.Parameters.AddWithValue("@FlatNo", flat.Text);
                        cm.Parameters.AddWithValue("@amount1", amount1.Text);
                        cm.Parameters.AddWithValue("@date1", date1.Value);
                        cm.Parameters.AddWithValue("@date2", date1.Value);
                        cm.Parameters.AddWithValue("@status", "Done");
                        cm.ExecuteNonQuery();
                        cn.Close();

                        cn.Open();
                        cm = new SqlCommand("INSERT INTO tblRecipt(Date,vno,cname,despr,amount,vtype) VALUES (@Date,@vno,@cname,@despr,@amount,@vtype)", cn);
                        cm.Parameters.AddWithValue("@date", date1.Value);
                        cm.Parameters.AddWithValue("@vno", flat.Text);
                        cm.Parameters.AddWithValue("@cname", cname.Text);
                        cm.Parameters.AddWithValue("@despr", "ON BOOKING");
                        cm.Parameters.AddWithValue("@amount", amount1.Text);
                        cm.Parameters.AddWithValue("@vtype", "CV");
                        cm.ExecuteNonQuery();
                        cn.Close();

                    }

                    if (amount2.Text != string.Empty)
                    {
                        cn.Open();
                        cm = new SqlCommand("INSERT INTO tblSchudule(cname,plann,Floor,FlatNo,amount1,date1,status) VALUES (@cname,@plann,@Floor,@FlatNo,@amount1,@date1,@status)", cn);
                        cm.Parameters.AddWithValue("@cname", cname.Text);
                        cm.Parameters.AddWithValue("@plann", plan.Text);
                        cm.Parameters.AddWithValue("@Floor", floor.Text);
                        cm.Parameters.AddWithValue("@FlatNo", flat.Text);

                        cm.Parameters.AddWithValue("@amount1", amount2.Text);
                        cm.Parameters.AddWithValue("@date1", date2.Value);
                        cm.Parameters.AddWithValue("@status", "Remaning");
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }

                    if (amount3.Text != string.Empty)
                    {
                        cn.Open();
                        cm = new SqlCommand("INSERT INTO tblSchudule(cname,plann,Floor,FlatNo,amount1,date1,status) VALUES (@cname,@plann,@Floor,@FlatNo,@amount1,@date1,@status)", cn);
                        cm.Parameters.AddWithValue("@cname", cname.Text);
                        cm.Parameters.AddWithValue("@plann", plan.Text);
                        cm.Parameters.AddWithValue("@Floor", floor.Text);
                        cm.Parameters.AddWithValue("@FlatNo", flat.Text);
                        cm.Parameters.AddWithValue("@amount1", amount3.Text);
                        cm.Parameters.AddWithValue("@date1", date3.Value);
                        cm.Parameters.AddWithValue("@status", "Remaning");
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }

                            if (amount4.Text != string.Empty)
                            {
                        if (Month.Text != string.Empty)
                        {
                            datee = date4.Value;
                            for(int i = 0; i < int.Parse(Month.Text.ToString()); i++)
                            {
                                
                                cn.Open();
                                cm = new SqlCommand("INSERT INTO tblSchudule(cname,plann,Floor,FlatNo,amount1,date1,status) VALUES (@cname,@plann,@Floor,@FlatNo,@amount1,@date1,@status)", cn);
                                cm.Parameters.AddWithValue("@cname", cname.Text);
                                cm.Parameters.AddWithValue("@plann", plan.Text);
                                cm.Parameters.AddWithValue("@Floor", floor.Text);
                                cm.Parameters.AddWithValue("@FlatNo", flat.Text);
                                cm.Parameters.AddWithValue("@amount1", amount4.Text);
                                cm.Parameters.AddWithValue("@date1", datee);
                                cm.Parameters.AddWithValue("@status", "Remaning");
                                cm.ExecuteNonQuery();
                                cn.Close();
                                datee = datee.AddMonths(1);
                            }
                        }
                      
                            }
                    if (amount5.Text != string.Empty)
                    {
                        if (month5.Text != string.Empty && duration5.Text != string.Empty)
                        {
                            DateTime datee1 = date5.Value;
                            for (int i = 0; i < int.Parse(month5.Text.ToString()); i++)
                            {

                                cn.Open();
                                cm = new SqlCommand("INSERT INTO tblSchudule(cname,plann,Floor,FlatNo,amount1,date1,status) VALUES (@cname,@plann,@Floor,@FlatNo,@amount1,@date1,@status)", cn);
                                cm.Parameters.AddWithValue("@cname", cname.Text);
                                cm.Parameters.AddWithValue("@plann", plan.Text);
                                cm.Parameters.AddWithValue("@Floor", floor.Text);
                                cm.Parameters.AddWithValue("@FlatNo", flat.Text);
                                cm.Parameters.AddWithValue("@amount1", amount5.Text);
                                cm.Parameters.AddWithValue("@date1", datee1);
                                cm.Parameters.AddWithValue("@status", "Remaning");
                                cm.ExecuteNonQuery();
                                cn.Close();
                                datee1 = datee1.AddMonths(int.Parse(duration5.Text.ToString()));
                            }
                        }

                    }
                    if (amount6.Text != string.Empty)
                    {
                        if (Month.Text != string.Empty)
                        {
                            cn.Open();
                            cm = new SqlCommand("INSERT INTO tblSchudule(cname,plann,Floor,FlatNo,amount1,date1,status) VALUES (@cname,@plann,@Floor,@FlatNo,@amount1,@date1,@status)", cn);
                            cm.Parameters.AddWithValue("@cname", cname.Text);
                            cm.Parameters.AddWithValue("@plann", plan.Text);
                            cm.Parameters.AddWithValue("@Floor", floor.Text);
                            cm.Parameters.AddWithValue("@FlatNo", flat.Text);
                            cm.Parameters.AddWithValue("@amount1", amount6.Text);
                            cm.Parameters.AddWithValue("@date1", datee);
                            cm.Parameters.AddWithValue("@status", "Remaning");
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }
                        else
                        {
                            cn.Open();
                            cm = new SqlCommand("INSERT INTO tblSchudule(cname,plann,Floor,FlatNo,amount1,date1,status) VALUES (@cname,@plann,@Floor,@FlatNo,@amount1,@date1,@status)", cn);
                            cm.Parameters.AddWithValue("@cname", cname.Text);
                            cm.Parameters.AddWithValue("@plann", plan.Text);
                            cm.Parameters.AddWithValue("@Floor", floor.Text);
                            cm.Parameters.AddWithValue("@FlatNo", flat.Text);
                            cm.Parameters.AddWithValue("@amount1", amount6.Text);
                            cm.Parameters.AddWithValue("@date1", date6.Value);
                            cm.Parameters.AddWithValue("@status", "Remaning");
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }
                    }
                                        if (amount7.Text != string.Empty)
                                        {
                                            cn.Open();
                        cm = new SqlCommand("INSERT INTO tblSchudule(cname,plann,Floor,FlatNo,amount1,date1,status) VALUES (@cname,@plann,@Floor,@FlatNo,@amount1,@date1,@status)", cn);
                        cm.Parameters.AddWithValue("@cname", cname.Text);
                                            cm.Parameters.AddWithValue("@plann", plan.Text);
                        cm.Parameters.AddWithValue("@Floor", floor.Text);
                        cm.Parameters.AddWithValue("@FlatNo", flat.Text);
                        cm.Parameters.AddWithValue("@amount1", amount7.Text);
                                            cm.Parameters.AddWithValue("@date1", date7.Value);
                                            cm.Parameters.AddWithValue("@status", "Remaning");
                                            cm.ExecuteNonQuery();
                                            cn.Close();
                                        }
                    MessageBox.Show("Customer has been Successfully Saved. ");
                    clear();
                    loadRecords();

                }
            }
            else
            {
                MessageBox.Show("PLEASE FILL THE BLANKS");
            }
        }

        public void loadRecords()
        {
            schudule.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select cname from tblSchudule group by cname order by cname ASC", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                
                schudule.Rows.Add(dr[0].ToString());
            }
            cn.Close();
        }

        public void clear()
        {
            cname.Text = "";
            plan.Text = "";
            floor.Clear();
            flat.Clear();
            amount1.Clear();
            Month.Clear();
            month5.Clear();
            duration5.Clear();
            date1.Value = DateTime.Now;
            amount2.Clear();
            date2.Value = DateTime.Now;
            amount3.Clear();
            date3.Value = DateTime.Now;
            amount4.Clear();
            date4.Value = DateTime.Now;
            amount5.Clear();
            date5.Value = DateTime.Now;
            amount6.Clear();
            date6.Value = DateTime.Now;
            amount7.Clear();
            date7.Value = DateTime.Now;

            cname.Focus();


        }
        private void frmAddSchudule_Load(object sender, EventArgs e)
        {
            getcustomer();
            loadRecords();
            cname.Focus();
        }

        private void schudule_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = this.schudule.Columns[e.ColumnIndex].Name;
            if (colName == "View")
            {
                frmScheduleView f1 = new frmScheduleView();
                   
                f1.view.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select * from tblSchudule where cname = '"+ this.schudule.Rows[e.RowIndex].Cells[1].Value.ToString() +"' order by date1", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {

                    f1.view.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), DateTime.Parse(dr[6].ToString()).ToString("dd/MM/yyyy"), dr[7].ToString(), dr[8].ToString());
                }
                cn.Close();

                f1.ShowDialog();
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

        private void cname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                plan.Focus();
            }
        }

        private void plan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                floor.Focus();
            }
        }

        private void amount1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                amount2.Focus();
            }
        }

        private void amount2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                amount3.Focus();
            }
        }

        private void amount3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                amount4.Focus();
            }
        }

        private void amount4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                amount5.Focus();
            }
        }

        private void amount5_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                amount6.Focus();
            }
        }

        private void amount6_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                amount7.Focus();
            }
        }

        private void amount7_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                date1.Focus();
            }
        }

        private void floor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                flat.Focus();
            }
        }

        private void flat_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                amount1.Focus();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cname_SelectedIndexChanged(object sender, EventArgs e)
        {
            getdata();
        }

        public void getdata()
        {
            cn.Open();
            cm = new SqlCommand("select * from tblBooking where cname = '"+cname.Text+"'",cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cn.Close();

            if (dt.Rows.Count > 0)
            {
                plan.Text = dt.Rows[0]["category"].ToString();
                floor.Text = dt.Rows[0]["floor"].ToString();
                flat.Text = dt.Rows[0]["flatno"].ToString();
            }
            else
            {
                plan.Text = "";
                floor.Text = "";
                flat.Text = "";
            }
        }

        private void amount1_KeyPress(object sender, KeyPressEventArgs e)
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

        private void amount2_KeyPress(object sender, KeyPressEventArgs e)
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

        private void amount3_KeyPress(object sender, KeyPressEventArgs e)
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

        private void amount4_KeyPress(object sender, KeyPressEventArgs e)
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

        private void amount5_KeyPress(object sender, KeyPressEventArgs e)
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

        private void amount6_KeyPress(object sender, KeyPressEventArgs e)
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

        private void amount7_KeyPress(object sender, KeyPressEventArgs e)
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

        private void Month_KeyPress(object sender, KeyPressEventArgs e)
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

        private void month5_KeyPress(object sender, KeyPressEventArgs e)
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

        private void duration5_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
