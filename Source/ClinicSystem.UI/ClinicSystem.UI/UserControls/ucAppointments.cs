using ClinicBusinessLayer;
using ClinicSystem.UI.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicSystem.UI.UserControls
{
    public partial class ucAppointments : UserControl
    {
        public ucAppointments()
        {
            InitializeComponent();
        }

        private void _RefreshAppointmentsListAndLabels()
        {
            dgvAppointments.DataSource = clsAppointment.GetAllAppointments();
            lblScheduledCount.Text = clsAppointment.TotalScheduledAppointments().ToString();
            lblCompletedCount.Text = clsAppointment.TotalCompletedAppointments().ToString();
            lblCancelledCount.Text = clsAppointment.TotalCancelledAppointments().ToString();
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            using (frmSelectPatientAppointment frm = new frmSelectPatientAppointment(-1,false))
            {
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() != DialogResult.OK)
                    return;

                using (frmAddEditAppointment AppointmentForm = new frmAddEditAppointment(-1, frm.SelectedPatientID))
                {
                    AppointmentForm.StartPosition = FormStartPosition.CenterParent;
                    AppointmentForm.ShowDialog();
                }
            }
            _RefreshAppointmentsListAndLabels();
        }

        private void btnCancelAppointment_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(" هل أنت متأكد أنك تريد الغاء موعد رقم " + dgvAppointments.CurrentRow.Cells[0].Value + " ؟",
                                                    "الغاء موعد",
                                    MessageBoxButtons.OKCancel,
                                    MessageBoxIcon.Warning);

            if (result == DialogResult.OK)
            {
                clsAppointment app = clsAppointment.FindAppointment(Convert.ToInt32(dgvAppointments.CurrentRow.Cells[0].Value));
                app.Appointment_Status = "ملغي";
                app.Save();
                _RefreshAppointmentsListAndLabels();
            }
        }

        private void btnEditAppointment_Click(object sender, EventArgs e)
        {
            Forms.frmAddEditAppointment frm = new frmAddEditAppointment(Convert.ToInt32(dgvAppointments.CurrentRow.Cells[0].Value), 
                Convert.ToInt32(dgvAppointments.CurrentRow.Cells[1].Value));

            frm.StartPosition = FormStartPosition.CenterParent;
            frm.Text = "تعديل موعد";
            frm.ShowDialog(this);
            _RefreshAppointmentsListAndLabels();
        }

        private void btnAddVisit_Click(object sender, EventArgs e)
        {
            frmAddEditVisit VisitForm = new frmAddEditVisit(-1, 
                Convert.ToInt32(dgvAppointments.CurrentRow.Cells[1].Value),
                Convert.ToInt32(dgvAppointments.CurrentRow.Cells[0].Value));

             VisitForm.StartPosition = FormStartPosition.CenterParent;
             VisitForm.ShowDialog();
            _RefreshAppointmentsListAndLabels();
        }

        private void ucAppointments_Load(object sender, EventArgs e)
        {
            dtpCalendar.Value = DateTime.Now;
            _RefreshAppointmentsListAndLabels();
        }

        private void tbAppointmentSearchBar_TextChanged(object sender, EventArgs e)
        {
            dgvAppointments.DataSource = clsAppointment.SearchAppointments(tbAppointmentSearchBar.Text);
        }

        private void dtpCalendar_ValueChanged(object sender, EventArgs e)
        {
            dgvAppointments.DataSource = clsAppointment.SearchAppointments(dtpCalendar.Value.Date.ToString("yyyy-MM-dd"));
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbAppointmentSearchBar.Text = "ادخل رقم او تاريخ الموعد";
            dtpCalendar.Value = DateTime.Now;
            _RefreshAppointmentsListAndLabels();
        }
    }
}
