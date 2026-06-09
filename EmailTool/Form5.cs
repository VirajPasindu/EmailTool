using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmailTool.Models;
using Newtonsoft.Json;

namespace EmailTool
{
    public partial class Form5 : Form
    {
        private string attachmentFilePath = "";
        private string customerEmail = "";

        private static readonly HttpClient _httpClient = new HttpClient();

        // =============================================
        // API URLs
        // =============================================
        private const string API_BASE_URL = "https://localhost:7258/api/IndividualCustomerDetails/GetCustomerDetails";
        private const string EMAIL_CONFIG_API_URL = "http://10.128.1.59:5010/api/BulkEmail/getcompanymessageconfig?companyname=EDL&messagetype=EBillMail";

        // =============================================
        // SMTP CONFIG — loaded from API (same as Form2)
        // =============================================
        private MailMsgConfig dbConfig = null;

        public Form5()
        {
            InitializeComponent();

            // ── Wire toolbar to the email body RichTextBox ────
            richToolbar.AttachTo(txtEmailBody);

            // Bypass self-signed SSL for localhost (DEV ONLY)
            ServicePointManager.ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => true;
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
            txtTestEmail.GotFocus += TxtTestEmail_GotFocus;
            txtTestEmail.LostFocus += TxtTestEmail_LostFocus;

            lblEmailResult.Visible = false;
            txtEmailResult.Visible = false;
            grpSendMode.Visible = false;
            grpEmailSection.Visible = false;

            // Default radio state
            rdoSendToCustomer.Checked = true;
            txtTestEmail.Enabled = false;
            txtTestEmail.ForeColor = Color.Gray;
            txtTestEmail.Text = "Enter Test Email Address...";

            // Wire radio buttons
            rdoSendToCustomer.CheckedChanged += RadioButton_CheckedChanged;
            rdoTesting.CheckedChanged += RadioButton_CheckedChanged;

            // Load SMTP config from API on startup
            _ = LoadEmailSettings();
        }

        // =============================================
        // LOAD SMTP SETTINGS FROM API
        // =============================================
        private async Task LoadEmailSettings()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.GetAsync(EMAIL_CONFIG_API_URL);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        if (!string.IsNullOrWhiteSpace(json))
                        {
                            if (json.Trim().StartsWith("["))
                            {
                                var list = JsonConvert.DeserializeObject<List<MailMsgConfig>>(json);
                                dbConfig = list?.Count > 0 ? list[0] : null;
                            }
                            else
                            {
                                dbConfig = JsonConvert.DeserializeObject<MailMsgConfig>(json);
                            }
                        }

