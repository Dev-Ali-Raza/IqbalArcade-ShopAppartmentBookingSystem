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
    public partial class frmScheduleViewRemindar : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        public frmScheduleViewRemindar()
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void view_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = this.view.Columns[e.ColumnIndex].Name;
            if (colName == "DELETE")
            {
                if (MessageBox.Show("Remove this Row?", "Remove?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    cn.Open();
                    cm = new SqlCommand("select status from tblSchudule where id = '" + this.view.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    da.Fill(dt);
                    cn.Close();

                    if (dt.Rows[0][0].ToString() == "Remaning")
                    {
                        cn.Open();
                        cm = new SqlCommand("delete from tblSchudule where id = '" + this.view.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                        cm.ExecuteNonQuery();
                        cn.Close();
                        MessageBox.Show("ROW has been Successfully DELETED. ");

                        this.view.Rows.Clear();
                        cn.Open();
                        cm = new SqlCommand("select * from tblSchudule where status = 'Remaning' ", cn);
                        SqlDataAdapter da1 = new SqlDataAdapter(cm);
                        DataTable dt1 = new DataTable();
                        da1.Fill(dt1);
                        cn.Close();
                        int j = 0;
                        DateTime tdate = DateTime.Now;
                        for (int i = 0; i < dt1.Rows.Count; i++)
                        {
                            var sdate = DateTime.Parse(dt1.Rows[i]["date1"].ToString());
                            int result = DateTime.Compare(tdate, sdate);
                            if (result == 1)
                            {
                                j++;
                                this.view.Rows.Add(j, dt1.Rows[i]["id"].ToString(), dt1.Rows[i]["cname"].ToString(), dt1.Rows[i]["plann"].ToString(), dt1.Rows[i]["Floor"].ToString(), dt1.Rows[i]["Flatno"].ToString(), string.Format("{0:n0}", double.Parse(dt1.Rows[i]["amount1"].ToString())), DateTime.Parse(dt1.Rows[i]["date1"].ToString()).ToString("dd/MM/yyyy"), dt1.Rows[i]["date2"].ToString(), dt1.Rows[i]["status"].ToString());
                            }

                        }

                    }
                    else
                    {
                        MessageBox.Show("You Can't Delete Because its amount already Done");
                    }
                }

            }
        }

        public void LoadRecords()
        {
            int i = 0;
            string cname = view.Rows[0].Cells[2].Value.ToString();
            view.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tblSchudule where cname = '" + cname + "' order by date1", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                view.Rows.Add(i,dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), string.Format("{0:n0}", double.Parse(dr[5].ToString())), DateTime.Parse(dr[6].ToString()).ToString("dd/MM/yyyy"), dr[7].ToString(), dr[8].ToString());
            }
            cn.Close();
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
        public void Loadbalance()
        {

            if (view.Rows.Count > 0)
            {
                string cname = view.Rows[0].Cells[2].Value.ToString();
                cn.Open();
                cm = new SqlCommand("select sum(amount1) from tblSchudule where cname = '" + cname + "'", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    total.Text = double.Parse(dr[0].ToString()).ToString("#,##0");
                }
                cn.Close();

                cn.Open();
                cm = new SqlCommand("select sum(amount1) from tblSchudule where status = 'Done' and cname = '" + cname + "' ", cn);
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cm);
                da.Fill(dt);
                if(dt.Rows[0][0].ToString() != string.Empty)
                {
                    rec.Text = double.Parse(dt.Rows[0][0].ToString()).ToString("#,##0");
                }
                cn.Close();
                if (rec.Text != string.Empty)
                {
                    netbal.Text = (double.Parse(total.Text.ToString()) - double.Parse(rec.Text.ToString())).ToString("#,##0");
                }
                else
                {
                    rec.Text = "0";
                    netbal.Text = (double.Parse(total.Text.ToString()) - 0).ToString("#,##0");
                }
            }
            else
            {
                rec.Text = "0";
                total.Text = "0";
                netbal.Text = "0";
            }
        }

        private void frmScheduleView_Load(object sender, EventArgs e)
        {
            Loadbalance();
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            string cname = view.Rows[0].Cells[2].Value.ToString();
            Form1 ff = new Form1();
            frmCashBook fr = new frmCashBook(ff);
            frmCBReport cb = new frmCBReport(fr);
            cb.loadReportSchudule(cname,total.Text.ToString(),rec.Text.ToString(), netbal.Text.ToString());
            cb.ShowDialog();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to DELETE?", "DELETE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                if (view.Rows.Count > 0)
                {
                    cn.Open();
                    cm = new SqlCommand("select id , status from tblSchudule where cname = '" + this.view.Rows[0].Cells[2].Value.ToString() + "' ", cn);
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    da.Fill(dt);
                    cn.Close();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (dt.Rows[i][1].ToString() == "Remaning")
                        {
                            cn.Open();
                            cm = new SqlCommand("delete from tblSchudule where id = '" + dt.Rows[i][0].ToString() + "'", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();
                            
                        }
                        else
                        {
                            MessageBox.Show("You Can't Delete Row No "+ i +" Because its amount already Done.");
                        }

                    }

                }
                


                LoadRecords();
                Loadbalance();
            }

        }

        private void view_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (view.RowCount > 0)
            {
                cn.Open();
                cm = new SqlCommand("select status from tblSchudule where id = '" + this.view.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cm);
                da.Fill(dt);
                cn.Close();

                if (dt.Rows[0][0].ToString() == "Remaning")
                {
                    cn.Open();
                    cm = new SqlCommand("update tblSchudule set amount1=@amount1 where  id = '" + this.view.Rows[e.RowIndex].Cells[1].Value.ToString() + "' ", cn);
                    cm.Parameters.AddWithValue("@amount1", float.Parse(this.view.Rows[e.RowIndex].Cells["Column3"].Value.ToString()));
                    cm.ExecuteNonQuery();
                    cn.Close();
                }
                else
                {
                    MessageBox.Show("You Can't Change Amount Because its already Done.");
                }
                LoadRecords();
                Loadbalance();
            }
        }
    }
}
