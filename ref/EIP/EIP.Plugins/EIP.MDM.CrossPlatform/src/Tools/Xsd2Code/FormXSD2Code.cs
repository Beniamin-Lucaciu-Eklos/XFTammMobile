using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Xsd2Code
{
    public partial class FormXSD2Code : Form
    {
        private string _pathFolder = string.Empty;
        private Dictionary<string, bool> _resume = new Dictionary<string, bool>();

        public FormXSD2Code()
        {
            InitializeComponent();
        }

        private void btnLoadFolder_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    _pathFolder = txtPathFolder.Text = folderBrowserDialog1.SelectedPath;
                    if (!Directory.Exists(_pathFolder))
                    {
                        MessageBox.Show("Folder \"" + _pathFolder + "\" does not exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    btnGenerate.Enabled = true;
                }
                finally
                {
                    this.Cursor = Cursors.Default;
                }
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                string namespaceStr = "Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes";
                bool xsdParseResult = false;
                bool checkSubfolders = chkSubFolders.Checked;
                _pathFolder = _pathFolder.IfNullOrWhiteSpace(() => txtPathFolder.Text);
                foreach (string xsdFile in Directory.GetFiles(_pathFolder, "*.xsd", checkSubfolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly))
                {
                    xsdParseResult = true;

                    LogMessage("START Processing File: " + xsdFile, LogLevel.Ok);

                    try
                    {
                        System.Diagnostics.Process pProcess = new System.Diagnostics.Process();
                        pProcess.StartInfo.FileName = @"..\..\Library\xsd.exe";
                        pProcess.StartInfo.Arguments = $" /l:CS /c /enableLinqDataSet /n:{namespaceStr} /o:\"{Path.GetDirectoryName(xsdFile)}\" \"{xsdFile}\"";
                        pProcess.StartInfo.UseShellExecute = false;
                        pProcess.StartInfo.RedirectStandardOutput = true;
                        pProcess.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
                        pProcess.StartInfo.CreateNoWindow = true; //not diplay a windows
                        pProcess.Start();
                        string outputSingleLine = pProcess.StandardOutput.ReadToEnd();
                        List<string> outputMultiLine = outputSingleLine.Split(new string[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries).ToList();
                        foreach (string outputLine in outputMultiLine)
                        {
                            if (outputLine.Contains("Microsoft (R)") || outputLine.Contains("Microsoft Corporation"))
                                continue;

                            LogMessage(outputLine, LogLevel.None);
                        }
                        pProcess.WaitForExit();
                    }
                    catch (Exception ex)
                    {
                        LogMessage("ERROR while parsing " + xsdFile + ":" + Environment.NewLine + ex.Message, LogLevel.Error);
                        xsdParseResult = false;
                    }

                    _resume.Add(xsdFile, xsdParseResult);
                    LogMessage("END Processing File: " + xsdFile, xsdParseResult ? LogLevel.Ok : LogLevel.Error);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex.Message, LogLevel.Error);
            }

            foreach (KeyValuePair<string, bool> resumeRow in _resume)
            {
                LogMessage(resumeRow.Key, resumeRow.Value ? LogLevel.Ok : LogLevel.Error);
            }
        }

        private enum LogLevel
        {
            Ok,
            Error,
            None
        }

        private void LogMessage(string message, LogLevel level)
        {
            switch (level)
            {
                case LogLevel.Error:
                    Xsd2CodeApplication.Current.Logger.WriteError(message);
                    this.Invoke((Action)(() => this.txtLog.SelectionColor = System.Drawing.Color.Red));
                    break;
                case LogLevel.Ok:
                    Xsd2CodeApplication.Current.Logger.WriteDebug(message);
                    this.Invoke((Action)(() => this.txtLog.SelectionColor = System.Drawing.Color.Lime));
                    break;
                case LogLevel.None:
                default:
                    Xsd2CodeApplication.Current.Logger.WriteInfo(message);
                    this.Invoke((Action)(() => this.txtLog.SelectionColor = System.Drawing.Color.Yellow));
                    break;
            }
            this.Invoke((Action)(() => this.txtLog.AppendText(message + Environment.NewLine)));
        }
    }
}
