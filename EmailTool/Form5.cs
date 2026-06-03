using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace EmailTool
{
    public partial class Form5 : Form
    {
        private string attachmentFilePath = "";

        public Form5()
        {
            InitializeComponent();
        }

        // =============================================
        // FORM LOAD
        // =============================================
        private void Form5_Load(object sender, EventArgs e)
        {
            txtAccountNumber.GotFocus += TxtAccountNumber_GotFocus;
            txtAccountNumber.LostFocus += TxtAccountNumber_LostFocus;

            txtSubject.GotFocus += TxtSubject_GotFocus;
            txtSubject.LostFocus += TxtSubject_LostFocus;

            lblEmailResult.Visible = false;
            txtEmailResult.Visible = false;
            grpEmailSection.Visible = false;
        }

        // =============================================
        // PLACEHOLDER — Account Number
        // =============================================
        private void TxtAccountNumber_GotFocus(object sender, EventArgs e)
        {
            if (txtAccountNumber.Text == "Enter Account Number...")
            {
                txtAccountNumber.Text = "";
                txtAccountNumber.ForeColor = Color.Black;
            }
        }

        private void TxtAccountNumber_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccountNumber.Text))
            {
                txtAccountNumber.Text = "Enter Account Number...";
                txtAccountNumber.ForeColor = Color.Gray;
            }
        }

        // =============================================
        // PLACEHOLDER — Subject
        // =============================================
        private void TxtSubject_GotFocus(object sender, EventArgs e)
        {
            if (txtSubject.Text == "Enter Subject...")
            {
                txtSubject.Text = "";
                txtSubject.ForeColor = Color.Black;
            }
        }

        private void TxtSubject_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                txtSubject.Text = "Enter Subject...";
                txtSubject.ForeColor = Color.Gray;
            }
        }

        // =============================================
        // SUBMIT BUTTON — Fetch email from DB
        // =============================================
        private void btnSubmitAccount_Click(object sender, EventArgs e)
        {
            string accountNumber = txtAccountNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(accountNumber) ||
                accountNumber == "Enter Account Number...")
            {
                MessageBox.Show(
                    "Please enter an Account Number.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string email = GetEmailByAccount(accountNumber);

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show(
                    "No email address found for this account.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblEmailResult.Visible = false;
                txtEmailResult.Visible = false;
                grpEmailSection.Visible = false;
                return;
            }

            txtEmailResult.Text = email;

            lblEmailResult.Visible = true;
            txtEmailResult.Visible = true;
            grpEmailSection.Visible = true;
        }

        // =============================================
        // DATABASE — Get email by account number
        // =============================================
        private string GetEmailByAccount(string accountNumber)
        {
            string email = "";

            // *** Replace with your actual connection string ***
            string connStr = "Your_Connection_String_Here";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // *** Replace table/column names to match your DB schema ***
                    string query = @"
                        SELECT TOP 1 EmailAddress
                        FROM   CustomerContacts
                        WHERE  AccountNumber = @AccountNumber
                          AND  EmailAddress  IS NOT NULL";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);
                        var result = cmd.ExecuteScalar();
                        if (result != null)
                            email = result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return email;
        }

        // =============================================
        // BROWSE ATTACHMENT BUTTON
        // =============================================
        private void btnBrowseAttachment_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Attachment File";
                ofd.Filter = "All Files (*.*)|*.*|PDF Files (*.pdf)|*.pdf|" +
                             "Word Documents (*.docx)|*.docx|" +
                             "Excel Files (*.xlsx)|*.xlsx|" +
                             "Images (*.jpg;*.png)|*.jpg;*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    attachmentFilePath = ofd.FileName;
                    txtAttachment.Text = ofd.FileName;
                    txtAttachment.ForeColor = Color.Black;
                }
            }
        }

        // =============================================
        // SEND EMAIL BUTTON
        // =============================================
        private void btnSendEmail_Click(object sender, EventArgs e)
        {
            string toEmail = txtEmailResult.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = txtEmailBody.Text.Trim();

            // Validations
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                MessageBox.Show("No email address found. Please submit a valid account number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(subject) || subject == "Enter Subject...")
            {
                MessageBox.Show("Please enter a Subject.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(body))
            {
                MessageBox.Show("Please enter a message body.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // -----------------------------------------------
                // TODO: Replace SMTP settings with your own
                // -----------------------------------------------
                using (SmtpClient smtp = new SmtpClient("smtp.yourserver.com", 587))
                {
                    smtp.Credentials = new NetworkCredential("your@email.com", "yourpassword");
                    smtp.EnableSsl = true;
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress("your@email.com");
                        mail.To.Add(toEmail);
                        mail.Subject = subject;
                        mail.Body = body;
                        mail.IsBodyHtml = false;

                        // Attach file if selected
                        if (!string.IsNullOrWhiteSpace(attachmentFilePath) &&
                            File.Exists(attachmentFilePath))
                        {
                            mail.Attachments.Add(new Attachment(attachmentFilePath));
                        }

                        smtp.Send(mail);
                    }
                }

                MessageBox.Show(
                    $"Email sent successfully!\n\nTo: {toEmail}\nSubject: {subject}",
                    "Email Sent",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Clear fields after send
                txtSubject.Text = "Enter Subject...";
                txtSubject.ForeColor = Color.Gray;
                txtEmailBody.Clear();
                txtAttachment.Text = "No file selected...";
                txtAttachment.ForeColor = Color.Gray;
                attachmentFilePath = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to send email.\n\n" + ex.Message,
                    "Send Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =============================================
        // BACK BUTTON
        // =============================================
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // =============================================
        // CLOSE BUTTON
        // =============================================
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}