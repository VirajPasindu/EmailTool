using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmailTool
{
    public partial class LoginForm : Form
    {
        private static readonly HttpClient Client = new HttpClient();

        public LoginForm()
        {
            InitializeComponent();

            // Set to TLS 1.2 only to avoid the 'Tls13' definition error
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            //Testing
            string url = "http://10.128.1.59:5010/api/SecInfo/login";

            //Production
            //string url = "http://10.128.1.227:5010/api/SecInfo/login";
            btnLogin.Enabled = false;

            try
            {
                // Using a simple string interpolation for the JSON 
                // to match exactly what you sent in Postman
                string jsonPayload = $"{{\"userId\": \"{txtUsername.Text.Trim()}\", \"password\": \"{txtPassword.Text.Trim()}\"}}";

                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                var response = await Client.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    string errorDetail = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Login Failed.\nStatus: {response.StatusCode}\nDetails: {errorDetail}",
                                    "Server Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}