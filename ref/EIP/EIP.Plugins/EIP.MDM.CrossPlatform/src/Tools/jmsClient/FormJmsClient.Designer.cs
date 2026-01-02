namespace JmsClient
{
    partial class FormJmsClient
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabJms = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnReceive = new System.Windows.Forms.Button();
            this.txtXmlRequest = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtProviderUrl = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSend = new System.Windows.Forms.Button();
            this.txtAsyncResultQueue = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtResponseQueue = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRequestQueue = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtFactory = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.ddlWOT = new System.Windows.Forms.ComboBox();
            this.lblWOT = new System.Windows.Forms.Label();
            this.btnXmlGenerate = new System.Windows.Forms.Button();
            this.txtXml = new System.Windows.Forms.RichTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.ddlProcesses = new System.Windows.Forms.ComboBox();
            this.tabJms.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabJms
            // 
            this.tabJms.Controls.Add(this.tabPage1);
            this.tabJms.Controls.Add(this.tabPage2);
            this.tabJms.Location = new System.Drawing.Point(13, 13);
            this.tabJms.Name = "tabJms";
            this.tabJms.SelectedIndex = 0;
            this.tabJms.Size = new System.Drawing.Size(578, 377);
            this.tabJms.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnReceive);
            this.tabPage1.Controls.Add(this.txtXmlRequest);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.txtProviderUrl);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.btnSend);
            this.tabPage1.Controls.Add(this.txtAsyncResultQueue);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.txtResponseQueue);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.txtRequestQueue);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.txtFactory);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(570, 351);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Test Req/Res/Pub";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnReceive
            // 
            this.btnReceive.Location = new System.Drawing.Point(136, 314);
            this.btnReceive.Name = "btnReceive";
            this.btnReceive.Size = new System.Drawing.Size(120, 23);
            this.btnReceive.TabIndex = 26;
            this.btnReceive.Text = "Listen for Response";
            this.btnReceive.UseVisualStyleBackColor = true;
            this.btnReceive.Click += new System.EventHandler(this.btnReceive_Click);
            // 
            // txtXmlRequest
            // 
            this.txtXmlRequest.Location = new System.Drawing.Point(10, 154);
            this.txtXmlRequest.MaxLength = 150000;
            this.txtXmlRequest.Multiline = true;
            this.txtXmlRequest.Name = "txtXmlRequest";
            this.txtXmlRequest.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtXmlRequest.Size = new System.Drawing.Size(554, 154);
            this.txtXmlRequest.TabIndex = 25;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 138);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 13);
            this.label6.TabIndex = 24;
            this.label6.Text = "XML string Request";
            // 
            // txtProviderUrl
            // 
            this.txtProviderUrl.Location = new System.Drawing.Point(114, 5);
            this.txtProviderUrl.MaxLength = 255;
            this.txtProviderUrl.Name = "txtProviderUrl";
            this.txtProviderUrl.Size = new System.Drawing.Size(450, 20);
            this.txtProviderUrl.TabIndex = 23;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 13);
            this.label5.TabIndex = 22;
            this.label5.Text = "Provider URL";
            // 
            // btnSend
            // 
            this.btnSend.Location = new System.Drawing.Point(10, 314);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(120, 23);
            this.btnSend.TabIndex = 21;
            this.btnSend.Text = "Send Request";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // txtAsyncResultQueue
            // 
            this.txtAsyncResultQueue.Location = new System.Drawing.Point(114, 109);
            this.txtAsyncResultQueue.MaxLength = 255;
            this.txtAsyncResultQueue.Name = "txtAsyncResultQueue";
            this.txtAsyncResultQueue.Size = new System.Drawing.Size(450, 20);
            this.txtAsyncResultQueue.TabIndex = 20;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 13);
            this.label4.TabIndex = 19;
            this.label4.Text = "Async Result Queue";
            // 
            // txtResponseQueue
            // 
            this.txtResponseQueue.Location = new System.Drawing.Point(114, 83);
            this.txtResponseQueue.MaxLength = 255;
            this.txtResponseQueue.Name = "txtResponseQueue";
            this.txtResponseQueue.Size = new System.Drawing.Size(450, 20);
            this.txtResponseQueue.TabIndex = 18;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 13);
            this.label3.TabIndex = 17;
            this.label3.Text = "Response Queue";
            // 
            // txtRequestQueue
            // 
            this.txtRequestQueue.Location = new System.Drawing.Point(114, 57);
            this.txtRequestQueue.MaxLength = 255;
            this.txtRequestQueue.Name = "txtRequestQueue";
            this.txtRequestQueue.Size = new System.Drawing.Size(450, 20);
            this.txtRequestQueue.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 13);
            this.label2.TabIndex = 15;
            this.label2.Text = "Request Queue";
            // 
            // txtFactory
            // 
            this.txtFactory.Location = new System.Drawing.Point(114, 31);
            this.txtFactory.MaxLength = 255;
            this.txtFactory.Name = "txtFactory";
            this.txtFactory.Size = new System.Drawing.Size(450, 20);
            this.txtFactory.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "Conn. Factory";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.ddlWOT);
            this.tabPage2.Controls.Add(this.lblWOT);
            this.tabPage2.Controls.Add(this.btnXmlGenerate);
            this.tabPage2.Controls.Add(this.txtXml);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.ddlProcesses);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(570, 351);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Xml File Generator";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // ddlWOT
            // 
            this.ddlWOT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlWOT.FormattingEnabled = true;
            this.ddlWOT.Location = new System.Drawing.Point(430, 4);
            this.ddlWOT.Name = "ddlWOT";
            this.ddlWOT.Size = new System.Drawing.Size(134, 21);
            this.ddlWOT.TabIndex = 5;
            // 
            // lblWOT
            // 
            this.lblWOT.AutoSize = true;
            this.lblWOT.Location = new System.Drawing.Point(334, 7);
            this.lblWOT.Name = "lblWOT";
            this.lblWOT.Size = new System.Drawing.Size(89, 13);
            this.lblWOT.TabIndex = 4;
            this.lblWOT.Text = "Work Order Type";
            // 
            // btnXmlGenerate
            // 
            this.btnXmlGenerate.Location = new System.Drawing.Point(6, 31);
            this.btnXmlGenerate.Name = "btnXmlGenerate";
            this.btnXmlGenerate.Size = new System.Drawing.Size(75, 23);
            this.btnXmlGenerate.TabIndex = 3;
            this.btnXmlGenerate.Text = "Generate!";
            this.btnXmlGenerate.UseVisualStyleBackColor = true;
            this.btnXmlGenerate.Click += new System.EventHandler(this.btnXmlGenerate_Click);
            // 
            // txtXml
            // 
            this.txtXml.Location = new System.Drawing.Point(6, 60);
            this.txtXml.Name = "txtXml";
            this.txtXml.Size = new System.Drawing.Size(558, 421);
            this.txtXml.TabIndex = 2;
            this.txtXml.Text = "";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(3, 7);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(45, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Process";
            // 
            // ddlProcesses
            // 
            this.ddlProcesses.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlProcesses.FormattingEnabled = true;
            this.ddlProcesses.Location = new System.Drawing.Point(54, 4);
            this.ddlProcesses.Name = "ddlProcesses";
            this.ddlProcesses.Size = new System.Drawing.Size(274, 21);
            this.ddlProcesses.TabIndex = 0;
            this.ddlProcesses.SelectedIndexChanged += new System.EventHandler(this.ddlProcesses_SelectedIndexChanged);
            // 
            // FormJmsClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(603, 401);
            this.Controls.Add(this.tabJms);
            this.Name = "FormJmsClient";
            this.Text = "Two Beat sample JMS client";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormJmsClient_Closing);
            this.Load += new System.EventHandler(this.FormJmsClient_Load);
            this.tabJms.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabJms;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBox txtXmlRequest;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtProviderUrl;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtAsyncResultQueue;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtResponseQueue;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtRequestQueue;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtFactory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox ddlProcesses;
        private System.Windows.Forms.RichTextBox txtXml;
        private System.Windows.Forms.Button btnXmlGenerate;
        private System.Windows.Forms.Label lblWOT;
        private System.Windows.Forms.ComboBox ddlWOT;
        private System.Windows.Forms.Button btnReceive;
    }
}