using BulkBillApp;
using System;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;

namespace EmailTool
{
    public partial class MenuForm : Form
    {
        private readonly Timer dateTimer = new Timer();
        private static readonly HttpClient Client = new HttpClient();
        private const string LoginUrl = "http://10.128.1.59:5010/api/SecInfo/login";

        public MenuForm()
        {
            InitializeComponent();
            InitializeDashboard();

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        }

        private void InitializeDashboard()
        {
            UpdateDateLabel();

            dateTimer.Interval = 1000;
            dateTimer.Tick += (sender, args) => UpdateDateLabel();
            dateTimer.Start();

            ApplyHoverEffect(btnBulkBill, Color.FromArgb(35, 113, 232));
            ApplyHoverEffect(btnOrdineryBill, Color.FromArgb(66, 74, 90));
            ApplyHoverEffect(btnEmailBulk, Color.FromArgb(229, 240, 255));
            ApplyHoverEffect(btnSmsBulk, Color.FromArgb(229, 240, 255));
            ApplyHoverEffect(btnEmailIndividual, Color.FromArgb(229, 240, 255));
            ApplyHoverEffect(btnSmsIndividual, Color.FromArgb(229, 240, 255));
            ApplyHoverEffect(btnMenuEDisconnection, Color.FromArgb(0, 173, 115));
            ApplyHoverEffect(btnMenuEBilling, Color.FromArgb(35, 113, 232));
            ApplyHoverEffect(btnMenuAdhocBilling, Color.FromArgb(66, 74, 90));
            ApplyHoverEffect(btnBackToCards, Color.FromArgb(245, 246, 248));

            ShowBulkBillView();
            SetAuthenticated(false);
        }

        private void SetAuthenticated(bool isAuthenticated)
        {
            panelLogin.Visible = !isAuthenticated;
            panelLogin.BringToFront();

            btnBulkBill.Enabled = isAuthenticated;
            btnOrdineryBill.Enabled = isAuthenticated;
            btnEmailBulk.Enabled = isAuthenticated;
            btnSmsBulk.Enabled = isAuthenticated;
            btnEmailIndividual.Enabled = isAuthenticated;
            btnSmsIndividual.Enabled = isAuthenticated;
            btnMenuEDisconnection.Enabled = isAuthenticated;
            btnMenuEBilling.Enabled = isAuthenticated;
            btnMenuAdhocBilling.Enabled = isAuthenticated;
            btnBackToCards.Enabled = isAuthenticated;
            btnLogout.Enabled = isAuthenticated;

            if (!isAuthenticated)
            {
                lblContentHint.Text = "Please login to continue.";
                tableLayoutCards.Visible = false;
                panelEmailBulkMenu.Visible = false;
                lblComingSoon.Visible = false;
                txtLoginPassword.Clear();
                txtLoginUsername.Focus();
            }
            else
            {
                ShowBulkBillView();
            }
        }

        private void UpdateDateLabel()
        {
            lblDateValue.Text = DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");
        }

        private static void ApplyHoverEffect(Button button, Color hoverColor)
        {
            var baseColor = button.BackColor;
            button.MouseEnter += (sender, args) =>
            {
                button.BackColor = hoverColor;
                button.Cursor = Cursors.Hand;
            };
            button.MouseLeave += (sender, args) => button.BackColor = baseColor;
        }

        private void ShowBulkBillView()
        {
            this.Text = "CommHub";
            btnBulkBill.BackColor = Color.FromArgb(22, 97, 214);
            btnOrdineryBill.BackColor = Color.FromArgb(49, 58, 70);
            tableLayoutCards.Visible = true;
            panelEmailBulkMenu.Visible = false;
            lblComingSoon.Visible = false;
            lblContentHint.Text = "Choose a workflow to continue.";
        }

        private void ShowOrdineryBillView()
        {
            btnBulkBill.BackColor = Color.FromArgb(49, 58, 70);
            btnOrdineryBill.BackColor = Color.FromArgb(22, 97, 214);
            tableLayoutCards.Visible = false;
            panelEmailBulkMenu.Visible = false;
            lblComingSoon.Visible = true;
            lblContentHint.Text = "Ordinery bill module is under development.";
        }

        private void ShowEmailBulkMenu()
        {
            this.Text = "CommHub";
            lblContentHint.Text = "Email Bulk menu";
            lblComingSoon.Visible = false;
            tableLayoutCards.Visible = false;
            panelEmailBulkMenu.Visible = true;
        }

        // ── Button click handlers ────────────────────────────

        private void btnEmailBulk_Click(object sender, EventArgs e)
        {
            ShowEmailBulkMenu();
        }

        private void btnEDisconnectionMail_Click(object sender, EventArgs e)
        {
            using (var form = new Form1())
            {
                form.Text = "EDisconnection";
                this.Hide();
                form.ShowDialog(this);
                this.Show();
            }
        }

        private void btnEBillMail_Click(object sender, EventArgs e)
        {
            using (var form = new Form2())
            {
                this.Hide();
                form.ShowDialog(this);
                this.Show();
            }
        }

        private void btnSolarMail_Click(object sender, EventArgs e)
        {
            using (var form = new Form3())
            {
                this.Hide();
                form.ShowDialog(this);
                this.Show();
            }
        }

        private void btnBulkBill_Click(object sender, EventArgs e)
        {
            ShowBulkBillView();
        }

        private void btnOrdineryBill_Click(object sender, EventArgs e)
        {
            ShowOrdineryBillView();
            MessageBox.Show("Ordinery bill module coming soon.", "Coming Soon",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // *** UPDATED — now opens Form4 ***
        private void btnSmsBulk_Click(object sender, EventArgs e)
        {
            using (var form = new Form4())
            {
                this.Hide();
                form.ShowDialog(this);
                this.Show();
            }
        }

        //indivudal email
        private void btnEmailIndividual_Click(object sender, EventArgs e)
        {
            using (var form = new EmailIndividual())
            {
                this.Hide();
                form.ShowDialog(this);
                this.Show();
            }
        }

        private void btnSmsIndividual_Click(object sender, EventArgs e)
        {
            MessageBox.Show("SMS Individual module coming soon.", "Coming Soon",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBackToCards_Click(object sender, EventArgs e)
        {
            ShowBulkBillView();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                SetAuthenticated(false);
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            btnLogin.Enabled = false;
            try
            {
                string jsonPayload =
                    $"{{\"userId\": \"{txtLoginUsername.Text.Trim()}\", " +
                    $"\"password\": \"{txtLoginPassword.Text.Trim()}\"}}";

                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                var response = await Client.PostAsync(LoginUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    SetAuthenticated(true);
                }
                else
                {
                    string errorDetail = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(
                        $"Login Failed.\nStatus: {response.StatusCode}\nDetails: {errorDetail}",
                        "Server Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Connection Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            dateTimer.Stop();
            dateTimer.Dispose();
            base.OnFormClosed(e);
        }
    }
}