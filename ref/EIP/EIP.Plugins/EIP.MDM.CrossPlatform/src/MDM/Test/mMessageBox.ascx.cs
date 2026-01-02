using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Web.UI;
using Terranova.EIP.Model.WebPage;

namespace Terranova.EIP.Plugin.MDM.Test
{
    [ExcludeFromCodeCoverage]
    public partial class mMessageBox : MessageBox
    {
        private string lblOK { get { return GetGlobalResourceObject("MessageBox", "lblOK") as string; } }
        private string lblKO { get { return GetGlobalResourceObject("MessageBox", "lblKO") as string; } }
        private string lblYES { get { return GetGlobalResourceObject("MessageBox", "lblYES") as string; } }
        private string lblNO { get { return GetGlobalResourceObject("MessageBox", "lblNO") as string; } }
        private string lblConfirm { get { return GetGlobalResourceObject("MessageBox", "lblConfirm") as string; } }
        private string lblCancel { get { return GetGlobalResourceObject("MessageBox", "lblCancel") as string; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (APS.IsWindowsForm && !Page.ClientScript.IsClientScriptBlockRegistered(this.GetType(), "MBoxSelect"))
                ScriptManager.RegisterStartupScript(this, this.GetType(), "MBoxSelect",
                            @" function MBoxPressOK() { theForm.__EVENTTARGET.value = '" + btnOK.UniqueID + @"'; theForm.__EVENTARGUMENT.value = ''; theForm.submit(); }
                               function MBoxPressKO() { theForm.__EVENTTARGET.value = '" + btnKO.UniqueID + @"'; theForm.__EVENTARGUMENT.value = ''; theForm.submit(); } ", true);
        }

        public override void ShowInformation(string title, string message, string callID, int code, string focusID)
        {
            HideAll();
            this.Code = code;
            this.CallID = callID;
            this.FocusID = focusID;
            pnlMessage.CssClass = "msg ico inf";
            btnOK.Visible = true;
            txtOK.Text = GetTextButton("check", lblOK);
            lblTitolo.Text = GetTitolo(GetGlobalResourceObject("MessageBox", "lblInformation") as string, title);
            lblMessage.Text = message;

            if (APS.IsWindowsForm)
                ShowWindowsForm("Information", title, message);
            else
                mdlMBox.Show();
        }

        public override void ShowAlert(string title, string message, string callID, int code, string focusID)
        {
            HideAll();
            this.Code = code;
            this.CallID = callID;
            this.FocusID = focusID;
            pnlMessage.CssClass = "msg ico ale";
            btnOK.Visible = true;
            txtOK.Text = GetTextButton("check", lblOK);
            lblTitolo.Text = GetTitolo(GetGlobalResourceObject("MessageBox", "lblNotification") as string, title);
            lblMessage.Text = message;

            if (APS.IsWindowsForm)
                ShowWindowsForm("Warning", title, message);
            else
                mdlMBox.Show();
        }

        public override void ShowValid(string title, string message, string callID, int code, string focusID)
        {
            HideAll();
            this.Code = code;
            this.CallID = callID;
            this.FocusID = focusID;
            pnlMessage.CssClass = "msg ico val";
            btnOK.Visible = true;
            txtOK.Text = GetTextButton("check", lblOK);
            lblTitolo.Text = GetTitolo(GetGlobalResourceObject("MessageBox", "lblResult") as string, title);
            lblMessage.Text = message;

            if (APS.IsWindowsForm)
                ShowWindowsForm("Information", title, message);
            else
                mdlMBox.Show();
        }

        public override void ShowConfirm(string title, string message, string callID, int code, string focusID)
        {
            HideAll();
            this.Code = code;
            this.CallID = callID;
            this.FocusID = focusID;
            pnlMessage.CssClass = "msg ico cnf";
            btnOK.Visible = true;
            txtOK.Text = GetTextButton("check", lblConfirm);
            btnKO.Visible = true;
            txtKO.Text = GetTextButton("closethick", lblCancel);
            lblTitolo.Text = GetTitolo(GetGlobalResourceObject("MessageBox", "lblConfirm") as string, title);
            lblMessage.Text = message;

            if (APS.IsWindowsForm)
                ShowWindowsForm("Confirm", title, message);
            else
                mdlMBox.Show();
        }

        public override void ShowChoice(string title, string message, string callID, int code, string focusID)
        {
            HideAll();
            this.Code = code;
            this.CallID = callID;
            this.FocusID = focusID;
            pnlMessage.CssClass = "msg ico cnf";
            btnOK.Visible = true;
            txtOK.Text = GetTextButton("check", lblYES);
            btnKO.Visible = true;
            txtKO.Text = GetTextButton("closethick", lblNO);
            lblTitolo.Text = GetTitolo(GetGlobalResourceObject("MessageBox", "lblConfirm") as string, title);
            lblMessage.Text = message;

            if (APS.IsWindowsForm)
                ShowWindowsForm("Choice", title, message);
            else
                mdlMBox.Show();
        }

        public override void ShowError(string title, string message, string callID, int code, string focusID)
        {
            HideAll();
            this.Code = code;
            this.CallID = callID;
            this.FocusID = focusID;
            pnlMessage.CssClass = "msg ico err";
            btnOK.Visible = true;
            txtOK.Text = GetTextButton("check", lblOK);
            lblTitolo.Text = GetTitolo(GetGlobalResourceObject("MessageBox", "lblError") as string, title);
            lblMessage.Text = message;

            if (APS.IsWindowsForm)
                ShowWindowsForm("Error", title, message);
            else
                mdlMBox.Show();
        }

        protected override void HideAll()
        {
            lblTitolo.Text = string.Empty;
            lblMessage.Text = string.Empty;
            btnOK.Visible = false;
            btnKO.Visible = false;
        }

        protected override void SetFocus()
        {
            if (string.IsNullOrWhiteSpace(FocusID))
                return;

            Control c = FindControl(Page.Controls.OfType<Control>());

            if (c != null)
                ScriptManager.RegisterStartupScript(this, this.GetType(), "FocusScript", string.Format("setTimeout(function(){{$get('{0}').focus();}}, 100);", c.ClientID), true);
        }

        private void ShowWindowsForm(string code, string title, string message)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowWindowsForm", string.Format(" TEIP.alertShow('{0}','{1}','{2}'); ",
                                                                                                        code,
                                                                                                        Convert.ToBase64String(Encoding.Unicode.GetBytes(message)),
                                                                                                        Convert.ToBase64String(Encoding.Unicode.GetBytes(title))), true);
        }
    }
}