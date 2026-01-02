using ClientRabbitMQ.Properties;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RabbitMQClient
{
    public partial class Form1 : Form
    {
        private IRabbitRepo _rabbitRepo;

        public Form1()
        {
            InitializeComponent();

            Icon = Resources.Icon1;

            _rabbitRepo = new RabbitRepo();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                _rabbitRepo.Disconnect();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cannot close connection: {ex.Message}", "Disconnect Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                btnConnect.Enabled = false;

                if (_rabbitRepo.IsConnected())
                    _rabbitRepo.Disconnect();
                else
                {
                    lblConnectionStatus.Text = "Connecting...";
                    var errMsg = await _rabbitRepo.Connect(txtServerAddress.Text, txtVirtualHost.Text, txtUserName.Text, txtPassword.Text, cmbReceiveQueue.Text).ConfigureAwait(true);

                    if (errMsg != null)
                        throw new Exception(errMsg);
                }

                var isConnected = _rabbitRepo.IsConnected();

                lblConnectionStatus.Text = isConnected ? $"Connected to: {txtServerAddress.Text}" : "Not Connected";
                btnConnect.Text = isConnected ? "Disconnect" : "Connect";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection Error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblConnectionStatus.Text = "Connection error";
            }
            finally
            {
                btnConnect.Enabled = true;
            }
        }

        private void btnReceive_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_rabbitRepo.IsConnected())
                    return;

                var message = _rabbitRepo.Receive(cmbReceiveQueue.Text);

                if (message != null)
                {
                    txtReceivedMsg.Text = message;
                    lblReceivedInfo.Text = $"Received at: {DateTime.Now.ToString("HH:mm:ss")} from: {cmbReceiveQueue.Text}";
                }
                else
                {
                    txtReceivedMsg.Text = string.Empty;
                    lblReceivedInfo.Text = $"No message found at: {DateTime.Now.ToString("HH:mm:ss")} from: {cmbReceiveQueue.Text}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cannot receive: {ex.Message}", "Receive Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_rabbitRepo.IsConnected())
                    return;

                _rabbitRepo.Send(cmbSendQueue.Text, txtMsgToSend.Text);

                lblSendInfo.Text = $"Sent at: {DateTime.Now.ToString("HH:mm:ss")} on: {cmbSendQueue.Text}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cannot send: {ex.Message}", "Send Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbSendQueue_TextUpdate(object sender, EventArgs e)
        {
            btnSend.Enabled = _rabbitRepo.IsConnected() && cmbSendQueue.Text != null && cmbSendQueue.Text.Length > 0;
        }

        private void cmbSendQueue_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSend.Enabled = _rabbitRepo.IsConnected() && cmbSendQueue.Text != null && cmbSendQueue.Text.Length > 0;
        }

        private void cmbReceiveQueue_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnReceive.Enabled = _rabbitRepo.IsConnected() && cmbReceiveQueue.Text != null && cmbReceiveQueue.Text.Length > 0;
        }

        private void cmbReceiveQueue_TextUpdate(object sender, EventArgs e)
        {
            btnReceive.Enabled = _rabbitRepo.IsConnected() && cmbReceiveQueue.Text != null && cmbReceiveQueue.Text.Length > 0;
        }
    }
}
