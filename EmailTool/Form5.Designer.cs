namespace EmailTool
{
    partial class Form5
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
            this.lblEmailResult = new System.Windows.Forms.Label();
            this.txtEmailResult = new System.Windows.Forms.TextBox();
            this.grpSendMode = new System.Windows.Forms.GroupBox();
            this.rdoSendToCustomer = new System.Windows.Forms.RadioButton();
            this.rdoTesting = new System.Windows.Forms.RadioButton();
            this.lblTestEmail = new System.Windows.Forms.Label();
            this.txtTestEmail = new System.Windows.Forms.TextBox();
            this.lblTestMode = new System.Windows.Forms.Label();
            this.grpEmailSection = new System.Windows.Forms.GroupBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.txtSubject = new System.Windows.Forms.TextBox();
            this.lblAttachment = new System.Windows.Forms.Label();
            this.txtAttachment = new System.Windows.Forms.TextBox();
            this.btnBrowseAttachment = new System.Windows.Forms.Button();
            this.lblEmailBody = new System.Windows.Forms.Label();
            this.richToolbar = new EmailTool.RichTextToolbar();
            this.txtEmailBody = new System.Windows.Forms.RichTextBox();
            this.btnSendEmail = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpSendMode.SuspendLayout();
            this.grpEmailSection.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 46, 97);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 70;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Email Tool > Send Email by Account";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.LightSteelBlue;
            this.lblSubtitle.Location = new System.Drawing.Point(17, 45);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Professional Bill Distribution System";

            // lblAccountNumber
            this.lblAccountNumber.AutoSize = true;
            this.lblAccountNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAccountNumber.Location = new System.Drawing.Point(25, 90);
            this.lblAccountNumber.Name = "lblAccountNumber";
            this.lblAccountNumber.Text = "Account Number:";

            // txtAccountNumber
            this.txtAccountNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAccountNumber.ForeColor = System.Drawing.Color.Gray;
            this.txtAccountNumber.Location = new System.Drawing.Point(155, 87);
            this.txtAccountNumber.Name = "txtAccountNumber";
            this.txtAccountNumber.Size = new System.Drawing.Size(280, 23);
            this.txtAccountNumber.Text = "Enter Account Number...";

            // btnSubmitAccount
            this.btnSubmitAccount.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnSubmitAccount.FlatAppearance.BorderSize = 0;
            this.btnSubmitAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitAccount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubmitAccount.ForeColor = System.Drawing.Color.White;
            this.btnSubmitAccount.Location = new System.Drawing.Point(155, 120);
            this.btnSubmitAccount.Name = "btnSubmitAccount";
            this.btnSubmitAccount.Size = new System.Drawing.Size(120, 30);
            this.btnSubmitAccount.Text = "Submit";
            this.btnSubmitAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmitAccount.Click += new System.EventHandler(this.btnSubmitAccount_Click);

            // lblEmailResult
            this.lblEmailResult.AutoSize = true;
            this.lblEmailResult.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmailResult.Location = new System.Drawing.Point(25, 168);
            this.lblEmailResult.Name = "lblEmailResult";
            this.lblEmailResult.Text = "Email Address:";
            this.lblEmailResult.Visible = false;

            // txtEmailResult
            this.txtEmailResult.BackColor = System.Drawing.Color.FromArgb(235, 235, 235);
            this.txtEmailResult.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmailResult.ForeColor = System.Drawing.Color.Black;
            this.txtEmailResult.Location = new System.Drawing.Point(155, 165);
            this.txtEmailResult.Name = "txtEmailResult";
            this.txtEmailResult.ReadOnly = true;
            this.txtEmailResult.Size = new System.Drawing.Size(380, 23);
            this.txtEmailResult.Visible = false;

            // grpSendMode
            this.grpSendMode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpSendMode.ForeColor = System.Drawing.Color.FromArgb(13, 46, 97);
            this.grpSendMode.Location = new System.Drawing.Point(15, 200);
            this.grpSendMode.Name = "grpSendMode";
            this.grpSendMode.Size = new System.Drawing.Size(980, 100);
            this.grpSendMode.Text = "Send Mode";
            this.grpSendMode.Visible = false;
            this.grpSendMode.Controls.Add(this.rdoSendToCustomer);
            this.grpSendMode.Controls.Add(this.rdoTesting);
            this.grpSendMode.Controls.Add(this.lblTestEmail);
            this.grpSendMode.Controls.Add(this.txtTestEmail);
            this.grpSendMode.Controls.Add(this.lblTestMode);

            // rdoSendToCustomer
            this.rdoSendToCustomer.AutoSize = true;
            this.rdoSendToCustomer.Checked = true;
            this.rdoSendToCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.rdoSendToCustomer.ForeColor = System.Drawing.Color.FromArgb(13, 46, 97);
            this.rdoSendToCustomer.Location = new System.Drawing.Point(15, 28);
            this.rdoSendToCustomer.Name = "rdoSendToCustomer";
            this.rdoSendToCustomer.Size = new System.Drawing.Size(140, 19);
            this.rdoSendToCustomer.Text = "Send to Customer";
            this.rdoSendToCustomer.Cursor = System.Windows.Forms.Cursors.Hand;

            // rdoTesting
            this.rdoTesting.AutoSize = true;
            this.rdoTesting.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.rdoTesting.ForeColor = System.Drawing.Color.OrangeRed;
            this.rdoTesting.Location = new System.Drawing.Point(175, 28);
            this.rdoTesting.Name = "rdoTesting";
            this.rdoTesting.Size = new System.Drawing.Size(75, 19);
            this.rdoTesting.Text = "Testing";
            this.rdoTesting.Cursor = System.Windows.Forms.Cursors.Hand;

            // lblTestEmail
            this.lblTestEmail.AutoSize = true;
            this.lblTestEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTestEmail.ForeColor = System.Drawing.Color.Gray;
            this.lblTestEmail.Location = new System.Drawing.Point(15, 62);
            this.lblTestEmail.Name = "lblTestEmail";
            this.lblTestEmail.Text = "Test Email Address:";

            // txtTestEmail
            this.txtTestEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTestEmail.ForeColor = System.Drawing.Color.Gray;
            this.txtTestEmail.Location = new System.Drawing.Point(155, 59);
            this.txtTestEmail.Name = "txtTestEmail";
            this.txtTestEmail.Size = new System.Drawing.Size(320, 23);
            this.txtTestEmail.Text = "Enter Test Email Address...";
            this.txtTestEmail.Enabled = false;
            this.txtTestEmail.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // lblTestMode
            this.lblTestMode.AutoSize = false;
            this.lblTestMode.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTestMode.ForeColor = System.Drawing.Color.White;
            this.lblTestMode.BackColor = System.Drawing.Color.OrangeRed;
            this.lblTestMode.Location = new System.Drawing.Point(490, 55);
            this.lblTestMode.Name = "lblTestMode";
            this.lblTestMode.Size = new System.Drawing.Size(470, 28);
            this.lblTestMode.Text = "  \u26a0  TEST MODE \u2014 Email will NOT be sent to the real customer";
            this.lblTestMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTestMode.Visible = false;

            // grpEmailSection  (height increased by 34px: 280 -> 314)
            this.grpEmailSection.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpEmailSection.ForeColor = System.Drawing.Color.FromArgb(13, 46, 97);
            this.grpEmailSection.Location = new System.Drawing.Point(15, 315);
            this.grpEmailSection.Name = "grpEmailSection";
            this.grpEmailSection.Size = new System.Drawing.Size(980, 314);
            this.grpEmailSection.Text = "Email Message";
            this.grpEmailSection.Visible = false;
            this.grpEmailSection.Controls.Add(this.lblSubject);
            this.grpEmailSection.Controls.Add(this.txtSubject);
            this.grpEmailSection.Controls.Add(this.lblAttachment);
            this.grpEmailSection.Controls.Add(this.txtAttachment);
            this.grpEmailSection.Controls.Add(this.btnBrowseAttachment);
            this.grpEmailSection.Controls.Add(this.lblEmailBody);
            this.grpEmailSection.Controls.Add(this.richToolbar);
            this.grpEmailSection.Controls.Add(this.txtEmailBody);
            this.grpEmailSection.Controls.Add(this.btnSendEmail);

            // lblSubject
            this.lblSubject.AutoSize = true;
            this.lblSubject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubject.Location = new System.Drawing.Point(10, 30);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Text = "Subject:";

            // txtSubject
            this.txtSubject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSubject.ForeColor = System.Drawing.Color.Gray;
            this.txtSubject.Location = new System.Drawing.Point(140, 27);
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.Size = new System.Drawing.Size(820, 23);
            this.txtSubject.Text = "Enter Subject...";

            // lblAttachment
            this.lblAttachment.AutoSize = true;
            this.lblAttachment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAttachment.Location = new System.Drawing.Point(10, 65);
            this.lblAttachment.Name = "lblAttachment";
            this.lblAttachment.Text = "Attachment:";

            // txtAttachment
            this.txtAttachment.BackColor = System.Drawing.Color.FromArgb(235, 235, 235);
            this.txtAttachment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAttachment.ForeColor = System.Drawing.Color.Gray;
            this.txtAttachment.Location = new System.Drawing.Point(140, 62);
            this.txtAttachment.Name = "txtAttachment";
            this.txtAttachment.ReadOnly = true;
            this.txtAttachment.Size = new System.Drawing.Size(620, 23);
            this.txtAttachment.Text = "No file selected...";

            // btnBrowseAttachment
            this.btnBrowseAttachment.BackColor = System.Drawing.Color.FromArgb(13, 46, 97);
            this.btnBrowseAttachment.FlatAppearance.BorderSize = 0;
            this.btnBrowseAttachment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseAttachment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBrowseAttachment.ForeColor = System.Drawing.Color.White;
            this.btnBrowseAttachment.Location = new System.Drawing.Point(775, 60);
            this.btnBrowseAttachment.Name = "btnBrowseAttachment";
            this.btnBrowseAttachment.Size = new System.Drawing.Size(185, 28);
            this.btnBrowseAttachment.Text = "Browse Attachment";
            this.btnBrowseAttachment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseAttachment.Click += new System.EventHandler(this.btnBrowseAttachment_Click);

            // lblEmailBody
            this.lblEmailBody.AutoSize = true;
            this.lblEmailBody.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmailBody.Location = new System.Drawing.Point(10, 103);
            this.lblEmailBody.Name = "lblEmailBody";
            this.lblEmailBody.Text = "Message Body:";

            // richToolbar  (sits at Y=100, same row as lblEmailBody, above txtEmailBody)
            this.richToolbar.Location = new System.Drawing.Point(140, 100);
            this.richToolbar.Width = 820;
            this.richToolbar.Height = 32;
            this.richToolbar.Name = "richToolbar";
            this.richToolbar.TabIndex = 10;

            // txtEmailBody  (pushed down 34px — was Y=100, now Y=134)
            this.txtEmailBody.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmailBody.Location = new System.Drawing.Point(140, 134);
            this.txtEmailBody.Name = "txtEmailBody";
            this.txtEmailBody.Size = new System.Drawing.Size(820, 120);
            this.txtEmailBody.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            // btnSendEmail  (pushed down 34px — was Y=235, now Y=269)
            this.btnSendEmail.BackColor = System.Drawing.Color.FromArgb(13, 46, 97);
            this.btnSendEmail.FlatAppearance.BorderSize = 0;
            this.btnSendEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSendEmail.ForeColor = System.Drawing.Color.White;
            this.btnSendEmail.Location = new System.Drawing.Point(140, 269);
            this.btnSendEmail.Name = "btnSendEmail";
            this.btnSendEmail.Size = new System.Drawing.Size(130, 33);
            this.btnSendEmail.Text = "Send Email";
            this.btnSendEmail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSendEmail.Click += new System.EventHandler(this.btnSendEmail_Click);

            // btnBack  (pushed down 34px — was Y=615, now Y=649)
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(15, 649);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 33);
            this.btnBack.Text = "Back";
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // btnClose  (pushed down 34px — was Y=615, now Y=649)
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(125, 649);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 33);
            this.btnClose.Text = "Close";
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // Form5  (height increased by 34px — was 665, now 699)
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.ClientSize = new System.Drawing.Size(1010, 699);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form5";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Email Tool - Professional Edition";
            this.Load += new System.EventHandler(this.Form5_Load);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblAccountNumber);
            this.Controls.Add(this.txtAccountNumber);
            this.Controls.Add(this.btnSubmitAccount);
            this.Controls.Add(this.lblEmailResult);
            this.Controls.Add(this.txtEmailResult);
            this.Controls.Add(this.grpSendMode);
            this.Controls.Add(this.grpEmailSection);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnClose);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpSendMode.ResumeLayout(false);
            this.grpSendMode.PerformLayout();
            this.grpEmailSection.ResumeLayout(false);
            this.grpEmailSection.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // Field declarations
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblAccountNumber;
        private System.Windows.Forms.TextBox txtAccountNumber;
        private System.Windows.Forms.Button btnSubmitAccount;
        private System.Windows.Forms.Label lblEmailResult;
        private System.Windows.Forms.TextBox txtEmailResult;
        private System.Windows.Forms.GroupBox grpSendMode;
        private System.Windows.Forms.RadioButton rdoSendToCustomer;
        private System.Windows.Forms.RadioButton rdoTesting;
        private System.Windows.Forms.Label lblTestEmail;
        private System.Windows.Forms.TextBox txtTestEmail;
        private System.Windows.Forms.Label lblTestMode;
        private System.Windows.Forms.GroupBox grpEmailSection;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.TextBox txtSubject;
        private System.Windows.Forms.Label lblAttachment;
        private System.Windows.Forms.TextBox txtAttachment;
        private System.Windows.Forms.Button btnBrowseAttachment;
        private System.Windows.Forms.Label lblEmailBody;
        private RichTextToolbar richToolbar;
        private System.Windows.Forms.RichTextBox txtEmailBody;
        private System.Windows.Forms.Button btnSendEmail;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnClose;
    }
}