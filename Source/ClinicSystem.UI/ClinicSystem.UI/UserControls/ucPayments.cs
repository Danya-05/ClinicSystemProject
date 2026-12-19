using ClinicBusinessLayer;
using ClinicSystem.UI.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicSystem.UI.UserControls
{
    public partial class ucPayments : UserControl
    {
        public ucPayments()
        {
            InitializeComponent();
        }

        private void _RefreshPaymentsList()
        {
            dgvPaymentsLog.DataSource = clsPayment.GetAllPayments();
            lblTotalPayedCount.Text = "JD " + clsPayment.GetMonthlyEarnings().ToString();
            //lblMonthlyDuesCount.Text = clsPayment
        }

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            using (frmSelectPatientAppointment frm = new frmSelectPatientAppointment(-1, false))
            {
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() != DialogResult.OK)
                    return;

                using (frmAddEditPayment PaymentForm = new frmAddEditPayment(-1, frm.SelectedPatientID))
                {
                    PaymentForm.StartPosition = FormStartPosition.CenterParent;
                    PaymentForm.ShowDialog();
                }
            }
            _RefreshPaymentsList();
        }

        private void btnEditPayment_Click(object sender, EventArgs e)
        {
            Forms.frmAddEditPayment frm = new frmAddEditPayment(Convert.ToInt32(dgvPaymentsLog.CurrentRow.Cells[0].Value),
                Convert.ToInt32(dgvPaymentsLog.CurrentRow.Cells[1].Value));

            frm.StartPosition = FormStartPosition.CenterParent;
            frm.Text = "تعديل موعد";
            frm.ShowDialog(this);
        }

        private void ucPayments_Load(object sender, EventArgs e)
        {
            _RefreshPaymentsList();
        }
    }
}
