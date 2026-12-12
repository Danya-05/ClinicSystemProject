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

    public partial class frmSelectAppointment : Form
    {
        public int SelectedAppointmentID { get; private set; } = -1;
        public int SelectedPatientID { get; private set; } = -1;

        private int _Patient_ID;
        private clsPatient _Patient;

        public frmSelectAppointment(int Patient_ID = -1)
        {
            InitializeComponent();

            _Patient_ID = Patient_ID;

            if (_Patient_ID != -1)
                _Patient = clsPatient.Find(_Patient_ID);
        }

        private void frmSelectAppointment_Load(object sender, EventArgs e)
        {
            if (_Patient_ID != -1)
            {
                lblPatientIDNum.Text = _Patient.Patient_ID.ToString();
                lblPatientFullName.Text =
                    _Patient.PAT_FirstName + " " + _Patient.PAT_LastName;

                dgvPatientsAppointments.DataSource = clsAppointment.SearchAppointments(_Patient.PAT_FirstName);
            }
            else
            {
                lblPatientID.Text = " : جميع مواعيد المرضى ";
                lblPatientIDNum.Visible = false;
                lblPatientFullName.Visible = false;
                lblPatientName.Visible = false;

                dgvPatientsAppointments.DataSource = clsAppointment.GetAllAppointments();
            }
        }

        private void btnChooseSelection_Click(object sender, EventArgs e)
        {
            if (dgvPatientsAppointments.CurrentRow == null)
            {
                MessageBox.Show("Please select an appointment.");
                return;
            }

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
    }

}
