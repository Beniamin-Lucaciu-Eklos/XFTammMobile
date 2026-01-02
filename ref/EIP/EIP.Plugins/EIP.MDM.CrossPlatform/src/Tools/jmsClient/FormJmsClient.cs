using System;
using System.Configuration;
using System.Linq;
using System.Windows.Forms;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;

namespace JmsClient
{
    public partial class FormJmsClient : Form
    {
        public FormJmsClient()
        {
            InitializeComponent();
            jmsConstants.ProviderUrl = ConfigurationSettings.AppSettings["ProviderUrl"].IfNullOrWhiteSpace(() => jmsConstants.ProviderUrl);
            jmsConstants.RequestQueue = ConfigurationSettings.AppSettings["RequestQueue"].IfNullOrWhiteSpace(() => jmsConstants.RequestQueue);
            jmsConstants.ConnectionFactoryName = ConfigurationSettings.AppSettings["ConnectionFactory"].IfNullOrWhiteSpace(() => jmsConstants.ConnectionFactoryName);
        }

        private void FormJmsClient_Load(object sender, EventArgs e)
        {
            //TODO(Gabriele): jmsConstants.host -> remember we need to pass DNS name, NOT IP ADDRESS!!!!
            txtProviderUrl.Text = jmsConstants.ProviderUrl;
            txtFactory.Text = jmsConstants.ConnectionFactoryName;
            txtRequestQueue.Text = jmsConstants.RequestQueue;
            //txtResponseQueue.Text = jmsConstants.loadProfileResponseQueueName;
            //txtAsyncResultQueue.Text = jmsConstants.loadProfilePublishEventQueueName;
            txtXmlRequest.Text = "<xml>DUMMY XML CONTENT</xml>";// "Please enter XML Request";

            ddlWOT.DataSource = EnumHelper.GetDbValues<WorkOrderType>();

            ddlProcesses.Items.Clear();
            ddlProcesses.Items.AddRange(JMSEnelTwoBeatContants.QueueInfos.Select(x => x.QueueName).ToArray());

            lblWOT.Visible = ddlWOT.Visible = false;
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                jmsManager.CreateConnection(txtProviderUrl.Text, txtFactory.Text);
                jmsManager.CreateQueues(txtRequestQueue.Text, null, null);
                jmsManager.SendRequest(txtXmlRequest.Text);
            }
            catch (Exception ex)
            {
                JmsClientApplication.Current.Logger.WriteError(ex);
                MessageBox.Show(ex.Message, "Error! (Please see log for further details)", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormJmsClient_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            jmsManager.CloseAll();
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtProviderUrl.Text))
            {
                MessageBox.Show("Please enter Provider Url", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtFactory.Text))
            {
                MessageBox.Show("Please enter Connection Factory", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtRequestQueue.Text) && string.IsNullOrWhiteSpace(txtResponseQueue.Text) && string.IsNullOrWhiteSpace(txtAsyncResultQueue.Text))
            {
                MessageBox.Show("Please at least a Queue", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtXmlRequest.Text) || txtXmlRequest.Text.Contains("Please enter XML Request"))
            {
                MessageBox.Show("Please enter XML Request", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void ddlProcesses_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (ddlProcesses.SelectedItem.ToString())
            {
                case JMSEnelTwoBeatContants.EnterCmoRequestQueueName:
                case JMSEnelTwoBeatContants.EnterCmoResponseQueueName:
                case JMSEnelTwoBeatContants.PublishCmoQueueName:
                    lblWOT.Visible = ddlWOT.Visible = true;
                    break;
                default:
                    lblWOT.Visible = ddlWOT.Visible = false;
                    break;
            }
        }

        private void btnXmlGenerate_Click(object sender, EventArgs e)
        {
            switch (ddlProcesses.SelectedItem.ToString())
            {
                case JMSEnelTwoBeatContants.EnterLpRequestQueueName:
                    txtXml.Text = EnelTwoBeatXmlGenerator.GetEnterLoadProfileRequest();
                    break;
                case JMSEnelTwoBeatContants.EnterLpResponseQueueName:
                    txtXml.Text = EnelTwoBeatXmlGenerator.GetEnterLoadProfileResponse();
                    break;
                case JMSEnelTwoBeatContants.PublishLpEventQueueName:
                    txtXml.Text = EnelTwoBeatXmlGenerator.GetPublishLoadProfile();
                    break;
                case JMSEnelTwoBeatContants.EnterCmoRequestQueueName:
                    txtXml.Text = GetEnterCmoRequest();
                    break;
                default:
                    MessageBox.Show($"Xml generation for queue {ddlProcesses.SelectedItem.ToString()} not implemented yet!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    break;
            }
        }

        public string GetEnterCmoRequest()
        {
            WorkOrderType wot = ddlWOT.SelectedItem.ToString().ParseDbValue<WorkOrderType>();

            switch (wot)
            {
                case WorkOrderType.ATT:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_ATT_Request();
                case WorkOrderType.DIS:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_DIS_Request();
                case WorkOrderType.VDC:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_VDC_Request();
                case WorkOrderType.VOL:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_VOL_Request();
                case WorkOrderType.RIP:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_RIP_Request(100, enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.A);
                case WorkOrderType.LCC:
                case WorkOrderType.LPC:
                case WorkOrderType.LPP:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_LXX_Request(wot);
                case WorkOrderType.RPM:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_RPM_Request();
                case WorkOrderType.DPM:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_DPM_Request();
                case WorkOrderType.APM:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_APM_Request();
                case WorkOrderType.INS:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_INS_Request(enterCmoRequestListInsertCmoRequestRequestedSupplySupplyStatus.D);
                case WorkOrderType.RIM:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_RIM_Request();
                case WorkOrderType.SPO:
                    return EnelTwoBeatXmlGenerator.GetEnterCMO_SPO_Request(100);
                case WorkOrderType.Cancel:
                    return EnelTwoBeatXmlGenerator.CancelEnterCMO_Request();
                default:
                    MessageBox.Show($"Xml generation for queue {ddlProcesses.SelectedItem.ToString()} and Work Order Type {wot} not implemented yet!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return null;
            }
        }

        private void btnReceive_Click(object sender, EventArgs e)
        {
            try
            {
                jmsManager.CreateConnection(txtProviderUrl.Text, txtFactory.Text);
                jmsManager.CreateQueues(null, txtResponseQueue.Text, null);
                JmsClientApplication.Current.Logger.WriteInfo("JMS Listner started!!");
            }
            catch (Exception ex)
            {
                JmsClientApplication.Current.Logger.WriteError(ex);
                MessageBox.Show(ex.Message, "Error! (Please see log for further details)", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
