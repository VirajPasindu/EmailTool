using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace EmailTool
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        // =============================================
        // FORM LOAD
        // =============================================
        private void Form4_Load(object sender, EventArgs e)
        {
            txtAccountNumber.GotFocus += TxtAccountNumber_GotFocus;
            txtAccountNumber.LostFocus += TxtAccountNumber_LostFocus;

            // Hide SMS section until account is submitted
            lblMobileNumbers.Visible = false;
            cmbMobileNumbers.Visible = false;
            grpSmsSection.Visible = false;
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
        // SUBMIT BUTTON — Fetch mobile numbers from DB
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

            cmbMobileNumbers.Items.Clear();
            List<string> numbers = GetMobileNumbersByAccount(accountNumber);

            if (numbers.Count == 0)
            {
                MessageBox.Show(
                    "No mobile numbers found for this account.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblMobileNumbers.Visible = false;
                cmbMobileNumbers.Visible = false;
                grpSmsSection.Visible = false;
                return;
            }

            foreach (string num in numbers)
                cmbMobileNumbers.Items.Add(num);

            cmbMobileNumbers.SelectedIndex = 0;

            lblMobileNumbers.Visible = true;
            cmbMobileNumbers.Visible = true;
            grpSmsSection.Visible = true;
        }

        // =============================================
        // DATABASE — Get mobile numbers by account
        // =============================================
        private List<string> GetMobileNumbersByAccount(string accountNumber)
        {
            List<string> numbers = new List<string>();

            // *** Replace with your actual connection string ***
            string connStr = "Your_Connection_String_Here";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // *** Replace table/column names with your actual schema ***
                    string query = @"
                        SELECT MobileNumber
                        FROM   CustomerContacts
                        WHERE  AccountNumber = @AccountNumber
                          AND  MobileNumber  IS NOT NULL";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                numbers.Add(reader["MobileNumber"].ToString());
                        }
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

            return numbers;
        }

        // =============================================
        // SEND SMS BUTTON
        // =============================================
        private void btnSendSms_Click(object sender, EventArgs e)
        {
            if (cmbMobileNumbers.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a mobile number.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSmsBody.Text))
            {
                MessageBox.Show(
                    "Please enter an SMS message.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string selectedNumber = cmbMobileNumbers.SelectedItem.ToString();
            string smsMessage = txtSmsBody.Text.Trim();

            // -----------------------------------------------
            // TODO: Replace this block with your SMS gateway
            // -----------------------------------------------
            // Example using Twilio (install NuGet: Twilio):
            //
            // TwilioClient.Init("ACCOUNT_SID", "AUTH_TOKEN");
            // MessageResource.Create(
            //     body: smsMessage,
            //     from: new Twilio.Types.PhoneNumber("+1XXXXXXXXXX"),
            //     to:   new Twilio.Types.PhoneNumber(selectedNumber)
            // );
            // -----------------------------------------------

            MessageBox.Show(
                $"SMS sent successfully!\n\nTo: {selectedNumber}\nMessage: {smsMessage}",
                "SMS Sent",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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