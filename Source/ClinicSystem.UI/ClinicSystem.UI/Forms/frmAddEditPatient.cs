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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ClinicSystem.UI.Forms
{
    public partial class frmAddEditPatient : Form
    {

        int _Patient_ID;
        clsPatient _Patient;
        clsInsurance _Insurance = null;
        private bool _IsInsuranceExists = false;

        public enum enMode { AddNew = 0, Update = 1};
        private enMode _Mode;

        public frmAddEditPatient(int Patient_ID)
        {
            InitializeComponent();

            _Patient_ID = Patient_ID;

            if (_Patient_ID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private void TrackBarPercentage_ValueChanged(object sender, EventArgs e)
        {
            lblPercentage.Text = TrackBarPercentage.Value + "%";
        }

        private void rbYes_CheckedChanged(object sender, EventArgs e)
        {
            pnlInsuranceOptions.Enabled = rbYes.Checked;

            if (rbYes.Checked && _Insurance == null)
            {
                _Insurance = new clsInsurance();
            }
        }

        private int CalculateAge()
        {
            DateTime birthDate = _Patient.PAT_BirthDate.Value;
            DateTime today = DateTime.Today;

            int age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age))
                age--;
            return age;
        }

        private void _LodeDate()
        {
            if (_Mode == enMode.AddNew)
            {
                this.Text = "اضافة مريض";
                _Patient = new clsPatient();
                return;
            }

            _Patient = clsPatient.Find(_Patient_ID);
            if(_Patient == null)
            {
                MessageBox.Show("This form will be closed, No Patient with this ID");
                this.Close();
                return;
            }

            this.Text = "تعديل مريض";
            lblPatientIDNum.Text = _Patient.Patient_ID.ToString();
            tbFirstName.Text = _Patient.PAT_FirstName;
            tbLastName.Text = _Patient.PAT_LastName;
            dtpBirthDate.Value = _Patient.PAT_BirthDate.Value;
            lblAgeNum.Text = CalculateAge().ToString();
            (_Patient.PAT_Gender == "Male" ? rbMale : rbFemale).Checked = true;
            tbPhoneNumber.Text = _Patient.PAT_PhoneNumber;
            tbChronicDiseases.Text = _Patient.PAT_ChronicDiseases;
            tbAllergic.Text = _Patient.PAT_Allergies;

            _Insurance = clsInsurance.Find(_Patient_ID);
            if (_Insurance != null)
            {
                _IsInsuranceExists = true;
                rbYes.Checked = true;
                tbInsuranceNum.Text = _Insurance.Insurance_ID.ToString();
                TrackBarPercentage.Value = Convert.ToInt32(_Insurance.Insurance_Rate);
                dtpExpier.Value = _Insurance.Insurance_ExpiryDate.Value;
            }
            else
            {
                _IsInsuranceExists = false;
                rbNo.Checked = true;
            }


        }

        private void frmAddEditPatient_Load(object sender, EventArgs e)
        {
            _LodeDate();
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            _Patient.PAT_FirstName = tbFirstName.Text;
            _Patient.PAT_LastName = tbLastName.Text;
            _Patient.PAT_BirthDate = dtpBirthDate.Value;
            _Patient.PAT_Gender = (rbMale.Checked ? "Male" : "Female");
            _Patient.PAT_PhoneNumber = tbPhoneNumber.Text;
            _Patient.PAT_ChronicDiseases = tbChronicDiseases.Text;
            _Patient.PAT_Allergies = tbAllergic.Text;

            if (!_Patient.Save())
            {
                MessageBox.Show("خطأ: لم يتم حفظ بيانات المريض");
                return;
            }

            MessageBox.Show("تم حفظ المريض بنجاح");

            if (rbYes.Checked)
            {
                if (_Insurance != null)
                    _Insurance = new clsInsurance();

                _Insurance.Insurance_Rate = TrackBarPercentage.Value;
                _Insurance.Insurance_ExpiryDate = dtpExpier.Value;
                _Insurance.Patient_ID = _Patient.Patient_ID;

                bool InsuranceSaved;
                if (_IsInsuranceExists)
                    InsuranceSaved = _Insurance.UpdateInsurance();
                else
                {
                    InsuranceSaved = _Insurance.AddNewInsurance();
                    tbInsuranceNum.Text = _Insurance.Insurance_ID.ToString();
                }
                if (!InsuranceSaved)
                {
                    MessageBox.Show("فشل حفظ بيانات التأمين");
                    return;
                }
            }
            
            _Mode = enMode.Update;
            this.Text = "تعديل مريض";
            lblPatientIDNum.Text = _Patient.Patient_ID.ToString();
            lblAgeNum.Text = CalculateAge().ToString();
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
