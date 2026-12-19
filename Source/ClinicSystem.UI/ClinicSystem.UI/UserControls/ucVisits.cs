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
    public partial class ucVisits : UserControl
    {
        public ucVisits()
        {
            InitializeComponent();
        }

        private void _RefreshVisitsList()
        {
            dgvVisits.DataSource = clsMedicalVisit.GetAllMedicalVisits();
        }

        private void btnAddVisit_Click(object sender, EventArgs e)
        {
            using (frmSelectPatientAppointment frm = new frmSelectPatientAppointment())
            {
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() != DialogResult.OK)
                    return;

                using (frmAddEditVisit VisitForm = new frmAddEditVisit(-1,frm.SelectedPatientID,frm.SelectedAppointmentID))
                {
                    VisitForm.StartPosition = FormStartPosition.CenterParent;
                    VisitForm.ShowDialog();
                }
            }
            _RefreshVisitsList();
        }

        private void btnEditVisit_Click(object sender, EventArgs e)
        {
            Forms.frmAddEditVisit frm = new frmAddEditVisit(Convert.ToInt32(dgvVisits.CurrentRow.Cells[0].Value)
                , Convert.ToInt32(dgvVisits.CurrentRow.Cells[1].Value),
                  Convert.ToInt32(dgvVisits.CurrentRow.Cells[4].Value));
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(this);
            _RefreshVisitsList();
        }

        private void btnShowVisit_Click(object sender, EventArgs e)
        {
            Forms.frmAddEditVisit frm = new frmAddEditVisit(Convert.ToInt32(dgvVisits.CurrentRow.Cells[0].Value)
                , Convert.ToInt32(dgvVisits.CurrentRow.Cells[1].Value),
                  Convert.ToInt32(dgvVisits.CurrentRow.Cells[4].Value),frmAddEditVisit.enMode.View);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(this);
            _RefreshVisitsList();
        }

        private void ucVisits_Load(object sender, EventArgs e)
        {
            _RefreshVisitsList();
        }

        private void tbVisitSearchBar_TextChanged(object sender, EventArgs e)
        {
            dgvVisits.DataSource = clsMedicalVisit.SearchMedicalVisits(tbVisitSearchBar.Text);
        }

        private void dtpCalendar_ValueChanged(object sender, EventArgs e)
        {
            dgvVisits.DataSource = clsMedicalVisit.SearchMedicalVisits(dtpCalendar.Value.Date.ToString("yyyy-MM-dd"));
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbVisitSearchBar.Text = "ادخل رقم الزيارة او المريض";
            dtpCalendar.Value = DateTime.Now;
            _RefreshVisitsList();
        }
    }
}
