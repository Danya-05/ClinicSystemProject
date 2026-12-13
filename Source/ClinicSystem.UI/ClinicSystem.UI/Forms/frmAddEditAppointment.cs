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
    public partial class frmAddEditAppointment : Form
    {
        int _Appointment_ID;
        clsPatient _Patient;
        clsAppointment _Appointment;
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        public frmAddEditAppointment(int Appointment_ID,int Patient_ID)
        {
            InitializeComponent();
            _Appointment_ID = Appointment_ID;

            if (_Appointment_ID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

            _Patient = clsPatient.Find(Patient_ID);
        }

        private void _FillDoctorsInComboBox()
        {
            DataTable dtDoctors = clsDoctor.GetAllDoctorsName();

            cbDoctors.DataSource = dtDoctors;
            cbDoctors.DisplayMember = "DoctorName";
            cbDoctors.ValueMember = "Doctor_ID";
        }

        private string _GetAppointmentStatus()
        {
            switch (_Appointment.Appointment_Status)
            {
                case "Scheduled":
                case "مجدول":
                    return "مجدول";

                case "Completed":
                case "مكتمل":
                    return "مكتمل";

                case "Cancelled":
                case "ملغي":
                    return "ملغي";

                default:
                    return null;
            }
        }

        private void _LodeDate()
        {
            if (_Mode == enMode.AddNew)
            {
                this.Text = "اضافة موعد";
                _Appointment = new clsAppointment();

                lblPatientIDNum.Text = _Patient.Patient_ID.ToString();
                dtpAppointmentDate.Value = DateTime.Today;
                dtpAppointmentTime.Value = DateTime.Now;
                _FillDoctorsInComboBox();
                cbDoctors.SelectedIndex = -1;
                cbStatus.SelectedIndex = 0;
                return;
            }
            _Appointment = clsAppointment.FindAppointment(_Appointment_ID);

            if (_Appointment == null || _Patient == null)
            {
                MessageBox.Show("This form will be closed, No Patient with this ID");
                this.Close();
                return;
            }

            this.Text = "تعديل موعد";
            lblAppointmentIDNum.Text = _Appointment.Appointment_ID.ToString();
            lblPatientIDNum.Text = _Patient.Patient_ID.ToString();
            dtpAppointmentDate.Value = _Appointment.Appointment_Date;
            dtpAppointmentTime.Value = DateTime.Today.Add(_Appointment.Appointment_Time);
            _FillDoctorsInComboBox();
            cbDoctors.SelectedValue = _Appointment.Doctor_ID;
            
            string Status = _GetAppointmentStatus();
            if (Status != null)
                cbStatus.SelectedIndex = cbStatus.FindStringExact(Status);
            else
                cbStatus.SelectedIndex = -1;

        }

        private void frmAddEditAppointment_Load(object sender, EventArgs e)
        {
            _LodeDate();
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {            
            _Appointment.Patient_ID = _Patient.Patient_ID;
            _Appointment.Appointment_Date = dtpAppointmentDate.Value;
            _Appointment.Appointment_Time = dtpAppointmentTime.Value.TimeOfDay;
            _Appointment.Doctor_ID = Convert.ToInt32(cbDoctors.SelectedValue);
            _Appointment.Appointment_Status = cbStatus.Text;

            if (!_Appointment.Save())
            {
                MessageBox.Show("خطأ: لم يتم حفظ بيانات الموعد");
                return;
            }

            MessageBox.Show("تم حفظ الموعد بنجاح");

            _Mode = enMode.Update;
            this.Text = "تعديل موعد";
            lblAppointmentIDNum.Text = _Appointment.Appointment_ID.ToString();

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
