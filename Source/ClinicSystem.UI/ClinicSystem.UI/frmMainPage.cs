using ClinicSystem.UI.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicSystem.UI
{
    public partial class frmMainMenu : Form
    {
        // Original Colors
        private Color defaultButtonColor = Color.FromArgb(51, 51, 76);
        private Color homeButtonOriginalColor = Color.FromArgb(39, 39, 58);
        private Color defaultTitleBarColor = Color.FromArgb(33, 110, 171);
        private Button activeButton = null;

        public frmMainMenu()
        {
            InitializeComponent();
        }

        private Color GetActiveBtnColor(Button btn)
        {
            switch (btn.Name)
            {
                case "btnHomePage":
                    return Color.FromArgb(33, 110, 171);

                case "btnPatients":
                    return Color.FromArgb(0, 150, 136);

                case "btnAppointments":
                    return Color.FromArgb(103, 80, 164);

                case "btnVisits":
                    return Color.FromArgb(133, 139, 69);

                case "btnPayments":
                    return Color.FromArgb(192, 120, 50);

                case "btnUsers":
                    return Color.FromArgb(180, 70, 100);

                case "btnSettings":
                    return Color.FromArgb(90, 110, 140);

                default:
                    return defaultButtonColor;
            }
        }

        private Color GetOriginalBtnColor(Button btn)
        {
            if (btn.Name == "btnHomePage")
                return homeButtonOriginalColor;

            return defaultButtonColor;
        }

        private void OpenUserControl(UserControl uc, object btnSender)
        {
            // Reset previous active button
            if (activeButton != null)
            {
                activeButton.BackColor = GetOriginalBtnColor(activeButton);
            }

            uc.Dock = DockStyle.Fill;
            panelDesktop.Controls.Clear();
            panelDesktop.Controls.Add(uc);
            uc.BringToFront();

            // Check if sender is a Button
            if (btnSender is Button clickedButton)
            {
                Color selectedColor = GetActiveBtnColor(clickedButton);

                clickedButton.BackColor = selectedColor;
                activeButton = clickedButton;
                PanelTitleBar.BackColor = selectedColor;
                lblTitle.Text = clickedButton.Text;
            }
            else
            {
                // No active button
                activeButton = null;

                PanelTitleBar.BackColor = defaultTitleBarColor;
                lblTitle.Text = "الصفحة الرئيسية";
            }
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            OpenUserControl(new ucPatients(), sender);
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            OpenUserControl(new ucAppointments(), sender);
        }

        private void btnVisits_Click(object sender, EventArgs e)
        {
            OpenUserControl(new ucVisits(), sender);
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            OpenUserControl(new ucPayments(), sender);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            OpenUserControl(new ucUsers(), sender);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            OpenUserControl(new ucSettings(), sender);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("هل أنت متأكد أنك تريد تسجيل الخروج؟",
                                                    "تأكيد تسجيل الخروج",
                                    MessageBoxButtons.OKCancel,
                                    MessageBoxIcon.Question);

            if (result == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void btnHomePage_Click(object sender, EventArgs e)
        {
            OpenUserControl(new ucDashboard(), sender);
        }

        private void frmMainMenu_Load(object sender, EventArgs e)
        {
            
            OpenUserControl(new ucDashboard(), btnHomePage);
        }

    }
}
