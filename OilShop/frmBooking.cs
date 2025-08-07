using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OilShop
{
    public partial class frmBooking : Form
    {
        
        public frmBooking()
        {

            
            InitializeComponent();
            
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnAddNewShudule_Click(object sender, EventArgs e)
        {
            frmAddSchudule fcb = new frmAddSchudule();
            fcb.Hide();
            fcb.TopLevel = false;
            panel4.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }

        private void btnNewBooking_Click(object sender, EventArgs e)
        {
            frmNewBooking fcb = new frmNewBooking();
            fcb.Hide();
            fcb.TopLevel = false;
            panel4.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }

        private void ViewAllBooking_Click(object sender, EventArgs e)
        {
            
            frmBookingView fcb = new frmBookingView();
            fcb.Hide();
            fcb.TopLevel = false;
            panel4.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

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
    }
}
