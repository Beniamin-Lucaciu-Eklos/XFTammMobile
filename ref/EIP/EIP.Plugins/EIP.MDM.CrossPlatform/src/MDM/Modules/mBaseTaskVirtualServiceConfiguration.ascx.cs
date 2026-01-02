using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.UI;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mBaseTaskVirtualServiceConfiguration : UserControlBase
    {
        private ITemplate contents = null;
        [TemplateContainer(typeof(TemplateControl))]
        [PersistenceMode(PersistenceMode.InnerProperty)]
        [TemplateInstance(TemplateInstance.Single)]
        public ITemplate Contents
        {
            get
            {
                return contents;
            }
            set
            {
                contents = value;
            }
        }

        public bool ShowMaxIterations { get; set; } = true;

        public event OnEnableStatusChangeEventHandler EnableStatusChange;

        public delegate void OnEnableStatusChangeEventHandler(object sender, EventArgs e);

        public mBaseTaskVirtualServiceConfiguration()
        {
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            if (contents != null)
                contents.InstantiateIn(placeholder);
        }

        public override void Inizialize()
        {
        }

        //public void SetOnEnabledStatusChange(Action<bool> action)
        //{
        //    OnEnableStatusChange = new Action<bool>((isEnabled) => action(isEnabled));
        //}

        public void SetConfigureDefault(TaskVirtualServiceConfiguration values)
        {
            try
            {
                lblckEnabled.Text = values.Enabled ? $" (default: {GetLocalResourceObject("Enabled")})" : $" (default: {GetLocalResourceObject("Disabled")})";
                lblQueueCycleTimeInterval.Text = " (default: " + values.Delay.ToString() + ")";
                lblMaxIterations.Text = " (default: " + values.MaxIterations.ToString() + ")";
                lblMaxItemsPerIteration.Text = " (default: " + values.MaxItemsPerIteration.ToString() + ")";
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void SetValues(TaskVirtualServiceConfiguration values)
        {
            try
            {
                if (values == null)
                {
                    ckEnabled.Checked = false;
                    dvImpo.Visible = false;
                    return;
                }

                ckEnabled.Checked = values.Enabled;
                dvImpo.Visible = ckEnabled.Checked;
                txtQueueCycleTimeInterval.Text = values.Delay.ToString();
                txtMaxIterations.Text = values.MaxIterations.ToString();
                txtMaxItemsPerIteration.Text = values.MaxItemsPerIteration.ToString();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public TaskVirtualServiceConfiguration GetValues()
        {
            try
            {
                TaskVirtualServiceConfiguration values = new TaskVirtualServiceConfiguration();
                values.Enabled = ckEnabled.Checked;
                int tempVal;
                values.Delay = int.TryParse(txtQueueCycleTimeInterval.Text, out tempVal) ? tempVal : (int?)null;
                values.MaxIterations = ShowMaxIterations && int.TryParse(txtMaxIterations.Text, out tempVal) ? tempVal : (int?)null;
                values.MaxItemsPerIteration = int.TryParse(txtMaxItemsPerIteration.Text, out tempVal) ? tempVal : (int?)null;
                return values;
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void Reset()
        {
            try
            {
                lblckEnabled.Text = string.Empty;
                lblQueueCycleTimeInterval.Text = string.Empty;
                lblMaxIterations.Text = string.Empty;
                lblMaxItemsPerIteration.Text = string.Empty;

                dvHeaderMaxIterations.Visible = dvItemMaxIterations.Visible = ShowMaxIterations;
                ckEnabled.Checked = dvImpo.Visible = false;
                txtQueueCycleTimeInterval.Text = txtMaxIterations.Text = txtMaxItemsPerIteration.Text = string.Empty;
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }



        protected void ck_Changed(object sender, EventArgs e)
        {
            try
            {
                dvImpo.Visible = ckEnabled.Checked;

                if (EnableStatusChange != null)
                {
                    EnableStatusChange(ckEnabled.Checked, null);
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }
    }
}