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
    public partial class ucPatients : UserControl
    {

        public ucPatients()
        {
            InitializeComponent();
        }

        private void _RefreshPatientsList()
        {
            dgvPatients.DataSource = clsPatient.GetAllPatients();
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            Forms.frmAddEditPatient frm = new frmAddEditPatient(-1);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(this);
            _RefreshPatientsList();
        }

        private void btnEditPatient_Click(object sender, EventArgs e)
        {
            Forms.frmAddEditPatient frm = new frmAddEditPatient(Convert.ToInt32(dgvPatients.CurrentRow.Cells[0].Value));
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(this);
            _RefreshPatientsList();
        }

        private void btnDeletePatient_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(" هل أنت متأكد أنك تريد حذف مريض رقم " + dgvPatients.CurrentRow.Cells[0].Value + " ؟",
                                                    "حذف مريض",
                                    MessageBoxButtons.OKCancel,
                                    MessageBoxIcon.Warning);

            if (result == DialogResult.OK)
            {
                if (!clsPatient.DeletePatient(Convert.ToInt32(dgvPatients.CurrentRow.Cells[0].Value)))
                    MessageBox.Show("لم يتم حذف المريض");
                else
                    MessageBox.Show("تم حذف المريض بنجاح");
                _RefreshPatientsList();
            }
        }

        private void btnShowMedicalFile_Click(object sender, EventArgs e)
        {
            Forms.frmMedicalFile frm = new frmMedicalFile(Convert.ToInt32(dgvPatients.CurrentRow.Cells[0].Value));
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(this);
            _RefreshPatientsList();
        }

        private void btnShowAllPayments_Click(object sender, EventArgs e)
        {
            Forms.frmPaymentLog frm = new frmPaymentLog(Convert.ToInt32(dgvPatients.CurrentRow.Cells[0].Value));
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(this);
            _RefreshPatientsList();
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            Forms.frmAddEditAppointment frm = new frmAddEditAppointment(-1, Convert.ToInt32(dgvPatients.CurrentRow.Cells[0].Value));
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(this);
            _RefreshPatientsList();
        }

        private void btnAddVisit_Click(object sender, EventArgs e)
        {
            int Patient_ID = Convert.ToInt32(dgvPatients.CurrentRow.Cells[0].Value);

            using (frmSelectPatientAppointment frm = new frmSelectPatientAppointment(Patient_ID))
            {
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() != DialogResult.OK)
                    return;

                int Appointment_ID = frm.SelectedAppointmentID;

                using (frmAddEditVisit VisitForm = new frmAddEditVisit(-1, Patient_ID, Appointment_ID))
                {
                    VisitForm.StartPosition = FormStartPosition.CenterParent;
                    VisitForm.ShowDialog();
                }
            }
            _RefreshPatientsList();
        }

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            using (frmSelectPatientAppointment frm = new frmSelectPatientAppointment(-1, false))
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
            _RefreshPatientsList();
        }

        private void ucPatients_Load(object sender, EventArgs e)
        {
            _RefreshPatientsList();
        }

        private void tbPatientSearchBar_TextChanged(object sender, EventArgs e)
        {
            dgvPatients.DataSource = clsPatient.SearchPatients(tbPatientSearchBar.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbPatientSearchBar.Text = "ادخل اسم المريض او رقم الهاتف";
            _RefreshPatientsList();
        }
    }
}
