using EmailTool.Models;
using Newtonsoft.Json;
using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BulkBillApp
{
    public partial class Form2 : Form
    {
        // Production API URLs
        private const string AreasApiUrl = "http://10.128.1.227:5010/api/BulkEmail/areas";
        private const string BillCycleApiUrl = "http://10.128.1.227:5010/api/BulkEmail/billinfo";
        private const string CustomersApiUrl = "http://10.128.1.227:5010/api/BulkEmail/getCustomermailaddress";

        private MailMsgConfig dbConfig = null;
        private const string SmtpHost = "smtp.sendgrid.net";
        private const int SmtpPort = 587;
        private const string SmtpUser = "apikey";
        private const int MaxRetryCount = 2;

        private string attachmentFolder = string.Empty;
        private string attachmentFilePath = string.Empty;
        private Logger logger;
        private int CorrectNo = 0;
        private int ErrorNo = 0;

        private List<AreaInfo> areas = new List<AreaInfo>();
        private List<BillCycleInfo> billCycles = new List<BillCycleInfo>();
        private List<CustomerEmail> selectedCustomers = new List<CustomerEmail>();
        private bool isLoadingSelections = false;

        public Form2()
        {
            InitializeComponent();
            this.Text = "E-Bill";
            SetupNLog();

            label1.Visible = false;
            textBox1.Visible = false;

            // Event handlers
            btnBrowseAttach.Click += BtnBrowseAttach_Click;
            btnSend.Click += BtnSend_Click;
            btnCancel.Click += BtnCancel_Click_1;
            cmbArea.SelectedIndexChanged += CmbSelectionChanged;
            cmbBillMonth.SelectedIndexChanged += CmbSelectionChanged;
            btnBrowseBillFolder.Click += BtnBrowseBillFolder_Click;
            btnBrowseErrorLog.Click += BtnBrowseErrorLog_Click;
            btnBack.Click += BtnBack_Click;

            LoadAreas();
            LoadBillCycles();
            _ = LoadEmailSettings();
            UpdateProgress(0, 0);

            // Initialise pie — idle state at startup
            pieProgress.Value = 0;
            pieProgress.ShowPercentText = false;
            pieProgress.Visible = true;
        }

        private void SetupNLog()
        {
            var logDirectory = @"C:\EmailToolLogs";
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

        // ====================== PIE PROGRESS HELPERS ======================

        /// <summary>Spin freely (indeterminate) — called when Send is clicked.</summary>
        public void StartLoadingAnimation()
        {
            pieProgress.Value = 0;
            pieProgress.ShowPercentText = false;
            pieProgress.Visible = true;
            pieProgress.StartAnimation();
        }

        /// <summary>Stop spinning, keep the pie visible with its current value.</summary>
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
                    areas = JsonConvert.DeserializeObject<List<AreaInfo>>(result) ?? new List<AreaInfo>();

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
                    var rawCycles = JsonConvert.DeserializeObject<List<BillCycleInfo>>(result) ?? new List<BillCycleInfo>();
                    billCycles = rawCycles.OrderByDescending(b => b.BillCycle).ToList();

                    isLoadingSelections = true;
                    cmbBillMonth.DataSource = null;
                    cmbBillMonth.DataSource = billCycles;
                    cmbBillMonth.DisplayMember = "DisplayText";
                    cmbBillMonth.ValueMember = "BillCycle";
                    cmbBillMonth.SelectedIndex = -1;
                    isLoadingSelections = false;
                }
            }
            catch (Exception ex)
            {
                isLoadingSelections = false;
                MessageBox.Show("Error loading bill cycles: " + ex.Message);
            }
        }

        private async Task LoadEmailSettings()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = "http://10.128.1.59:5010/api/BulkEmail/getcompanymessageconfig?companyname=EDL&messagetype=EBillMail";
                    var response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        if (!string.IsNullOrWhiteSpace(json))
                        {
                            if (json.Trim().StartsWith("["))
                            {
                                var list = JsonConvert.DeserializeObject<List<MailMsgConfig>>(json);
                                dbConfig = list?.FirstOrDefault();
                            }
                            else
                            {
                                dbConfig = JsonConvert.DeserializeObject<MailMsgConfig>(json);
                            }
                        }

                        if (dbConfig != null)
                            logger.Info("Database email settings loaded successfully.");
                        else
                            logger.Warn("API returned success, but dbConfig is still null.");
                    }
                    else
                    {
                        logger.Error($"API Error: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error in LoadEmailSettings: " + ex.Message);
            }
        }

        private async void CmbSelectionChanged(object sender, EventArgs e)
        {
            if (isLoadingSelections) return;
            await LoadCustomersForCurrentSelection();
        }

        private async Task LoadCustomersForCurrentSelection()
        {
            if (isLoadingSelections || cmbArea.SelectedItem is null || cmbBillMonth.SelectedItem is null)
                return;

            try
            {
                if (!(cmbArea.SelectedItem is AreaInfo selectedArea) ||
                    !(cmbBillMonth.SelectedItem is BillCycleInfo selectedBill))
                    return;

                DateTime dt1 = DateTime.Today.AddMonths(-1);
                string billmonth = dt1.ToString("MMMM") + " " + DateTime.Now.Year;

                txtCc.Text = selectedArea.ArEmail ?? string.Empty;
                txtContactEmail.Text = selectedArea.ArEmail2 ?? string.Empty;
                txtPhone.Text = selectedArea.Telephone ?? string.Empty;
                txtSubject.Text = "e_Bill for the month of " + billmonth;

                string areaCode = selectedArea.AreaCode.Trim();
                string billCycle = selectedBill.BillCycle.Trim();

                selectedCustomers = await GetCustomers(areaCode, billCycle) ?? new List<CustomerEmail>();
                UpdateProgress(0, 0);
            }
            catch (Exception ex)
            {
                logger.Error("Error in LoadCustomersForCurrentSelection: " + ex.Message);
            }
        }

        private void BtnBrowseAttach_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                fileDialog.Title = "Select Terms & Conditions File";
                fileDialog.Filter = "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*";
                if (fileDialog.ShowDialog() == DialogResult.OK)
                {
                    attachmentFilePath = fileDialog.FileName;
                    txtAttachPath.Text = attachmentFilePath;
                    logger.Info($"T&C Attachment selected: {attachmentFilePath}");
                }
            }
        }

        private void BtnBrowseBillFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select Folder Containing Bill PDFs";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    attachmentFolder = folderDialog.SelectedPath;
                    txtBillFolder.Text = attachmentFolder;
                }
            }
        }

        private void BtnBrowseErrorLog_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select Error Log Folder";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                    txtErrorLogPath.Text = folderDialog.SelectedPath;
            }
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            // ── Validations ───────────────────────────────────────────────────
            if (selectedCustomers == null || selectedCustomers.Count == 0)
            {
                MessageBox.Show("No customers found for selected Area and Bill Cycle.");
                return;
            }

            string sendGridApiKey = ConfigurationManager.AppSettings["apikeyr"];
            var pdfFiles = Directory.GetFiles(attachmentFolder, "*.pdf", SearchOption.TopDirectoryOnly).ToList();
            if (pdfFiles.Count == 0) { MessageBox.Show("No PDFs found."); return; }

            // ── UI: start state ───────────────────────────────────────────────
            btnSend.Enabled = false;
            lblStatus.Visible = true;
            lblStatus.ForeColor = System.Drawing.Color.Blue;
            lblStatus.Text = "Preparing batch and starting to send emails...";
            StartLoadingAnimation();   // ← pie starts spinning

            // ── Batch preparation ─────────────────────────────────────────────
            string batchTimestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string logFolder = txtErrorLogPath.Text;
            string areaCode = (cmbArea.SelectedItem as AreaInfo)?.AreaCode?.Trim() ?? "General";
            var selectedBill = cmbBillMonth.SelectedItem as BillCycleInfo;
            string billMonthLabel = string.Join("_", (selectedBill?.BillMonth ?? "Month").Split(Path.GetInvalidFileNameChars()));

            var customerByAccount = selectedCustomers
                .Where(c => !string.IsNullOrWhiteSpace(c.AccountNumber))
                .ToDictionary(g => g.AccountNumber, g => g.Email);

            int processedCount = 0, successCount = 0, failedCount = 0;
            CorrectNo = 1; ErrorNo = 1;

            // ── Parallel send loop ────────────────────────────────────────────
            var semaphore = new SemaphoreSlim(10);
            var tasks = pdfFiles.Select(async pdfFile =>
            {
                await semaphore.WaitAsync();
                DateTime individualStartTime = DateTime.Now;
                try
                {
                    string accountNumber = ExtractAccountNumberFromPdfFile(pdfFile);
                    string targetEmail = radioButton2.Checked
                        ? textBox1.Text.Trim()
                        : (customerByAccount.ContainsKey(accountNumber ?? "") ? customerByAccount[accountNumber] : "Unknown");

                    try
                    {
                        if (string.IsNullOrWhiteSpace(accountNumber)) throw new Exception("Invalid PDF name");
                        if (targetEmail == "Unknown") throw new Exception("Customer email not found in DB");

                        bool sent = await SendEmail(targetEmail, accountNumber, pdfFile, sendGridApiKey);

                        if (sent)
                        {
                            Interlocked.Increment(ref successCount);
                            lock (this) { CorrectLogging(accountNumber, areaCode, billMonthLabel, CorrectNo++, logFolder, targetEmail, batchTimestamp, individualStartTime); }
                        }
                        else throw new Exception("SMTP failure after retries");
                    }
                    catch (Exception ex)
                    {
                        Interlocked.Increment(ref failedCount);
                        lock (this) { ErrorLogging(ex, accountNumber ?? "Unknown", areaCode, billMonthLabel, ErrorNo++, logFolder, targetEmail, batchTimestamp, individualStartTime); }
                    }
                    finally
                    {
                        int current = Interlocked.Increment(ref processedCount);
                        this.BeginInvoke((Action)(() =>
                        {
                            // ── Update pie with real % after each email ───────
                            UpdateProgress(current, pdfFiles.Count);
                            lblStatus.Text = $"Processed: {current} / {pdfFiles.Count} emails. Please wait...";
                        }));
                    }
                }
                finally { semaphore.Release(); }
            });

            await Task.WhenAll(tasks);

            // ── UI: end state ─────────────────────────────────────────────────
            StopLoadingAnimation();         // ← pie stops spinning
            pieProgress.Value = 100;        // ← snap to 100 %

            btnSend.Enabled = true;
            lblStatus.ForeColor = System.Drawing.Color.Green;
            lblStatus.Text = $"Finished! Sent: {successCount} | Failed: {failedCount}";
            MessageBox.Show("Email batch process complete.");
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

            lblStatus.Text = $"{processed} out of {total}";
        }

        private void CorrectLogging(string billactno, string areano, string billMonth,
            int correctN, string folderPath, string toEmail, string batchTimestamp, DateTime startTime)
        {
            if (string.IsNullOrWhiteSpace(folderPath)) return;
            string strPath = Path.Combine(folderPath, $"{areano}_Success_{billMonth}_{batchTimestamp}.txt");
            lock (this)
            {
                using (StreamWriter sw = File.AppendText(strPath))
                    sw.WriteLine($"{correctN}. To: {toEmail} - Acc: {billactno} | Start: {startTime:HH:mm:ss} | End: {DateTime.Now:HH:mm:ss}");
            }
        }

        private void ErrorLogging(Exception ex, string billactno, string areano, string billMonth,
            int errorN, string folderPath, string toEmail, string batchTimestamp, DateTime startTime)
        {
            if (string.IsNullOrWhiteSpace(folderPath)) return;
            string strPath = Path.Combine(folderPath, $"{areano}_Error_{billMonth}_{batchTimestamp}.txt");
            lock (this)
            {
                using (StreamWriter sw = File.AppendText(strPath))
                    sw.WriteLine($"{errorN}. account No:{billactno}| email:{toEmail}| error:{ex.Message}| startTime:{startTime:HH:mm:ss}| EndTime:{DateTime.Now:HH:mm:ss}");
            }
        }

        private void BtnCancel_Click_1(object sender, EventArgs e) => this.Close();
        private void BtnBack_Click(object sender, EventArgs e) => this.Close();
        private void txtContactEmail_TextChanged(object sender, EventArgs e) { }
        private void txtPhone_TextChanged(object sender, EventArgs e) { }

        private string ExtractAccountNumberFromPdfFile(string pdfPath)
        {
            string fileName = Path.GetFileNameWithoutExtension(pdfPath);
            if (string.IsNullOrWhiteSpace(fileName)) return null;
            int sep = fileName.IndexOf('_');
            return sep <= 0 ? null : fileName.Substring(0, sep).Trim();
        }

        private async Task<List<CustomerEmail>> GetCustomers(string areaCode, string billCycle)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var payload = new { AreaCode = areaCode, BillCycle = billCycle };
                    var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(CustomersApiUrl, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var err = await response.Content.ReadAsStringAsync();
                        logger.Error($"API Error: {response.StatusCode} - {err}");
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
                logger.Error("Error fetching customers: " + ex.Message);
                MessageBox.Show("Error fetching customers: " + ex.Message);
                return new List<CustomerEmail>();
            }
        }

        private async Task<bool> SendEmail(string toEmail, string accountNumber, string pdfPath, string sendGridApiKey)
        {
            if (dbConfig == null)
            {
                logger.Error("dbConfig is null. Cannot send email.");
                return false;
            }

            try
            {
                using (MailMessage mail = new MailMessage(dbConfig.MessageFrom, toEmail.Trim()))
                {
                    string subjectText = string.IsNullOrWhiteSpace(txtSubject.Text) ? "Your e-Bill" : txtSubject.Text.Trim();
                    mail.Subject = $"{accountNumber} {subjectText}";

                    mail.CC.Clear();
                    if (!radioButton2.Checked && !string.IsNullOrWhiteSpace(txtCc.Text))
                    {
                        string cc = txtCc.Text.Trim();
                        if (cc.Contains("@")) mail.CC.Add(cc);
                    }

                    DateTime dt1 = DateTime.Today.AddMonths(-1);
                    string monthStr = dt1.ToString("MMMM") + " " + DateTime.Now.Year;

                    StringBuilder sb = new StringBuilder();
                    sb.Append("<html><body><div style='font-family: Verdana, Geneva, sans-serif; font-size: 12px;'>");
                    sb.Append($"<p>Dear Customer,<br><br>Please find attached e-copy of your {monthStr} month electricity invoice.<br>");
                    sb.Append("The hard copy of the same will not be delivered to your given address.</p>");
                    sb.Append("<p style='color: #999; font-size: 11px;'><br>This is a system generated advice and does not require a signature.<br>Please do not reply to this mail.</p>");
                    sb.Append("<hr style='border:none; border-top: 1px dotted #999; width: 450px; margin-left: 0;'>");
                    sb.Append("<p>Regards,<br>Electricity Distribution Lanka Pvt.(Ltd).</p>");
                    sb.Append($"<p>For any queries or difficulties Contact:<br>Email: <a href='mailto:{txtContactEmail.Text}'>{txtContactEmail.Text}</a><br>Telephone No: {txtPhone.Text}</p>");
                    sb.Append("<p><a href='http://www.edl.lk'>www.edl.lk</a></p>");
                    sb.Append("<div style='border-top: 1px dotted #999; width: 500px; font-size: 9px; color: #333; margin-top: 20px;'>© 2026 Utility Solutions & Automation Branch, EDL Pvt. (Ltd). All Rights Reserved</div>");
                    sb.Append("</div></body></html>");
                    mail.Body = sb.ToString();
                    mail.IsBodyHtml = true;

                    mail.Attachments.Add(new Attachment(pdfPath));
                    if (!string.IsNullOrWhiteSpace(attachmentFilePath) && File.Exists(attachmentFilePath))
                        mail.Attachments.Add(new Attachment(attachmentFilePath));

                    using (SmtpClient smtp = new SmtpClient(dbConfig.SenderName, dbConfig.SenderPort))
                    {
                        smtp.Credentials = new NetworkCredential(dbConfig.SenderUserName, dbConfig.SenderPasswd);
                        smtp.EnableSsl = true;
                        logger.Info($"START | Sending to: {toEmail} | Account: {accountNumber}");
                        await smtp.SendMailAsync(mail);
                        logger.Info($"END (Success) | Sent to: {toEmail} | Account: {accountNumber}");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                logger.Error($"END (Failed) | {toEmail} | {accountNumber} | \"{ex.Message}\"");
                return false;
            }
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
                var cycle = (BillCycle ?? string.Empty).Trim();
                var month = (BillMonth ?? string.Empty).Trim();
                return (string.IsNullOrWhiteSpace(cycle) && string.IsNullOrWhiteSpace(month))
                    ? string.Empty
                    : $"{cycle} - {month}";
            }
        }
    }

    public class CustomerEmail
    {
        public string AccountNumber { get; set; }
        public string Email { get; set; }
    }
}