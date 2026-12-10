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
    public partial class frmMedicalFile : Form
    {
        clsPatient _Patient;

        public frmMedicalFile(int Patient_ID)
        {
            InitializeComponent();
            _Patient = clsPatient.Find(Patient_ID);
        }

        private void _LodeDate()
        {
            if (_Patient != null)
            {
                lblPatientIDNum.Text = _Patient.Patient_ID.ToString();
                lblFullName.Text = _Patient.PAT_FirstName.ToString() + " " + _Patient.PAT_LastName.ToString();
                dgvPreviousVisits.DataSource = clsMedicalVisit.GetAllMedicalVisitsForPatient(_Patient.Patient_ID);
                dgvPrescriptions.DataSource = clsPrescription.ShowAllPrescriptionForPatient(_Patient.Patient_ID);
                dgvDiagnoses.DataSource = clsDiagnosis.ShowAllDiagnosisForPatient(_Patient.Patient_ID);
            }
            else
            {
                MessageBox.Show("This form will be closed, No Patient with this ID");
                this.Close();
                return;
            }
        }

        private void frmMedicalFile_Load(object sender, EventArgs e)
        {
            _LodeDate();
        }
    }
}
