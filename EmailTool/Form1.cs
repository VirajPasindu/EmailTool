using EmailTool.Models;
using Newtonsoft.Json;
using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmailTool
{
    public partial class Form1 : Form
    {
        private const string AreasApiUrl = "http://10.128.1.227:5010/api/BulkEmail/areas";
        private const string BillCycleApiUrl = "http://10.128.1.227:5010/api/BulkEmail/billinfo";
        private const string CustomersApiUrl = "http://10.128.1.227:5010/api/BulkEmail/getCustomers";
        private const string CompanyConfigApiUrl = "http://10.128.1.227:5010/api/BulkEmail/getcompanymessageconfig";
        private const int MaxRetryCount = 2;

        private string attachmentFolder = string.Empty;
        private string additionalAttachmentPath = string.Empty;
        private Logger logger;
        private List<AreaInfo> areas = new List<AreaInfo>();
        private List<CustomerEmail> selectedCustomers = new List<CustomerEmail>();
        private bool isLoadingSelections;

        public Form1()
        {
            InitializeComponent();
            SetupNLog();
            this.Text = "EDisconnection";

            // Wire up events
            btnBrowse.Click += BtnBrowse_Click;
            button1.Click += BtnBrowseBillsFolder_Click;
            button2.Click += BtnBrowseErrorLogFolder_Click;
            btnSend.Click += BtnSend_Click;
            button4.Click += BtnClose_Click;
            button3.Click += button3_Click;

            cmbArea.SelectedIndexChanged += CmbSelectionChanged;
            cmbBillCycle.SelectedIndexChanged += CmbSelectionChanged;
            radioButton1.CheckedChanged += AttachmentModeChanged;
            radioButton2.CheckedChanged += AttachmentModeChanged;
            rbSendCustomer.CheckedChanged += SendModeChanged;
            rbTesting.CheckedChanged += SendModeChanged;

            radioButton2.Checked = true;
            radioButton1.Checked = false;
            rbSendCustomer.Checked = true;
            rbTesting.Checked = false;

            txtBody.Text = "Please find the pdf notice attached here with.";

            AttachmentModeChanged(null, EventArgs.Empty);
            SendModeChanged(null, EventArgs.Empty);
            LoadAreas();
            LoadBillCycles();
            UpdateProgress(0, 0);

            // pieProgress is already created in Form1.Designer.cs
            // Start hidden until send begins
            pieProgress.Visible = true;
            pieProgress.Value = 0;
            pieProgress.ShowPercentText = false;
        }

        private void SetupNLog(string logDirectory = null)
        {
            logDirectory = string.IsNullOrWhiteSpace(logDirectory) ? @"C:\EmailToolLogs" : logDirectory;
            Directory.CreateDirectory(logDirectory);
            var config = new LoggingConfiguration();
            var logfile = new FileTarget("logfile")
            {
                FileName = Path.Combine(logDirectory, "EmailLog_${shortdate}.txt"),
                Layout = "${longdate} | ${level:uppercase=true} | ${message}"
            };
            config.AddRule(LogLevel.Info, LogLevel.Fatal, logfile);
            LogManager.Configuration = config;
            logger = LogManager.GetCurrentClassLogger();
        }

        // ====================== PIE PROGRESS CONTROL ======================

        /// <summary>
        /// Call when a long operation starts — pie spins freely (indeterminate).
        /// </summary>
        public void StartLoadingAnimation()
        {
            pieProgress.Value = 0;
            pieProgress.ShowPercentText = false; // no % text while spinning freely
            pieProgress.Visible = true;
            pieProgress.StartAnimation();
        }

        /// <summary>
        /// Call when operation finishes — stops spinning, keeps final % visible.
        /// </summary>
        public void StopLoadingAnimation()
        {
            pieProgress.StopAnimation();
            pieProgress.ShowPercentText = true;
            pieProgress.Visible = true;
        }

        // ==================================================================

        private async void LoadAreas()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.GetAsync(AreasApiUrl);
                    response.EnsureSuccessStatusCode();
                    var result = await response.Content.ReadAsStringAsync();
                    var apiAreas = JsonConvert.DeserializeObject<List<AreaInfo>>(result) ?? new List<AreaInfo>();
                    areas = apiAreas;
                    isLoadingSelections = true;
                    cmbArea.DataSource = null;
                    cmbArea.Items.Clear();
                    cmbArea.DataSource = areas;
                    cmbArea.DisplayMember = "DisplayText";
                    cmbArea.ValueMember = "AreaCode";
                    cmbArea.SelectedIndex = -1;
                    isLoadingSelections = false;
                }
            }
            catch (Exception ex)
            {
                isLoadingSelections = false;
                MessageBox.Show("Error loading areas: " + ex.Message);
            }
        }

        private async void LoadBillCycles()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.GetAsync(BillCycleApiUrl);
                    response.EnsureSuccessStatusCode();
                    var result = await response.Content.ReadAsStringAsync();
                    var cycles = JsonConvert.DeserializeObject<List<BillCycleInfo>>(result) ?? new List<BillCycleInfo>();
                    cycles = cycles.OrderByDescending(c => c.BillCycle).ToList();
                    isLoadingSelections = true;
                    cmbBillCycle.DataSource = null;
                    cmbBillCycle.Items.Clear();
                    cmbBillCycle.DataSource = cycles;
                    cmbBillCycle.DisplayMember = "DisplayText";
                    cmbBillCycle.ValueMember = "BillCycle";
                    cmbBillCycle.SelectedIndex = -1;
                    isLoadingSelections = false;
                }
            }
            catch (Exception ex)
            {
                isLoadingSelections = false;
                MessageBox.Show("Error loading bill cycles: " + ex.Message);
            }
        }

        private async void CmbSelectionChanged(object sender, EventArgs e)
        {
            if (isLoadingSelections) return;
            PopulateAreaContactDetails();
            await LoadCustomersForCurrentSelection();
        }

        private void PopulateAreaContactDetails()
        {
            var selectedArea = cmbArea.SelectedItem as AreaInfo;
            if (selectedArea == null) return;
            txtCC.Text = selectedArea.ArEmail ?? string.Empty;
            textBox1.Text = !string.IsNullOrWhiteSpace(selectedArea.ArEmail2)
                ? selectedArea.ArEmail2
                : (selectedArea.ArEmail ?? string.Empty);
            textBox2.Text = !string.IsNullOrWhiteSpace(selectedArea.Telephone)
                ? selectedArea.Telephone
                : "N/A";
        }

        private async Task LoadCustomersForCurrentSelection()
        {
            if (isLoadingSelections || cmbArea.SelectedItem == null || cmbBillCycle.SelectedItem == null)
                return;

            try
            {
                var selectedArea = cmbArea.SelectedItem as AreaInfo;
                var selectedBill = cmbBillCycle.SelectedItem as BillCycleInfo;
                if (selectedArea == null || selectedBill == null) return;

                string areaCode = (selectedArea.AreaCode ?? string.Empty).Trim();
                string billCycle = (selectedBill.BillCycle ?? string.Empty).Trim();
                selectedCustomers = await GetCustomers(areaCode, billCycle);
                UpdateProgress(0, 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                fileDialog.Title = "Select Additional Attachment File";
                fileDialog.Filter = "All Files (*.*)|*.*";
                if (fileDialog.ShowDialog() == DialogResult.OK)
                {
                    additionalAttachmentPath = fileDialog.FileName;
                    txtAttachment.Text = additionalAttachmentPath;
                }
            }
        }

        private void BtnBrowseBillsFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select Folder Containing Customer Bill PDFs";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    attachmentFolder = folderDialog.SelectedPath;
                    txtTo.Text = attachmentFolder;
                }
            }
        }

        private void BtnBrowseErrorLogFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select Error Log Folder";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    textBox3.Text = folderDialog.SelectedPath;
                }
            }
        }

        private void CorrectLogging(string billactno, string areano, string billMonth,
            int correctN, string folderPath, string toEmail, string batchTimestamp, DateTime startTime)
        {
            if (string.IsNullOrWhiteSpace(folderPath)) return;
            string fileName = $"{areano}_Success_{billMonth}_{batchTimestamp}.txt";
            string strPath = Path.Combine(folderPath, fileName);
            lock (this)
            {
                using (StreamWriter sw = File.AppendText(strPath))
                {
                    sw.WriteLine($"{correctN}. To: {toEmail} - Acc: {billactno} | Start: {startTime:HH:mm:ss} | End: {DateTime.Now:HH:mm:ss}");
                }
            }
        }

        private void ErrorLogging(Exception ex, string billactno, string areano, string billMonth,
            int errorN, string folderPath, string toEmail, string batchTimestamp, DateTime startTime)
        {
            if (string.IsNullOrWhiteSpace(folderPath)) return;
            string fileName = $"{areano}_Error_{billMonth}_{batchTimestamp}.txt";
            string strPath = Path.Combine(folderPath, fileName);
            lock (this)
            {
                using (StreamWriter sw = File.AppendText(strPath))
                {
                    sw.WriteLine($"{errorN}. account No:{billactno}| email:{toEmail}| error:{ex.Message}| startTime:{startTime:HH:mm:ss}| EndTime:{DateTime.Now:HH:mm:ss}");
                }
            }
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            if (selectedCustomers == null || selectedCustomers.Count == 0)
            {
                MessageBox.Show("No customers found for selected Area and Bill Cycle.");
                return;
            }
            if (string.IsNullOrWhiteSpace(attachmentFolder) || !Directory.Exists(attachmentFolder))
            {
                MessageBox.Show("Please browse and select the bill PDF folder.");
                return;
            }

            // ── Disable send button and start pie spinning ────────────────────
            btnSend.Enabled = false;
            StartLoadingAnimation();

            lblProgressStatus.Visible = true;
            lblProgressStatus.ForeColor = System.Drawing.Color.Blue;
            lblProgressStatus.Text = "Preparing batch and fetching configuration...";

            SetupNLog(textBox3.Text.Trim());
            var mailConfig = await GetCompanyMessageConfig("EDL", "EDisconnectionMail");
            if (mailConfig == null)
            {
                MessageBox.Show("Mail configuration not found.");
                btnSend.Enabled = true;
                StopLoadingAnimation();
                return;
            }

            var pdfFiles = Directory.GetFiles(attachmentFolder, "*.pdf", SearchOption.TopDirectoryOnly).ToList();
            if (pdfFiles.Count == 0)
            {
                MessageBox.Show("No PDF files found in the selected bill folder.");
                UpdateProgress(0, 0);
                btnSend.Enabled = true;
                StopLoadingAnimation();
                return;
            }

            var customerByAccount = selectedCustomers
                .Where(c => !string.IsNullOrWhiteSpace(c.AccountNumber) && !string.IsNullOrWhiteSpace(c.Email))
                .GroupBy(c => c.AccountNumber)
                .ToDictionary(g => g.Key, g => g.First().Email);

            int successCount = 0;
            int failedCount = 0;
            int processedCount = 0;
            int totalPdfCount = pdfFiles.Count;
            DateTime batchStartedAt = DateTime.Now;
            string batchTimestamp = batchStartedAt.ToString("yyyy-MM-dd_HH-mm-ss");
            string logFolder = textBox3.Text.Trim();
            string areaCode = (cmbArea.SelectedItem as AreaInfo)?.AreaCode?.Trim() ?? "General";
            var selectedBill = cmbBillCycle.SelectedItem as BillCycleInfo;
            string billMonthLabel = string.Join("_", (selectedBill?.BillMonth ?? "Month").Split(Path.GetInvalidFileNameChars()));
            int CorrectNo = 1;
            int ErrorNo = 1;

            foreach (var pdfFile in pdfFiles)
            {
                lblProgressStatus.Text = $"Processing: {processedCount + 1} / {totalPdfCount} emails. Please wait...";

                string accountNumber = ExtractAccountNumberFromPdfFile(pdfFile);
                bool sent = false;
                DateTime individualStartTime = DateTime.Now;

                try
                {
                    if (string.IsNullOrWhiteSpace(accountNumber))
                    {
                        failedCount++;
                        ErrorLogging(new Exception("Invalid PDF file name format"),
                            Path.GetFileName(pdfFile), areaCode, billMonthLabel,
                            ErrorNo++, logFolder, "Unknown", batchTimestamp, individualStartTime);
                    }
                    else if (!customerByAccount.ContainsKey(accountNumber))
                    {
                        failedCount++;
                        ErrorLogging(new Exception("No matching customer email found"),
                            accountNumber, areaCode, billMonthLabel,
                            ErrorNo++, logFolder, "Unknown", batchTimestamp, individualStartTime);
                    }
                    else
                    {
                        for (int attempt = 1; attempt <= MaxRetryCount + 1; attempt++)
                        {
                            string targetEmail = rbTesting.Checked
                                ? txtTestMail.Text.Trim()
                                : customerByAccount[accountNumber];

                            sent = await SendEmail(targetEmail, accountNumber, pdfFile,
                                additionalAttachmentPath, mailConfig);

                            if (sent)
                            {
                                CorrectLogging(accountNumber, areaCode, billMonthLabel,
                                    CorrectNo++, logFolder, targetEmail, batchTimestamp, individualStartTime);
                                break;
                            }
                        }

                        if (sent)
                        {
                            successCount++;
                        }
                        else
                        {
                            failedCount++;
                            string targetEmailLog = rbTesting.Checked
                                ? txtTestMail.Text.Trim()
                                : customerByAccount[accountNumber];
                            ErrorLogging(new Exception("SMTP failure after retries"),
                                accountNumber, areaCode, billMonthLabel,
                                ErrorNo++, logFolder, targetEmailLog, batchTimestamp, individualStartTime);
                        }
                    }
                }
                catch (Exception ex)
                {
                    failedCount++;
                    ErrorLogging(ex, accountNumber ?? Path.GetFileName(pdfFile),
                        areaCode, billMonthLabel, ErrorNo++, logFolder,
                        "Unknown", batchTimestamp, individualStartTime);
                }

                processedCount++;

                // ── Update pie to show real progress after each email ─────────
                UpdateProgress(processedCount, totalPdfCount);
            }

            DateTime batchFinishedAt = DateTime.Now;
            TimeSpan totalDuration = batchFinishedAt - batchStartedAt;

            // ── Stop spinning, show 100%, green status ────────────────────────
            StopLoadingAnimation();
            pieProgress.Value = 100;

            lblProgressStatus.ForeColor = System.Drawing.Color.Green;
            lblProgressStatus.Text = $"Finished! Sent: {successCount} | Failed: {failedCount}";
            btnSend.Enabled = true;

            MessageBox.Show($"Email process completed.\nSuccess: {successCount}\nFailed: {failedCount}\nDuration: {totalDuration:mm\\:ss}s");
        }

        /// <summary>
        /// Updates the pie progress control and the status label.
        /// Switches from indeterminate spin to a real percentage arc.
        /// </summary>
        private void UpdateProgress(int processed, int total)
        {
            int safeTotal = total > 0 ? total : 1;
            int safeProcessed = processed < 0 ? 0 : (processed > safeTotal ? safeTotal : processed);

            // Switch pie from spinning mode to determinate percentage mode
            int percent = (int)((safeProcessed / (double)safeTotal) * 100);
            pieProgress.StopAnimation();
            pieProgress.ShowPercentText = true;
            pieProgress.Value = percent;

            lblProgressStatus.Text = $"{processed} out of {total}";
        }

        private string ExtractAccountNumberFromPdfFile(string pdfPath)
        {
            string fileName = Path.GetFileNameWithoutExtension(pdfPath);
            return string.IsNullOrWhiteSpace(fileName) ? null : fileName.Trim();
        }

        private async Task<List<CustomerEmail>> GetCustomers(string areaCode, string billCycle)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var data = new { AreaCode = areaCode, BillCycle = billCycle };
                    var content = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(CustomersApiUrl, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        logger.Error($"API Error fetching customers. Code: {response.StatusCode}. Details: {errorContent}");
                        return new List<CustomerEmail>();
                    }

                    var result = await response.Content.ReadAsStringAsync();
                    var customers = JsonConvert.DeserializeObject<List<CustomerEmail>>(result) ?? new List<CustomerEmail>();
                    return customers
                        .Where(c => !string.IsNullOrWhiteSpace(c.AccountNumber) && !string.IsNullOrWhiteSpace(c.Email))
                        .GroupBy(c => c.AccountNumber)
                        .Select(g => g.First())
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching customers: " + ex.Message);
                return new List<CustomerEmail>();
            }
        }

        private async Task<MailMsgConfig> GetCompanyMessageConfig(string companyname, string messagetype)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string requestUrl = CompanyConfigApiUrl
                        + "?companyname=" + Uri.EscapeDataString(companyname)
                        + "&messagetype=" + Uri.EscapeDataString(messagetype);
                    var response = await client.GetAsync(requestUrl);
                    response.EnsureSuccessStatusCode();
                    var result = await response.Content.ReadAsStringAsync();
                    var list = JsonConvert.DeserializeObject<List<MailMsgConfig>>(result) ?? new List<MailMsgConfig>();
                    return list.FirstOrDefault(x => x.Active == "Y") ?? list.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error loading message config: " + ex.Message);
                return null;
            }
        }

        private async Task<bool> SendEmail(string toEmail, string accountNumber,
            string billPdfPath, string optionalAttachmentPath, MailMsgConfig config)
        {
            DateTime startedAt = DateTime.Now;
            try
            {
                using (MailMessage mail = new MailMessage(config.MessageFrom, toEmail.Trim()))
                {
                    mail.Subject = string.IsNullOrWhiteSpace(txtSubject.Text)
                        ? $"Your e-Bill {accountNumber}"
                        : txtSubject.Text.Trim();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("<html><body><div style='font-family: Verdana, Geneva, sans-serif; font-size: 12px;'>");
                    if (!string.IsNullOrWhiteSpace(txtBody.Text))
                        sb.Append($"<p>{System.Net.WebUtility.HtmlEncode(txtBody.Text).Replace("\n", "<br>")}</p>");
                    sb.Append("</div></body></html>");

                    mail.Body = sb.ToString();
                    mail.IsBodyHtml = true;

                    if (!string.IsNullOrWhiteSpace(billPdfPath) && File.Exists(billPdfPath))
                        mail.Attachments.Add(new Attachment(billPdfPath));

                    if (radioButton2.Checked && !string.IsNullOrWhiteSpace(optionalAttachmentPath) && File.Exists(optionalAttachmentPath))
                        mail.Attachments.Add(new Attachment(optionalAttachmentPath));

                    if (!rbTesting.Checked && !string.IsNullOrWhiteSpace(txtCC.Text))
                        mail.CC.Add(txtCC.Text.Trim());

                    using (SmtpClient smtp = new SmtpClient(config.SenderName, config.SenderPort))
                    {
                        smtp.Credentials = new NetworkCredential(config.SenderUserName, config.SenderPasswd);
                        smtp.EnableSsl = true;
                        await smtp.SendMailAsync(mail);
                    }
                }

                DateTime finishedAt = DateTime.Now;
                logger.Info($"Success | {toEmail} | {accountNumber} | started {startedAt:HH:mm:ss} | finished {finishedAt:HH:mm:ss}");
                return true;
            }
            catch (Exception ex)
            {
                logger.Error($"Failed | {toEmail} | {accountNumber} | started {startedAt:HH:mm:ss} | exception \"{ex.Message}\"");
                return false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AttachmentModeChanged(object sender, EventArgs e)
        {
            bool yes = radioButton2.Checked;
            btnBrowse.Visible = yes;
            txtAttachment.Visible = yes;
            lblAttach.Visible = yes;
            if (!yes)
            {
                txtAttachment.Text = string.Empty;
                additionalAttachmentPath = string.Empty;
            }
        }

        private void SendModeChanged(object sender, EventArgs e)
        {
            bool testing = rbTesting.Checked;
            txtCC.Enabled = !testing;
            lblTestMail.Visible = testing;
            txtTestMail.Visible = testing;
        }

        
    }

    // ── Model Classes ─────────────────────────────────────────────────────────

    public class AreaInfo
    {
        [JsonProperty("area_code")] public string AreaCode { get; set; }
        [JsonProperty("area_name")] public string AreaName { get; set; }
        [JsonProperty("ar_email")] public string ArEmail { get; set; }
        [JsonProperty("ar_email_2")] public string ArEmail2 { get; set; }
        [JsonProperty("ar_tel_1")] public string Telephone { get; set; }
        [JsonIgnore]
        public string DisplayText => $"{AreaCode} - {AreaName}";
    }

    public class BillCycleInfo
    {
        [JsonProperty("bill_cycle")] public string BillCycle { get; set; }
        [JsonProperty("bill_mnth")] public string BillMonth { get; set; }
        [JsonIgnore]
        public string DisplayText
        {
            get
            {
                var cycle = (BillCycle ?? "").Trim();
                var month = (BillMonth ?? "").Trim();
                return string.IsNullOrEmpty(cycle) && string.IsNullOrEmpty(month)
                    ? ""
                    : $"{cycle} - {month}";
            }
        }
    }

    public class CustomerEmail
    {
        public string AccountNumber { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}