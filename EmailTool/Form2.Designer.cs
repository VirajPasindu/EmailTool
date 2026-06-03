using System;
using System.Drawing;
using System.Windows.Forms;

namespace BulkBillApp
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.ComboBox cmbArea;
        private System.Windows.Forms.Label lblBillMonth;
        private System.Windows.Forms.ComboBox cmbBillMonth;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Button btnBrowseBillFolder;
        private System.Windows.Forms.TextBox txtBillFolder;
        private System.Windows.Forms.Label lblCc;
        private System.Windows.Forms.TextBox txtCc;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.TextBox txtSubject;
        private System.Windows.Forms.Label lblAttachTerms;
        private System.Windows.Forms.Button btnBrowseAttach;
        private System.Windows.Forms.TextBox txtAttachPath;
        private System.Windows.Forms.Label lblContactHeader;
        private System.Windows.Forms.Label lblEmailAddr;
        private System.Windows.Forms.TextBox txtContactEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblErrorLog;
        private System.Windows.Forms.Button btnBrowseErrorLog;
        private System.Windows.Forms.TextBox txtErrorLogPath;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnBack;

        // ── REMOVED: old linear progress bar ──────────────────────────────────
        // private System.Windows.Forms.ProgressBar progressBar1;

        // ── NEW: pie-chart style progress control ─────────────────────────────
        private EmailTool.PieProgressControl pieProgress;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.cmbArea = new System.Windows.Forms.ComboBox();
            this.lblBillMonth = new System.Windows.Forms.Label();
            this.cmbBillMonth = new System.Windows.Forms.ComboBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.btnBrowseBillFolder = new System.Windows.Forms.Button();
            this.txtBillFolder = new System.Windows.Forms.TextBox();
            this.lblCc = new System.Windows.Forms.Label();
            this.txtCc = new System.Windows.Forms.TextBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.txtSubject = new System.Windows.Forms.TextBox();
            this.lblAttachTerms = new System.Windows.Forms.Label();
            this.btnBrowseAttach = new System.Windows.Forms.Button();
            this.txtAttachPath = new System.Windows.Forms.TextBox();
            this.lblContactHeader = new System.Windows.Forms.Label();
            this.lblEmailAddr = new System.Windows.Forms.Label();
            this.txtContactEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblErrorLog = new System.Windows.Forms.Label();
            this.btnBrowseErrorLog = new System.Windows.Forms.Button();
            this.txtErrorLogPath = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.lblStatus = new System.Windows.Forms.Label();
            this.companyname = new System.Windows.Forms.Label();
            this.Company = new System.Windows.Forms.ComboBox();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.pnlSep1 = new System.Windows.Forms.Panel();
            this.pnlSep2 = new System.Windows.Forms.Panel();
            this.pnlSep3 = new System.Windows.Forms.Panel();
            this.pnlSep4 = new System.Windows.Forms.Panel();
            this.lblAttachmentRight = new System.Windows.Forms.Label();
            this.pnlSep5 = new System.Windows.Forms.Panel();
            this.pnlSep6 = new System.Windows.Forms.Panel();
            this.pnlSep7 = new System.Windows.Forms.Panel();
            this.pnlSep8 = new System.Windows.Forms.Panel();
            this.pieProgress = new EmailTool.PieProgressControl();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(207, 602);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 15);
            this.label1.TabIndex = 27;
            this.label1.Text = "Your Testing Mail Address:";
            this.label1.Visible = false;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(411, 599);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(193, 23);
            this.textBox1.TabIndex = 28;
            this.textBox1.Visible = false;
            // 
            // lblArea
            // 
            this.lblArea.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblArea.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblArea.Location = new System.Drawing.Point(20, 85);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new System.Drawing.Size(78, 23);
            this.lblArea.TabIndex = 0;
            this.lblArea.Text = "Area:";
            // 
            // cmbArea
            // 
            this.cmbArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbArea.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbArea.Items.AddRange(new object[] {
            "27 Ja Ela"});
            this.cmbArea.Location = new System.Drawing.Point(100, 82);
            this.cmbArea.Name = "cmbArea";
            this.cmbArea.Size = new System.Drawing.Size(180, 23);
            this.cmbArea.TabIndex = 1;
            // 
            // lblBillMonth
            // 
            this.lblBillMonth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBillMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblBillMonth.Location = new System.Drawing.Point(310, 85);
            this.lblBillMonth.Name = "lblBillMonth";
            this.lblBillMonth.Size = new System.Drawing.Size(80, 23);
            this.lblBillMonth.TabIndex = 2;
            this.lblBillMonth.Text = "Bill Cycle:";
            // 
            // cmbBillMonth
            // 
            this.cmbBillMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbBillMonth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBillMonth.Items.AddRange(new object[] {
            "450 2026 Feb"});
            this.cmbBillMonth.Location = new System.Drawing.Point(400, 82);
            this.cmbBillMonth.Name = "cmbBillMonth";
            this.cmbBillMonth.Size = new System.Drawing.Size(150, 23);
            this.cmbBillMonth.TabIndex = 3;
            // 
            // lblTo
            // 
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblTo.Location = new System.Drawing.Point(20, 138);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(120, 23);
            this.lblTo.TabIndex = 4;
            this.lblTo.Text = "To:";
            // 
            // btnBrowseBillFolder
            // 
            this.btnBrowseBillFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(120)))), ((int)(((byte)(210)))));
            this.btnBrowseBillFolder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseBillFolder.FlatAppearance.BorderSize = 0;
            this.btnBrowseBillFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseBillFolder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBrowseBillFolder.ForeColor = System.Drawing.Color.White;
            this.btnBrowseBillFolder.Location = new System.Drawing.Point(148, 133);
            this.btnBrowseBillFolder.Name = "btnBrowseBillFolder";
            this.btnBrowseBillFolder.Size = new System.Drawing.Size(160, 30);
            this.btnBrowseBillFolder.TabIndex = 5;
            this.btnBrowseBillFolder.Text = "Browse Bill Folder";
            this.btnBrowseBillFolder.UseVisualStyleBackColor = false;
            // 
            // txtBillFolder
            // 
            this.txtBillFolder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBillFolder.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBillFolder.Location = new System.Drawing.Point(318, 135);
            this.txtBillFolder.Name = "txtBillFolder";
            this.txtBillFolder.Size = new System.Drawing.Size(650, 23);
            this.txtBillFolder.TabIndex = 6;
            // 
            // lblCc
            // 
            this.lblCc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblCc.Location = new System.Drawing.Point(20, 192);
            this.lblCc.Name = "lblCc";
            this.lblCc.Size = new System.Drawing.Size(100, 23);
            this.lblCc.TabIndex = 7;
            this.lblCc.Text = "CC:";
            // 
            // txtCc
            // 
            this.txtCc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCc.Location = new System.Drawing.Point(148, 189);
            this.txtCc.Name = "txtCc";
            this.txtCc.Size = new System.Drawing.Size(400, 23);
            this.txtCc.TabIndex = 8;
            // 
            // lblSubject
            // 
            this.lblSubject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblSubject.Location = new System.Drawing.Point(20, 245);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(100, 23);
            this.lblSubject.TabIndex = 9;
            this.lblSubject.Text = "Subject:";
            // 
            // txtSubject
            // 
            this.txtSubject.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSubject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSubject.Location = new System.Drawing.Point(148, 242);
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.Size = new System.Drawing.Size(820, 23);
            this.txtSubject.TabIndex = 10;
            // 
            // lblAttachTerms
            // 
            this.lblAttachTerms.AutoSize = true;
            this.lblAttachTerms.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAttachTerms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblAttachTerms.Location = new System.Drawing.Point(20, 298);
            this.lblAttachTerms.Name = "lblAttachTerms";
            this.lblAttachTerms.Size = new System.Drawing.Size(164, 15);
            this.lblAttachTerms.TabIndex = 11;
            this.lblAttachTerms.Text = "Attach Bill Terms_Conditions";
            // 
            // btnBrowseAttach
            // 
            this.btnBrowseAttach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(120)))), ((int)(((byte)(210)))));
            this.btnBrowseAttach.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseAttach.FlatAppearance.BorderSize = 0;
            this.btnBrowseAttach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseAttach.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBrowseAttach.ForeColor = System.Drawing.Color.White;
            this.btnBrowseAttach.Location = new System.Drawing.Point(200, 314);
            this.btnBrowseAttach.Name = "btnBrowseAttach";
            this.btnBrowseAttach.Size = new System.Drawing.Size(193, 30);
            this.btnBrowseAttach.TabIndex = 12;
            this.btnBrowseAttach.Text = "Browse Attachement";
            this.btnBrowseAttach.UseVisualStyleBackColor = false;
            // 
            // txtAttachPath
            // 
            this.txtAttachPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAttachPath.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAttachPath.Location = new System.Drawing.Point(530, 320);
            this.txtAttachPath.Name = "txtAttachPath";
            this.txtAttachPath.Size = new System.Drawing.Size(440, 23);
            this.txtAttachPath.TabIndex = 13;
            // 
            // lblContactHeader
            // 
            this.lblContactHeader.AutoSize = true;
            this.lblContactHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContactHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.lblContactHeader.Location = new System.Drawing.Point(20, 376);
            this.lblContactHeader.Name = "lblContactHeader";
            this.lblContactHeader.Size = new System.Drawing.Size(281, 15);
            this.lblContactHeader.TabIndex = 14;
            this.lblContactHeader.Text = "Details of (For any queries or difficulties Contact:)";
            // 
            // lblEmailAddr
            // 
            this.lblEmailAddr.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmailAddr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblEmailAddr.Location = new System.Drawing.Point(20, 410);
            this.lblEmailAddr.Name = "lblEmailAddr";
            this.lblEmailAddr.Size = new System.Drawing.Size(120, 23);
            this.lblEmailAddr.TabIndex = 15;
            this.lblEmailAddr.Text = "Email Address";
            // 
            // txtContactEmail
            // 
            this.txtContactEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContactEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtContactEmail.Location = new System.Drawing.Point(148, 407);
            this.txtContactEmail.Name = "txtContactEmail";
            this.txtContactEmail.Size = new System.Drawing.Size(260, 23);
            this.txtContactEmail.TabIndex = 16;
            this.txtContactEmail.TextChanged += new System.EventHandler(this.txtContactEmail_TextChanged);
            // 
            // lblPhone
            // 
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblPhone.Location = new System.Drawing.Point(20, 448);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(100, 23);
            this.lblPhone.TabIndex = 17;
            this.lblPhone.Text = "Telephone";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPhone.Location = new System.Drawing.Point(148, 445);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(200, 23);
            this.txtPhone.TabIndex = 18;
            this.txtPhone.TextChanged += new System.EventHandler(this.txtPhone_TextChanged);
            // 
            // lblErrorLog
            // 
            this.lblErrorLog.AutoSize = true;
            this.lblErrorLog.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblErrorLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblErrorLog.Location = new System.Drawing.Point(20, 500);
            this.lblErrorLog.Name = "lblErrorLog";
            this.lblErrorLog.Size = new System.Drawing.Size(118, 15);
            this.lblErrorLog.TabIndex = 19;
            this.lblErrorLog.Text = "Error Log Folder Path";
            // 
            // btnBrowseErrorLog
            // 
            this.btnBrowseErrorLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(120)))), ((int)(((byte)(210)))));
            this.btnBrowseErrorLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseErrorLog.FlatAppearance.BorderSize = 0;
            this.btnBrowseErrorLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseErrorLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBrowseErrorLog.ForeColor = System.Drawing.Color.White;
            this.btnBrowseErrorLog.Location = new System.Drawing.Point(180, 496);
            this.btnBrowseErrorLog.Name = "btnBrowseErrorLog";
            this.btnBrowseErrorLog.Size = new System.Drawing.Size(160, 30);
            this.btnBrowseErrorLog.TabIndex = 20;
            this.btnBrowseErrorLog.Text = "Browse Folder";
            this.btnBrowseErrorLog.UseVisualStyleBackColor = false;
            // 
            // txtErrorLogPath
            // 
            this.txtErrorLogPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtErrorLogPath.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtErrorLogPath.Location = new System.Drawing.Point(352, 498);
            this.txtErrorLogPath.Name = "txtErrorLogPath";
            this.txtErrorLogPath.Size = new System.Drawing.Size(616, 23);
            this.txtErrorLogPath.TabIndex = 21;
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(180, 673);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(150, 38);
            this.btnSend.TabIndex = 22;
            this.btnSend.Text = "Send";
            this.btnSend.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(340, 673);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(150, 38);
            this.btnCancel.TabIndex = 23;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(20, 673);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(150, 38);
            this.btnBack.TabIndex = 32;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioButton1.Location = new System.Drawing.Point(20, 558);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(122, 19);
            this.radioButton1.TabIndex = 25;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Send To Customer";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioButton2.Location = new System.Drawing.Point(200, 558);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(262, 19);
            this.radioButton2.TabIndex = 26;
            this.radioButton2.Text = "Testing (Send All Mails To Your Mail Address)";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.lblStatus.Location = new System.Drawing.Point(837, 658);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(61, 15);
            this.lblStatus.TabIndex = 29;
            this.lblStatus.Text = "0 out of 0";
            // 
            // companyname
            // 
            this.companyname.AutoSize = true;
            this.companyname.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.companyname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.companyname.Location = new System.Drawing.Point(590, 85);
            this.companyname.Name = "companyname";
            this.companyname.Size = new System.Drawing.Size(94, 15);
            this.companyname.TabIndex = 30;
            this.companyname.Text = "Comapny Name";
            // 
            // Company
            // 
            this.Company.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Company.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Company.FormattingEnabled = true;
            this.Company.Items.AddRange(new object[] {
            "EDL",
            "CEB"});
            this.Company.Location = new System.Drawing.Point(720, 82);
            this.Company.Name = "Company";
            this.Company.Size = new System.Drawing.Size(121, 23);
            this.Company.TabIndex = 31;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(52)))), ((int)(((byte)(95)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubTitle);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(995, 68);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(393, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Email Message (Bulk sending) > EBill";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(210)))), ((int)(((byte)(240)))));
            this.lblSubTitle.Location = new System.Drawing.Point(20, 42);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(196, 15);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Professional Bill Distribution System";
            // 
            // pnlSep1
            // 
            this.pnlSep1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.pnlSep1.Location = new System.Drawing.Point(0, 118);
            this.pnlSep1.Name = "pnlSep1";
            this.pnlSep1.Size = new System.Drawing.Size(995, 1);
            this.pnlSep1.TabIndex = 1;
            // 
            // pnlSep2
            // 
            this.pnlSep2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.pnlSep2.Location = new System.Drawing.Point(0, 172);
            this.pnlSep2.Name = "pnlSep2";
            this.pnlSep2.Size = new System.Drawing.Size(995, 1);
            this.pnlSep2.TabIndex = 2;
            // 
            // pnlSep3
            // 
            this.pnlSep3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.pnlSep3.Location = new System.Drawing.Point(0, 225);
            this.pnlSep3.Name = "pnlSep3";
            this.pnlSep3.Size = new System.Drawing.Size(995, 1);
            this.pnlSep3.TabIndex = 3;
            // 
            // pnlSep4
            // 
            this.pnlSep4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.pnlSep4.Location = new System.Drawing.Point(0, 278);
            this.pnlSep4.Name = "pnlSep4";
            this.pnlSep4.Size = new System.Drawing.Size(995, 1);
            this.pnlSep4.TabIndex = 4;
            // 
            // lblAttachmentRight
            // 
            this.lblAttachmentRight.AutoSize = true;
            this.lblAttachmentRight.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAttachmentRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblAttachmentRight.Location = new System.Drawing.Point(440, 322);
            this.lblAttachmentRight.Name = "lblAttachmentRight";
            this.lblAttachmentRight.Size = new System.Drawing.Size(73, 15);
            this.lblAttachmentRight.TabIndex = 32;
            this.lblAttachmentRight.Text = "Attachment:";
            // 
            // pnlSep5
            // 
            this.pnlSep5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.pnlSep5.Location = new System.Drawing.Point(0, 360);
            this.pnlSep5.Name = "pnlSep5";
            this.pnlSep5.Size = new System.Drawing.Size(995, 1);
            this.pnlSep5.TabIndex = 5;
            // 
            // pnlSep6
            // 
            this.pnlSep6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.pnlSep6.Location = new System.Drawing.Point(0, 483);
            this.pnlSep6.Name = "pnlSep6";
            this.pnlSep6.Size = new System.Drawing.Size(995, 1);
            this.pnlSep6.TabIndex = 6;
            // 
            // pnlSep7
            // 
            this.pnlSep7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.pnlSep7.Location = new System.Drawing.Point(0, 538);
            this.pnlSep7.Name = "pnlSep7";
            this.pnlSep7.Size = new System.Drawing.Size(995, 1);
            this.pnlSep7.TabIndex = 7;
            // 
            // pnlSep8
            // 
            this.pnlSep8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.pnlSep8.Location = new System.Drawing.Point(0, 592);
            this.pnlSep8.Name = "pnlSep8";
            this.pnlSep8.Size = new System.Drawing.Size(995, 1);
            this.pnlSep8.TabIndex = 8;
            // 
            // pieProgress
            // 
            this.pieProgress.BackCircleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(180)))));
            this.pieProgress.BackColor = System.Drawing.Color.Transparent;
            this.pieProgress.Location = new System.Drawing.Point(774, 602);
            this.pieProgress.Name = "pieProgress";
            this.pieProgress.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.pieProgress.ShowPercentText = false;
            this.pieProgress.Size = new System.Drawing.Size(221, 150);
            this.pieProgress.TabIndex = 99;
            this.pieProgress.Value = 0;
            // 
            // Form2
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(995, 774);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSep1);
            this.Controls.Add(this.pnlSep2);
            this.Controls.Add(this.pnlSep3);
            this.Controls.Add(this.pnlSep4);
            this.Controls.Add(this.pnlSep5);
            this.Controls.Add(this.pnlSep6);
            this.Controls.Add(this.pnlSep7);
            this.Controls.Add(this.pnlSep8);
            this.Controls.Add(this.lblArea);
            this.Controls.Add(this.cmbArea);
            this.Controls.Add(this.lblBillMonth);
            this.Controls.Add(this.cmbBillMonth);
            this.Controls.Add(this.companyname);
            this.Controls.Add(this.Company);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.btnBrowseBillFolder);
            this.Controls.Add(this.txtBillFolder);
            this.Controls.Add(this.lblCc);
            this.Controls.Add(this.txtCc);
            this.Controls.Add(this.lblSubject);
            this.Controls.Add(this.txtSubject);
            this.Controls.Add(this.lblAttachTerms);
            this.Controls.Add(this.btnBrowseAttach);
            this.Controls.Add(this.lblAttachmentRight);
            this.Controls.Add(this.txtAttachPath);
            this.Controls.Add(this.lblContactHeader);
            this.Controls.Add(this.lblEmailAddr);
            this.Controls.Add(this.txtContactEmail);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblErrorLog);
            this.Controls.Add(this.btnBrowseErrorLog);
            this.Controls.Add(this.txtErrorLogPath);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.pieProgress);
            this.Controls.Add(this.lblStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "Form2";
            this.Text = "Email Tool - Professional Edition";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            label1.Visible = radioButton2.Checked;
            textBox1.Visible = radioButton2.Checked;
        }

        // Field declarations
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubTitle;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Label label1;
        private TextBox textBox1;
        private Label lblStatus;
        private Label companyname;
        private ComboBox Company;
        private Panel pnlSep1, pnlSep2, pnlSep3, pnlSep4;
        private Label lblAttachmentRight;
        private Panel pnlSep5, pnlSep6, pnlSep7, pnlSep8;
    }
}