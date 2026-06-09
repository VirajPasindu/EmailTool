using EmailTool;

namespace EmailTool
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblAccountNumber = new System.Windows.Forms.Label();
            this.txtAccountNumber = new System.Windows.Forms.TextBox();
            this.btnSubmitAccount = new System.Windows.Forms.Button();
            this.lblTelNbr = new System.Windows.Forms.Label();
            this.txtTelNbr = new System.Windows.Forms.TextBox();
            this.lblMobileNumbers = new System.Windows.Forms.Label();
            this.cmbMobileNumbers = new System.Windows.Forms.ComboBox();
            this.lblAlias = new System.Windows.Forms.Label();
            this.cmbAlias = new System.Windows.Forms.ComboBox();
            this.grpSmsSection = new System.Windows.Forms.GroupBox();
            this.lblSmsBody = new System.Windows.Forms.Label();
            this.richToolbar = new EmailTool.RichTextToolbar();
            this.txtSmsBody = new System.Windows.Forms.RichTextBox();
            this.btnSendSms = new System.Windows.Forms.Button();
            this.grpSendMode = new System.Windows.Forms.GroupBox();
            this.rdoSendToCustomer = new System.Windows.Forms.RadioButton();
            this.rdoTesting = new System.Windows.Forms.RadioButton();
            this.lblTestNumber = new System.Windows.Forms.Label();
            this.txtTestNumber = new System.Windows.Forms.TextBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpSmsSection.SuspendLayout();
            this.grpSendMode.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 46, 97);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 70);
            this.pnlHeader.TabIndex = 0;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "SMS Tool > Send SMS by Account";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.LightSteelBlue;
            this.lblSubtitle.Location = new System.Drawing.Point(17, 42);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Professional Bill Distribution System";

            // lblAccountNumber
            this.lblAccountNumber.AutoSize = true;
            this.lblAccountNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAccountNumber.Location = new System.Drawing.Point(25, 100);
            this.lblAccountNumber.Name = "lblAccountNumber";
            this.lblAccountNumber.TabIndex = 1;
            this.lblAccountNumber.Text = "Account Number:";

            // txtAccountNumber
            this.txtAccountNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtAccountNumber.ForeColor = System.Drawing.Color.Gray;
            this.txtAccountNumber.Location = new System.Drawing.Point(155, 97);
            this.txtAccountNumber.Name = "txtAccountNumber";
            this.txtAccountNumber.Size = new System.Drawing.Size(280, 21);
            this.txtAccountNumber.TabIndex = 2;
            this.txtAccountNumber.Text = "Enter Account Number...";

            // btnSubmitAccount
            this.btnSubmitAccount.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnSubmitAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmitAccount.FlatAppearance.BorderSize = 0;
            this.btnSubmitAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubmitAccount.ForeColor = System.Drawing.Color.White;
            this.btnSubmitAccount.Location = new System.Drawing.Point(450, 95);
            this.btnSubmitAccount.Name = "btnSubmitAccount";
            this.btnSubmitAccount.Size = new System.Drawing.Size(100, 25);
            this.btnSubmitAccount.TabIndex = 3;
            this.btnSubmitAccount.Text = "Submit";
            this.btnSubmitAccount.UseVisualStyleBackColor = false;
            this.btnSubmitAccount.Click += new System.EventHandler(this.btnSubmitAccount_Click);

            // lblTelNbr
            this.lblTelNbr.AutoSize = true;
            this.lblTelNbr.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblTelNbr.Location = new System.Drawing.Point(25, 135);
            this.lblTelNbr.Name = "lblTelNbr";
            this.lblTelNbr.TabIndex = 10;
            this.lblTelNbr.Text = "Tel Number:";
            this.lblTelNbr.Visible = false;

            // txtTelNbr
            this.txtTelNbr.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtTelNbr.Location = new System.Drawing.Point(155, 132);
            this.txtTelNbr.Name = "txtTelNbr";
            this.txtTelNbr.ReadOnly = true;
            this.txtTelNbr.Size = new System.Drawing.Size(280, 21);
            this.txtTelNbr.TabIndex = 11;
            this.txtTelNbr.BackColor = System.Drawing.Color.FromArgb(235, 235, 235);
            this.txtTelNbr.Visible = false;

            // lblMobileNumbers
            this.lblMobileNumbers.AutoSize = true;
            this.lblMobileNumbers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMobileNumbers.Location = new System.Drawing.Point(25, 170);
            this.lblMobileNumbers.Name = "lblMobileNumbers";
            this.lblMobileNumbers.TabIndex = 4;
            this.lblMobileNumbers.Text = "Mobile Number:";
            this.lblMobileNumbers.Visible = false;

            // cmbMobileNumbers
            this.cmbMobileNumbers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMobileNumbers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbMobileNumbers.Location = new System.Drawing.Point(155, 167);
            this.cmbMobileNumbers.Name = "cmbMobileNumbers";
            this.cmbMobileNumbers.Size = new System.Drawing.Size(280, 23);
            this.cmbMobileNumbers.TabIndex = 5;
            this.cmbMobileNumbers.Visible = false;

            // lblAlias
            this.lblAlias.AutoSize = true;
            this.lblAlias.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAlias.Location = new System.Drawing.Point(25, 207);
            this.lblAlias.Name = "lblAlias";
            this.lblAlias.TabIndex = 12;
            this.lblAlias.Text = "Alias:";
            this.lblAlias.Visible = false;

            // cmbAlias
            this.cmbAlias.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlias.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbAlias.Location = new System.Drawing.Point(155, 204);
            this.cmbAlias.Name = "cmbAlias";
            this.cmbAlias.Size = new System.Drawing.Size(280, 23);
            this.cmbAlias.TabIndex = 13;
            this.cmbAlias.Visible = false;

            // grpSmsSection  (height increased by 34px to accommodate toolbar: 160 -> 194)
            this.grpSmsSection.Controls.Add(this.lblSmsBody);
            this.grpSmsSection.Controls.Add(this.richToolbar);
            this.grpSmsSection.Controls.Add(this.txtSmsBody);
            this.grpSmsSection.Controls.Add(this.btnSendSms);
            this.grpSmsSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.grpSmsSection.ForeColor = System.Drawing.Color.FromArgb(13, 46, 97);
            this.grpSmsSection.Location = new System.Drawing.Point(15, 245);
            this.grpSmsSection.Name = "grpSmsSection";
            this.grpSmsSection.Size = new System.Drawing.Size(960, 194);
            this.grpSmsSection.TabIndex = 6;
            this.grpSmsSection.TabStop = false;
            this.grpSmsSection.Text = "SMS Message";
            this.grpSmsSection.Visible = false;

            // lblSmsBody
            this.lblSmsBody.AutoSize = true;
            this.lblSmsBody.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSmsBody.Location = new System.Drawing.Point(10, 28);
            this.lblSmsBody.Name = "lblSmsBody";
            this.lblSmsBody.TabIndex = 0;
            this.lblSmsBody.Text = "Message Body:";

            // richToolbar  (sits just below lblSmsBody, above txtSmsBody)
            this.richToolbar.Location = new System.Drawing.Point(110, 22);
            this.richToolbar.Width = 830;
            this.richToolbar.Height = 32;
            this.richToolbar.Name = "richToolbar";
            this.richToolbar.TabIndex = 10;

            // txtSmsBody  (pushed down 34px — was Y=22, now Y=56)
            this.txtSmsBody.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtSmsBody.Location = new System.Drawing.Point(110, 56);
            this.txtSmsBody.Name = "txtSmsBody";
            this.txtSmsBody.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.txtSmsBody.Size = new System.Drawing.Size(830, 85);
            this.txtSmsBody.TabIndex = 1;
            this.txtSmsBody.Text = "";

            // btnSendSms  (pushed down 34px — was Y=118, now Y=152)
            this.btnSendSms.BackColor = System.Drawing.Color.FromArgb(13, 46, 97);
            this.btnSendSms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSendSms.FlatAppearance.BorderSize = 0;
            this.btnSendSms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendSms.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSendSms.ForeColor = System.Drawing.Color.White;
            this.btnSendSms.Location = new System.Drawing.Point(110, 152);
            this.btnSendSms.Name = "btnSendSms";
            this.btnSendSms.Size = new System.Drawing.Size(130, 33);
            this.btnSendSms.TabIndex = 2;
            this.btnSendSms.Text = "Send SMS";
            this.btnSendSms.UseVisualStyleBackColor = false;
            this.btnSendSms.Click += new System.EventHandler(this.btnSendSms_Click);

            // grpSendMode  (shifted down 34px — was Y=415, now Y=449)
            this.grpSendMode.Controls.Add(this.rdoSendToCustomer);
            this.grpSendMode.Controls.Add(this.rdoTesting);
            this.grpSendMode.Controls.Add(this.lblTestNumber);
            this.grpSendMode.Controls.Add(this.txtTestNumber);
            this.grpSendMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.grpSendMode.ForeColor = System.Drawing.Color.FromArgb(13, 46, 97);
            this.grpSendMode.Location = new System.Drawing.Point(15, 449);
            this.grpSendMode.Name = "grpSendMode";
            this.grpSendMode.Size = new System.Drawing.Size(960, 60);
            this.grpSendMode.TabIndex = 14;
            this.grpSendMode.TabStop = false;
            this.grpSendMode.Text = "Send Mode";
            this.grpSendMode.Visible = false;

            // rdoSendToCustomer
            this.rdoSendToCustomer.AutoSize = true;
            this.rdoSendToCustomer.Checked = true;
            this.rdoSendToCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular);
            this.rdoSendToCustomer.ForeColor = System.Drawing.Color.Black;
            this.rdoSendToCustomer.Location = new System.Drawing.Point(10, 25);
            this.rdoSendToCustomer.Name = "rdoSendToCustomer";
            this.rdoSendToCustomer.Size = new System.Drawing.Size(130, 19);
            this.rdoSendToCustomer.TabIndex = 0;
            this.rdoSendToCustomer.TabStop = true;
            this.rdoSendToCustomer.Text = "Send to Customer";
            this.rdoSendToCustomer.UseVisualStyleBackColor = true;
            this.rdoSendToCustomer.CheckedChanged += new System.EventHandler(this.rdoSendMode_CheckedChanged);

            // rdoTesting
            this.rdoTesting.AutoSize = true;
            this.rdoTesting.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular);
            this.rdoTesting.ForeColor = System.Drawing.Color.Black;
            this.rdoTesting.Location = new System.Drawing.Point(160, 25);
            this.rdoTesting.Name = "rdoTesting";
            this.rdoTesting.Size = new System.Drawing.Size(70, 19);
            this.rdoTesting.TabIndex = 1;
            this.rdoTesting.Text = "Testing";
            this.rdoTesting.UseVisualStyleBackColor = true;
            this.rdoTesting.CheckedChanged += new System.EventHandler(this.rdoSendMode_CheckedChanged);

            // lblTestNumber
            this.lblTestNumber.AutoSize = true;
            this.lblTestNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular);
            this.lblTestNumber.ForeColor = System.Drawing.Color.Black;
            this.lblTestNumber.Location = new System.Drawing.Point(250, 27);
            this.lblTestNumber.Name = "lblTestNumber";
            this.lblTestNumber.TabIndex = 2;
            this.lblTestNumber.Text = "Test Number:";
            this.lblTestNumber.Visible = false;

            // txtTestNumber
            this.txtTestNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtTestNumber.Location = new System.Drawing.Point(345, 24);
            this.txtTestNumber.Name = "txtTestNumber";
            this.txtTestNumber.Size = new System.Drawing.Size(200, 21);
            this.txtTestNumber.TabIndex = 3;
            this.txtTestNumber.Visible = false;

            // btnBack  (shifted down 34px — was Y=490, now Y=524)
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(15, 524);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 33);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // btnClose  (shifted down 34px — was Y=490, now Y=524)
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(125, 524);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 33);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // Form4  (height increased by 34px — was 540, now 574)
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.ClientSize = new System.Drawing.Size(1000, 574);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblAccountNumber);
            this.Controls.Add(this.txtAccountNumber);
            this.Controls.Add(this.btnSubmitAccount);
            this.Controls.Add(this.lblTelNbr);
            this.Controls.Add(this.txtTelNbr);
            this.Controls.Add(this.lblMobileNumbers);
            this.Controls.Add(this.cmbMobileNumbers);
            this.Controls.Add(this.lblAlias);
            this.Controls.Add(this.cmbAlias);
            this.Controls.Add(this.grpSmsSection);
            this.Controls.Add(this.grpSendMode);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Email Tool - Professional Edition";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpSmsSection.ResumeLayout(false);
            this.grpSmsSection.PerformLayout();
            this.grpSendMode.ResumeLayout(false);
            this.grpSendMode.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblAccountNumber;
        private System.Windows.Forms.TextBox txtAccountNumber;
        private System.Windows.Forms.Button btnSubmitAccount;
        private System.Windows.Forms.Label lblTelNbr;
        private System.Windows.Forms.TextBox txtTelNbr;
        private System.Windows.Forms.Label lblMobileNumbers;
        private System.Windows.Forms.ComboBox cmbMobileNumbers;
        private System.Windows.Forms.Label lblAlias;
        private System.Windows.Forms.ComboBox cmbAlias;
        private System.Windows.Forms.GroupBox grpSmsSection;
        private System.Windows.Forms.Label lblSmsBody;
        private RichTextToolbar richToolbar;
        private System.Windows.Forms.RichTextBox txtSmsBody;
        private System.Windows.Forms.Button btnSendSms;
        private System.Windows.Forms.GroupBox grpSendMode;
        private System.Windows.Forms.RadioButton rdoSendToCustomer;
        private System.Windows.Forms.RadioButton rdoTesting;
        private System.Windows.Forms.Label lblTestNumber;
        private System.Windows.Forms.TextBox txtTestNumber;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnClose;
    }
}