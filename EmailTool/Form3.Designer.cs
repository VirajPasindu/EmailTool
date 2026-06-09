using System.Windows.Forms;

namespace EmailTool
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblArea;
        private Label lblBillCycle;
        private Label lblTo;
        private Label lblCC;
        private Label lblSubject;
        private Label lblBody;
        private Label lblAttach;
        private Label lblProgressStatus;
        private TextBox txtTo;
        private TextBox txtCC;
        private TextBox txtSubject;
        private RichTextBox txtBody;
        private TextBox txtAttachment;
        private ComboBox cmbArea;
        private ComboBox cmbBillCycle;
        private Button btnBrowse;
        private Button btnSend;
        private OpenFileDialog openFileDialog1;
        private RichTextToolbar richToolbar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblArea = new System.Windows.Forms.Label();
            this.lblBillCycle = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblCC = new System.Windows.Forms.Label();
            this.lblSubject = new System.Windows.Forms.Label();
            this.lblBody = new System.Windows.Forms.Label();
            this.lblAttach = new System.Windows.Forms.Label();
            this.lblProgressStatus = new System.Windows.Forms.Label();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.txtCC = new System.Windows.Forms.TextBox();
            this.txtSubject = new System.Windows.Forms.TextBox();
            this.txtBody = new System.Windows.Forms.RichTextBox();
            this.txtAttachment = new System.Windows.Forms.TextBox();
            this.cmbArea = new System.Windows.Forms.ComboBox();
            this.cmbBillCycle = new System.Windows.Forms.ComboBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnSend = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.rbSendCustomer = new System.Windows.Forms.RadioButton();
            this.rbTesting = new System.Windows.Forms.RadioButton();
            this.lblTestMail = new System.Windows.Forms.Label();
            this.txtTestMail = new System.Windows.Forms.TextBox();
            this.panelSendMode = new System.Windows.Forms.Panel();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.panelAttachment = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.sep1 = new System.Windows.Forms.Panel();
            this.sep2 = new System.Windows.Forms.Panel();
            this.sep3 = new System.Windows.Forms.Panel();
            this.sep4 = new System.Windows.Forms.Panel();
            this.sep5 = new System.Windows.Forms.Panel();
            this.sep6 = new System.Windows.Forms.Panel();
            this.sep7 = new System.Windows.Forms.Panel();
            this.sep8 = new System.Windows.Forms.Panel();
            this.sep9 = new System.Windows.Forms.Panel();
            this.sep10 = new System.Windows.Forms.Panel();
            this.richToolbar = new EmailTool.RichTextToolbar();
            this.pieProgress = new EmailTool.PieProgressControl();
            this.panelAttachment.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblArea
            // 
            this.lblArea.AutoSize = true;
            this.lblArea.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblArea.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblArea.Location = new System.Drawing.Point(20, 88);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new System.Drawing.Size(34, 15);
            this.lblArea.TabIndex = 0;
            this.lblArea.Text = "Area:";
            // 
            // lblBillCycle
            // 
            this.lblBillCycle.AutoSize = true;
            this.lblBillCycle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBillCycle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblBillCycle.Location = new System.Drawing.Point(320, 88);
            this.lblBillCycle.Name = "lblBillCycle";
            this.lblBillCycle.Size = new System.Drawing.Size(58, 15);
            this.lblBillCycle.TabIndex = 2;
            this.lblBillCycle.Text = "Bill Cycle:";
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblTo.Location = new System.Drawing.Point(12, 122);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(86, 15);
            this.lblTo.TabIndex = 6;
            this.lblTo.Text = "Bill PDF Folder:";
            // 
            // lblCC
            // 
            this.lblCC.AutoSize = true;
            this.lblCC.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblCC.Location = new System.Drawing.Point(21, 162);
            this.lblCC.Name = "lblCC";
            this.lblCC.Size = new System.Drawing.Size(26, 15);
            this.lblCC.TabIndex = 8;
            this.lblCC.Text = "CC:";
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblSubject.Location = new System.Drawing.Point(20, 202);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(49, 15);
            this.lblSubject.TabIndex = 10;
            this.lblSubject.Text = "Subject:";
            // 
            // lblBody
            // 
            this.lblBody.AutoSize = true;
            this.lblBody.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblBody.Location = new System.Drawing.Point(360, 352);
            this.lblBody.Name = "lblBody";
            this.lblBody.Size = new System.Drawing.Size(86, 15);
            this.lblBody.TabIndex = 12;
            this.lblBody.Text = "Message Body:";
            // 
            // lblAttach
            // 
            this.lblAttach.AutoSize = true;
            this.lblAttach.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAttach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblAttach.Location = new System.Drawing.Point(360, 284);
            this.lblAttach.Name = "lblAttach";
            this.lblAttach.Size = new System.Drawing.Size(73, 15);
            this.lblAttach.TabIndex = 14;
            this.lblAttach.Text = "Attachment:";
            // 
            // lblProgressStatus
            // 
            this.lblProgressStatus.AutoSize = true;
            this.lblProgressStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProgressStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.lblProgressStatus.Location = new System.Drawing.Point(948, 673);
            this.lblProgressStatus.Name = "lblProgressStatus";
            this.lblProgressStatus.Size = new System.Drawing.Size(61, 15);
            this.lblProgressStatus.TabIndex = 19;
            this.lblProgressStatus.Text = "0 out of 0";
            // 
            // txtTo
            // 
            this.txtTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTo.Location = new System.Drawing.Point(365, 119);
            this.txtTo.Name = "txtTo";
            this.txtTo.ReadOnly = true;
            this.txtTo.Size = new System.Drawing.Size(620, 23);
            this.txtTo.TabIndex = 7;
            // 
            // txtCC
            // 
            this.txtCC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCC.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCC.Location = new System.Drawing.Point(100, 158);
            this.txtCC.Name = "txtCC";
            this.txtCC.Size = new System.Drawing.Size(430, 23);
            this.txtCC.TabIndex = 9;
            // 
            // txtSubject
            // 
            this.txtSubject.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSubject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSubject.Location = new System.Drawing.Point(100, 198);
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.Size = new System.Drawing.Size(885, 23);
            this.txtSubject.TabIndex = 11;
            this.txtSubject.Text = "Submission of Document - EDL Lanka (Private) Limited";
            // 
            // txtBody
            // 
            this.txtBody.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBody.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBody.Location = new System.Drawing.Point(460, 387);
            this.txtBody.Name = "txtBody";
            this.txtBody.Size = new System.Drawing.Size(525, 120);
            this.txtBody.TabIndex = 13;
            this.txtBody.Text = "Dear Sir/Madam,\n\nPlease find the attached document containing the required inform" +
    "ation from EDL Lanka (Private) Limited for your reference.\n\nThank you \n\nBest reg" +
    "ards,\nEDL Lanka (Private) Limited\n\n";
            // 
            // txtAttachment
            // 
            this.txtAttachment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAttachment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAttachment.Location = new System.Drawing.Point(460, 282);
            this.txtAttachment.Name = "txtAttachment";
            this.txtAttachment.ReadOnly = true;
            this.txtAttachment.Size = new System.Drawing.Size(525, 23);
            this.txtAttachment.TabIndex = 15;
            // 
            // cmbArea
            // 
            this.cmbArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbArea.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbArea.Location = new System.Drawing.Point(100, 84);
            this.cmbArea.Name = "cmbArea";
            this.cmbArea.Size = new System.Drawing.Size(200, 23);
            this.cmbArea.TabIndex = 1;
            // 
            // cmbBillCycle
            // 
            this.cmbBillCycle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBillCycle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbBillCycle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBillCycle.Location = new System.Drawing.Point(410, 84);
            this.cmbBillCycle.Name = "cmbBillCycle";
            this.cmbBillCycle.Size = new System.Drawing.Size(120, 23);
            this.cmbBillCycle.TabIndex = 3;
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(120)))), ((int)(((byte)(210)))));
            this.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Location = new System.Drawing.Point(145, 280);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(195, 28);
            this.btnBrowse.TabIndex = 16;
            this.btnBrowse.Text = "Browse Attachment File";
            this.btnBrowse.UseVisualStyleBackColor = false;
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(240, 650);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(155, 38);
            this.btnSend.TabIndex = 17;
            this.btnSend.Text = "Send Email";
            this.btnSend.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(120)))), ((int)(((byte)(210)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(148, 117);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(207, 27);
            this.button1.TabIndex = 20;
            this.button1.Text = "Browse Bill Folder";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.label1.Location = new System.Drawing.Point(20, 248);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 15);
            this.label1.TabIndex = 21;
            this.label1.Text = "Add Extra Attachment";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.label2.Location = new System.Drawing.Point(20, 352);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(281, 15);
            this.label2.TabIndex = 24;
            this.label2.Text = "Details of (For any queries or difficulties Contact.)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.label3.Location = new System.Drawing.Point(21, 432);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 15);
            this.label3.TabIndex = 25;
            this.label3.Text = "Email Address";
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBox1.Location = new System.Drawing.Point(138, 428);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(257, 23);
            this.textBox1.TabIndex = 26;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.label4.Location = new System.Drawing.Point(21, 472);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 15);
            this.label4.TabIndex = 27;
            this.label4.Text = "Telephone ";
            // 
            // textBox2
            // 
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBox2.Location = new System.Drawing.Point(138, 468);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(228, 23);
            this.textBox2.TabIndex = 28;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.label5.Location = new System.Drawing.Point(21, 524);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 15);
            this.label5.TabIndex = 29;
            this.label5.Text = "Error Log Folder Path";
            // 
            // textBox3
            // 
            this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBox3.Location = new System.Drawing.Point(363, 522);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(605, 23);
            this.textBox3.TabIndex = 31;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(120)))), ((int)(((byte)(210)))));
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(169, 517);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(171, 29);
            this.button2.TabIndex = 32;
            this.button2.Text = "Browse Folder";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(72, 650);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(155, 38);
            this.button3.TabIndex = 33;
            this.button3.Text = "Back";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(402, 650);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(123, 38);
            this.button4.TabIndex = 34;
            this.button4.Text = "Close";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // rbSendCustomer
            // 
            this.rbSendCustomer.AutoSize = true;
            this.rbSendCustomer.Checked = true;
            this.rbSendCustomer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rbSendCustomer.Location = new System.Drawing.Point(57, 585);
            this.rbSendCustomer.Name = "rbSendCustomer";
            this.rbSendCustomer.Size = new System.Drawing.Size(122, 19);
            this.rbSendCustomer.TabIndex = 35;
            this.rbSendCustomer.TabStop = true;
            this.rbSendCustomer.Text = "Send To Customer";
            this.rbSendCustomer.UseVisualStyleBackColor = true;
            // 
            // rbTesting
            // 
            this.rbTesting.AutoSize = true;
            this.rbTesting.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rbTesting.Location = new System.Drawing.Point(237, 586);
            this.rbTesting.Name = "rbTesting";
            this.rbTesting.Size = new System.Drawing.Size(63, 19);
            this.rbTesting.TabIndex = 36;
            this.rbTesting.Text = "Testing";
            this.rbTesting.UseVisualStyleBackColor = true;
            // 
            // lblTestMail
            // 
            this.lblTestMail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTestMail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblTestMail.Location = new System.Drawing.Point(0, 0);
            this.lblTestMail.Name = "lblTestMail";
            this.lblTestMail.Size = new System.Drawing.Size(100, 23);
            this.lblTestMail.TabIndex = 1;
            // 
            // txtTestMail
            // 
            this.txtTestMail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTestMail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTestMail.Location = new System.Drawing.Point(336, 585);
            this.txtTestMail.Name = "txtTestMail";
            this.txtTestMail.Size = new System.Drawing.Size(220, 23);
            this.txtTestMail.TabIndex = 0;
            this.txtTestMail.Text = "nethmik2001@gmail.com";
            // 
            // panelSendMode
            // 
            this.panelSendMode.Location = new System.Drawing.Point(24, 579);
            this.panelSendMode.Name = "panelSendMode";
            this.panelSendMode.Size = new System.Drawing.Size(290, 30);
            this.panelSendMode.TabIndex = 101;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioButton2.Location = new System.Drawing.Point(0, 30);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(42, 19);
            this.radioButton2.TabIndex = 23;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Yes";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioButton1.Location = new System.Drawing.Point(0, 0);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(41, 19);
            this.radioButton1.TabIndex = 22;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "No";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // panelAttachment
            // 
            this.panelAttachment.Controls.Add(this.radioButton1);
            this.panelAttachment.Controls.Add(this.radioButton2);
            this.panelAttachment.Location = new System.Drawing.Point(20, 268);
            this.panelAttachment.Name = "panelAttachment";
            this.panelAttachment.Size = new System.Drawing.Size(100, 60);
            this.panelAttachment.TabIndex = 100;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(52)))), ((int)(((byte)(95)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubTitle);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1009, 68);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(487, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Email Message (Bulk sending) > Adhoc Emails";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(210)))), ((int)(((byte)(240)))));
            this.lblSubTitle.Location = new System.Drawing.Point(20, 44);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(196, 15);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Professional Bill Distribution System";
            // 
            // sep1
            // 
            this.sep1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.sep1.Location = new System.Drawing.Point(0, 108);
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(1009, 1);
            this.sep1.TabIndex = 1;
            // 
            // sep2
            // 
            this.sep2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.sep2.Location = new System.Drawing.Point(0, 148);
            this.sep2.Name = "sep2";
            this.sep2.Size = new System.Drawing.Size(1009, 1);
            this.sep2.TabIndex = 2;
            // 
            // sep3
            // 
            this.sep3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.sep3.Location = new System.Drawing.Point(0, 188);
            this.sep3.Name = "sep3";
            this.sep3.Size = new System.Drawing.Size(1009, 1);
            this.sep3.TabIndex = 3;
            // 
            // sep4
            // 
            this.sep4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.sep4.Location = new System.Drawing.Point(0, 228);
            this.sep4.Name = "sep4";
            this.sep4.Size = new System.Drawing.Size(1009, 1);
            this.sep4.TabIndex = 4;
            // 
            // sep5
            // 
            this.sep5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.sep5.Location = new System.Drawing.Point(0, 340);
            this.sep5.Name = "sep5";
            this.sep5.Size = new System.Drawing.Size(1009, 1);
            this.sep5.TabIndex = 5;
            // 
            // sep6
            // 
            this.sep6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.sep6.Location = new System.Drawing.Point(0, 380);
            this.sep6.Name = "sep6";
            this.sep6.Size = new System.Drawing.Size(1009, 1);
            this.sep6.TabIndex = 6;
            // 
            // sep7
            // 
            this.sep7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.sep7.Location = new System.Drawing.Point(0, 420);
            this.sep7.Name = "sep7";
            this.sep7.Size = new System.Drawing.Size(1009, 1);
            this.sep7.TabIndex = 7;
            // 
            // sep8
            // 
            this.sep8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.sep8.Location = new System.Drawing.Point(0, 460);
            this.sep8.Name = "sep8";
            this.sep8.Size = new System.Drawing.Size(1009, 1);
            this.sep8.TabIndex = 8;
            // 
            // sep9
            // 
            this.sep9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.sep9.Location = new System.Drawing.Point(0, 505);
            this.sep9.Name = "sep9";
            this.sep9.Size = new System.Drawing.Size(1009, 1);
            this.sep9.TabIndex = 9;
            // 
            // sep10
            // 
            this.sep10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.sep10.Location = new System.Drawing.Point(0, 555);
            this.sep10.Name = "sep10";
            this.sep10.Size = new System.Drawing.Size(1009, 1);
            this.sep10.TabIndex = 10;
            // 
            // richToolbar
            // 
            this.richToolbar.Location = new System.Drawing.Point(460, 346);
            this.richToolbar.Name = "richToolbar";
            this.richToolbar.Size = new System.Drawing.Size(525, 32);
            this.richToolbar.TabIndex = 103;
            // 
            // pieProgress
            // 
            this.pieProgress.BackCircleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(180)))));
            this.pieProgress.Location = new System.Drawing.Point(858, 585);
            this.pieProgress.Name = "pieProgress";
            this.pieProgress.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.pieProgress.ShowPercentText = true;
            this.pieProgress.Size = new System.Drawing.Size(151, 152);
            this.pieProgress.TabIndex = 102;
            this.pieProgress.Value = 0;
            // 
            // Form3
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1009, 740);
            this.Controls.Add(this.pieProgress);
            this.Controls.Add(this.richToolbar);
            this.Controls.Add(this.rbSendCustomer);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.rbTesting);
            this.Controls.Add(this.sep1);
            this.Controls.Add(this.sep2);
            this.Controls.Add(this.sep3);
            this.Controls.Add(this.sep4);
            this.Controls.Add(this.sep5);
            this.Controls.Add(this.sep6);
            this.Controls.Add(this.sep7);
            this.Controls.Add(this.sep8);
            this.Controls.Add(this.sep9);
            this.Controls.Add(this.sep10);
            this.Controls.Add(this.lblArea);
            this.Controls.Add(this.cmbArea);
            this.Controls.Add(this.lblBillCycle);
            this.Controls.Add(this.cmbBillCycle);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtTo);
            this.Controls.Add(this.lblCC);
            this.Controls.Add(this.txtCC);
            this.Controls.Add(this.lblSubject);
            this.Controls.Add(this.txtSubject);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panelAttachment);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.lblAttach);
            this.Controls.Add(this.txtAttachment);
            this.Controls.Add(this.lblBody);
            this.Controls.Add(this.txtBody);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.panelSendMode);
            this.Controls.Add(this.txtTestMail);
            this.Controls.Add(this.lblTestMail);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.lblProgressStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "Form3";
            this.Text = "Email Tool - Professional Edition";
            this.panelAttachment.ResumeLayout(false);
            this.panelAttachment.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        // Field declarations
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;

        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private Label label4;
        private TextBox textBox2;
        private Label label5;
        private TextBox textBox3;
        private Button button2;
        private Button button3;
        private Button button4;
        private RadioButton rbSendCustomer;
        private RadioButton rbTesting;
        private Label lblTestMail;
        private TextBox txtTestMail;
        private Panel panelSendMode;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Panel panelAttachment;
        private Panel sep1, sep2, sep3, sep4, sep5;
        private Panel sep6, sep7, sep8, sep9, sep10;
        private PieProgressControl pieProgress;
    }
}