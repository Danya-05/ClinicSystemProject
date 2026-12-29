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

namespace ClinicSystem.UI.UserControls
{
    public partial class ucDashboard : UserControl
    {
        public ucDashboard()
        {
            InitializeComponent();
        }

        private void _RefreshAppointmentsListAndLabels()
        {
            dgvTodayAppointments.DataSource = clsAppointment.GetAppointmentsToday();
            lblPNum.Text = clsPatient.GetAllPatients().Rows.Count.ToString();
            lblANum.Text = clsAppointment.TotalScheduledAppointments().ToString();
            lblDNum.Text = clsDoctor.GetAllDoctors().Rows.Count.ToString();
            lblPayNum.Text = clsPayment.GetDailyEarnings().ToString() +" JD";
        }

        private void ucDashboard_Load(object sender, EventArgs e)
        {
            // Patient label
            Point labelPositionPD = lblPDescription.Parent.PointToScreen(lblPDescription.Location);
            Point labelPositionPN = lblPNum.Parent.PointToScreen(lblPNum.Location);

            pbPatients.Controls.Add(lblPDescription);
            pbPatients.Controls.Add(lblPNum);

            lblPDescription.Location = pbPatients.PointToClient(labelPositionPD);
            lblPNum.Location = pbPatients.PointToClient(labelPositionPN);

            lblPDescription.BackColor = Color.Transparent;
            lblPDescription.BringToFront();
            lblPNum.BackColor = Color.Transparent;
            lblPNum.BringToFront();

            // Appointment label
            Point labelPositionAD = lblADescription.Parent.PointToScreen(lblADescription.Location);
            Point labelPositionAN = lblANum.Parent.PointToScreen(lblANum.Location);

            pbAppointments.Controls.Add(lblADescription);
            pbAppointments.Controls.Add(lblANum);

            lblADescription.Location = pbAppointments.PointToClient(labelPositionAD);
            lblANum.Location = pbAppointments.PointToClient(labelPositionAN);

            lblADescription.BackColor = Color.Transparent;
            lblADescription.BringToFront();
            lblANum.BackColor = Color.Transparent;
            lblANum.BringToFront();

            // Doctor label
            Point labelPositionDD = lblDDescription.Parent.PointToScreen(lblDDescription.Location);
            Point labelPositionDN = lblDNum.Parent.PointToScreen(lblDNum.Location);

            pbDoctors.Controls.Add(lblDDescription);
            pbDoctors.Controls.Add(lblDNum);

            lblDDescription.Location = pbDoctors.PointToClient(labelPositionDD);
            lblDNum.Location = pbDoctors.PointToClient(labelPositionDN);

            lblDDescription.BackColor = Color.Transparent;
            lblDDescription.BringToFront();
            lblDNum.BackColor = Color.Transparent;
            lblDNum.BringToFront();

            // Payments label
            Point labelPositionPayD = lblPayDescription.Parent.PointToScreen(lblPayDescription.Location);
            Point labelPositionPayN = lblPayNum.Parent.PointToScreen(lblPayNum.Location);

            pbPayments.Controls.Add(lblPayDescription);
            pbPayments.Controls.Add(lblPayNum);

            lblPayDescription.Location = pbPayments.PointToClient(labelPositionPayD);
            lblPayNum.Location = pbPayments.PointToClient(labelPositionPayN);

            lblPayDescription.BackColor = Color.Transparent;
            lblPayDescription.BringToFront();
            lblPayNum.BackColor = Color.Transparent;
            lblPayNum.BringToFront();

            _RefreshAppointmentsListAndLabels();

        }
    }
}
