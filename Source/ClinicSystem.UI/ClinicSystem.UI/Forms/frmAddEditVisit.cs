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
    public partial class frmAddEditVisit : Form
    {
        int _Visit_ID;
        clsPatient _Patient;
        clsAppointment _Appointment;
        clsMedicalVisit _Visit;
        clsDoctor _Doctor;
        clsUser _User;
        public enum enMode { AddNew = 0, Update = 1, View = 2 };
        private enMode _Mode;

        public frmAddEditVisit(int Visit_ID, int Patient_ID, int Appointment_ID)
        {
            InitializeComponent();
            _Visit_ID = Visit_ID;

            if (_Visit_ID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

            _Patient = clsPatient.Find(Patient_ID);
            _Appointment = clsAppointment.FindAppointment(Appointment_ID);

        }

        public frmAddEditVisit(int Visit_ID, int Patient_ID, int Appointment_ID, enMode Mode)
        {
            InitializeComponent();
            _Visit_ID = Visit_ID;

            _Mode = enMode.View;

            _Patient = clsPatient.Find(Patient_ID);
            _Appointment = clsAppointment.FindAppointment(Appointment_ID);

        }

        private void btnShowMedicalFile_Click(object sender, EventArgs e)
        {
            Forms.frmMedicalFile frm = new frmMedicalFile(_Patient.Patient_ID);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(this);
        }

        public void SetViewMode()
        {
            // Hide Buttons
            btnShowMedicalFile.Visible = false;
            btnSaveChanges.Visible = false;
            btnCancel.Visible = false;

            // Make RichTextBoxes ReadOnly
            rtbDiagnosis.ReadOnly = true;
            rtbPrescription.ReadOnly = true;
            rtbFees.ReadOnly = true;
            rtbNotes.ReadOnly = true;

            // Make RichTextBoxes with white back color
            rtbDiagnosis.BackColor = Color.White;
            rtbPrescription.BackColor = Color.White;
            rtbFees.BackColor = Color.White;
            rtbNotes.BackColor = Color.White;

            this.Text = "عرض زيارة";
        }

        private void _LodeDate()
        {
            if (_Mode == enMode.AddNew)
            {
                this.Text = "اضافة زيارة";
                _Visit = new clsMedicalVisit();

                lblAppointmentIDNum.Text = _Appointment.Appointment_ID.ToString();
                lblPatientFullName.Text = _Patient.PAT_FirstName + " " + _Patient.PAT_LastName;

                _Doctor = clsDoctor.FindDoctorByID(_Appointment.Doctor_ID);
                _User = clsUser.Find(_Doctor.User_ID);
                lblDoctorFullName.Text = _User.User_FirstName + " " + _User.User_LastName;

                dtpVisitDate.Value = _Appointment.Appointment_Date;
                dtpVisitTime.Value = DateTime.Today.Add(_Appointment.Appointment_Time);
                return;
            }
            _Visit = clsMedicalVisit.FindMedicalVisit(_Visit_ID);

            if (_Visit == null || _Appointment == null || _Patient == null)
            {
                MessageBox.Show("This form will be closed, No Patient with this ID");
                this.Close();
                return;
            }

            this.Text = "تعديل زيارة";

            if (_Mode == enMode.View)
                SetViewMode();

            lblVisitIDNum.Text = _Visit.MedicalVisit_ID.ToString();
            lblAppointmentIDNum.Text = _Appointment.Appointment_ID.ToString();
            lblPatientFullName.Text = _Patient.PAT_FirstName + " " + _Patient.PAT_LastName;

            _Doctor = clsDoctor.FindDoctorByID(_Appointment.Doctor_ID);
            _User = clsUser.Find(_Doctor.User_ID);
            lblDoctorFullName.Text = _User.User_FirstName + " " + _User.User_LastName;

            dtpVisitDate.Value = clsAppointment.FindAppointment(_Visit.Appointment_ID).Appointment_Date;
            dtpVisitTime.Value = DateTime.Today.Add(clsAppointment.FindAppointment(_Visit.Appointment_ID).Appointment_Time);

            clsDiagnosis Diagnosis = clsDiagnosis.FindDiagnosisByVisitID(_Visit.MedicalVisit_ID);
            if (Diagnosis != null)
                rtbDiagnosis.Text = Diagnosis.Diagnosis_Name;
            else
                rtbDiagnosis.Text = "";

            clsPrescription Prescription = clsPrescription.FindPrescriptionByVisitID(_Visit.MedicalVisit_ID);
            if (Prescription != null)
            {
                rtbPrescription.Text = Prescription.PRE_Medicine;
                rtbNotes.Text = Prescription.PRE_Notes;
            }
            else
            { 
                rtbPrescription.Text = "";
                rtbNotes.Text = "";
            }

           rtbFees.Text = _Visit.MedicalVisit_Fee.ToString();

        }

        private void frmAddEditVisit_Load(object sender, EventArgs e)
        {
            _LodeDate();
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            _Visit.MedicalVisit_Fee = Convert.ToDecimal(rtbFees.Text);
            _Visit.Appointment_ID = _Appointment.Appointment_ID;

            if (!_Visit.Save())
            {
                MessageBox.Show("خطأ: لم يتم حفظ بيانات الزيارة");
                return;
            }
            else 
            {
                if (!string.IsNullOrWhiteSpace(rtbDiagnosis.Text))
                {
                    clsDiagnosis _Diagnosis = clsDiagnosis.FindDiagnosisByVisitID(_Visit.MedicalVisit_ID);

                    if (_Diagnosis == null)
                    {
                        _Diagnosis = new clsDiagnosis();
                        _Diagnosis.Diagnosis_Name = rtbDiagnosis.Text;
                        _Diagnosis.MedicalVisit_ID = _Visit.MedicalVisit_ID;

                        _Diagnosis.AddThisDiagnosis();
                    }
                    else
                    {
                        _Diagnosis.Diagnosis_Name = rtbDiagnosis.Text;
                        _Diagnosis.UpdateThisDiagnosis();
                    }
                }
                if (!string.IsNullOrWhiteSpace(rtbPrescription.Text))
                {
                    clsPrescription _Prescription = clsPrescription.FindPrescriptionByVisitID(_Visit.MedicalVisit_ID);

                    if (_Prescription == null)
                    {
                        _Prescription = new clsPrescription();
                        _Prescription.PRE_Medicine = rtbPrescription.Text;
                        _Prescription.PRE_Notes = rtbNotes.Text;
                        _Prescription.MedicalVisit_ID = _Visit.MedicalVisit_ID;

                        _Prescription.AddThisPrescription();
                    }
                    else
                    {
                        _Prescription.PRE_Medicine = rtbPrescription.Text;
                        _Prescription.PRE_Notes = rtbNotes.Text;

                        _Prescription.UpdateThisPrescription();
                    }
                }
            }
            MessageBox.Show("تم حفظ الزيارة بنجاح");
            _Mode = enMode.Update;
            this.Text = "تعديل زيارة";
            lblVisitIDNum.Text = _Visit.MedicalVisit_ID.ToString();
            _Appointment.Appointment_Status = "مكتمل";
            _Appointment.Save();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "هل أنت متأكد من إلغاء التعديلات؟",
            "تأكيد الإلغاء",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Question);

            if (result == DialogResult.OK)
            {
                this.Close();
            }
        }
    }
}
