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
using System.IO;

namespace OilShop
{
    public partial class frmEvi : Form
    {

        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        public frmEvi()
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

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btngetimage_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "Image files (*.jpg)|*.jpg|(*.png) |*.png";
                openFileDialog1.ShowDialog();
                pictureBox2.BackgroundImage = Image.FromFile(openFileDialog1.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

  

        private void frmEvi_Load(object sender, EventArgs e)
        {
            
            LoadRecord();
            vno.Focus();
        }

        public void LoadRecord()
        {
            view.Rows.Clear();
           
            cn.Open();
            cm = new SqlCommand("select * from tblEvidence where cname like '%" + txtSearch.Text + "%' order by id", cn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cm);
            da.Fill(dt);
            cn.Close();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                view.Rows.Add(dt.Rows[i]["id"].ToString(), dt.Rows[i]["Date"].ToString(), dt.Rows[i]["vno"].ToString(), dt.Rows[i]["cname"].ToString(),dt.Rows[i]["type"], dt.Rows[i]["despc"].ToString(), string.Format("{0:n0}",double.Parse( dt.Rows[i]["amount"].ToString())), dt.Rows[i]["signature"]);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadRecord();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                MemoryStream ms = new MemoryStream();
                pictureBox2.BackgroundImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                Byte[] arrImage = ms.ToArray();
               
                    cn.Open();
                    cm = new SqlCommand("update tblEvidence set signature=@signature where vno='"+vno.Text+"' and type='"+type.Text+"'", cn);
                    cm.Parameters.AddWithValue("@signature", arrImage);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("UPDATED!");
                    clear();
                   LoadRecord();

               }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            clear();
        }

        public void clear()
        {
            type.Text = "";
            vno.Clear();

            type.Focus();
        }



        private void view_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {


            vno.Text = this.view.Rows[e.RowIndex].Cells[2].Value.ToString();

            type.Text = this.view.Rows[e.RowIndex].Cells[4].Value.ToString();

        
        }
    }
}
