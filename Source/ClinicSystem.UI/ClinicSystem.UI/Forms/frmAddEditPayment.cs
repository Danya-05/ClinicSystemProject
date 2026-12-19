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
using TheArtOfDevHtmlRenderer.Adapters;

namespace ClinicSystem.UI.Forms
{
    public partial class frmAddEditPayment : Form
    {
        private int _Payment_ID;
        clsPatient _Patient;
        clsPayment _Payment;

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;


        public frmAddEditPayment(int Payment_ID,int Patient_ID)
        {
            InitializeComponent();
            _Payment_ID = Payment_ID;

            if (_Payment_ID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

            _Patient = clsPatient.Find(Patient_ID);
        }

        private void _SetPaymentMethod()
        {
            switch (_Payment.Payment_Method)
            {
                case "Cash":
                    rbCash.Checked = true;
                    break;

                case "Visa":
                    rbVisa.Checked = true;
                    break;

                case "Click":
                    rbClick.Checked = true;
                    break;
            }
        }

        private string _GetPaymentMethod()
        {
            if (rbCash.Checked)
                return "Cash";

            if (rbVisa.Checked)
                return "Visa";

            if (rbClick.Checked)
                return "Click";

            return "";
        }

        private void _LodeDate()
        {
            if (_Mode == enMode.AddNew && _Patient != null)
            {
                this.Text = "اضافة دفعة";
                _Payment = new clsPayment();

                lblPatientIDNum.Text = _Patient.Patient_ID.ToString();
                lblFullName.Text = _Patient.PAT_FirstName + " " + _Patient.PAT_LastName;
                dtpDate.Value = DateTime.Today;
                dtpTime.Value = DateTime.Now;
                lblTotalAmountNum.Text = "JD " + _Patient.Total_Fees.ToString();
                lblTotalPayedNum.Text = "JD " + _Patient.Total_Paid.ToString();
                lblRemainingNum.Text = "JD " + _Patient.Remaining_Amount.ToString();
                return;
            }
            _Payment = clsPayment.Find(_Payment_ID);

            if (_Payment == null || _Patient == null)
            {
                MessageBox.Show("This form will be closed, No Patient with this ID");
                this.Close();
                return;
            }

            this.Text = "تعديل دفعة";
            lblPaymenIDNum.Text = _Payment.Payment_ID.ToString();
            lblPatientIDNum.Text = _Patient.Patient_ID.ToString();
            lblFullName.Text = _Patient.PAT_FirstName + " " + _Patient.PAT_LastName;
            dtpDate.Value = _Payment.Payment_Date;
            dtpTime.Value = DateTime.Today.Add(_Payment.Payment_Time);
            lblTotalAmountNum.Text = "JD " + _Patient.Total_Fees.ToString();
            lblTotalPayedNum.Text = "JD " + _Patient.Total_Paid.ToString();
            lblRemainingNum.Text = "JD " + _Patient.Remaining_Amount.ToString();
            rtbPayed.Text = _Payment.Payment_Amount.ToString();
            _SetPaymentMethod();
        }

        private void frmAddEditPayment_Load(object sender, EventArgs e)
        {
            _LodeDate();
        }
        
        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            _Payment.Payment_Date = dtpDate.Value;
            _Payment.Payment_Time = dtpTime.Value.TimeOfDay;
            _Payment.Payment_Amount = Convert.ToDecimal(rtbPayed.Text);
            _Payment.Payment_Method = _GetPaymentMethod();
            _Payment.Patient_ID = _Patient.Patient_ID;

            if (!_Payment.Save())
            {
                MessageBox.Show("خطأ: لم يتم حفظ بيانات دفعة");
                return;
            }

            MessageBox.Show("تم حفظ دفعة بنجاح");

            _Mode = enMode.Update;
            this.Text = "تعديل دفعة";
            lblPaymenIDNum.Text = _Payment.Payment_ID.ToString();

            _Patient = clsPatient.Find(_Patient.Patient_ID);
            lblTotalAmountNum.Text = "JD " + _Patient.Total_Fees.ToString();
            lblTotalPayedNum.Text = "JD " + _Patient.Total_Paid.ToString();
            lblRemainingNum.Text = "JD " + _Patient.Remaining_Amount.ToString();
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
