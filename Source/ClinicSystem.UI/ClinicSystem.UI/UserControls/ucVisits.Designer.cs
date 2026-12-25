namespace ClinicSystem.UI.UserControls
{
    partial class ucVisits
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
            this.dtpCalendar = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddVisit = new Guna.UI2.WinForms.Guna2Button();
            this.btnEditVisit = new Guna.UI2.WinForms.Guna2Button();
            this.btnShowVisitDetails = new Guna.UI2.WinForms.Guna2Button();
            this.lblNote = new System.Windows.Forms.Label();
            this.tbVisitSearchBar = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblVisitSearch = new System.Windows.Forms.Label();
            this.dgvVisits = new Guna.UI2.WinForms.Guna2DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpCalendar
            // 
            this.dtpCalendar.BackColor = System.Drawing.Color.Transparent;
            this.dtpCalendar.Checked = true;
            this.dtpCalendar.FillColor = System.Drawing.Color.LightGray;
            this.dtpCalendar.Font = new System.Drawing.Font("Segoe UI Light", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCalendar.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpCalendar.Location = new System.Drawing.Point(275, 36);
            this.dtpCalendar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpCalendar.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpCalendar.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpCalendar.Name = "dtpCalendar";
            this.dtpCalendar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpCalendar.Size = new System.Drawing.Size(255, 30);
            this.dtpCalendar.TabIndex = 52;
            this.dtpCalendar.UseTransparentBackground = true;
            this.dtpCalendar.Value = new System.DateTime(2026, 11, 18, 15, 27, 27, 776);
            this.dtpCalendar.ValueChanged += new System.EventHandler(this.dtpCalendar_ValueChanged);
            // 
            // btnClear
            // 
            this.btnClear.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClear.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClear.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClear.FillColor = System.Drawing.Color.Silver;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(153, 36);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(104, 30);
            this.btnClear.TabIndex = 50;
            this.btnClear.Text = "تفريغ";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnAddVisit
            // 
            this.btnAddVisit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddVisit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddVisit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddVisit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddVisit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddVisit.FillColor = System.Drawing.Color.Silver;
            this.btnAddVisit.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnAddVisit.ForeColor = System.Drawing.Color.Black;
            this.btnAddVisit.Location = new System.Drawing.Point(881, 498);
            this.btnAddVisit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAddVisit.Name = "btnAddVisit";
            this.btnAddVisit.Size = new System.Drawing.Size(157, 62);
            this.btnAddVisit.TabIndex = 49;
            this.btnAddVisit.Text = "انشاء زيارة";
            this.btnAddVisit.Click += new System.EventHandler(this.btnAddVisit_Click);
            // 
            // btnEditVisit
            // 
            this.btnEditVisit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditVisit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEditVisit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEditVisit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEditVisit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEditVisit.FillColor = System.Drawing.Color.Silver;
            this.btnEditVisit.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnEditVisit.ForeColor = System.Drawing.Color.Black;
            this.btnEditVisit.Location = new System.Drawing.Point(652, 498);
            this.btnEditVisit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEditVisit.Name = "btnEditVisit";
            this.btnEditVisit.Size = new System.Drawing.Size(157, 62);
            this.btnEditVisit.TabIndex = 48;
            this.btnEditVisit.Text = "تعديل زيارة";
            this.btnEditVisit.Click += new System.EventHandler(this.btnEditVisit_Click);
            // 
            // btnShowVisitDetails
            // 
            this.btnShowVisitDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnShowVisitDetails.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnShowVisitDetails.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnShowVisitDetails.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnShowVisitDetails.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnShowVisitDetails.FillColor = System.Drawing.Color.Silver;
            this.btnShowVisitDetails.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnShowVisitDetails.ForeColor = System.Drawing.Color.Black;
            this.btnShowVisitDetails.Location = new System.Drawing.Point(423, 498);
            this.btnShowVisitDetails.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnShowVisitDetails.Name = "btnShowVisitDetails";
            this.btnShowVisitDetails.Size = new System.Drawing.Size(157, 62);
            this.btnShowVisitDetails.TabIndex = 46;
            this.btnShowVisitDetails.Text = "عرض تفاصيل زيارة";
            this.btnShowVisitDetails.Click += new System.EventHandler(this.btnShowVisit_Click);
            // 
            // lblNote
            // 
            this.lblNote.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI Light", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNote.ForeColor = System.Drawing.Color.Black;
            this.lblNote.Location = new System.Drawing.Point(748, 446);
            this.lblNote.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(214, 20);
            this.lblNote.TabIndex = 45;
            this.lblNote.Text = " حدد الزيارة من الجدول قبل الاختيار *";
            this.lblNote.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // tbVisitSearchBar
            // 
            this.tbVisitSearchBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbVisitSearchBar.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbVisitSearchBar.DefaultText = "ادخل رقم الزيارة او المريض";
            this.tbVisitSearchBar.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbVisitSearchBar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbVisitSearchBar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbVisitSearchBar.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbVisitSearchBar.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbVisitSearchBar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbVisitSearchBar.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbVisitSearchBar.Location = new System.Drawing.Point(275, 36);
            this.tbVisitSearchBar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbVisitSearchBar.Name = "tbVisitSearchBar";
            this.tbVisitSearchBar.PlaceholderText = "";
            this.tbVisitSearchBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tbVisitSearchBar.SelectedText = "";
            this.tbVisitSearchBar.Size = new System.Drawing.Size(553, 30);
            this.tbVisitSearchBar.TabIndex = 43;
            this.tbVisitSearchBar.TextChanged += new System.EventHandler(this.tbVisitSearchBar_TextChanged);
            // 
            // lblVisitSearch
            // 
            this.lblVisitSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVisitSearch.AutoSize = true;
            this.lblVisitSearch.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVisitSearch.ForeColor = System.Drawing.Color.Black;
            this.lblVisitSearch.Location = new System.Drawing.Point(835, 36);
            this.lblVisitSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVisitSearch.Name = "lblVisitSearch";
            this.lblVisitSearch.Size = new System.Drawing.Size(148, 25);
            this.lblVisitSearch.TabIndex = 42;
            this.lblVisitSearch.Text = " : البحث عن زيارة ";
            this.lblVisitSearch.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // dgvVisits
            // 
            this.dgvVisits.AllowUserToAddRows = false;
            this.dgvVisits.AllowUserToDeleteRows = false;
            this.dgvVisits.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvVisits.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvVisits.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(76)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(133)))), ((int)(((byte)(139)))), ((int)(((byte)(69)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvVisits.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvVisits.ColumnHeadersHeight = 45;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 12F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(227)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvVisits.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvVisits.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvVisits.Location = new System.Drawing.Point(153, 102);
            this.dgvVisits.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvVisits.Name = "dgvVisits";
            this.dgvVisits.ReadOnly = true;
            this.dgvVisits.RowHeadersVisible = false;
            this.dgvVisits.RowTemplate.Height = 24;
            this.dgvVisits.Size = new System.Drawing.Size(885, 324);
            this.dgvVisits.TabIndex = 53;
            this.dgvVisits.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvVisits.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(76)))));
            this.dgvVisits.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvVisits.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvVisits.ThemeStyle.HeaderStyle.Height = 45;
            this.dgvVisits.ThemeStyle.ReadOnly = true;
            this.dgvVisits.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.dgvVisits.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.dgvVisits.ThemeStyle.RowsStyle.Height = 24;
            this.dgvVisits.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(227)))), ((int)(((byte)(242)))));
            this.dgvVisits.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(58)))));
            // 
            // ucVisits
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvVisits);
            this.Controls.Add(this.dtpCalendar);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAddVisit);
            this.Controls.Add(this.btnEditVisit);
            this.Controls.Add(this.btnShowVisitDetails);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.tbVisitSearchBar);
            this.Controls.Add(this.lblVisitSearch);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ucVisits";
            this.Size = new System.Drawing.Size(1169, 697);
            this.Load += new System.EventHandler(this.ucVisits_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DateTimePicker dtpCalendar;
        private Guna.UI2.WinForms.Guna2Button btnClear;
        private Guna.UI2.WinForms.Guna2Button btnAddVisit;
        private Guna.UI2.WinForms.Guna2Button btnEditVisit;
        private Guna.UI2.WinForms.Guna2Button btnShowVisitDetails;
        private System.Windows.Forms.Label lblNote;
        private Guna.UI2.WinForms.Guna2TextBox tbVisitSearchBar;
        private System.Windows.Forms.Label lblVisitSearch;
        private Guna.UI2.WinForms.Guna2DataGridView dgvVisits;
    }
}
