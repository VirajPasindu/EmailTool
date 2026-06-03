using System;

namespace EmailTool
{
    partial class MenuForm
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblDateValue = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnOrdineryBill = new System.Windows.Forms.Button();
            this.btnBulkBill = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelEmailBulkMenu = new System.Windows.Forms.Panel();
            this.btnBackToCards = new System.Windows.Forms.Button();
            this.btnMenuAdhocBilling = new System.Windows.Forms.Button();
            this.btnMenuEBilling = new System.Windows.Forms.Button();
            this.btnMenuEDisconnection = new System.Windows.Forms.Button();
            this.lblBulkMenuTitle = new System.Windows.Forms.Label();
            this.lblComingSoon = new System.Windows.Forms.Label();
            this.tableLayoutCards = new System.Windows.Forms.TableLayoutPanel();
            this.btnEmailBulk = new System.Windows.Forms.Button();
            this.btnSmsBulk = new System.Windows.Forms.Button();
            this.btnEmailIndividual = new System.Windows.Forms.Button();
            this.btnSmsIndividual = new System.Windows.Forms.Button();
            this.lblContentHint = new System.Windows.Forms.Label();
            this.panelLogin = new System.Windows.Forms.Panel();
            this.btnLogin = new System.Windows.Forms.Button();
            this.txtLoginPassword = new System.Windows.Forms.TextBox();
            this.lblLoginPassword = new System.Windows.Forms.Label();
            this.txtLoginUsername = new System.Windows.Forms.TextBox();
            this.lblLoginUsername = new System.Windows.Forms.Label();
            this.lblLoginTitle = new System.Windows.Forms.Label();

