using System;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace EmailTool
{
    public partial class Form4 : Form
    {
        // ── Change this to your actual API base URL ──────────────
        private const string ApiBaseUrl = "https://localhost:7258";
        // ─────────────────────────────────────────────────────────

        private static readonly HttpClient _http = new HttpClient(
            new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            });

        private CustomerDetailDto _customer = null;

        public Form4()
        {
            InitializeComponent();

            // ── Wire toolbar to the SMS body RichTextBox ──────────
            richToolbar.AttachTo(txtSmsBody);
        }

        // =============================================
        // FORM LOAD
        // =============================================
        private void Form4_Load(object sender, EventArgs e)
        {
            txtAccountNumber.GotFocus += TxtAccountNumber_GotFocus;
            txtAccountNumber.LostFocus += TxtAccountNumber_LostFocus;

            cmbAlias.Items.AddRange(new object[] { "CEB Info", "EDL Info" });

            HideCustomerFields();
        }

        // =============================================
        // PLACEHOLDER EVENTS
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
        // SUBMIT — fetch customer details from API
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
            HideCustomerFields();

            try
            {
                var requestBody = new { AccNbr = accountNumber };
                string jsonBody = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _http.PostAsync(
                    ApiBaseUrl + "/api/IndividualCustomerDetails/GetCustomerDetails", content);

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show("No customer found for this account number.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("API error: " + response.StatusCode,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string responseJson = await response.Content.ReadAsStringAsync();
                _customer = JsonConvert.DeserializeObject<CustomerDetailDto>(responseJson);

                if (_customer == null)
                {
                    MessageBox.Show("Unexpected empty response from API.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ── Populate Tel Number (read-only display) ────────
                txtTelNbr.Text = _customer.TelNbr != null ? _customer.TelNbr.Trim() : string.Empty;

                // ── Populate mobile number dropdown ────────────────
                cmbMobileNumbers.Items.Clear();

                if (!string.IsNullOrWhiteSpace(_customer.MobileNo))
                    cmbMobileNumbers.Items.Add(_customer.MobileNo.Trim());

                if (!string.IsNullOrWhiteSpace(_customer.TelNbr) &&
                    _customer.TelNbr.Trim() != (_customer.MobileNo != null ? _customer.MobileNo.Trim() : string.Empty))
                    cmbMobileNumbers.Items.Add(_customer.TelNbr.Trim());

                if (cmbMobileNumbers.Items.Count == 0)
                {
                    MessageBox.Show("No mobile numbers found for this account.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                cmbMobileNumbers.SelectedIndex = 0;

                lblTelNbr.Visible = true;
                txtTelNbr.Visible = true;
                lblMobileNumbers.Visible = true;
                cmbMobileNumbers.Visible = true;
                lblAlias.Visible = true;
                cmbAlias.Visible = true;
                grpSmsSection.Visible = true;
                grpSendMode.Visible = true;

                if (cmbAlias.Items.Count > 0)
                    cmbAlias.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error contacting API: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSubmitAccount.Enabled = true;
            }
        }

        // =============================================
        // SEND MODE RADIO BUTTONS
        // =============================================
        private void rdoSendMode_CheckedChanged(object sender, EventArgs e)
        {
            bool isTesting = rdoTesting.Checked;
            lblTestNumber.Visible = isTesting;
            txtTestNumber.Visible = isTesting;

            if (!isTesting)
                txtTestNumber.Text = string.Empty;
        }

        // =============================================
        // SEND SMS — POST to /api/Smsout/insert
        // =============================================
        private async void btnSendSms_Click(object sender, EventArgs e)
        {
            if (cmbMobileNumbers.SelectedItem == null)
            {
                MessageBox.Show("Please select a mobile number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbAlias.SelectedItem == null)
            {
                MessageBox.Show("Please select an Alias.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSmsBody.Text))
            {
                MessageBox.Show("Please enter an SMS message.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── Determine target number based on send mode ─────────
            string targetMobile;

            if (rdoTesting.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtTestNumber.Text))
                {
                    MessageBox.Show("Please enter a test mobile number.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTestNumber.Focus();
                    return;
                }
                targetMobile = txtTestNumber.Text.Trim();
            }
            else
            {
                targetMobile = cmbMobileNumbers.SelectedItem.ToString();
            }

            string selectedAlias = cmbAlias.SelectedItem.ToString();
            string accountNumber = txtAccountNumber.Text.Trim();
            string message = txtSmsBody.Text.Trim();

            var payload = new
            {
                teleNo = targetMobile,
                acctNumber = accountNumber,
                message = message,
                alias = selectedAlias
            };

            btnSendSms.Enabled = false;

            try
            {
                string jsonPayload = JsonConvert.SerializeObject(payload);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _http.PostAsync(
                    ApiBaseUrl + "/api/Smsout/insert", content);

                if (response.IsSuccessStatusCode)
                {
                    string responseJson = await response.Content.ReadAsStringAsync();
                    SmsInsertResponseDto result = JsonConvert.DeserializeObject<SmsInsertResponseDto>(responseJson);

                    string recNo = result != null ? result.RecNo.ToString() : "N/A";
                    string modeLabel = rdoTesting.Checked ? " [TEST MODE]" : string.Empty;

                    MessageBox.Show(
                        "SMS queued successfully!" + modeLabel + "\n\nTo: " + targetMobile + "\nRecord No: " + recNo,
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtSmsBody.Clear();
                }
                else
                {
                    string errorBody = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Failed to send SMS.\n\nStatus: " + response.StatusCode + "\n" + errorBody,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error contacting API: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSendSms.Enabled = true;
            }
        }

        // =============================================
        // HELPERS
        // =============================================
        private void HideCustomerFields()
        {
            _customer = null;
            txtTelNbr.Text = string.Empty;
            lblTelNbr.Visible = false;
            txtTelNbr.Visible = false;
            lblMobileNumbers.Visible = false;
            cmbMobileNumbers.Visible = false;
            lblAlias.Visible = false;
            cmbAlias.Visible = false;
            grpSmsSection.Visible = false;
            grpSendMode.Visible = false;

            // Reset send mode back to default
            rdoSendToCustomer.Checked = true;
            txtTestNumber.Text = string.Empty;
            lblTestNumber.Visible = false;
            txtTestNumber.Visible = false;
        }

        // =============================================
        // BACK / CLOSE
        // =============================================
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }

    // ── Local DTOs ───────────────────────────────────────────
    internal class CustomerDetailDto
    {
        public string AccNbr { get; set; }
        public string Name { get; set; }
        public string TelNbr { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string AddressL1 { get; set; }
        public string AddressL2 { get; set; }
        public string City { get; set; }
    }

    internal class SmsInsertResponseDto
    {
        public bool Success { get; set; }
        public int RecNo { get; set; }
        public string Message { get; set; }
    }
}