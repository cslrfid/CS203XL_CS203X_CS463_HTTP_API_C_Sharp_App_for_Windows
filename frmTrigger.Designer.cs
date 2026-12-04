namespace CS463_HL_CS
{
    partial class frmTrigger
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
            this.label1 = new System.Windows.Forms.Label();
            this.cbID = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbMode = new System.Windows.Forms.ComboBox();
            this.chkAnt1 = new System.Windows.Forms.CheckBox();
            this.chkAnt2 = new System.Windows.Forms.CheckBox();
            this.chkAnt3 = new System.Windows.Forms.CheckBox();
            this.chkAnt4 = new System.Windows.Forms.CheckBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblTimeSpan = new System.Windows.Forms.Label();
            this.gAntenna = new System.Windows.Forms.GroupBox();
            this.chkAnt13 = new System.Windows.Forms.CheckBox();
            this.chkAnt14 = new System.Windows.Forms.CheckBox();
            this.chkAnt9 = new System.Windows.Forms.CheckBox();
            this.chkAnt15 = new System.Windows.Forms.CheckBox();
            this.chkAnt10 = new System.Windows.Forms.CheckBox();
            this.chkAnt16 = new System.Windows.Forms.CheckBox();
            this.chkAnt5 = new System.Windows.Forms.CheckBox();
            this.chkAnt11 = new System.Windows.Forms.CheckBox();
            this.chkAnt6 = new System.Windows.Forms.CheckBox();
            this.chkAnt12 = new System.Windows.Forms.CheckBox();
            this.chkAnt7 = new System.Windows.Forms.CheckBox();
            this.chkAnt8 = new System.Windows.Forms.CheckBox();
            this.gUDP = new System.Windows.Forms.GroupBox();
            this.lblUDPMsgNote = new System.Windows.Forms.Label();
            this.textBoxUDPMsg = new System.Windows.Forms.TextBox();
            this.lblUDPMsg = new System.Windows.Forms.Label();
            this.nUDUdpPort = new System.Windows.Forms.NumericUpDown();
            this.lblUDPPort = new System.Windows.Forms.Label();
            this.lblUDPIpNote = new System.Windows.Forms.Label();
            this.lblIPFm = new System.Windows.Forms.Label();
            this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            this.nUDTimeSpan = new System.Windows.Forms.NumericUpDown();
            this.gSensor = new System.Windows.Forms.GroupBox();
            this.rbLevelLow = new System.Windows.Forms.RadioButton();
            this.rbLevelHigh = new System.Windows.Forms.RadioButton();
            this.cbSensor = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblStateMode = new System.Windows.Forms.Label();
            this.cbStateMode = new System.Windows.Forms.ComboBox();
            this.lblTagGrpID = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lblTagDBName = new System.Windows.Forms.Label();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.lblRSSIThd = new System.Windows.Forms.Label();
            this.lblMoistureThd = new System.Windows.Forms.Label();
            this.lblTempThd = new System.Windows.Forms.Label();
            this.nUDRSSIThd = new System.Windows.Forms.NumericUpDown();
            this.lbldBm = new System.Windows.Forms.Label();
            this.lblRSSIGt = new System.Windows.Forms.Label();
            this.lblMoistureGt = new System.Windows.Forms.Label();
            this.nUDMoistureThd = new System.Windows.Forms.NumericUpDown();
            this.lblPercent = new System.Windows.Forms.Label();
            this.lblTempGt = new System.Windows.Forms.Label();
            this.nUDTempThd = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.lblTimsMs = new System.Windows.Forms.Label();
            this.lblTriggerDealy = new System.Windows.Forms.Label();
            this.nUDTriggerDealy = new System.Windows.Forms.NumericUpDown();
            this.lblTriggerDelayNote = new System.Windows.Forms.Label();
            this.lblNwkLatComp = new System.Windows.Forms.Label();
            this.lblNwkLatCompNote = new System.Windows.Forms.Label();
            this.nUDNwkLatComp = new System.Windows.Forms.NumericUpDown();
            this.pnlModeDescription = new System.Windows.Forms.Panel();
            this.lblModeHeading = new System.Windows.Forms.Label();
            this.lblModeDescription = new System.Windows.Forms.Label();
            this.gAntenna.SuspendLayout();
            this.gUDP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDUdpPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTimeSpan)).BeginInit();
            this.gSensor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDRSSIThd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDMoistureThd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTempThd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTriggerDealy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDNwkLatComp)).BeginInit();
            this.pnlModeDescription.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(26, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Trigger ID:";
            // 
            // cbID
            // 
            this.cbID.FormattingEnabled = true;
            this.cbID.Location = new System.Drawing.Point(108, 29);
            this.cbID.Name = "cbID";
            this.cbID.Size = new System.Drawing.Size(350, 21);
            this.cbID.TabIndex = 1;
            this.cbID.SelectionChangeCommitted += new System.EventHandler(this.cbID_SelectionChangeCommitted);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Description:";
            // 
            // txtDesc
            // 
            this.txtDesc.Location = new System.Drawing.Point(108, 61);
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.Size = new System.Drawing.Size(350, 20);
            this.txtDesc.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Trigger Mode:";
            // 
            // cbMode
            // 
            this.cbMode.FormattingEnabled = true;
            this.cbMode.Items.AddRange(new object[] {
            "Read Any Tags (any ID, 1 trigger per tag)",
            "Input Sensor State",
            "No Tag Read in Specified Time Span from Start of Inventory",
            "No Tag Read in Specified Time Span from last Tag Read and Triggered",
            "Trigger in Tag Group",
            "Trigger in Tag Database",
            "Trigger if RSSI larger than or equal to",
            "Trigger if Moisture is larger than or equal to",
            "Trigger if Moisture is less than or equal to",
            "Trigger if Temperature is larger than or equal to",
            "Trigger if Temperature is less than or equal to",
            "Specified Time Span elapsed from start of Inventory",
            "Periodic Time",
            "UDP Trigger"});
            this.cbMode.Location = new System.Drawing.Point(108, 92);
            this.cbMode.Name = "cbMode";
            this.cbMode.Size = new System.Drawing.Size(350, 21);
            this.cbMode.TabIndex = 5;
            this.cbMode.SelectedIndexChanged += new System.EventHandler(this.cbMode_SelectedIndexChanged);
            // 
            // chkAnt1
            // 
            this.chkAnt1.AutoSize = true;
            this.chkAnt1.Location = new System.Drawing.Point(40, 22);
            this.chkAnt1.Name = "chkAnt1";
            this.chkAnt1.Size = new System.Drawing.Size(72, 17);
            this.chkAnt1.TabIndex = 6;
            this.chkAnt1.Text = "Antenna1";
            this.chkAnt1.UseVisualStyleBackColor = true;
            // 
            // chkAnt2
            // 
            this.chkAnt2.AutoSize = true;
            this.chkAnt2.Location = new System.Drawing.Point(40, 45);
            this.chkAnt2.Name = "chkAnt2";
            this.chkAnt2.Size = new System.Drawing.Size(72, 17);
            this.chkAnt2.TabIndex = 7;
            this.chkAnt2.Text = "Antenna2";
            this.chkAnt2.UseVisualStyleBackColor = true;
            // 
            // chkAnt3
            // 
            this.chkAnt3.AutoSize = true;
            this.chkAnt3.Location = new System.Drawing.Point(40, 68);
            this.chkAnt3.Name = "chkAnt3";
            this.chkAnt3.Size = new System.Drawing.Size(72, 17);
            this.chkAnt3.TabIndex = 8;
            this.chkAnt3.Text = "Antenna3";
            this.chkAnt3.UseVisualStyleBackColor = true;
            // 
            // chkAnt4
            // 
            this.chkAnt4.AutoSize = true;
            this.chkAnt4.Location = new System.Drawing.Point(40, 91);
            this.chkAnt4.Name = "chkAnt4";
            this.chkAnt4.Size = new System.Drawing.Size(72, 17);
            this.chkAnt4.TabIndex = 9;
            this.chkAnt4.Text = "Antenna4";
            this.chkAnt4.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(25, 580);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(90, 28);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(126, 580);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(90, 28);
            this.btnRemove.TabIndex = 11;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(227, 580);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 28);
            this.btnRefresh.TabIndex = 12;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(328, 580);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 28);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblTimeSpan
            // 
            this.lblTimeSpan.AutoSize = true;
            this.lblTimeSpan.Location = new System.Drawing.Point(26, 450);
            this.lblTimeSpan.Name = "lblTimeSpan";
            this.lblTimeSpan.Size = new System.Drawing.Size(61, 13);
            this.lblTimeSpan.TabIndex = 14;
            this.lblTimeSpan.Text = "Time Span:";
            // 
            // gAntenna
            // 
            this.gAntenna.Controls.Add(this.chkAnt13);
            this.gAntenna.Controls.Add(this.chkAnt14);
            this.gAntenna.Controls.Add(this.chkAnt9);
            this.gAntenna.Controls.Add(this.chkAnt15);
            this.gAntenna.Controls.Add(this.chkAnt10);
            this.gAntenna.Controls.Add(this.chkAnt16);
            this.gAntenna.Controls.Add(this.chkAnt5);
            this.gAntenna.Controls.Add(this.chkAnt11);
            this.gAntenna.Controls.Add(this.chkAnt6);
            this.gAntenna.Controls.Add(this.chkAnt12);
            this.gAntenna.Controls.Add(this.chkAnt7);
            this.gAntenna.Controls.Add(this.chkAnt8);
            this.gAntenna.Controls.Add(this.chkAnt1);
            this.gAntenna.Controls.Add(this.chkAnt2);
            this.gAntenna.Controls.Add(this.chkAnt3);
            this.gAntenna.Controls.Add(this.chkAnt4);
            this.gAntenna.Location = new System.Drawing.Point(25, 119);
            this.gAntenna.Name = "gAntenna";
            this.gAntenna.Size = new System.Drawing.Size(430, 124);
            this.gAntenna.TabIndex = 15;
            this.gAntenna.TabStop = false;
            this.gAntenna.Text = "Select Antenna";
            // 
            // chkAnt13
            // 
            this.chkAnt13.AutoSize = true;
            this.chkAnt13.Location = new System.Drawing.Point(315, 22);
            this.chkAnt13.Name = "chkAnt13";
            this.chkAnt13.Size = new System.Drawing.Size(78, 17);
            this.chkAnt13.TabIndex = 22;
            this.chkAnt13.Text = "Antenna13";
            this.chkAnt13.UseVisualStyleBackColor = true;
            // 
            // chkAnt14
            // 
            this.chkAnt14.AutoSize = true;
            this.chkAnt14.Location = new System.Drawing.Point(315, 45);
            this.chkAnt14.Name = "chkAnt14";
            this.chkAnt14.Size = new System.Drawing.Size(78, 17);
            this.chkAnt14.TabIndex = 23;
            this.chkAnt14.Text = "Antenna14";
            this.chkAnt14.UseVisualStyleBackColor = true;
            // 
            // chkAnt9
            // 
            this.chkAnt9.AutoSize = true;
            this.chkAnt9.Location = new System.Drawing.Point(222, 22);
            this.chkAnt9.Name = "chkAnt9";
            this.chkAnt9.Size = new System.Drawing.Size(72, 17);
            this.chkAnt9.TabIndex = 18;
            this.chkAnt9.Text = "Antenna9";
            this.chkAnt9.UseVisualStyleBackColor = true;
            // 
            // chkAnt15
            // 
            this.chkAnt15.AutoSize = true;
            this.chkAnt15.Location = new System.Drawing.Point(315, 68);
            this.chkAnt15.Name = "chkAnt15";
            this.chkAnt15.Size = new System.Drawing.Size(78, 17);
            this.chkAnt15.TabIndex = 24;
            this.chkAnt15.Text = "Antenna15";
            this.chkAnt15.UseVisualStyleBackColor = true;
            // 
            // chkAnt10
            // 
            this.chkAnt10.AutoSize = true;
            this.chkAnt10.Location = new System.Drawing.Point(222, 45);
            this.chkAnt10.Name = "chkAnt10";
            this.chkAnt10.Size = new System.Drawing.Size(78, 17);
            this.chkAnt10.TabIndex = 19;
            this.chkAnt10.Text = "Antenna10";
            this.chkAnt10.UseVisualStyleBackColor = true;
            // 
            // chkAnt16
            // 
            this.chkAnt16.AutoSize = true;
            this.chkAnt16.Location = new System.Drawing.Point(315, 91);
            this.chkAnt16.Name = "chkAnt16";
            this.chkAnt16.Size = new System.Drawing.Size(78, 17);
            this.chkAnt16.TabIndex = 25;
            this.chkAnt16.Text = "Antenna16";
            this.chkAnt16.UseVisualStyleBackColor = true;
            // 
            // chkAnt5
            // 
            this.chkAnt5.AutoSize = true;
            this.chkAnt5.Location = new System.Drawing.Point(131, 22);
            this.chkAnt5.Name = "chkAnt5";
            this.chkAnt5.Size = new System.Drawing.Size(72, 17);
            this.chkAnt5.TabIndex = 10;
            this.chkAnt5.Text = "Antenna5";
            this.chkAnt5.UseVisualStyleBackColor = true;
            // 
            // chkAnt11
            // 
            this.chkAnt11.AutoSize = true;
            this.chkAnt11.Location = new System.Drawing.Point(222, 68);
            this.chkAnt11.Name = "chkAnt11";
            this.chkAnt11.Size = new System.Drawing.Size(78, 17);
            this.chkAnt11.TabIndex = 20;
            this.chkAnt11.Text = "Antenna11";
            this.chkAnt11.UseVisualStyleBackColor = true;
            // 
            // chkAnt6
            // 
            this.chkAnt6.AutoSize = true;
            this.chkAnt6.Location = new System.Drawing.Point(131, 45);
            this.chkAnt6.Name = "chkAnt6";
            this.chkAnt6.Size = new System.Drawing.Size(72, 17);
            this.chkAnt6.TabIndex = 11;
            this.chkAnt6.Text = "Antenna6";
            this.chkAnt6.UseVisualStyleBackColor = true;
            // 
            // chkAnt12
            // 
            this.chkAnt12.AutoSize = true;
            this.chkAnt12.Location = new System.Drawing.Point(222, 91);
            this.chkAnt12.Name = "chkAnt12";
            this.chkAnt12.Size = new System.Drawing.Size(78, 17);
            this.chkAnt12.TabIndex = 21;
            this.chkAnt12.Text = "Antenna12";
            this.chkAnt12.UseVisualStyleBackColor = true;
            // 
            // chkAnt7
            // 
            this.chkAnt7.AutoSize = true;
            this.chkAnt7.Location = new System.Drawing.Point(131, 68);
            this.chkAnt7.Name = "chkAnt7";
            this.chkAnt7.Size = new System.Drawing.Size(72, 17);
            this.chkAnt7.TabIndex = 12;
            this.chkAnt7.Text = "Antenna7";
            this.chkAnt7.UseVisualStyleBackColor = true;
            // 
            // chkAnt8
            // 
            this.chkAnt8.AutoSize = true;
            this.chkAnt8.Location = new System.Drawing.Point(131, 91);
            this.chkAnt8.Name = "chkAnt8";
            this.chkAnt8.Size = new System.Drawing.Size(72, 17);
            this.chkAnt8.TabIndex = 13;
            this.chkAnt8.Text = "Antenna8";
            this.chkAnt8.UseVisualStyleBackColor = true;
            // 
            // gUDP
            // 
            this.gUDP.Controls.Add(this.nUDNwkLatComp);
            this.gUDP.Controls.Add(this.lblNwkLatCompNote);
            this.gUDP.Controls.Add(this.lblNwkLatComp);
            this.gUDP.Controls.Add(this.lblTriggerDelayNote);
            this.gUDP.Controls.Add(this.nUDTriggerDealy);
            this.gUDP.Controls.Add(this.lblTriggerDealy);
            this.gUDP.Controls.Add(this.lblUDPMsgNote);
            this.gUDP.Controls.Add(this.textBoxUDPMsg);
            this.gUDP.Controls.Add(this.lblUDPMsg);
            this.gUDP.Controls.Add(this.nUDUdpPort);
            this.gUDP.Controls.Add(this.lblUDPPort);
            this.gUDP.Controls.Add(this.lblUDPIpNote);
            this.gUDP.Controls.Add(this.lblIPFm);
            this.gUDP.Controls.Add(this.maskedTextBox1);
            this.gUDP.Location = new System.Drawing.Point(256, 321);
            this.gUDP.Name = "gUDP";
            this.gUDP.Size = new System.Drawing.Size(300, 240);
            this.gUDP.TabIndex = 16;
            this.gUDP.TabStop = false;
            this.gUDP.Text = "UDP";
            // 
            // lblUDPMsgNote
            // 
            this.lblUDPMsgNote.Location = new System.Drawing.Point(185, 83);
            this.lblUDPMsgNote.Name = "lblUDPMsgNote";
            this.lblUDPMsgNote.Size = new System.Drawing.Size(100, 40);
            this.lblUDPMsgNote.TabIndex = 7;
            this.lblUDPMsgNote.Text = "Leave blank to allow any message to trigger";
            // 
            // textBoxUDPMsg
            // 
            this.textBoxUDPMsg.Location = new System.Drawing.Point(80, 85);
            this.textBoxUDPMsg.Multiline = true;
            this.textBoxUDPMsg.Name = "textBoxUDPMsg";
            this.textBoxUDPMsg.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxUDPMsg.Size = new System.Drawing.Size(95, 40);
            this.textBoxUDPMsg.TabIndex = 6;
            this.textBoxUDPMsg.Text = "1234";
            // 
            // lblUDPMsg
            // 
            this.lblUDPMsg.Location = new System.Drawing.Point(6, 86);
            this.lblUDPMsg.Name = "lblUDPMsg";
            this.lblUDPMsg.Size = new System.Drawing.Size(55, 29);
            this.lblUDPMsg.TabIndex = 5;
            this.lblUDPMsg.Text = "Message (ASCII):";
            // 
            // nUDUdpPort
            // 
            this.nUDUdpPort.Location = new System.Drawing.Point(80, 53);
            this.nUDUdpPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.nUDUdpPort.Name = "nUDUdpPort";
            this.nUDUdpPort.Size = new System.Drawing.Size(95, 20);
            this.nUDUdpPort.TabIndex = 4;
            this.nUDUdpPort.Value = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            // 
            // lblUDPPort
            // 
            this.lblUDPPort.AutoSize = true;
            this.lblUDPPort.Location = new System.Drawing.Point(6, 55);
            this.lblUDPPort.Name = "lblUDPPort";
            this.lblUDPPort.Size = new System.Drawing.Size(29, 13);
            this.lblUDPPort.TabIndex = 3;
            this.lblUDPPort.Text = "Port:";
            // 
            // lblUDPIpNote
            // 
            this.lblUDPIpNote.Location = new System.Drawing.Point(185, 20);
            this.lblUDPIpNote.Name = "lblUDPIpNote";
            this.lblUDPIpNote.Size = new System.Drawing.Size(100, 33);
            this.lblUDPIpNote.TabIndex = 2;
            this.lblUDPIpNote.Text = "Leave blank to accept from any IP";
            // 
            // lblIPFm
            // 
            this.lblIPFm.AutoSize = true;
            this.lblIPFm.Location = new System.Drawing.Point(6, 25);
            this.lblIPFm.Name = "lblIPFm";
            this.lblIPFm.Size = new System.Drawing.Size(43, 13);
            this.lblIPFm.TabIndex = 1;
            this.lblIPFm.Text = "IP from:";
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.Location = new System.Drawing.Point(80, 23);
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.Size = new System.Drawing.Size(95, 20);
            this.maskedTextBox1.TabIndex = 0;
            // 
            // nUDTimeSpan
            // 
            this.nUDTimeSpan.Location = new System.Drawing.Point(124, 446);
            this.nUDTimeSpan.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.nUDTimeSpan.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nUDTimeSpan.Name = "nUDTimeSpan";
            this.nUDTimeSpan.Size = new System.Drawing.Size(70, 20);
            this.nUDTimeSpan.TabIndex = 15;
            this.nUDTimeSpan.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // gSensor
            // 
            this.gSensor.Controls.Add(this.rbLevelLow);
            this.gSensor.Controls.Add(this.rbLevelHigh);
            this.gSensor.Controls.Add(this.cbSensor);
            this.gSensor.Controls.Add(this.label6);
            this.gSensor.Controls.Add(this.label5);
            this.gSensor.Location = new System.Drawing.Point(25, 249);
            this.gSensor.Name = "gSensor";
            this.gSensor.Size = new System.Drawing.Size(220, 63);
            this.gSensor.TabIndex = 17;
            this.gSensor.TabStop = false;
            this.gSensor.Text = "Input Sensors";
            // 
            // rbLevelLow
            // 
            this.rbLevelLow.AutoSize = true;
            this.rbLevelLow.Location = new System.Drawing.Point(170, 36);
            this.rbLevelLow.Name = "rbLevelLow";
            this.rbLevelLow.Size = new System.Drawing.Size(45, 17);
            this.rbLevelLow.TabIndex = 5;
            this.rbLevelLow.TabStop = true;
            this.rbLevelLow.Text = "Low";
            this.rbLevelLow.UseVisualStyleBackColor = true;
            // 
            // rbLevelHigh
            // 
            this.rbLevelHigh.AutoSize = true;
            this.rbLevelHigh.Location = new System.Drawing.Point(170, 19);
            this.rbLevelHigh.Name = "rbLevelHigh";
            this.rbLevelHigh.Size = new System.Drawing.Size(47, 17);
            this.rbLevelHigh.TabIndex = 4;
            this.rbLevelHigh.TabStop = true;
            this.rbLevelHigh.Text = "High";
            this.rbLevelHigh.UseVisualStyleBackColor = true;
            // 
            // cbSensor
            // 
            this.cbSensor.FormattingEnabled = true;
            this.cbSensor.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4"});
            this.cbSensor.Location = new System.Drawing.Point(78, 20);
            this.cbSensor.Name = "cbSensor";
            this.cbSensor.Size = new System.Drawing.Size(41, 21);
            this.cbSensor.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(128, 23);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(36, 13);
            this.label6.TabIndex = 1;
            this.label6.Text = "Level:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 23);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Port Number:";
            // 
            // lblStateMode
            // 
            this.lblStateMode.AutoSize = true;
            this.lblStateMode.Location = new System.Drawing.Point(253, 255);
            this.lblStateMode.Name = "lblStateMode";
            this.lblStateMode.Size = new System.Drawing.Size(37, 13);
            this.lblStateMode.TabIndex = 18;
            this.lblStateMode.Text = "Mode:";
            // 
            // cbStateMode
            // 
            this.cbStateMode.FormattingEnabled = true;
            this.cbStateMode.Location = new System.Drawing.Point(312, 255);
            this.cbStateMode.Name = "cbStateMode";
            this.cbStateMode.Size = new System.Drawing.Size(104, 21);
            this.cbStateMode.TabIndex = 19;
            // 
            // lblTagGrpID
            // 
            this.lblTagGrpID.Location = new System.Drawing.Point(253, 282);
            this.lblTagGrpID.Name = "lblTagGrpID";
            this.lblTagGrpID.Size = new System.Drawing.Size(55, 36);
            this.lblTagGrpID.TabIndex = 16;
            this.lblTagGrpID.Text = "Tag Group ID:";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(312, 285);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(104, 21);
            this.comboBox1.TabIndex = 20;
            // 
            // lblTagDBName
            // 
            this.lblTagDBName.Location = new System.Drawing.Point(26, 323);
            this.lblTagDBName.Name = "lblTagDBName";
            this.lblTagDBName.Size = new System.Drawing.Size(89, 35);
            this.lblTagDBName.TabIndex = 21;
            this.lblTagDBName.Text = "Tag Database Name:";
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(108, 325);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(137, 21);
            this.comboBox2.TabIndex = 16;
            // 
            // lblRSSIThd
            // 
            this.lblRSSIThd.AutoSize = true;
            this.lblRSSIThd.Location = new System.Drawing.Point(26, 358);
            this.lblRSSIThd.Name = "lblRSSIThd";
            this.lblRSSIThd.Size = new System.Drawing.Size(60, 13);
            this.lblRSSIThd.TabIndex = 22;
            this.lblRSSIThd.Text = "RSSI Filter:";
            // 
            // lblMoistureThd
            // 
            this.lblMoistureThd.AutoSize = true;
            this.lblMoistureThd.Location = new System.Drawing.Point(26, 386);
            this.lblMoistureThd.Name = "lblMoistureThd";
            this.lblMoistureThd.Size = new System.Drawing.Size(75, 13);
            this.lblMoistureThd.TabIndex = 23;
            this.lblMoistureThd.Text = "Moisture Filter:";
            // 
            // lblTempThd
            // 
            this.lblTempThd.Location = new System.Drawing.Point(26, 416);
            this.lblTempThd.Name = "lblTempThd";
            this.lblTempThd.Size = new System.Drawing.Size(75, 33);
            this.lblTempThd.TabIndex = 24;
            this.lblTempThd.Text = "Temperature Filter:";
            // 
            // nUDRSSIThd
            // 
            this.nUDRSSIThd.DecimalPlaces = 1;
            this.nUDRSSIThd.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nUDRSSIThd.Location = new System.Drawing.Point(125, 355);
            this.nUDRSSIThd.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nUDRSSIThd.Name = "nUDRSSIThd";
            this.nUDRSSIThd.Size = new System.Drawing.Size(70, 20);
            this.nUDRSSIThd.TabIndex = 25;
            // 
            // lbldBm
            // 
            this.lbldBm.AutoSize = true;
            this.lbldBm.Location = new System.Drawing.Point(200, 358);
            this.lbldBm.Name = "lbldBm";
            this.lbldBm.Size = new System.Drawing.Size(28, 13);
            this.lbldBm.TabIndex = 26;
            this.lbldBm.Text = "dBm";
            // 
            // lblRSSIGt
            // 
            this.lblRSSIGt.AutoSize = true;
            this.lblRSSIGt.Location = new System.Drawing.Point(105, 358);
            this.lblRSSIGt.Name = "lblRSSIGt";
            this.lblRSSIGt.Size = new System.Drawing.Size(13, 13);
            this.lblRSSIGt.TabIndex = 27;
            this.lblRSSIGt.Text = ">";
            // 
            // lblMoistureGt
            // 
            this.lblMoistureGt.AutoSize = true;
            this.lblMoistureGt.Location = new System.Drawing.Point(105, 386);
            this.lblMoistureGt.Name = "lblMoistureGt";
            this.lblMoistureGt.Size = new System.Drawing.Size(13, 13);
            this.lblMoistureGt.TabIndex = 28;
            this.lblMoistureGt.Text = ">";
            // 
            // nUDMoistureThd
            // 
            this.nUDMoistureThd.DecimalPlaces = 1;
            this.nUDMoistureThd.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nUDMoistureThd.Location = new System.Drawing.Point(124, 385);
            this.nUDMoistureThd.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nUDMoistureThd.Name = "nUDMoistureThd";
            this.nUDMoistureThd.Size = new System.Drawing.Size(70, 20);
            this.nUDMoistureThd.TabIndex = 29;
            this.nUDMoistureThd.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // lblPercent
            // 
            this.lblPercent.AutoSize = true;
            this.lblPercent.Location = new System.Drawing.Point(200, 388);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Size = new System.Drawing.Size(15, 13);
            this.lblPercent.TabIndex = 30;
            this.lblPercent.Text = "%";
            // 
            // lblTempGt
            // 
            this.lblTempGt.AutoSize = true;
            this.lblTempGt.Location = new System.Drawing.Point(105, 416);
            this.lblTempGt.Name = "lblTempGt";
            this.lblTempGt.Size = new System.Drawing.Size(13, 13);
            this.lblTempGt.TabIndex = 31;
            this.lblTempGt.Text = ">";
            // 
            // nUDTempThd
            // 
            this.nUDTempThd.DecimalPlaces = 1;
            this.nUDTempThd.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nUDTempThd.Location = new System.Drawing.Point(124, 416);
            this.nUDTempThd.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nUDTempThd.Name = "nUDTempThd";
            this.nUDTempThd.Size = new System.Drawing.Size(70, 20);
            this.nUDTempThd.TabIndex = 32;
            this.nUDTempThd.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(200, 418);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(45, 13);
            this.label7.TabIndex = 33;
            this.label7.Text = "degrees";
            // 
            // lblTimsMs
            // 
            this.lblTimsMs.AutoSize = true;
            this.lblTimsMs.Location = new System.Drawing.Point(200, 448);
            this.lblTimsMs.Name = "lblTimsMs";
            this.lblTimsMs.Size = new System.Drawing.Size(20, 13);
            this.lblTimsMs.TabIndex = 34;
            this.lblTimsMs.Text = "ms";
            // 
            // lblTriggerDealy
            // 
            this.lblTriggerDealy.Location = new System.Drawing.Point(6, 133);
            this.lblTriggerDealy.Name = "lblTriggerDealy";
            this.lblTriggerDealy.Size = new System.Drawing.Size(62, 29);
            this.lblTriggerDealy.TabIndex = 8;
            this.lblTriggerDealy.Text = "Trigger Delay (ms):";
            // 
            // nUDTriggerDealy
            // 
            this.nUDTriggerDealy.Location = new System.Drawing.Point(80, 136);
            this.nUDTriggerDealy.Name = "nUDTriggerDealy";
            this.nUDTriggerDealy.Size = new System.Drawing.Size(95, 20);
            this.nUDTriggerDealy.TabIndex = 9;
            // 
            // lblTriggerDelayNote
            // 
            this.lblTriggerDelayNote.Location = new System.Drawing.Point(185, 133);
            this.lblTriggerDelayNote.Name = "lblTriggerDelayNote";
            this.lblTriggerDelayNote.Size = new System.Drawing.Size(100, 30);
            this.lblTriggerDelayNote.TabIndex = 10;
            this.lblTriggerDelayNote.Text = "Delay before triggering";
            // 
            // lblNwkLatComp
            // 
            this.lblNwkLatComp.Location = new System.Drawing.Point(6, 175);
            this.lblNwkLatComp.Name = "lblNwkLatComp";
            this.lblNwkLatComp.Size = new System.Drawing.Size(75, 55);
            this.lblNwkLatComp.TabIndex = 11;
            this.lblNwkLatComp.Text = "Network Latency Compensation (ms):";
            // 
            // lblNwkLatCompNote
            // 
            this.lblNwkLatCompNote.Location = new System.Drawing.Point(185, 178);
            this.lblNwkLatCompNote.Name = "lblNwkLatCompNote";
            this.lblNwkLatCompNote.Size = new System.Drawing.Size(100, 30);
            this.lblNwkLatCompNote.TabIndex = 35;
            this.lblNwkLatCompNote.Text = "Compensates for network delay";
            // 
            // nUDNwkLatComp
            // 
            this.nUDNwkLatComp.Location = new System.Drawing.Point(80, 180);
            this.nUDNwkLatComp.Maximum = new decimal(new int[] {
            50000,
            0,
            0,
            0});
            this.nUDNwkLatComp.Name = "nUDNwkLatComp";
            this.nUDNwkLatComp.Size = new System.Drawing.Size(95, 20);
            this.nUDNwkLatComp.TabIndex = 35;
            this.nUDNwkLatComp.Value = new decimal(new int[] {
            110,
            0,
            0,
            0});
            // 
            // pnlModeDescription
            // 
            this.pnlModeDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlModeDescription.Controls.Add(this.lblModeDescription);
            this.pnlModeDescription.Controls.Add(this.lblModeHeading);
            this.pnlModeDescription.Location = new System.Drawing.Point(470, 29);
            this.pnlModeDescription.Name = "pnlModeDescription";
            this.pnlModeDescription.Size = new System.Drawing.Size(105, 145);
            this.pnlModeDescription.TabIndex = 35;
            // 
            // lblModeHeading
            // 
            this.lblModeHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModeHeading.Location = new System.Drawing.Point(8, 8);
            this.lblModeHeading.Name = "lblModeHeading";
            this.lblModeHeading.Size = new System.Drawing.Size(90, 63);
            this.lblModeHeading.TabIndex = 0;
            this.lblModeHeading.Text = "Can be Used in\r\n______________\r\n";
            // 
            // lblModeDescription
            // 
            this.lblModeDescription.Location = new System.Drawing.Point(8, 80);
            this.lblModeDescription.Name = "lblModeDescription";
            this.lblModeDescription.Size = new System.Drawing.Size(90, 58);
            this.lblModeDescription.TabIndex = 1;
            this.lblModeDescription.Text = "lblModeDescription";
            // 
            // frmTrigger
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 626);
            this.Controls.Add(this.pnlModeDescription);
            this.Controls.Add(this.lblTimsMs);
            this.Controls.Add(this.nUDTimeSpan);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblTimeSpan);
            this.Controls.Add(this.nUDTempThd);
            this.Controls.Add(this.lblTempGt);
            this.Controls.Add(this.lblPercent);
            this.Controls.Add(this.nUDMoistureThd);
            this.Controls.Add(this.lblMoistureGt);
            this.Controls.Add(this.lblRSSIGt);
            this.Controls.Add(this.lbldBm);
            this.Controls.Add(this.nUDRSSIThd);
            this.Controls.Add(this.lblTempThd);
            this.Controls.Add(this.lblMoistureThd);
            this.Controls.Add(this.lblRSSIThd);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.lblTagDBName);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lblTagGrpID);
            this.Controls.Add(this.cbStateMode);
            this.Controls.Add(this.lblStateMode);
            this.Controls.Add(this.gSensor);
            this.Controls.Add(this.gUDP);
            this.Controls.Add(this.gAntenna);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.cbMode);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtDesc);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbID);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmTrigger";
            this.Text = "Trigger";
            this.Load += new System.EventHandler(this.frmTrigger_Load);
            this.gAntenna.ResumeLayout(false);
            this.gAntenna.PerformLayout();
            this.gUDP.ResumeLayout(false);
            this.gUDP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDUdpPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTimeSpan)).EndInit();
            this.gSensor.ResumeLayout(false);
            this.gSensor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDRSSIThd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDMoistureThd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTempThd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTriggerDealy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDNwkLatComp)).EndInit();
            this.pnlModeDescription.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbMode;
        private System.Windows.Forms.CheckBox chkAnt1;
        private System.Windows.Forms.CheckBox chkAnt2;
        private System.Windows.Forms.CheckBox chkAnt3;
        private System.Windows.Forms.CheckBox chkAnt4;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTimeSpan;
        private System.Windows.Forms.GroupBox gAntenna;
        private System.Windows.Forms.GroupBox gUDP;
        private System.Windows.Forms.NumericUpDown nUDTimeSpan;
        private System.Windows.Forms.GroupBox gSensor;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbSensor;
        private System.Windows.Forms.CheckBox chkAnt5;
        private System.Windows.Forms.CheckBox chkAnt6;
        private System.Windows.Forms.CheckBox chkAnt7;
        private System.Windows.Forms.CheckBox chkAnt8;
        private System.Windows.Forms.CheckBox chkAnt9;
        private System.Windows.Forms.CheckBox chkAnt10;
        private System.Windows.Forms.CheckBox chkAnt11;
        private System.Windows.Forms.CheckBox chkAnt12;
        private System.Windows.Forms.CheckBox chkAnt13;
        private System.Windows.Forms.CheckBox chkAnt14;
        private System.Windows.Forms.CheckBox chkAnt15;
        private System.Windows.Forms.CheckBox chkAnt16;
        private System.Windows.Forms.RadioButton rbLevelHigh;
        private System.Windows.Forms.RadioButton rbLevelLow;
        private System.Windows.Forms.Label lblStateMode;
        private System.Windows.Forms.ComboBox cbStateMode;
        private System.Windows.Forms.Label lblTagGrpID;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label lblTagDBName;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label lblRSSIThd;
        private System.Windows.Forms.Label lblMoistureThd;
        private System.Windows.Forms.Label lblTempThd;
        private System.Windows.Forms.NumericUpDown nUDRSSIThd;
        private System.Windows.Forms.Label lbldBm;
        private System.Windows.Forms.Label lblRSSIGt;
        private System.Windows.Forms.Label lblMoistureGt;
        private System.Windows.Forms.NumericUpDown nUDMoistureThd;
        private System.Windows.Forms.Label lblPercent;
        private System.Windows.Forms.Label lblTempGt;
        private System.Windows.Forms.NumericUpDown nUDTempThd;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblTimsMs;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
        private System.Windows.Forms.Label lblIPFm;
        private System.Windows.Forms.Label lblUDPIpNote;
        private System.Windows.Forms.Label lblUDPPort;
        private System.Windows.Forms.Label lblUDPMsg;
        private System.Windows.Forms.NumericUpDown nUDUdpPort;
        private System.Windows.Forms.TextBox textBoxUDPMsg;
        private System.Windows.Forms.Label lblUDPMsgNote;
        private System.Windows.Forms.Label lblTriggerDealy;
        private System.Windows.Forms.Label lblTriggerDelayNote;
        private System.Windows.Forms.NumericUpDown nUDTriggerDealy;
        private System.Windows.Forms.Label lblNwkLatCompNote;
        private System.Windows.Forms.Label lblNwkLatComp;
        private System.Windows.Forms.NumericUpDown nUDNwkLatComp;
        private System.Windows.Forms.Panel pnlModeDescription;
        private System.Windows.Forms.Label lblModeHeading;
        private System.Windows.Forms.Label lblModeDescription;
    }
}