            this.panelHeader.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelEmailBulkMenu.SuspendLayout();
            this.tableLayoutCards.SuspendLayout();
            this.panelLogin.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.lblDateValue);
            this.panelHeader.Controls.Add(this.lblDate);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.panelHeader.Size = new System.Drawing.Size(693, 55);
            this.panelHeader.TabIndex = 0;
            // 
            // lblDateValue
            // 
            this.lblDateValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDateValue.AutoSize = true;
            this.lblDateValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDateValue.Location = new System.Drawing.Point(547, 10);
            this.lblDateValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDateValue.Name = "lblDateValue";
            this.lblDateValue.Size = new System.Drawing.Size(84, 15);
            this.lblDateValue.TabIndex = 3;
            this.lblDateValue.Text = "dd MMM yyyy";
            // 
            // lblDate
            // 
            this.lblDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDate.ForeColor = System.Drawing.Color.DimGray;
            this.lblDate.Location = new System.Drawing.Point(515, 10);
            this.lblDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(31, 15);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "Date";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 97, 214);
            this.lblTitle.Location = new System.Drawing.Point(15, 12);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(111, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CommHub";
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(40)))), ((int)(((byte)(49)))));
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.btnOrdineryBill);
            this.panelSidebar.Controls.Add(this.btnBulkBill);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 55);
            this.panelSidebar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(147, 374);
            this.panelSidebar.TabIndex = 1;

            // btnBulkBill
            this.btnBulkBill.BackColor = System.Drawing.Color.FromArgb(22, 97, 214);
            this.btnBulkBill.FlatAppearance.BorderSize = 0;
            this.btnBulkBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBulkBill.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBulkBill.ForeColor = System.Drawing.Color.White;
            this.btnBulkBill.Location = new System.Drawing.Point(11, 16);
            this.btnBulkBill.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBulkBill.Name = "btnBulkBill";
            this.btnBulkBill.Size = new System.Drawing.Size(125, 38);
            this.btnBulkBill.TabIndex = 0;
            this.btnBulkBill.Text = "Heavy Supply";
            this.btnBulkBill.UseVisualStyleBackColor = false;
            this.btnBulkBill.Click += new System.EventHandler(this.btnBulkBill_Click);

            // btnOrdineryBill
            // 
            this.btnOrdineryBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(58)))), ((int)(((byte)(70)))));
            this.btnOrdineryBill.FlatAppearance.BorderSize = 0;
            this.btnOrdineryBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrdineryBill.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOrdineryBill.ForeColor = System.Drawing.Color.White;
            this.btnOrdineryBill.Location = new System.Drawing.Point(11, 61);
            this.btnOrdineryBill.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnOrdineryBill.Name = "btnOrdineryBill";
            this.btnOrdineryBill.Size = new System.Drawing.Size(125, 38);
            this.btnOrdineryBill.TabIndex = 1;
            this.btnOrdineryBill.Text = "Ordinery Supply";
            this.btnOrdineryBill.UseVisualStyleBackColor = false;
            this.btnOrdineryBill.Click += new System.EventHandler(this.btnOrdineryBill_Click);

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(217, 83, 79);
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 342);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(147, 32);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // ─────────────────────────────────────────────────
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(246)))), ((int)(((byte)(251)))));
            this.panelContent.Controls.Add(this.panelEmailBulkMenu);
            this.panelContent.Controls.Add(this.lblComingSoon);
            this.panelContent.Controls.Add(this.tableLayoutCards);
            this.panelContent.Controls.Add(this.lblContentHint);
            this.panelContent.Controls.Add(this.panelLogin);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(147, 55);
            this.panelContent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(16, 12, 16, 13);
            this.panelContent.Size = new System.Drawing.Size(546, 374);
            this.panelContent.TabIndex = 2;
            // 
            // panelEmailBulkMenu
            // 
            this.panelEmailBulkMenu.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelEmailBulkMenu.BackColor = System.Drawing.Color.White;
            this.panelEmailBulkMenu.Controls.Add(this.btnBackToCards);
            this.panelEmailBulkMenu.Controls.Add(this.btnMenuAdhocBilling);
            this.panelEmailBulkMenu.Controls.Add(this.btnMenuEBilling);
            this.panelEmailBulkMenu.Controls.Add(this.btnMenuEDisconnection);
            this.panelEmailBulkMenu.Controls.Add(this.lblBulkMenuTitle);
            this.panelEmailBulkMenu.Location = new System.Drawing.Point(143, 69);
            this.panelEmailBulkMenu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelEmailBulkMenu.Name = "panelEmailBulkMenu";
            this.panelEmailBulkMenu.Size = new System.Drawing.Size(260, 237);
            this.panelEmailBulkMenu.TabIndex = 3;
            this.panelEmailBulkMenu.Visible = false;

            // lblBulkMenuTitle
            this.lblBulkMenuTitle.AutoSize = true;
            this.lblBulkMenuTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblBulkMenuTitle.ForeColor = System.Drawing.Color.FromArgb(34, 40, 49);
            this.lblBulkMenuTitle.Location = new System.Drawing.Point(12, 16);
            this.lblBulkMenuTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBulkMenuTitle.Name = "lblBulkMenuTitle";
            this.lblBulkMenuTitle.Size = new System.Drawing.Size(213, 20);
            this.lblBulkMenuTitle.TabIndex = 0;
            this.lblBulkMenuTitle.Text = "Email Message (Bulk Sending)";

            // btnMenuEDisconnection
            this.btnMenuEDisconnection.BackColor = System.Drawing.Color.FromArgb(0, 153, 102);
            this.btnMenuEDisconnection.FlatAppearance.BorderSize = 0;
            this.btnMenuEDisconnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuEDisconnection.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenuEDisconnection.ForeColor = System.Drawing.Color.White;
            this.btnMenuEDisconnection.Location = new System.Drawing.Point(16, 68);
            this.btnMenuEDisconnection.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMenuEDisconnection.Name = "btnMenuEDisconnection";
            this.btnMenuEDisconnection.Size = new System.Drawing.Size(227, 32);
            this.btnMenuEDisconnection.TabIndex = 1;
            this.btnMenuEDisconnection.Text = "EDisconnection";
            this.btnMenuEDisconnection.UseVisualStyleBackColor = false;
            this.btnMenuEDisconnection.Click += new System.EventHandler(this.btnEDisconnectionMail_Click);

            // btnMenuEBilling
            this.btnMenuEBilling.BackColor = System.Drawing.Color.FromArgb(22, 97, 214);
            this.btnMenuEBilling.FlatAppearance.BorderSize = 0;
            this.btnMenuEBilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuEBilling.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenuEBilling.ForeColor = System.Drawing.Color.White;
            this.btnMenuEBilling.Location = new System.Drawing.Point(16, 110);
            this.btnMenuEBilling.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMenuEBilling.Name = "btnMenuEBilling";
            this.btnMenuEBilling.Size = new System.Drawing.Size(227, 32);
            this.btnMenuEBilling.TabIndex = 2;
            this.btnMenuEBilling.Text = "EBill";
            this.btnMenuEBilling.UseVisualStyleBackColor = false;
            this.btnMenuEBilling.Click += new System.EventHandler(this.btnEBillMail_Click);

            // btnMenuAdhocBilling
            this.btnMenuAdhocBilling.BackColor = System.Drawing.Color.FromArgb(49, 58, 70);
            this.btnMenuAdhocBilling.FlatAppearance.BorderSize = 0;
            this.btnMenuAdhocBilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuAdhocBilling.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenuAdhocBilling.ForeColor = System.Drawing.Color.White;
            this.btnMenuAdhocBilling.Location = new System.Drawing.Point(16, 152);
            this.btnMenuAdhocBilling.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMenuAdhocBilling.Name = "btnMenuAdhocBilling";
            this.btnMenuAdhocBilling.Size = new System.Drawing.Size(227, 32);
            this.btnMenuAdhocBilling.TabIndex = 3;
            this.btnMenuAdhocBilling.Text = "Adhoc Emails";
            this.btnMenuAdhocBilling.UseVisualStyleBackColor = false;
            this.btnMenuAdhocBilling.Click += new System.EventHandler(this.btnSolarMail_Click);

            // btnBackToCards
            // 
            this.btnBackToCards.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnBackToCards.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToCards.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBackToCards.ForeColor = System.Drawing.Color.DimGray;
            this.btnBackToCards.Location = new System.Drawing.Point(16, 195);
            this.btnBackToCards.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBackToCards.Name = "btnBackToCards";
            this.btnBackToCards.Size = new System.Drawing.Size(227, 26);
            this.btnBackToCards.TabIndex = 4;
            this.btnBackToCards.Text = "Back";
            this.btnBackToCards.UseVisualStyleBackColor = true;
            this.btnBackToCards.Click += new System.EventHandler(this.btnBackToCards_Click);
            // 
            // btnMenuAdhocBilling
            // 
            this.btnMenuAdhocBilling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(58)))), ((int)(((byte)(70)))));
            this.btnMenuAdhocBilling.FlatAppearance.BorderSize = 0;
            this.btnMenuAdhocBilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuAdhocBilling.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenuAdhocBilling.ForeColor = System.Drawing.Color.White;
            this.btnMenuAdhocBilling.Location = new System.Drawing.Point(24, 234);
            this.btnMenuAdhocBilling.Name = "btnMenuAdhocBilling";
            this.btnMenuAdhocBilling.Size = new System.Drawing.Size(340, 50);
            this.btnMenuAdhocBilling.TabIndex = 3;
            this.btnMenuAdhocBilling.Text = "Adhoc Emails";
            this.btnMenuAdhocBilling.UseVisualStyleBackColor = false;
            this.btnMenuAdhocBilling.Click += new System.EventHandler(this.btnSolarMail_Click);
            // 
            // btnMenuEBilling
            // 
            this.btnMenuEBilling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(97)))), ((int)(((byte)(214)))));
            this.btnMenuEBilling.FlatAppearance.BorderSize = 0;
            this.btnMenuEBilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuEBilling.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenuEBilling.ForeColor = System.Drawing.Color.White;
            this.btnMenuEBilling.Location = new System.Drawing.Point(24, 169);
            this.btnMenuEBilling.Name = "btnMenuEBilling";
            this.btnMenuEBilling.Size = new System.Drawing.Size(340, 50);
            this.btnMenuEBilling.TabIndex = 2;
            this.btnMenuEBilling.Text = "EBill";
            this.btnMenuEBilling.UseVisualStyleBackColor = false;
            this.btnMenuEBilling.Click += new System.EventHandler(this.btnEBillMail_Click);
            // 
            // btnMenuEDisconnection
            // 
            this.btnMenuEDisconnection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(102)))));
            this.btnMenuEDisconnection.FlatAppearance.BorderSize = 0;
            this.btnMenuEDisconnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuEDisconnection.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenuEDisconnection.ForeColor = System.Drawing.Color.White;
            this.btnMenuEDisconnection.Location = new System.Drawing.Point(24, 104);
            this.btnMenuEDisconnection.Name = "btnMenuEDisconnection";
            this.btnMenuEDisconnection.Size = new System.Drawing.Size(340, 50);
            this.btnMenuEDisconnection.TabIndex = 1;
            this.btnMenuEDisconnection.Text = "EDisconnection";
            this.btnMenuEDisconnection.UseVisualStyleBackColor = false;
            this.btnMenuEDisconnection.Click += new System.EventHandler(this.btnEDisconnectionMail_Click);
            // 
            // lblBulkMenuTitle
            // 
            this.lblBulkMenuTitle.AutoSize = true;
            this.lblBulkMenuTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblBulkMenuTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(40)))), ((int)(((byte)(49)))));
            this.lblBulkMenuTitle.Location = new System.Drawing.Point(18, 24);
            this.lblBulkMenuTitle.Name = "lblBulkMenuTitle";
            this.lblBulkMenuTitle.Size = new System.Drawing.Size(310, 30);
            this.lblBulkMenuTitle.TabIndex = 0;
            this.lblBulkMenuTitle.Text = "Email Message (Bulk Sending)";
            // 
            // lblComingSoon
            // 
            this.lblComingSoon.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblComingSoon.AutoSize = true;
            this.lblComingSoon.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblComingSoon.ForeColor = System.Drawing.Color.DimGray;
            this.lblComingSoon.Location = new System.Drawing.Point(186, 172);
            this.lblComingSoon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblComingSoon.Name = "lblComingSoon";
            this.lblComingSoon.Size = new System.Drawing.Size(163, 30);
            this.lblComingSoon.TabIndex = 2;
            this.lblComingSoon.Text = "Coming Soon...";
            this.lblComingSoon.Visible = false;
            // 
            // tableLayoutCards
            // 
            this.tableLayoutCards.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutCards.ColumnCount = 2;
            this.tableLayoutCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutCards.Controls.Add(this.btnEmailBulk, 0, 0);
            this.tableLayoutCards.Controls.Add(this.btnSmsBulk, 1, 0);
            this.tableLayoutCards.Controls.Add(this.btnEmailIndividual, 0, 1);
            this.tableLayoutCards.Controls.Add(this.btnSmsIndividual, 1, 1);
            this.tableLayoutCards.Location = new System.Drawing.Point(16, 43);
            this.tableLayoutCards.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutCards.Name = "tableLayoutCards";
            this.tableLayoutCards.Padding = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.tableLayoutCards.RowCount = 2;
            this.tableLayoutCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutCards.Size = new System.Drawing.Size(514, 316);
            this.tableLayoutCards.TabIndex = 1;
            // 
            // btnEmailBulk
            // 
            this.btnEmailBulk.BackColor = System.Drawing.Color.White;
            this.btnEmailBulk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEmailBulk.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnEmailBulk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmailBulk.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnEmailBulk.ForeColor = System.Drawing.Color.FromArgb(34, 40, 49);
            this.btnEmailBulk.Location = new System.Drawing.Point(15, 14);
            this.btnEmailBulk.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.btnEmailBulk.Name = "btnEmailBulk";
            this.btnEmailBulk.Size = new System.Drawing.Size(234, 136);
            this.btnEmailBulk.TabIndex = 0;
            this.btnEmailBulk.Text = "Email Message (Bulk Sending)";
            this.btnEmailBulk.UseVisualStyleBackColor = false;
            this.btnEmailBulk.Click += new System.EventHandler(this.btnEmailBulk_Click);

            // btnSmsBulk
            this.btnSmsBulk.BackColor = System.Drawing.Color.White;
            this.btnSmsBulk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSmsBulk.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnSmsBulk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSmsBulk.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSmsBulk.ForeColor = System.Drawing.Color.FromArgb(34, 40, 49);
            this.btnSmsBulk.Location = new System.Drawing.Point(265, 14);
            this.btnSmsBulk.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.btnSmsBulk.Name = "btnSmsBulk";
            this.btnSmsBulk.Size = new System.Drawing.Size(234, 136);
            this.btnSmsBulk.TabIndex = 1;
            this.btnSmsBulk.Text = "SMS Message (Individual Sending)";
            this.btnSmsBulk.UseVisualStyleBackColor = false;
            this.btnSmsBulk.Click += new System.EventHandler(this.btnSmsBulk_Click);

            // *** UPDATED — btnEmailIndividual now links to Form5 ***
            this.btnEmailIndividual.BackColor = System.Drawing.Color.White;
            this.btnEmailIndividual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEmailIndividual.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnEmailIndividual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmailIndividual.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnEmailIndividual.ForeColor = System.Drawing.Color.FromArgb(34, 40, 49);
            this.btnEmailIndividual.Location = new System.Drawing.Point(15, 166);
            this.btnEmailIndividual.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.btnEmailIndividual.Name = "btnEmailIndividual";
            this.btnEmailIndividual.Size = new System.Drawing.Size(234, 136);
            this.btnEmailIndividual.TabIndex = 2;
            this.btnEmailIndividual.Text = "Email Message (Individual Sending)";
            this.btnEmailIndividual.UseVisualStyleBackColor = false;
            this.btnEmailIndividual.Click += new System.EventHandler(this.btnEmailIndividual_Click);

            // btnSmsIndividual
            // 
            this.btnSmsIndividual.BackColor = System.Drawing.Color.White;
            this.btnSmsIndividual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSmsIndividual.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnSmsIndividual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSmsIndividual.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSmsIndividual.ForeColor = System.Drawing.Color.FromArgb(34, 40, 49);
            this.btnSmsIndividual.Location = new System.Drawing.Point(265, 166);
            this.btnSmsIndividual.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.btnSmsIndividual.Name = "btnSmsIndividual";
            this.btnSmsIndividual.Size = new System.Drawing.Size(234, 136);
            this.btnSmsIndividual.TabIndex = 3;
            this.btnSmsIndividual.Text = "SMS Bulk Sending";
            this.btnSmsIndividual.UseVisualStyleBackColor = false;
            this.btnSmsIndividual.Click += new System.EventHandler(this.btnSmsIndividual_Click);
            // 
            // lblContentHint
            // 
            this.lblContentHint.AutoSize = true;
            this.lblContentHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblContentHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblContentHint.Location = new System.Drawing.Point(15, 13);
            this.lblContentHint.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblContentHint.Name = "lblContentHint";
            this.lblContentHint.Size = new System.Drawing.Size(175, 15);
            this.lblContentHint.TabIndex = 0;
            this.lblContentHint.Text = "Choose a workflow to continue.";
            // 
            // panelLogin
            // 
            this.panelLogin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelLogin.BackColor = System.Drawing.Color.White;
            this.panelLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLogin.Controls.Add(this.btnLogin);
            this.panelLogin.Controls.Add(this.txtLoginPassword);
            this.panelLogin.Controls.Add(this.lblLoginPassword);
            this.panelLogin.Controls.Add(this.txtLoginUsername);
            this.panelLogin.Controls.Add(this.lblLoginUsername);
            this.panelLogin.Controls.Add(this.lblLoginTitle);
            this.panelLogin.Location = new System.Drawing.Point(151, 91);
            this.panelLogin.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelLogin.Name = "panelLogin";
            this.panelLogin.Size = new System.Drawing.Size(246, 170);
            this.panelLogin.TabIndex = 4;

            // lblLoginTitle
            this.lblLoginTitle.AutoSize = true;
            this.lblLoginTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblLoginTitle.Location = new System.Drawing.Point(16, 13);
            this.lblLoginTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLoginTitle.Name = "lblLoginTitle";
            this.lblLoginTitle.Size = new System.Drawing.Size(47, 20);
            this.lblLoginTitle.TabIndex = 0;
            this.lblLoginTitle.Text = "Login";

            // lblLoginUsername
            this.lblLoginUsername.AutoSize = true;
            this.lblLoginUsername.Location = new System.Drawing.Point(17, 47);
            this.lblLoginUsername.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLoginUsername.Name = "lblLoginUsername";
            this.lblLoginUsername.Size = new System.Drawing.Size(55, 13);
            this.lblLoginUsername.TabIndex = 1;
            this.lblLoginUsername.Text = "Username";

            // txtLoginUsername
            this.txtLoginUsername.Location = new System.Drawing.Point(20, 62);
            this.txtLoginUsername.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtLoginUsername.Name = "txtLoginUsername";
            this.txtLoginUsername.Size = new System.Drawing.Size(207, 20);
            this.txtLoginUsername.TabIndex = 2;

            // lblLoginPassword
            this.lblLoginPassword.AutoSize = true;
            this.lblLoginPassword.Location = new System.Drawing.Point(17, 86);
            this.lblLoginPassword.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLoginPassword.Name = "lblLoginPassword";
            this.lblLoginPassword.Size = new System.Drawing.Size(53, 13);
            this.lblLoginPassword.TabIndex = 3;
            this.lblLoginPassword.Text = "Password";

            // txtLoginPassword
            this.txtLoginPassword.Location = new System.Drawing.Point(20, 101);
            this.txtLoginPassword.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtLoginPassword.Name = "txtLoginPassword";
            this.txtLoginPassword.Size = new System.Drawing.Size(207, 20);
            this.txtLoginPassword.TabIndex = 4;
            this.txtLoginPassword.UseSystemPasswordChar = true;

            // btnLogin
            this.btnLogin.Location = new System.Drawing.Point(20, 130);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(205, 26);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtLoginPassword
            // 
            this.txtLoginPassword.Location = new System.Drawing.Point(30, 156);
            this.txtLoginPassword.Name = "txtLoginPassword";
            this.txtLoginPassword.Size = new System.Drawing.Size(308, 26);
            this.txtLoginPassword.TabIndex = 4;
            this.txtLoginPassword.UseSystemPasswordChar = true;
            // 
            // lblLoginPassword
            // 
            this.lblLoginPassword.AutoSize = true;
            this.lblLoginPassword.Location = new System.Drawing.Point(26, 132);
            this.lblLoginPassword.Name = "lblLoginPassword";
            this.lblLoginPassword.Size = new System.Drawing.Size(78, 20);
            this.lblLoginPassword.TabIndex = 3;
            this.lblLoginPassword.Text = "Password";
            // 
            // txtLoginUsername
            // 
            this.txtLoginUsername.Location = new System.Drawing.Point(30, 96);
            this.txtLoginUsername.Name = "txtLoginUsername";
            this.txtLoginUsername.Size = new System.Drawing.Size(308, 26);
            this.txtLoginUsername.TabIndex = 2;
            // 
            // lblLoginUsername
            // 
            this.lblLoginUsername.AutoSize = true;
            this.lblLoginUsername.Location = new System.Drawing.Point(26, 72);
            this.lblLoginUsername.Name = "lblLoginUsername";
            this.lblLoginUsername.Size = new System.Drawing.Size(83, 20);
            this.lblLoginUsername.TabIndex = 1;
            this.lblLoginUsername.Text = "Username";
            // 
            // lblLoginTitle
            // 
            this.lblLoginTitle.AutoSize = true;
            this.lblLoginTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblLoginTitle.Location = new System.Drawing.Point(24, 20);
            this.lblLoginTitle.Name = "lblLoginTitle";
            this.lblLoginTitle.Size = new System.Drawing.Size(69, 30);
            this.lblLoginTitle.TabIndex = 0;
            this.lblLoginTitle.Text = "Login";
            // 
            // MenuForm
            // ─────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(693, 429);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.panelHeader);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(625, 417);
            this.Name = "MenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CommHub";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelSidebar.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.panelEmailBulkMenu.ResumeLayout(false);
            this.panelEmailBulkMenu.PerformLayout();
            this.tableLayoutCards.ResumeLayout(false);
            this.panelLogin.ResumeLayout(false);
            this.panelLogin.PerformLayout();
            this.ResumeLayout(false);

        }

        // ── Designer field declarations ───────────────────────
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblDateValue;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Button btnBulkBill;
        private System.Windows.Forms.Button btnOrdineryBill;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelEmailBulkMenu;
        private System.Windows.Forms.Button btnBackToCards;
        private System.Windows.Forms.Button btnMenuAdhocBilling;
        private System.Windows.Forms.Button btnMenuEBilling;
        private System.Windows.Forms.Button btnMenuEDisconnection;
        private System.Windows.Forms.Label lblBulkMenuTitle;
        private System.Windows.Forms.Label lblContentHint;
        private System.Windows.Forms.TableLayoutPanel tableLayoutCards;
        private System.Windows.Forms.Button btnEmailBulk;
        private System.Windows.Forms.Button btnSmsBulk;
        private System.Windows.Forms.Button btnEmailIndividual;
        private System.Windows.Forms.Button btnSmsIndividual;
        private System.Windows.Forms.Label lblComingSoon;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelLogin;
        private System.Windows.Forms.Label lblLoginTitle;
        private System.Windows.Forms.Label lblLoginUsername;
        private System.Windows.Forms.TextBox txtLoginUsername;
        private System.Windows.Forms.Label lblLoginPassword;
        private System.Windows.Forms.TextBox txtLoginPassword;
        private System.Windows.Forms.Button btnLogin;
    }
}