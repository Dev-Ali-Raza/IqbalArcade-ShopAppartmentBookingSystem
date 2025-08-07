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
    public partial class frmBankDetail : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        public frmBankDetail()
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
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (chequeno.Text != string.Empty)
            {
                if (MessageBox.Show("Are you sure you want to update?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (radioButton1.Checked == true)
                    {
                        cn.Open();
                        cm = new SqlCommand("Update tblBank set status=@status where chequeno = '" + chequeno.Text + "'", cn);
                        cm.Parameters.AddWithValue("@status", "Pass");
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }
                    else if (radioButton2.Checked == true)
                    {
                        cn.Open();
                        cm = new SqlCommand("Update tblBank set status=@status where chequeno = '" + chequeno.Text + "'", cn);
                        cm.Parameters.AddWithValue("@status", "Pending");
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }

                    loadRecord();
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            chequeno.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
        }


        public void loadRecord()
        {
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("Select * from tblBank", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                dataGridView1.Rows.Add(dr[0].ToString(), dr[1].ToString(), DateTime.Parse(dr[3].ToString()).ToString("dd/MM/yyyy"), dr[2].ToString(), DateTime.Parse(dr[4].ToString()).ToString("dd/MM/yyyy"), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), String.Format("{0:n0}", double.Parse(dr[8].ToString())), dr[9].ToString());
            }
            if (dr.HasRows)
            {
                dataGridView1.FirstDisplayedScrollingRowIndex = dataGridView1.RowCount - 1;
            };
            cn.Close();
        }
    }
}
