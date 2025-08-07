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
    public partial class frmDisplay : Form
    {

        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        Form1 f1;
        public frmDisplay(Form1 ff)
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
            f1 = ff;
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
             frmCustomer fc = new frmCustomer();
             fc.ShowDialog();

        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            frmProduct fp = new frmProduct();
            fp.ShowDialog();
        }

        private void frmDisplay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control == true && e.KeyCode == Keys.C)
            {
                btnCustomer.PerformClick();
            }
            if (e.Control == true && e.KeyCode == Keys.P)
            {
                btnProduct.PerformClick();
            }
            if (e.Control == true && e.KeyCode == Keys.V)
            {
                btnCashbook.PerformClick();
            }
            if (e.Control == true && e.KeyCode == Keys.B)
            {
                btnBillBook.PerformClick();
            }
            if (e.Control == true && e.KeyCode == Keys.L)
            {
                btnledger.PerformClick();
            }

        }

        private void btnCashbook_Click(object sender, EventArgs e)
        {
            frmCashBook fcb = new frmCashBook(f1);
            fcb.Hide();
            fcb.TopLevel = false;
            f1.panel2.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();

        }

        private void btnBillBook_Click(object sender, EventArgs e)
        {
            frmBillBook fcb = new frmBillBook(f1);
            fcb.Hide();
            fcb.TopLevel = false;
            f1.panel2.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }

        private void btnledger_Click(object sender, EventArgs e)
        {
            frmLedger fcb = new frmLedger(f1);
            fcb.Hide();
            fcb.TopLevel = false;
            f1.panel2.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();

        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            frmReports fcb = new frmReports();
            fcb.Hide();
            fcb.TopLevel = false;
            f1.panel2.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }
        public void loadBank()
        {
            frmBankDetail f1 = new frmBankDetail();
            f1.dataGridView1.Rows.Clear();
            DateTime tdate = DateTime.Now;
            cn.Open();
            cm = new SqlCommand("select * from tblBank where status = 'pending' ", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cn.Close();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var sdate = DateTime.Parse(dt.Rows[i]["chequedate"].ToString());
                int result = DateTime.Compare(tdate, sdate);
                if (result == 1)
                {
                    f1.dataGridView1.Rows.Add(dt.Rows[i]["id"].ToString(), dt.Rows[i]["vno"].ToString(), dt.Rows[i]["date"].ToString(), dt.Rows[i]["chequeno"].ToString(), dt.Rows[i]["chequedate"].ToString(), dt.Rows[i]["cname"].ToString(),dt.Rows[i]["cname1"].ToString(), dt.Rows[i]["despr"].ToString(), dt.Rows[i]["amount"].ToString(), dt.Rows[i]["status"].ToString());
                }
            }
            if (f1.dataGridView1.Rows.Count > 0)
            {
                string count = f1.dataGridView1.Rows.Count.ToString();
                btnReminderBank.BackColor = System.Drawing.Color.Red;
                btnReminderBank.Text = "REMINDER OF CHEQUE        " + count;
                btnReminderBank.Font = new Font(this.Font, FontStyle.Bold);
            }
            if (f1.dataGridView1.Rows.Count == 0)
            {
                this.btnReminderBank.BackColor = System.Drawing.Color.Navy;
                this.btnReminderBank.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnReminderBank.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.btnReminderBank.ForeColor = System.Drawing.Color.White;
                this.btnReminderBank.Location = new System.Drawing.Point(1011, 81);
                this.btnReminderBank.Name = "btnReminderBank";
                this.btnReminderBank.Size = new System.Drawing.Size(335, 47);
                this.btnReminderBank.TabIndex = 55;
                this.btnReminderBank.Text = "REMINDER OF CHEQUE";
                this.btnReminderBank.UseVisualStyleBackColor = false;
            }
        }
        public void load()
        {
            frmScheduleView f1 = new frmScheduleView();
            f1.view.Rows.Clear();
            DateTime tdate = DateTime.Now;
            cn.Open();
            cm = new SqlCommand("select * from tblSchudule where status = 'Remaning' ", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cn.Close();
            int j = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var sdate = DateTime.Parse(dt.Rows[i]["date1"].ToString());
                int result = DateTime.Compare(tdate, sdate);
                if (result == 1)
                {
                    j++;
                    f1.view.Rows.Add(j,dt.Rows[i]["id"].ToString(), dt.Rows[i]["cname"].ToString(), dt.Rows[i]["plann"].ToString(), dt.Rows[i]["amount1"].ToString(), dt.Rows[i]["date1"].ToString(), dt.Rows[i]["date2"].ToString(), dt.Rows[i]["status"].ToString());
                }
          
            }

            if (f1.view.Rows.Count > 0)
            {
                string count = f1.view.Rows.Count.ToString();
                btnReminder.BackColor = System.Drawing.Color.Red;
                btnReminder.Text = "REMINDER OF PAYMENT        " + count;
                btnReminder.Font = new Font(this.Font, FontStyle.Bold);
            }
            if (f1.view.Rows.Count == 0)
            {
                this.btnReminder.BackColor = System.Drawing.Color.Navy;
                this.btnReminder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnReminder.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.btnReminder.ForeColor = System.Drawing.Color.White;
                this.btnReminder.Location = new System.Drawing.Point(1011, 17);
                this.btnReminder.Name = "btnReminder";
                this.btnReminder.Size = new System.Drawing.Size(335, 47);
                this.btnReminder.TabIndex = 11;
                this.btnReminder.Text = "REMINDER OF PAYMENT";
                this.btnReminder.UseVisualStyleBackColor = false;
            }
        }

        private void btnReminder_Click(object sender, EventArgs e)
        {
            frmScheduleViewRemindar F2 = new frmScheduleViewRemindar();
            DateTime tdate = DateTime.Now;
            cn.Open();
            cm = new SqlCommand("select * from tblSchudule where status = 'Remaning' ", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cn.Close();
            int j = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var sdate = DateTime.Parse(dt.Rows[i]["date1"].ToString());
                int result = DateTime.Compare(tdate, sdate);
                if (result == 1)
                {
                    j++;
                    F2.view.Rows.Add(j,dt.Rows[i]["id"].ToString(), dt.Rows[i]["cname"].ToString(), dt.Rows[i]["plann"].ToString(), dt.Rows[i]["Floor"].ToString(), dt.Rows[i]["Flatno"].ToString(),string.Format("{0:n0}", double.Parse(dt.Rows[i]["amount1"].ToString())), DateTime.Parse(dt.Rows[i]["date1"].ToString()).ToString("dd/MM/yyyy"), dt.Rows[i]["date2"].ToString() , dt.Rows[i]["status"].ToString());
                }
            
            }
            F2.buttonDelete.Hide();
            
            F2.btnprint.Hide();
            F2.rec.Hide();
            F2.netbal.Hide();
            F2.total.Hide();
            F2.label1.Hide();

            F2.label12.Hide();
            F2.label19.Hide();
            F2.ShowDialog();


        }
        private void frmDisplay_Load(object sender, EventArgs e)
        {
            load();
            loadBank();
        }

        private void btnsodabook_Click(object sender, EventArgs e)
        {
            FrmSodaBook fcb = new FrmSodaBook();
            fcb.Hide();
            fcb.TopLevel = false;
            f1.panel2.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            
            frmBooking fcb = new frmBooking();
            fcb.Hide();
            fcb.TopLevel = false;
            f1.panel2.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }



        int timeleft = 5;

        private void timer1_Tick_1(object sender, EventArgs e)
        {

            if (timeleft > 0)
            {
                timeleft = timeleft - 1;
                time.Text = timeleft + "";
            }

            if (time.Text == "0")
            {
                this.load();
                this.loadBank();
                timeleft = 5;

            }
        }

        private void btnBank_Click(object sender, EventArgs e)
        {
            frmBank fcb = new frmBank();
            fcb.Hide();
            fcb.TopLevel = false;
            f1.panel2.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }

        private void btnReminderBank_Click(object sender, EventArgs e)
        {
            frmBankDetail f1 = new frmBankDetail();
            f1.dataGridView1.Rows.Clear();
            DateTime tdate = DateTime.Now;
            cn.Open();
            cm = new SqlCommand("select * from tblBank where status = 'pending' ", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cn.Close();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var sdate = DateTime.Parse(dt.Rows[i]["chequedate"].ToString());
                int result = DateTime.Compare(tdate, sdate);
                if (result == 1)
                {
                    f1.dataGridView1.Rows.Add(dt.Rows[i]["id"].ToString(), dt.Rows[i]["vno"].ToString(), DateTime.Parse(dt.Rows[i]["date"].ToString()).ToString("dd/MM/yyyy"), dt.Rows[i]["chequeno"].ToString(),DateTime.Parse(dt.Rows[i]["chequedate"].ToString()).ToString("dd/MM/yyyy"), dt.Rows[i]["cname"].ToString(), dt.Rows[i]["cname1"].ToString(), dt.Rows[i]["despr"].ToString(), string.Format("{0:n0}", double.Parse(dt.Rows[i]["amount"].ToString())), dt.Rows[i]["status"].ToString());
                }

            }
            f1.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmEvi fcb = new frmEvi();
            fcb.Hide();
            fcb.TopLevel = false;
            f1.panel2.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
