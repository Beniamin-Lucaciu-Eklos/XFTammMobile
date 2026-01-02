namespace RabbitMQClient
{
    partial class Form1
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
            this.tblLayout = new System.Windows.Forms.TableLayoutPanel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabConnection = new System.Windows.Forms.TabPage();
            this.tableConnection = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtServerAddress = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtVirtualHost = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.tabSend = new System.Windows.Forms.TabPage();
            this.tableSend = new System.Windows.Forms.TableLayoutPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMsgToSend = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.cmbSendQueue = new System.Windows.Forms.ComboBox();
            this.lblSendInfo = new System.Windows.Forms.Label();
            this.tabReceive = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtReceivedMsg = new System.Windows.Forms.TextBox();
            this.btnReceive = new System.Windows.Forms.Button();
            this.cmbReceiveQueue = new System.Windows.Forms.ComboBox();
            this.lblReceivedInfo = new System.Windows.Forms.Label();
            this.flwStatusBar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.tblLayout.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabConnection.SuspendLayout();
            this.tableConnection.SuspendLayout();
            this.tabSend.SuspendLayout();
            this.tableSend.SuspendLayout();
            this.tabReceive.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.flwStatusBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblLayout
            // 
            this.tblLayout.ColumnCount = 1;
            this.tblLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblLayout.Controls.Add(this.tabControl, 0, 0);
            this.tblLayout.Controls.Add(this.flwStatusBar, 0, 1);
            this.tblLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblLayout.Location = new System.Drawing.Point(0, 0);
            this.tblLayout.Name = "tblLayout";
            this.tblLayout.RowCount = 2;
            this.tblLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblLayout.Size = new System.Drawing.Size(946, 594);
            this.tblLayout.TabIndex = 0;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabConnection);
            this.tabControl.Controls.Add(this.tabSend);
            this.tabControl.Controls.Add(this.tabReceive);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(3, 3);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(940, 545);
            this.tabControl.TabIndex = 2;
            // 
            // tabConnection
            // 
            this.tabConnection.Controls.Add(this.tableConnection);
            this.tabConnection.Location = new System.Drawing.Point(4, 25);
            this.tabConnection.Name = "tabConnection";
            this.tabConnection.Padding = new System.Windows.Forms.Padding(3);
            this.tabConnection.Size = new System.Drawing.Size(932, 516);
            this.tabConnection.TabIndex = 0;
            this.tabConnection.Text = "Connection";
            this.tabConnection.UseVisualStyleBackColor = true;
            // 
            // tableConnection
            // 
            this.tableConnection.AutoSize = true;
            this.tableConnection.ColumnCount = 2;
            this.tableConnection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableConnection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableConnection.Controls.Add(this.label1, 0, 0);
            this.tableConnection.Controls.Add(this.txtServerAddress, 1, 0);
            this.tableConnection.Controls.Add(this.label8, 0, 1);
            this.tableConnection.Controls.Add(this.txtVirtualHost, 1, 1);
            this.tableConnection.Controls.Add(this.label2, 0, 2);
            this.tableConnection.Controls.Add(this.txtUserName, 1, 2);
            this.tableConnection.Controls.Add(this.label3, 0, 3);
            this.tableConnection.Controls.Add(this.txtPassword, 1, 3);
            this.tableConnection.Controls.Add(this.btnConnect, 1, 4);
            this.tableConnection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableConnection.Location = new System.Drawing.Point(3, 3);
            this.tableConnection.Name = "tableConnection";
            this.tableConnection.RowCount = 5;
            this.tableConnection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableConnection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableConnection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableConnection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableConnection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableConnection.Size = new System.Drawing.Size(926, 510);
            this.tableConnection.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Server Address";
            // 
            // txtServerAddress
            // 
            this.txtServerAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtServerAddress.Location = new System.Drawing.Point(123, 3);
            this.txtServerAddress.Name = "txtServerAddress";
            this.txtServerAddress.Size = new System.Drawing.Size(800, 22);
            this.txtServerAddress.TabIndex = 1;
            this.txtServerAddress.Text = "amqp://10.0.0.12:5672";
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(42, 40);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 16);
            this.label8.TabIndex = 7;
            this.label8.Text = "Virtual Host";
            // 
            // txtVirtualHost
            // 
            this.txtVirtualHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtVirtualHost.Location = new System.Drawing.Point(123, 35);
            this.txtVirtualHost.Name = "txtVirtualHost";
            this.txtVirtualHost.Size = new System.Drawing.Size(800, 22);
            this.txtVirtualHost.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(41, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "User Name";
            // 
            // txtUserName
            // 
            this.txtUserName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUserName.Location = new System.Drawing.Point(123, 67);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(800, 22);
            this.txtUserName.TabIndex = 3;
            this.txtUserName.Text = "usi5";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(50, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.Location = new System.Drawing.Point(123, 99);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(800, 22);
            this.txtPassword.TabIndex = 5;
            // 
            // btnConnect
            // 
            this.btnConnect.AutoSize = true;
            this.btnConnect.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnConnect.Location = new System.Drawing.Point(123, 131);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(66, 26);
            this.btnConnect.TabIndex = 6;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // tabSend
            // 
            this.tabSend.Controls.Add(this.tableSend);
            this.tabSend.Location = new System.Drawing.Point(4, 25);
            this.tabSend.Name = "tabSend";
            this.tabSend.Padding = new System.Windows.Forms.Padding(3);
            this.tabSend.Size = new System.Drawing.Size(932, 516);
            this.tabSend.TabIndex = 1;
            this.tabSend.Text = "Send";
            this.tabSend.UseVisualStyleBackColor = true;
            // 
            // tableSend
            // 
            this.tableSend.AutoSize = true;
            this.tableSend.ColumnCount = 2;
            this.tableSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSend.Controls.Add(this.label4, 0, 0);
            this.tableSend.Controls.Add(this.label5, 0, 1);
            this.tableSend.Controls.Add(this.txtMsgToSend, 1, 1);
            this.tableSend.Controls.Add(this.btnSend, 1, 3);
            this.tableSend.Controls.Add(this.cmbSendQueue, 1, 0);
            this.tableSend.Controls.Add(this.lblSendInfo, 1, 2);
            this.tableSend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSend.Location = new System.Drawing.Point(3, 3);
            this.tableSend.Name = "tableSend";
            this.tableSend.RowCount = 4;
            this.tableSend.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableSend.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSend.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableSend.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableSend.Size = new System.Drawing.Size(926, 510);
            this.tableSend.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(70, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 16);
            this.label4.TabIndex = 0;
            this.label4.Text = "Queue";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(53, 32);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.label5.Size = new System.Drawing.Size(64, 22);
            this.label5.TabIndex = 2;
            this.label5.Text = "Message";
            // 
            // txtMsgToSend
            // 
            this.txtMsgToSend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMsgToSend.Location = new System.Drawing.Point(123, 35);
            this.txtMsgToSend.Multiline = true;
            this.txtMsgToSend.Name = "txtMsgToSend";
            this.txtMsgToSend.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtMsgToSend.Size = new System.Drawing.Size(800, 408);
            this.txtMsgToSend.TabIndex = 3;
            // 
            // btnSend
            // 
            this.btnSend.Enabled = false;
            this.btnSend.Location = new System.Drawing.Point(123, 481);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(75, 23);
            this.btnSend.TabIndex = 6;
            this.btnSend.Text = "Send";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // cmbSendQueue
            // 
            this.cmbSendQueue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbSendQueue.FormattingEnabled = true;
            this.cmbSendQueue.Items.AddRange(new object[] {
            "measures/loadprofiles/publishes",
            "measures/readings/publishes",
            "commissioning/publishes",
            "lowvoltagenetwork/inventory/requests",
            "lowvoltagenetwork/inventory/responses",
            "masterfiles/supplypoints/requests",
            "masterfiles/supplypoints/responses",
            "masterfiles/meters/requests",
            "masterfiles/meters/responses",
            "masterfiles/supplypointmeterinventory/requests",
            "masterfiles/supplypointmeterinventory/responses",
            "masterfiles/operators/requests",
            "masterfiles/operators/responses",
            "masterfiles/operationalunits/requests",
            "masterfiles/operationalunits/responses",
            "workorders/customermanagementorders/requests",
            "workorders/customermanagementorders/responses",
            "workorders/customermanagementorders/publishes",
            "workorders/readingorders/requests",
            "workorders/readingorders/responses",
            "workorders/readingorders/publishes",
            "workorders/unplannedorders/requests",
            "workorders/unplannedorders/responses"});
            this.cmbSendQueue.Location = new System.Drawing.Point(123, 3);
            this.cmbSendQueue.Name = "cmbSendQueue";
            this.cmbSendQueue.Size = new System.Drawing.Size(800, 24);
            this.cmbSendQueue.TabIndex = 7;
            this.cmbSendQueue.SelectedIndexChanged += new System.EventHandler(this.cmbSendQueue_SelectedIndexChanged);
            this.cmbSendQueue.TextUpdate += new System.EventHandler(this.cmbSendQueue_TextUpdate);
            // 
            // lblSendInfo
            // 
            this.lblSendInfo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSendInfo.AutoSize = true;
            this.lblSendInfo.Location = new System.Drawing.Point(123, 454);
            this.lblSendInfo.Name = "lblSendInfo";
            this.lblSendInfo.Size = new System.Drawing.Size(0, 16);
            this.lblSendInfo.TabIndex = 8;
            // 
            // tabReceive
            // 
            this.tabReceive.Controls.Add(this.tableLayoutPanel1);
            this.tabReceive.Location = new System.Drawing.Point(4, 25);
            this.tabReceive.Name = "tabReceive";
            this.tabReceive.Padding = new System.Windows.Forms.Padding(3);
            this.tabReceive.Size = new System.Drawing.Size(932, 516);
            this.tabReceive.TabIndex = 2;
            this.tabReceive.Text = "Receive";
            this.tabReceive.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtReceivedMsg, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnReceive, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.cmbReceiveQueue, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblReceivedInfo, 1, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(926, 510);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(70, 8);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 16);
            this.label6.TabIndex = 0;
            this.label6.Text = "Queue";
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(53, 64);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.label7.Size = new System.Drawing.Size(64, 22);
            this.label7.TabIndex = 2;
            this.label7.Text = "Message";
            // 
            // txtReceivedMsg
            // 
            this.txtReceivedMsg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReceivedMsg.Location = new System.Drawing.Point(123, 67);
            this.txtReceivedMsg.Multiline = true;
            this.txtReceivedMsg.Name = "txtReceivedMsg";
            this.txtReceivedMsg.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtReceivedMsg.Size = new System.Drawing.Size(800, 408);
            this.txtReceivedMsg.TabIndex = 3;
            // 
            // btnReceive
            // 
            this.btnReceive.Enabled = false;
            this.btnReceive.Location = new System.Drawing.Point(123, 35);
            this.btnReceive.Name = "btnReceive";
            this.btnReceive.Size = new System.Drawing.Size(75, 23);
            this.btnReceive.TabIndex = 6;
            this.btnReceive.Text = "Receive";
            this.btnReceive.UseVisualStyleBackColor = true;
            this.btnReceive.Click += new System.EventHandler(this.btnReceive_Click);
            // 
            // cmbReceiveQueue
            // 
            this.cmbReceiveQueue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbReceiveQueue.FormattingEnabled = true;
            this.cmbReceiveQueue.Items.AddRange(new object[] {
            "measures/loadprofiles/publishes",
            "measures/readings/publishes",
            "commissioning/publishes",
            "lowvoltagenetwork/inventory/requests",
            "lowvoltagenetwork/inventory/responses",
            "masterfiles/supplypoints/requests",
            "masterfiles/supplypoints/responses",
            "masterfiles/meters/requests",
            "masterfiles/meters/responses",
            "masterfiles/supplypointmeterinventory/requests",
            "masterfiles/supplypointmeterinventory/responses",
            "masterfiles/operators/requests",
            "masterfiles/operators/responses",
            "masterfiles/operationalunits/requests",
            "masterfiles/operationalunits/responses",
            "workorders/customermanagementorders/requests",
            "workorders/customermanagementorders/responses",
            "workorders/customermanagementorders/publishes",
            "workorders/readingorders/requests",
            "workorders/readingorders/responses",
            "workorders/readingorders/publishes",
            "workorders/unplannedorders/requests",
            "workorders/unplannedorders/responses"});
            this.cmbReceiveQueue.Location = new System.Drawing.Point(123, 3);
            this.cmbReceiveQueue.Name = "cmbReceiveQueue";
            this.cmbReceiveQueue.Size = new System.Drawing.Size(800, 24);
            this.cmbReceiveQueue.TabIndex = 7;
            this.cmbReceiveQueue.SelectedIndexChanged += new System.EventHandler(this.cmbReceiveQueue_SelectedIndexChanged);
            this.cmbReceiveQueue.TextUpdate += new System.EventHandler(this.cmbReceiveQueue_TextUpdate);
            // 
            // lblReceivedInfo
            // 
            this.lblReceivedInfo.AutoSize = true;
            this.lblReceivedInfo.Location = new System.Drawing.Point(123, 478);
            this.lblReceivedInfo.Name = "lblReceivedInfo";
            this.lblReceivedInfo.Size = new System.Drawing.Size(0, 16);
            this.lblReceivedInfo.TabIndex = 8;
            // 
            // flwStatusBar
            // 
            this.flwStatusBar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flwStatusBar.Controls.Add(this.lblConnectionStatus);
            this.flwStatusBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flwStatusBar.Location = new System.Drawing.Point(3, 554);
            this.flwStatusBar.Name = "flwStatusBar";
            this.flwStatusBar.Size = new System.Drawing.Size(940, 37);
            this.flwStatusBar.TabIndex = 0;
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblConnectionStatus.AutoSize = true;
            this.lblConnectionStatus.Location = new System.Drawing.Point(3, 0);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(96, 16);
            this.lblConnectionStatus.TabIndex = 1;
            this.lblConnectionStatus.Text = "Not Connected";
            this.lblConnectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(946, 594);
            this.Controls.Add(this.tblLayout);
            this.Name = "Form1";
            this.Text = "RabbitMQ Client";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.tblLayout.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabConnection.ResumeLayout(false);
            this.tabConnection.PerformLayout();
            this.tableConnection.ResumeLayout(false);
            this.tableConnection.PerformLayout();
            this.tabSend.ResumeLayout(false);
            this.tabSend.PerformLayout();
            this.tableSend.ResumeLayout(false);
            this.tableSend.PerformLayout();
            this.tabReceive.ResumeLayout(false);
            this.tabReceive.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.flwStatusBar.ResumeLayout(false);
            this.flwStatusBar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblLayout;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabConnection;
        private System.Windows.Forms.TabPage tabSend;
        private System.Windows.Forms.TabPage tabReceive;
        private System.Windows.Forms.FlowLayoutPanel flwStatusBar;
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.TableLayoutPanel tableConnection;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtServerAddress;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.TableLayoutPanel tableSend;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMsgToSend;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.ComboBox cmbSendQueue;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtReceivedMsg;
        private System.Windows.Forms.Button btnReceive;
        private System.Windows.Forms.ComboBox cmbReceiveQueue;
        private System.Windows.Forms.Label lblSendInfo;
        private System.Windows.Forms.Label lblReceivedInfo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtVirtualHost;
    }
}

