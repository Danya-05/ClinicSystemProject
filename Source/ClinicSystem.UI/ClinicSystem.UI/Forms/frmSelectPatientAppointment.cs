using ClinicBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicSystem.UI.Forms
{

    public partial class frmSelectPatientAppointment : Form
    {
        public int SelectedAppointmentID { get; private set; } = -1;
        public int SelectedPatientID { get; private set; } = -1;

        private int _Patient_ID;
        private clsPatient _Patient;

        private bool _IsAppointment = true;

        public frmSelectPatientAppointment(int Patient_ID = -1, bool IsForAppointment = true)
        {
            InitializeComponent();

            _Patient_ID = Patient_ID;
            _IsAppointment = IsForAppointment;

            if (_Patient_ID != -1)
                _Patient = clsPatient.Find(_Patient_ID);
        }

        private void frmSelectAppointment_Load(object sender, EventArgs e)
        {
            if (_Patient_ID != -1)
            {
                lblPatientIDNum.Text = _Patient.Patient_ID.ToString();
                lblPatientFullName.Text = _Patient.PAT_FirstName + " " + _Patient.PAT_LastName;
                
                lblPatientSearch.Visible = false;
                tbPatientSearchBar.Visible = false;
                btnClear.Visible = false;

                dgvPatientsAppointments.DataSource = clsAppointment.SearchAppointments(_Patient.PAT_FirstName);
            }
            else if (_IsAppointment)
            {
                lblPatientID.Text = " : جميع مواعيد المرضى ";
                lblPatientIDNum.Visible = false;
                lblPatientFullName.Visible = false;
                lblPatientName.Visible = false;

                lblPatientSearch.Visible = false;
                tbPatientSearchBar.Visible = false;
                btnClear.Visible = false;

                dgvPatientsAppointments.DataSource = clsAppointment.GetAllAppointments();
            }
            else
            {
                this.Text = "اختيار مريض";
                lblPatientID.Visible = false;
                lblPatientIDNum.Visible = false;
                lblPatientFullName.Visible = false;
                lblPatientName.Visible = false;
                lblTitle.Visible = false;

                dgvPatientsAppointments.DataSource = clsPatient.GetAllPatients();
            }
        }

        private void btnChooseSelection_Click(object sender, EventArgs e)
        {
            if (dgvPatientsAppointments.CurrentRow == null)
            {
                MessageBox.Show("Please select an appointment.");
                return;
            }

            if(_IsAppointment)
                SelectedAppointmentID = Convert.ToInt32(dgvPatientsAppointments.CurrentRow.Cells["Appointment_ID"].Value);

            SelectedPatientID = Convert.ToInt32(dgvPatientsAppointments.CurrentRow.Cells["Patient_ID"].Value);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void tbPatientSearchBar_TextChanged(object sender, EventArgs e)
        {
            dgvPatientsAppointments.DataSource = clsPatient.SearchPatients(tbPatientSearchBar.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbPatientSearchBar.Text = "ادخل اسم المريض او رقم الهاتف";
            dgvPatientsAppointments.DataSource = clsPatient.GetAllPatients();
        }
    }

}
