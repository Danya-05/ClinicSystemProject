namespace ClinicSystem.UI.UserControls
{
    partial class ucDashboard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvTodayAppointments = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblTodayAppointments = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlVisitSummary = new Guna.UI2.WinForms.Guna2Panel();
            this.lblVisitSummary = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pbImageBar = new Guna.UI2.WinForms.Guna2PictureBox();
            this.pbPayments = new Guna.UI2.WinForms.Guna2PictureBox();
            this.pbDoctors = new Guna.UI2.WinForms.Guna2PictureBox();
            this.pbAppointments = new Guna.UI2.WinForms.Guna2PictureBox();
            this.pbPatients = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lblPDescription = new System.Windows.Forms.Label();
            this.lblPNum = new System.Windows.Forms.Label();
            this.lblANum = new System.Windows.Forms.Label();
            this.lblADescription = new System.Windows.Forms.Label();
            this.lblPayNum = new System.Windows.Forms.Label();
            this.lblPayDescription = new System.Windows.Forms.Label();
            this.lblDNum = new System.Windows.Forms.Label();
            this.lblDDescription = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTodayAppointments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbImageBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPayments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDoctors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAppointments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPatients)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTodayAppointments
            // 
            this.dgvTodayAppointments.AllowUserToAddRows = false;
            this.dgvTodayAppointments.AllowUserToDeleteRows = false;
            this.dgvTodayAppointments.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvTodayAppointments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTodayAppointments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(76)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(31)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTodayAppointments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTodayAppointments.ColumnHeadersHeight = 45;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(227)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTodayAppointments.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvTodayAppointments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvTodayAppointments.Location = new System.Drawing.Point(23, 386);
            this.dgvTodayAppointments.Margin = new System.Windows.Forms.Padding(2);
            this.dgvTodayAppointments.Name = "dgvTodayAppointments";
            this.dgvTodayAppointments.ReadOnly = true;
            this.dgvTodayAppointments.RowHeadersVisible = false;
            this.dgvTodayAppointments.RowTemplate.Height = 24;
            this.dgvTodayAppointments.Size = new System.Drawing.Size(1100, 305);
            this.dgvTodayAppointments.TabIndex = 43;
            this.dgvTodayAppointments.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvTodayAppointments.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(76)))));
            this.dgvTodayAppointments.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvTodayAppointments.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTodayAppointments.ThemeStyle.HeaderStyle.Height = 45;
            this.dgvTodayAppointments.ThemeStyle.ReadOnly = true;
            this.dgvTodayAppointments.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvTodayAppointments.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.dgvTodayAppointments.ThemeStyle.RowsStyle.Height = 24;
            this.dgvTodayAppointments.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(227)))), ((int)(((byte)(242)))));
            this.dgvTodayAppointments.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(58)))));
            // 
            // lblTodayAppointments
            // 
            this.lblTodayAppointments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTodayAppointments.AutoSize = false;
            this.lblTodayAppointments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(31)))), ((int)(((byte)(72)))));
            this.lblTodayAppointments.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTodayAppointments.ForeColor = System.Drawing.Color.White;
            this.lblTodayAppointments.Location = new System.Drawing.Point(23, 363);
            this.lblTodayAppointments.Name = "lblTodayAppointments";
            this.lblTodayAppointments.Size = new System.Drawing.Size(1100, 29);
            this.lblTodayAppointments.TabIndex = 44;
            this.lblTodayAppointments.Text = "اليوم مواعيد \r\n";
            this.lblTodayAppointments.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlVisitSummary
            // 
            this.pnlVisitSummary.BackColor = System.Drawing.Color.White;
            this.pnlVisitSummary.Location = new System.Drawing.Point(23, 196);
            this.pnlVisitSummary.Name = "pnlVisitSummary";
            this.pnlVisitSummary.Size = new System.Drawing.Size(469, 330);
            this.pnlVisitSummary.TabIndex = 45;
            // 
            // lblVisitSummary
            // 
            this.lblVisitSummary.AutoSize = false;
            this.lblVisitSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(31)))), ((int)(((byte)(72)))));
            this.lblVisitSummary.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVisitSummary.ForeColor = System.Drawing.Color.White;
            this.lblVisitSummary.Location = new System.Drawing.Point(23, 170);
            this.lblVisitSummary.Name = "lblVisitSummary";
            this.lblVisitSummary.Size = new System.Drawing.Size(469, 29);
            this.lblVisitSummary.TabIndex = 46;
            this.lblVisitSummary.Text = "اليوم زيارات ملخص\r\n";
            this.lblVisitSummary.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbImageBar
            // 
            this.pbImageBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbImageBar.AutoRoundedCorners = true;
            this.pbImageBar.Image = global::ClinicSystem.UI.Resources.Neon_Heartbeat_Over_Teal_Waves;
            this.pbImageBar.ImageRotate = 0F;
            this.pbImageBar.Location = new System.Drawing.Point(23, 33);
            this.pbImageBar.Name = "pbImageBar";
            this.pbImageBar.Size = new System.Drawing.Size(1100, 104);
            this.pbImageBar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbImageBar.TabIndex = 0;
            this.pbImageBar.TabStop = false;
            // 
            // pbPayments
            // 
            this.pbPayments.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pbPayments.Image = global::ClinicSystem.UI.Resources.Payments_laber;
            this.pbPayments.ImageRotate = 0F;
            this.pbPayments.Location = new System.Drawing.Point(650, 363);
            this.pbPayments.Name = "pbPayments";
            this.pbPayments.Size = new System.Drawing.Size(326, 172);
            this.pbPayments.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPayments.TabIndex = 47;
            this.pbPayments.TabStop = false;
            // 
            // pbDoctors
            // 
            this.pbDoctors.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbDoctors.Image = global::ClinicSystem.UI.Resources.Doctors_label;
            this.pbDoctors.ImageRotate = 0F;
            this.pbDoctors.Location = new System.Drawing.Point(797, 363);
            this.pbDoctors.Name = "pbDoctors";
            this.pbDoctors.Size = new System.Drawing.Size(326, 172);
            this.pbDoctors.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbDoctors.TabIndex = 48;
            this.pbDoctors.TabStop = false;
            // 
            // pbAppointments
            // 
            this.pbAppointments.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pbAppointments.Image = global::ClinicSystem.UI.Resources.Appointments_label;
            this.pbAppointments.ImageRotate = 0F;
            this.pbAppointments.Location = new System.Drawing.Point(650, 170);
            this.pbAppointments.Name = "pbAppointments";
            this.pbAppointments.Size = new System.Drawing.Size(326, 172);
            this.pbAppointments.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbAppointments.TabIndex = 49;
            this.pbAppointments.TabStop = false;
            // 
            // pbPatients
            // 
            this.pbPatients.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbPatients.Image = global::ClinicSystem.UI.Resources.Patients_label;
            this.pbPatients.ImageRotate = 0F;
            this.pbPatients.Location = new System.Drawing.Point(797, 170);
            this.pbPatients.Name = "pbPatients";
            this.pbPatients.Size = new System.Drawing.Size(326, 172);
            this.pbPatients.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPatients.TabIndex = 50;
            this.pbPatients.TabStop = false;
            // 
            // lblPDescription
            // 
            this.lblPDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblPDescription.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPDescription.ForeColor = System.Drawing.Color.White;
            this.lblPDescription.Location = new System.Drawing.Point(944, 282);
            this.lblPDescription.Name = "lblPDescription";
            this.lblPDescription.Size = new System.Drawing.Size(144, 38);
            this.lblPDescription.TabIndex = 51;
            this.lblPDescription.Text = "مريض مسجل";
            this.lblPDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPNum
            // 
            this.lblPNum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPNum.BackColor = System.Drawing.Color.Transparent;
            this.lblPNum.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPNum.ForeColor = System.Drawing.Color.White;
            this.lblPNum.Location = new System.Drawing.Point(944, 236);
            this.lblPNum.Name = "lblPNum";
            this.lblPNum.Size = new System.Drawing.Size(144, 37);
            this.lblPNum.TabIndex = 52;
            this.lblPNum.Text = "0";
            this.lblPNum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblANum
            // 
            this.lblANum.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblANum.BackColor = System.Drawing.Color.Transparent;
            this.lblANum.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblANum.ForeColor = System.Drawing.Color.White;
            this.lblANum.Location = new System.Drawing.Point(792, 236);
            this.lblANum.Name = "lblANum";
            this.lblANum.Size = new System.Drawing.Size(144, 37);
            this.lblANum.TabIndex = 54;
            this.lblANum.Text = "0";
            this.lblANum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblADescription
            // 
            this.lblADescription.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblADescription.BackColor = System.Drawing.Color.Transparent;
            this.lblADescription.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblADescription.ForeColor = System.Drawing.Color.White;
            this.lblADescription.Location = new System.Drawing.Point(792, 282);
            this.lblADescription.Name = "lblADescription";
            this.lblADescription.Size = new System.Drawing.Size(144, 38);
            this.lblADescription.TabIndex = 53;
            this.lblADescription.Text = "موعد قادم";
            this.lblADescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPayNum
            // 
            this.lblPayNum.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblPayNum.BackColor = System.Drawing.Color.Transparent;
            this.lblPayNum.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayNum.ForeColor = System.Drawing.Color.White;
            this.lblPayNum.Location = new System.Drawing.Point(792, 426);
            this.lblPayNum.Name = "lblPayNum";
            this.lblPayNum.Size = new System.Drawing.Size(144, 37);
            this.lblPayNum.TabIndex = 58;
            this.lblPayNum.Text = "0 JD";
            this.lblPayNum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPayDescription
            // 
            this.lblPayDescription.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblPayDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblPayDescription.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayDescription.ForeColor = System.Drawing.Color.White;
            this.lblPayDescription.Location = new System.Drawing.Point(792, 472);
            this.lblPayDescription.Name = "lblPayDescription";
            this.lblPayDescription.Size = new System.Drawing.Size(144, 38);
            this.lblPayDescription.TabIndex = 57;
            this.lblPayDescription.Text = "ايرادات اليوم";
            this.lblPayDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDNum
            // 
            this.lblDNum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDNum.BackColor = System.Drawing.Color.Transparent;
            this.lblDNum.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDNum.ForeColor = System.Drawing.Color.White;
            this.lblDNum.Location = new System.Drawing.Point(944, 426);
            this.lblDNum.Name = "lblDNum";
            this.lblDNum.Size = new System.Drawing.Size(144, 37);
            this.lblDNum.TabIndex = 56;
            this.lblDNum.Text = "0";
            this.lblDNum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDDescription
            // 
            this.lblDDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblDDescription.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDDescription.ForeColor = System.Drawing.Color.White;
            this.lblDDescription.Location = new System.Drawing.Point(944, 472);
            this.lblDDescription.Name = "lblDDescription";
            this.lblDDescription.Size = new System.Drawing.Size(144, 38);
            this.lblDDescription.TabIndex = 55;
            this.lblDDescription.Text = "اطباء مسجلين";
            this.lblDDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ucDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblPayNum);
            this.Controls.Add(this.lblPayDescription);
            this.Controls.Add(this.lblDNum);
            this.Controls.Add(this.lblDDescription);
            this.Controls.Add(this.lblANum);
            this.Controls.Add(this.lblADescription);
            this.Controls.Add(this.lblPNum);
            this.Controls.Add(this.lblPDescription);
            this.Controls.Add(this.pbPatients);
            this.Controls.Add(this.pbAppointments);
            this.Controls.Add(this.pbDoctors);
            this.Controls.Add(this.pbPayments);
            this.Controls.Add(this.lblVisitSummary);
            this.Controls.Add(this.pnlVisitSummary);
            this.Controls.Add(this.lblTodayAppointments);
            this.Controls.Add(this.dgvTodayAppointments);
            this.Controls.Add(this.pbImageBar);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "ucDashboard";
            this.Size = new System.Drawing.Size(1165, 721);
            this.Load += new System.EventHandler(this.ucDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTodayAppointments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbImageBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPayments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDoctors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAppointments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPatients)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox pbImageBar;
        private Guna.UI2.WinForms.Guna2DataGridView dgvTodayAppointments;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTodayAppointments;
        private Guna.UI2.WinForms.Guna2Panel pnlVisitSummary;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblVisitSummary;
        private Guna.UI2.WinForms.Guna2PictureBox pbPayments;
        private Guna.UI2.WinForms.Guna2PictureBox pbDoctors;
        private Guna.UI2.WinForms.Guna2PictureBox pbAppointments;
        private Guna.UI2.WinForms.Guna2PictureBox pbPatients;
        private System.Windows.Forms.Label lblPDescription;
        private System.Windows.Forms.Label lblPNum;
        private System.Windows.Forms.Label lblANum;
        private System.Windows.Forms.Label lblADescription;
        private System.Windows.Forms.Label lblPayNum;
        private System.Windows.Forms.Label lblPayDescription;
        private System.Windows.Forms.Label lblDNum;
        private System.Windows.Forms.Label lblDDescription;
    }
}
