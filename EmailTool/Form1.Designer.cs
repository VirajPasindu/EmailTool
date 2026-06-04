using System.Windows.Forms;

namespace EmailTool
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblArea;
        private Label lblBillCycle;
        private Label lblTo;
        private Label lblCC;
        private Label lblSubject;
        private Label lblBody;
        private Label lblAttach;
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

        // Decoration controls
        private RichTextToolbar richToolbar;
        private Panel panelHeader;
        private Label lblAppTitle;
        private Label lblAppSubtitle;
        private Panel panelTopBar;
        private Panel panelDivider1;
        private Panel panelDivider2;
        private Panel panelDivider3;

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
            this.panelTopBar = new System.Windows.Forms.Panel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblAppSubtitle = new System.Windows.Forms.Label();
            this.panelDivider1 = new System.Windows.Forms.Panel();
            this.panelDivider2 = new System.Windows.Forms.Panel();
            this.panelDivider3 = new System.Windows.Forms.Panel();
            this.lblProgressStatus = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.richToolbar = new EmailTool.RichTextToolbar();
            this.pieProgress = new EmailTool.PieProgressControl();
            this.panelAttachment.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblArea
            // 
            this.lblArea.AutoSize = true;
            this.lblArea.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblArea.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.lblArea.Location = new System.Drawing.Point(20, 88);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new System.Drawing.Size(40, 17);
            this.lblArea.TabIndex = 0;
            this.lblArea.Text = "Area:";
            // 
            // lblBillCycle
            // 
            this.lblBillCycle.AutoSize = true;
            this.lblBillCycle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBillCycle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.lblBillCycle.Location = new System.Drawing.Point(320, 88);
            this.lblBillCycle.Name = "lblBillCycle";
            this.lblBillCycle.Size = new System.Drawing.Size(77, 17);
            this.lblBillCycle.TabIndex = 2;
            this.lblBillCycle.Text = "Bill Month:";
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.lblTo.Location = new System.Drawing.Point(12, 137);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(105, 17);
            this.lblTo.TabIndex = 6;
            this.lblTo.Text = "Bill PDF Folder:";
            // 
            // lblCC
            // 
            this.lblCC.AutoSize = true;
            this.lblCC.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.lblCC.Location = new System.Drawing.Point(21, 184);
            this.lblCC.Name = "lblCC";
            this.lblCC.Size = new System.Drawing.Size(28, 17);
            this.lblCC.TabIndex = 8;
            this.lblCC.Text = "CC:";
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSubject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.lblSubject.Location = new System.Drawing.Point(20, 225);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(57, 17);
            this.lblSubject.TabIndex = 10;
            this.lblSubject.Text = "Subject:";
            // 
            // lblBody
            // 
            this.lblBody.AutoSize = true;
            this.lblBody.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.lblBody.Location = new System.Drawing.Point(413, 305);
            this.lblBody.Name = "lblBody";
            this.lblBody.Size = new System.Drawing.Size(100, 17);
            this.lblBody.TabIndex = 12;
            this.lblBody.Text = "Message Body:";
            // 
            // lblAttach
            // 
            this.lblAttach.AutoSize = true;
            this.lblAttach.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAttach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.lblAttach.Location = new System.Drawing.Point(415, 277);
            this.lblAttach.Name = "lblAttach";
            this.lblAttach.Size = new System.Drawing.Size(84, 17);
            this.lblAttach.TabIndex = 14;
            this.lblAttach.Text = "Attachment:";
            // 
            // txtTo
            // 
            this.txtTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(243)))), ((int)(((byte)(248)))));
            this.txtTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTo.Location = new System.Drawing.Point(394, 133);
            this.txtTo.Name = "txtTo";
            this.txtTo.ReadOnly = true;
            this.txtTo.Size = new System.Drawing.Size(430, 23);
            this.txtTo.TabIndex = 7;
            // 
            // txtCC
            // 
            this.txtCC.BackColor = System.Drawing.Color.White;
            this.txtCC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCC.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCC.Location = new System.Drawing.Point(100, 178);
            this.txtCC.Name = "txtCC";
            this.txtCC.Size = new System.Drawing.Size(430, 23);
            this.txtCC.TabIndex = 9;
            // 
            // txtSubject
            // 
            this.txtSubject.BackColor = System.Drawing.Color.White;
            this.txtSubject.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSubject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSubject.Location = new System.Drawing.Point(100, 225);
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.Size = new System.Drawing.Size(430, 23);
            this.txtSubject.TabIndex = 11;
            // 
            // txtBody
            // 
            this.txtBody.BackColor = System.Drawing.Color.White;
            this.txtBody.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBody.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBody.Location = new System.Drawing.Point(530, 344);
            this.txtBody.Name = "txtBody";
            this.txtBody.Size = new System.Drawing.Size(416, 120);
            this.txtBody.TabIndex = 13;
            this.txtBody.Text = "\n";
            // 
            // txtAttachment
            // 
            this.txtAttachment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(243)))), ((int)(((byte)(248)))));
            this.txtAttachment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAttachment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAttachment.Location = new System.Drawing.Point(530, 273);
            this.txtAttachment.Name = "txtAttachment";
            this.txtAttachment.ReadOnly = true;
            this.txtAttachment.Size = new System.Drawing.Size(430, 23);
            this.txtAttachment.TabIndex = 15;
            // 
            // cmbArea
            // 
            this.cmbArea.BackColor = System.Drawing.Color.White;
            this.cmbArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArea.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbArea.Location = new System.Drawing.Point(100, 86);
            this.cmbArea.Name = "cmbArea";
            this.cmbArea.Size = new System.Drawing.Size(200, 23);
            this.cmbArea.TabIndex = 1;
            // 
            // cmbBillCycle
            // 
            this.cmbBillCycle.BackColor = System.Drawing.Color.White;
            this.cmbBillCycle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBillCycle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBillCycle.Location = new System.Drawing.Point(410, 86);
            this.cmbBillCycle.Name = "cmbBillCycle";
            this.cmbBillCycle.Size = new System.Drawing.Size(120, 23);
            this.cmbBillCycle.TabIndex = 3;
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Location = new System.Drawing.Point(202, 264);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(195, 30);
            this.btnBrowse.TabIndex = 16;
            this.btnBrowse.Text = "Browse Attachment File";
            this.btnBrowse.UseVisualStyleBackColor = false;
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(76)))));
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(160, 627);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(140, 36);
            this.btnSend.TabIndex = 17;
            this.btnSend.Text = "Send Email";
            this.btnSend.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(148, 131);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(220, 27);
            this.button1.TabIndex = 20;
            this.button1.Text = "Browse Disconnection Notice Folder";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.label1.Location = new System.Drawing.Point(22, 273);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 17);
            this.label1.TabIndex = 21;
            this.label1.Text = "Add Extra Attachment";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(80)))), ((int)(((byte)(160)))));
            this.label2.Location = new System.Drawing.Point(20, 375);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(319, 17);
            this.label2.TabIndex = 24;
            this.label2.Text = "Details of (For any queries or difficulties Contact.)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.label3.Location = new System.Drawing.Point(21, 415);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 15);
            this.label3.TabIndex = 25;
            this.label3.Text = "Email Address";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.White;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBox1.Location = new System.Drawing.Point(138, 412);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(257, 23);
            this.textBox1.TabIndex = 26;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.label4.Location = new System.Drawing.Point(21, 458);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 15);
            this.label4.TabIndex = 27;
            this.label4.Text = "Telephone ";
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.Color.White;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBox2.Location = new System.Drawing.Point(138, 455);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(228, 23);
            this.textBox2.TabIndex = 28;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.label5.Location = new System.Drawing.Point(14, 526);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 15);
            this.label5.TabIndex = 29;
            this.label5.Text = "Error Log Folder Path";
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.Color.White;
            this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBox3.Location = new System.Drawing.Point(379, 524);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(394, 23);
            this.textBox3.TabIndex = 31;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(191, 522);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(171, 29);
            this.button2.TabIndex = 32;
            this.button2.Text = "Browse Folder";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(14, 627);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(130, 36);
            this.button3.TabIndex = 33;
            this.button3.Text = "Back";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(105)))), ((int)(((byte)(115)))));
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(315, 627);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(123, 36);
            this.button4.TabIndex = 34;
            this.button4.Text = "Close";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // rbSendCustomer
            // 
            this.rbSendCustomer.AutoSize = true;
            this.rbSendCustomer.Checked = true;
            this.rbSendCustomer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rbSendCustomer.Location = new System.Drawing.Point(22, 584);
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
            this.rbTesting.Location = new System.Drawing.Point(197, 585);
            this.rbTesting.Name = "rbTesting";
            this.rbTesting.Size = new System.Drawing.Size(63, 19);
            this.rbTesting.TabIndex = 36;
            this.rbTesting.Text = "Testing";
            this.rbTesting.UseVisualStyleBackColor = true;
            // 
            // lblTestMail
            // 
            this.lblTestMail.Location = new System.Drawing.Point(0, 0);
            this.lblTestMail.Name = "lblTestMail";
            this.lblTestMail.Size = new System.Drawing.Size(100, 23);
            this.lblTestMail.TabIndex = 1;
            // 
            // txtTestMail
            // 
            this.txtTestMail.BackColor = System.Drawing.Color.White;
            this.txtTestMail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTestMail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTestMail.Location = new System.Drawing.Point(310, 581);
            this.txtTestMail.Name = "txtTestMail";
            this.txtTestMail.Size = new System.Drawing.Size(220, 23);
            this.txtTestMail.TabIndex = 0;
            // 
            // panelSendMode
            // 
            this.panelSendMode.BackColor = System.Drawing.Color.Transparent;
            this.panelSendMode.Location = new System.Drawing.Point(25, 581);
            this.panelSendMode.Name = "panelSendMode";
            this.panelSendMode.Size = new System.Drawing.Size(280, 30);
            this.panelSendMode.TabIndex = 101;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioButton2.Location = new System.Drawing.Point(0, 28);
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
            this.panelAttachment.BackColor = System.Drawing.Color.Transparent;
            this.panelAttachment.Controls.Add(this.radioButton1);
            this.panelAttachment.Controls.Add(this.radioButton2);
            this.panelAttachment.Location = new System.Drawing.Point(100, 295);
            this.panelAttachment.Name = "panelAttachment";
            this.panelAttachment.Size = new System.Drawing.Size(80, 60);
            this.panelAttachment.TabIndex = 100;
            // 
            // panelTopBar
            // 
            this.panelTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(180)))));
            this.panelTopBar.Location = new System.Drawing.Point(0, 0);
            this.panelTopBar.Name = "panelTopBar";
            this.panelTopBar.Size = new System.Drawing.Size(1009, 5);
            this.panelTopBar.TabIndex = 0;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.panelHeader.Controls.Add(this.lblAppTitle);
            this.panelHeader.Controls.Add(this.lblAppSubtitle);
            this.panelHeader.Location = new System.Drawing.Point(0, 5);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1009, 62);
            this.panelHeader.TabIndex = 1;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(18, 8);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(466, 28);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "Email Message (Bulk sending) > EDisconnection";
            // 
            // lblAppSubtitle
            // 
            this.lblAppSubtitle.AutoSize = true;
            this.lblAppSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAppSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(210)))), ((int)(((byte)(240)))));
            this.lblAppSubtitle.Location = new System.Drawing.Point(22, 40);
            this.lblAppSubtitle.Name = "lblAppSubtitle";
            this.lblAppSubtitle.Size = new System.Drawing.Size(196, 15);
            this.lblAppSubtitle.TabIndex = 1;
            this.lblAppSubtitle.Text = "Professional Bill Distribution System";
            // 
            // panelDivider1
            // 
            this.panelDivider1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(215)))), ((int)(((byte)(225)))));
            this.panelDivider1.Location = new System.Drawing.Point(12, 155);
            this.panelDivider1.Name = "panelDivider1";
            this.panelDivider1.Size = new System.Drawing.Size(983, 1);
            this.panelDivider1.TabIndex = 2;
            // 
            // panelDivider2
            // 
            this.panelDivider2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(215)))), ((int)(((byte)(225)))));
            this.panelDivider2.Location = new System.Drawing.Point(415, 90);
            this.panelDivider2.Name = "panelDivider2";
            this.panelDivider2.Size = new System.Drawing.Size(1, 485);
            this.panelDivider2.TabIndex = 3;
            // 
            // panelDivider3
            // 
            this.panelDivider3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(215)))), ((int)(((byte)(225)))));
            this.panelDivider3.Location = new System.Drawing.Point(12, 295);
            this.panelDivider3.Name = "panelDivider3";
            this.panelDivider3.Size = new System.Drawing.Size(400, 1);
            this.panelDivider3.TabIndex = 4;
            // 
            // lblProgressStatus
            // 
            this.lblProgressStatus.Location = new System.Drawing.Point(840, 573);
            this.lblProgressStatus.Name = "lblProgressStatus";
            this.lblProgressStatus.Size = new System.Drawing.Size(100, 23);
            this.lblProgressStatus.TabIndex = 19;
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(235)))), ((int)(((byte)(242)))));
            this.panelFooter.Location = new System.Drawing.Point(0, 669);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1009, 65);
            this.panelFooter.TabIndex = 5;
            // 
            // richToolbar
            // 
            this.richToolbar.Location = new System.Drawing.Point(530, 306);
            this.richToolbar.Name = "richToolbar";
            this.richToolbar.Size = new System.Drawing.Size(416, 32);
            this.richToolbar.TabIndex = 103;
            // 
            // pieProgress
            // 
            this.pieProgress.BackCircleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(180)))));
            this.pieProgress.Location = new System.Drawing.Point(831, 505);
            this.pieProgress.Name = "pieProgress";
            this.pieProgress.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.pieProgress.ShowPercentText = true;
            this.pieProgress.Size = new System.Drawing.Size(166, 158);
            this.pieProgress.TabIndex = 18;
            this.pieProgress.Value = 0;
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1009, 737);
            this.Controls.Add(this.rbSendCustomer);
            this.Controls.Add(this.pieProgress);
            this.Controls.Add(this.rbTesting);
            this.Controls.Add(this.richToolbar);
            this.Controls.Add(this.panelTopBar);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.panelDivider1);
            this.Controls.Add(this.panelDivider2);
            this.Controls.Add(this.panelDivider3);
            this.Controls.Add(this.panelFooter);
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
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblBody);
            this.Controls.Add(this.txtBody);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.panelSendMode);
            this.Controls.Add(this.lblTestMail);
            this.Controls.Add(this.txtTestMail);
            this.Controls.Add(this.lblProgressStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Email Tool - Professional Edition";
            this.panelAttachment.ResumeLayout(false);
            this.panelAttachment.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Label lblProgressStatus;
        private Panel panelFooter;
        private PieProgressControl pieProgress;
    }
}