                        if (dbConfig == null)
                        {
                            MessageBox.Show(
                                "Email configuration loaded but is empty.\nSending may not work correctly.",
                                "Config Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            $"Failed to load email configuration.\nStatus: {(int)response.StatusCode} {response.ReasonPhrase}",
                            "Config Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading email settings:\n\n" + ex.Message,
                    "Config Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =============================================
        // RADIO BUTTON — Toggle test email field
        // =============================================
        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoTesting.Checked)
            {
                txtTestEmail.Enabled = true;
                txtTestEmail.BackColor = Color.White;
                lblTestEmail.ForeColor = Color.OrangeRed;
                lblTestMode.Visible = true;
            }
            else
            {
                txtTestEmail.Enabled = false;
                txtTestEmail.BackColor = Color.FromArgb(240, 240, 240);
                lblTestEmail.ForeColor = Color.Gray;
                lblTestMode.Visible = false;
            }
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
        // PLACEHOLDER — Test Email
        // =============================================
        private void TxtTestEmail_GotFocus(object sender, EventArgs e)
        {
            if (txtTestEmail.Text == "Enter Test Email Address...")
            {
                txtTestEmail.Text = "";
                txtTestEmail.ForeColor = Color.Black;
            }
        }

        private void TxtTestEmail_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTestEmail.Text))
            {
                txtTestEmail.Text = "Enter Test Email Address...";
                txtTestEmail.ForeColor = Color.Gray;
            }
        }

        // =============================================
        // SUBMIT BUTTON — Fetch email from API
        // =============================================
        private async void btnSubmitAccount_Click(object sender, EventArgs e)
        {
            string accountNumber = txtAccountNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(accountNumber) ||
                accountNumber == "Enter Account Number...")
            {
                MessageBox.Show("Please enter an Account Number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSubmitAccount.Enabled = false;
            btnSubmitAccount.Text = "Searching...";

            try
            {
                string email = await GetEmailByAccountAsync(accountNumber);

                if (string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("No email address found for this account.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    lblEmailResult.Visible = false;
                    txtEmailResult.Visible = false;
                    grpSendMode.Visible = false;
                    grpEmailSection.Visible = false;
                    customerEmail = "";
                    return;
                }

                customerEmail = email;
                txtEmailResult.Text = email;
                lblEmailResult.Visible = true;
                txtEmailResult.Visible = true;
                grpSendMode.Visible = true;
                grpEmailSection.Visible = true;
            }
            finally
            {
                btnSubmitAccount.Enabled = true;
                btnSubmitAccount.Text = "Submit";
            }
        }

        // =============================================
        // API CALL — POST { AccNbr: "..." }
        // =============================================
        private async Task<string> GetEmailByAccountAsync(string accountNumber)
        {
            try
            {
                var payload = new { AccNbr = accountNumber };
                string jsonPayload = System.Text.Json.JsonSerializer.Serialize(payload);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(API_BASE_URL, content);

                if (!response.IsSuccessStatusCode)
                {
                    string errorBody = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(
                        $"API returned an error.\n\nStatus: {(int)response.StatusCode} {response.ReasonPhrase}\n\nDetails: {errorBody}",
                        "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "";
                }

                string json = await response.Content.ReadAsStringAsync();

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement root = doc.RootElement;

                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        string[] possibleFields =
                        {
                            "emailAddress", "email", "Email", "EmailAddress",
                            "custEmail",    "CustEmail",
                            "customerEmail","CustomerEmail"
                        };

                        foreach (string field in possibleFields)
                        {
                            if (root.TryGetProperty(field, out JsonElement emailProp))
                            {
                                string val = emailProp.GetString();
                                if (!string.IsNullOrWhiteSpace(val))
                                    return val;
                            }
                        }
                    }

                    MessageBox.Show(
                        "Could not find an email field in the API response.\n\nRaw response:\n" + json,
                        "Parse Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                return "";
            }
            catch (HttpRequestException httpEx)
            {
                MessageBox.Show(
                    "Could not reach the API.\n\nMake sure the API server is running.\n\n" + httpEx.Message,
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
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
        private async void btnSendEmail_Click(object sender, EventArgs e)
        {
            if (dbConfig == null)
            {
                MessageBox.Show(
                    "Email configuration is not loaded yet.\n\nPlease wait a moment and try again,\nor restart the application if this persists.",
                    "Config Not Ready", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string subject = txtSubject.Text.Trim();
            string body = txtEmailBody.Text.Trim();

            string toEmail = "";

            if (rdoTesting.Checked)
            {
                string testEmail = txtTestEmail.Text.Trim();

                if (string.IsNullOrWhiteSpace(testEmail) ||
                    testEmail == "Enter Test Email Address...")
                {
                    MessageBox.Show(
                        "You are in Testing mode.\nPlease enter a Test Email Address.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                toEmail = testEmail;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(customerEmail))
                {
                    MessageBox.Show(
                        "No customer email found.\nPlease enter an Account Number and click Submit first.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                toEmail = customerEmail;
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

            if (rdoSendToCustomer.Checked)
            {
                DialogResult confirm = MessageBox.Show(
                    $"You are about to send a REAL email to the customer:\n\n{toEmail}\n\nAre you sure?",
                    "Confirm Send", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;
            }

            btnSendEmail.Enabled = false;
            btnSendEmail.Text = "Sending...";

            try
            {
                bool sent = await SendEmailAsync(toEmail, subject, body);

                if (sent)
                {
                    string modeLabel = rdoTesting.Checked ? "TEST email" : "Email";

                    MessageBox.Show(
                        $"{modeLabel} sent successfully!\n\nTo: {toEmail}\nSubject: {subject}",
                        "Email Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtSubject.Text = "Enter Subject...";
                    txtSubject.ForeColor = Color.Gray;
                    txtEmailBody.Clear();
                    txtAttachment.Text = "No file selected...";
                    txtAttachment.ForeColor = Color.Gray;
                    attachmentFilePath = "";
                }
                else
                {
                    MessageBox.Show(
                        "Failed to send email. Please check the logs or try again.",
                        "Send Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                btnSendEmail.Enabled = true;
                btnSendEmail.Text = "Send Email";
            }
        }

        // =============================================
        // SEND EMAIL — uses dbConfig
        // =============================================
        private async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                using (MailMessage mail = new MailMessage(dbConfig.MessageFrom, toEmail.Trim()))
                {
                    mail.Subject = rdoTesting.Checked ? $"[TEST] {subject}" : subject;
                    mail.Body = body;
                    mail.IsBodyHtml = false;

                    if (!string.IsNullOrWhiteSpace(attachmentFilePath) && File.Exists(attachmentFilePath))
                        mail.Attachments.Add(new Attachment(attachmentFilePath));

                    using (SmtpClient smtp = new SmtpClient(dbConfig.SenderName, dbConfig.SenderPort))
                    {
                        smtp.Credentials = new NetworkCredential(dbConfig.SenderUserName, dbConfig.SenderPasswd);
                        smtp.EnableSsl = true;
                        await smtp.SendMailAsync(mail);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to send email.\n\n" + ex.Message,
                    "Send Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // =============================================
        // BACK / CLOSE
        // =============================================
        private void btnBack_Click(object sender, EventArgs e) => this.Close();
        private void btnClose_Click(object sender, EventArgs e) => Application.Exit();
    }
}