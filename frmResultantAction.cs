using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using CSL;

namespace CS463_HL_CS
{
    public partial class frmResultantAction : Form
    {
// EC001 Begin
        private string selectedReaderModel = "";
// EC001 End
        System.Collections.ArrayList list;
// EC001 Begin
        System.Collections.ArrayList displayFormatList = new System.Collections.ArrayList();
// EC001 End

        CS463_HL_API reader = new CS463_HL_API();

        public frmResultantAction()
        {
            InitializeComponent();
// EC001 Begin
            cbCondition.Items.AddRange(new object[] {"None", "Input Sensor State", "No tag was scanned"});
            cbCondition.SelectedIndex = 0;

            cbInputPort.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cbInputPort.SelectedIndex = -1;
            rbLevelHigh.Checked = false;
            rbLevelLow.Checked = false;
            cbTransportType.Items.Clear();
            cbTransportType.Items.AddRange(new object[] {"HTTP POST", "TCP", "TCP_SINGLETAGPERPACKET_SERVERRESPONSE", "MQTT"});
            cbTransportType.SelectedIndex = 0;
            cbCondition_SelectedIndexChanged(this, EventArgs.Empty);
            cbContiuousLogging.DropDownStyle = ComboBoxStyle.DropDownList;
            cbContiuousLogging.Items.Clear();
            cbContiuousLogging.Items.AddRange(new object[] {"Log Every Tag", "Log Cumulative Snapshot"});
            cbContiuousLogging.SelectedIndex = 0;
            nUDBatchAlertTimeCycle.Minimum = 5;
            nUDBatchAlertTimeCycle.Maximum = 60;
            nUDBatchAlertTimeCycle.Value = 5;
            nUDFileSize.Minimum = 1;
            nUDFileSize.Maximum = 100;
            nUDFileSize.Value = 10;
            txtFilePath.Text = "";
            txtFileName.Text = "";
            nUDBatchAlertTimeCycle.Maximum = 3600;
            nUDBatchAlertTimeCycle.Value = 60;

            cbDisplayTimeFactorType.Items.Clear();
            cbDisplayTimeFactorType.Items.Add("Multiplicative");
            cbDisplayTimeFactorType.SelectedIndex = -1;
            nUDDisplayTimeMulFactor.DecimalPlaces = 1;
            nUDDisplayTimeMulFactor.Increment = 0.1M;
            cbDisplayTimeFactorType.Items.Clear();
            cbDisplayTimeFactorType.Items.AddRange(new object[] { "Multiplicative", "Additive" });
            cbDisplayTimeFactorType.SelectedIndex = 0;
            
            nUDDisplayTimeMulFactor.Minimum = 0;
            nUDDisplayTimeMulFactor.Maximum = 1000000;
            nUDDisplayTimeMulFactor.DecimalPlaces = 1;
            nUDDisplayTimeMulFactor.Increment = 0.1M;
            nUDDisplayTimeMulFactor.Value = 1.1M;
            
            cbDisplayTimeFactorType.SelectedIndexChanged += (s, args) =>
            {
                bool additive = cbDisplayTimeFactorType.Text == "Additive";
                lblDisplayTimeMulFactor.Text = additive ? "Display Time Additive Factor (ms):" : "Display Time Multiplicative Factor:";
                nUDDisplayTimeMulFactor.DecimalPlaces = additive ? 0 : 1;
                nUDDisplayTimeMulFactor.Increment = additive ? 1M : 0.1M;
                nUDDisplayTimeMulFactor.Value = additive ? 3000M : 1.1M;
            };

            // GPO Configuration
            cbOutputPortNumber.Items.Clear();
            cbOutputPortNumber.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cbOutputPortNumber.SelectedIndex = 0;
            cbSwitch.Items.Clear();
            cbSwitch.Items.AddRange(new object[] { "Open", "Close", "Pulse" });
            cbSwitch.SelectedIndex = 0;
            cbPulseMode.Items.Clear();
            cbPulseMode.Items.AddRange(new object[] { "One Shot Pulse", "Pulse Train" });
            cbPulseMode.SelectedIndex = 0;
            rbLogicPos.Checked = rbLogicNeg.Checked = false;
            nUDPreActionWait.Minimum = 0;
            nUDPreActionWait.Maximum = 3600000;
            nUDPostActionDelay.Minimum = 0;
            nUDPostActionDelay.Maximum = 3600000;
            nUDPulseWidth.Minimum = 0;
            nUDPulseWidth.Maximum = 3600000;
            nUDDutyCycle.Minimum = 0;
            nUDDutyCycle.Maximum = 100;
            nUDDuration.Minimum = 0;
            nUDDuration.Maximum = 2147483647;
            cbSwitch.SelectedIndexChanged += cbSwitch_SelectedIndexChanged;
            cbPulseMode.SelectedIndexChanged += cbPulseMode_SelectedIndexChanged;
            UpdateGPOControls();
// EC001 End 
            loadUserSettings();
        }
// EC001 Begin
        public frmResultantAction(string readerModel) : this()
        {
            selectedReaderModel = readerModel;
            reader.SetReaderModel(selectedReaderModel);
            this.Text += " - [" + new Uri(reader.getURI()).Host + "] (" + readerModel + ")";
        }
// EC001 End 
        private void frmResultantAction_Load(object sender, EventArgs e)
        {
            this.btnRefresh.PerformClick();
        }

        private void loadUserSettings()
        {
            lock (this)
            {
                reader.login_name = (string)Application.UserAppDataRegistry.GetValue("LoginName", "root");
                reader.login_password = (string)Application.UserAppDataRegistry.GetValue("LoginPassword", "csl");
                reader.http_timeout = (int)Application.UserAppDataRegistry.GetValue("HttpTimeout", 30000);
                reader.setURI((string)Application.UserAppDataRegistry.GetValue("URI", "http://192.168.25.208/"));
                reader.api_log_level = reader.LogLevel((string)Application.UserAppDataRegistry.GetValue("LogLevel", "Info"));
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (reader.connect() == false)
            {
                MessageBox.Show(String.Format("Cannot connect to reader.\n ({0})", reader.error_msg), "Get Resultant Action", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            System.Collections.ArrayList svrList = reader.listServer();
            cbServerID.Items.Clear();
            if (svrList != null)
            {
                foreach (SERVER_INFO s in svrList)
                {
                    cbServerID.Items.Add(s.id);
                }
            }
// EC001 Begin
            System.Collections.ArrayList fmtList = reader.listDataFormat();
            cbDataFormatID.Items.Clear();
            
            if (fmtList != null)
            {
                foreach (string id in fmtList)
                {
                    cbDataFormatID.Items.Add(id);
                }
            }

            displayFormatList = reader.listDisplayFormat();

            if (displayFormatList == null)
            {
                displayFormatList = new System.Collections.ArrayList();
                MessageBox.Show("Cannot retrieve Display Format List.\n" + reader.error_msg, "Get Display Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
// EC001 End 
            list = reader.listResultantAction();

            cbID.Items.Clear();
            if (list == null)
            {
                cbID.Text = "";
                txtDesc.Text = "";
                cbMode.Text = "";
                cbReportID.Text = "";
                cbServerID.Text = "";
                return;
            }

            foreach (RESULTANT_ACTION_INFO r in list)
            {
                cbID.Items.Add(r.action_id);
            }

            RESULTANT_ACTION_INFO info = (RESULTANT_ACTION_INFO)list[0];

            cbID.Text = info.action_id;
            txtDesc.Text = info.desc;
            cbMode.SelectedIndex = cbMode.FindStringExact((info.action_mode ?? "").Trim());
            cbServerID.Text = info.server_id;
            if (!string.IsNullOrEmpty(info.data_format_id))
            {
                if (!cbDataFormatID.Items.Contains(info.data_format_id))
                {
                    cbDataFormatID.Items.Add(info.data_format_id);
                }
            
                cbDataFormatID.SelectedIndex = cbDataFormatID.FindStringExact(info.data_format_id);
            }
// EC001 Begin
            // cbReportID.Text = info.report_id;
            // cbCondition.Text = info.condition;
            // cbCondition_SelectedIndexChanged(this, EventArgs.Empty);
            PopulateConditionControls(info);
            cbMode_SelectedIndexChanged(this, EventArgs.Empty);
            cbDisplayFormatID.SelectedIndex = cbDisplayFormatID.FindStringExact(info.display_format_id);
            cbDisplayTimeFactorType.SelectedIndex = cbDisplayTimeFactorType.FindStringExact(info.display_time_factor_type);
            
            if (cbDisplayTimeFactorType.SelectedIndex < 0)
                cbDisplayTimeFactorType.SelectedIndex = 0;
            
            nUDDisplayTimeMulFactor.Value = Math.Min(nUDDisplayTimeMulFactor.Maximum, Math.Max(nUDDisplayTimeMulFactor.Minimum, info.display_time_factor));
            PopulateGPOControls(info);
// EC001 End
            reader.logout();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cbID.Text == "")
                return;

            if (reader.connect() == false)
            {
                MessageBox.Show(String.Format("Cannot connect to reader.\n ({0})", reader.error_msg), "Set Resultant Action", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RESULTANT_ACTION_INFO info = new RESULTANT_ACTION_INFO();
            info.action_id = cbID.Text;
            info.desc = txtDesc.Text;
            info.action_mode = cbMode.Text;
            info.server_id = cbServerID.Text;
            info.report_id = cbReportID.Text;
// EC001 Begin
            info.condition = cbCondition.Text;
            info.condition_logic = String.Format("Sensor{0}:{1}", cbInputPort.Text, rbLevelHigh.Checked ? "0" : "1");
            info.data_format_id = cbDataFormatID.Text;
            info.display_format_id = cbDisplayFormatID.Text;
            info.display_time_factor_type = cbDisplayTimeFactorType.Text;
            info.display_time_factor = nUDDisplayTimeMulFactor.Value;

            if (info.action_mode == "Output Port")
            {
                info.action = String.Format("Port{0}:{1}", cbOutputPortNumber.Text, cbSwitch.Text == "Open" ? "0" : cbSwitch.Text == "Close" ? "1" : "Pulse");
                info.pre_action_wait = (UInt32)nUDPreActionWait.Value;
                info.post_action_delay = (UInt32)nUDPostActionDelay.Value;
            
                if (cbSwitch.Text == "Pulse")
                {
                    info.pulse_logic = rbLogicPos.Checked ? "Positive" : "Negative";
                    info.pulse_mode = cbPulseMode.Text;
                    info.pulse_width = (UInt32)nUDPulseWidth.Value;
            
                    if (info.pulse_mode == "Pulse Train")
                    {
                        info.dutycycle = (UInt32)nUDDutyCycle.Value;
                        info.duration = (UInt32)nUDDuration.Value;
                    }
                }
            }
// EC001 End
            if (cbID.SelectedIndex > -1)
            {
                if (reader.modResultantAction(info))
                {
                    MessageBox.Show("Resultant Action Modified.", "Modify Resultant Action", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(String.Format("Cannot Modify Resultant Action.\n ({0})", reader.error_msg), "Modify Resultant Action", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {

                if (reader.addResultantAction(info))
                {
                    MessageBox.Show("Resultant Action Updated.", "Set Resultant Action", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(String.Format("Cannot update Resultant Action.\n ({0})", reader.error_msg), "Set Resultant Action", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            this.btnRefresh.PerformClick();
        }

        private void cbID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int index = cbID.SelectedIndex;
// EC001 Begin
            // if (index < 0)
            //    return;
            if (index >= 0)
            {
                RESULTANT_ACTION_INFO info = (RESULTANT_ACTION_INFO)list[index];
				cbID.Text = info.action_id;
                txtDesc.Text = info.desc;
                cbMode.SelectedIndex = cbMode.FindStringExact((info.action_mode ?? "").Trim());

                if (cbMode.SelectedIndex < 0)
                {
                    MessageBox.Show("Unrecognized Action Mode returned by API: [" + info.action_mode + "]", "Action Mode Mapping", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (!string.IsNullOrEmpty(info.data_format_id))
                {
                    if (!cbDataFormatID.Items.Contains(info.data_format_id))
                    {
                        cbDataFormatID.Items.Add(info.data_format_id);
                    }
                
                    cbDataFormatID.SelectedIndex = cbDataFormatID.FindStringExact(info.data_format_id);
                }

				// cbCondition.Text = info.condition;
                // cbCondition_SelectedIndexChanged(this, EventArgs.Empty);
				PopulateConditionControls(info);
/*
                // Action-specific fields
                string mode = cbMode.Text;
                bool batch = (mode == "Batch Alert to Server");
                bool server = batch || (mode == "Instant Alert to Server (No Duplicate Elimination)") || (mode == "Low Latency Alert to Server");
                bool tcpListening = (mode == "Alert on TCP Listening Port");
                bool debug = (mode == "Debug Serial Port (No Duplicate Elimination)") || (mode == "Debug Serial Port (with Duplicate Elimination)");
                bool memoryEnabled = (mode == "Save to External USB Memory");
                bool udp = (mode == "UDP Message");
                bool transport = server;
                bool dataFormat = server || tcpListening || debug || memoryEnabled;
*/
                UpdateActionModeControls();
                cbDisplayFormatID.SelectedIndex = cbDisplayFormatID.FindStringExact(info.display_format_id);
                cbDisplayTimeFactorType.SelectedIndex = cbDisplayTimeFactorType.FindStringExact(info.display_time_factor_type);
                
                if (cbDisplayTimeFactorType.SelectedIndex < 0)
                    cbDisplayTimeFactorType.SelectedIndex = 0;
                
                nUDDisplayTimeMulFactor.Value = Math.Min(nUDDisplayTimeMulFactor.Maximum, Math.Max(nUDDisplayTimeMulFactor.Minimum, info.display_time_factor));

                cbTransportType.SelectedIndex = cbTransportType.FindStringExact(info.transport);
                cbServerID.SelectedIndex = cbServerID.FindStringExact(info.server_id);

                // Restore the selected Action ID's GPO characteristics
                nUDPreActionWait.Value = Math.Min(nUDPreActionWait.Maximum, info.pre_action_wait);
                nUDPostActionDelay.Value = Math.Min(nUDPostActionDelay.Maximum, info.post_action_delay);
                cbPulseMode.SelectedIndex = (info.pulse_mode == "PULSE_TRAIN" || info.pulse_mode == "Pulse Train") ? 1 : 0;
                nUDPulseWidth.Value = Math.Min(nUDPulseWidth.Maximum, info.pulse_width);
                nUDDuration.Value = Math.Min(nUDDuration.Maximum, info.duration);
                nUDDutyCycle.Value = Math.Min(nUDDutyCycle.Maximum, info.dutycycle);
                PopulateGPOControls(info);
			}
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (cbID.SelectedIndex > -1)
            {
                if (reader.connect() == false)
                {
                    MessageBox.Show(String.Format("Cannot connect to reader.\n ({0})", reader.error_msg), "Remove Resultant Action", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (reader.delResultantAction(cbID.Text))
                    MessageBox.Show("Resultant Action Removed.", "Remove Resultant Action", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(String.Format("Fail to Resultant Action.\n ({0})", reader.error_msg), "Remove Resultant Action", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.btnRefresh.PerformClick();
            }

            this.btnRefresh.PerformClick();
        }
// EC001 Begin
        private void UpdateActionModeControls()
        {
            string mode = cbMode.Text;
            bool batch = (mode == "Batch Alert to Server");
            bool displayEnabled = (mode == "Display Tag Database Record") || (mode == "Display Tag Group Record");
            bool server = batch || (mode == "Instant Alert to Server (No Duplicate Elimination)") || (mode == "Low Latency Alert to Server");
            bool tcpListening = (mode == "Alert on TCP Listening Port");
            bool debug = (mode == "Debug Serial Port (No Duplicate Elimination)") || (mode == "Debug Serial Port (with Duplicate Elimination)");
            bool memoryEnabled = (mode == "Save to External USB Memory");
            bool udp = (mode == "UDP Message");
            bool transport = server;
            bool dataFormat = server || tcpListening || debug || memoryEnabled;

            // Network / Reporting / Display Configuration
            groupBoxMemoryCfg.Enabled = memoryEnabled;
            groupBoxDisplayCfg.Enabled = displayEnabled;
            groupBoxNwkRptCfg.Enabled = server || tcpListening || debug || memoryEnabled || udp;

            // Memory Configuration
            cbContiuousLogging.Enabled = memoryEnabled;
            nUDSaveToFilePeriod.Enabled = memoryEnabled;
            txtFilePath.Enabled = memoryEnabled;
            txtFileName.Enabled = memoryEnabled;
            nUDFileSize.Enabled = memoryEnabled;

            // Network / Reporting Configuration
            nUDBatchAlertTimeCycle.Enabled = batch;
            cbTransportType.Enabled = transport;
            cbServerID.Enabled = server || udp;
            cbDataFormatID.Enabled = dataFormat;
            cbReportID.Text = "";
            cbReportID.Enabled = false;

            // Display Configuration
            cbDisplayFormatID.Enabled = displayEnabled;
            cbDisplayTimeFactorType.Enabled = displayEnabled;
            nUDDisplayTimeMulFactor.Enabled = displayEnabled;

            string selectedDisplayFormat = cbDisplayFormatID.Text;
            cbDisplayFormatID.Items.Clear();

            if (displayEnabled && displayFormatList != null)
            {
                foreach (string[] format in displayFormatList)
                {
                    bool databaseFormat = !string.IsNullOrEmpty(format[1]);
            
                    if ((mode == "Display Tag Database Record" && databaseFormat) || (mode == "Display Tag Group Record" && !databaseFormat))
                    {
                        cbDisplayFormatID.Items.Add(format[0]);
                    }
                }
            
                cbDisplayFormatID.Sorted = true;
                cbDisplayFormatID.SelectedIndex = cbDisplayFormatID.FindStringExact(selectedDisplayFormat);
            }

            UpdateGPOControls();
        }

        private void UpdateGPOControls()
        {
            bool output = (cbMode.Text == "Output Port");
            bool pulse = output && (cbSwitch.Text == "Pulse");
            bool train = pulse && (cbPulseMode.Text == "Pulse Train");

            // The two main panels occupy the same coordinates
            pnlNetwork.Visible = !output;
            pnlGPOutput.Visible = output;

            cbOutputPortNumber.Enabled = output;
            cbSwitch.Enabled = output;
            nUDPreActionWait.Enabled = output;
            nUDPostActionDelay.Enabled = output;

            groupBoxPulse.Enabled = pulse;
            nUDDutyCycle.Enabled = train;
            nUDDuration.Enabled = train;
            lblDutyCycle.Enabled = train;
            lblDutyCyclePtg.Enabled = train;
            lblDuration.Enabled = train;
            lblDurationMs.Enabled = train;
        }

        private void PopulateGPOControls(RESULTANT_ACTION_INFO info)
        {
            string action = (info.action ?? "").Trim();
            string[] parts = action.Split(':');
            cbOutputPortNumber.SelectedIndex = -1;
            cbSwitch.SelectedIndex = -1;
            
            if (parts.Length == 2 && parts[0].Trim().StartsWith("Port", StringComparison.OrdinalIgnoreCase))
            {
                string port = parts[0].Trim().Substring(4).Trim();
                string operation = parts[1].Trim();
                cbOutputPortNumber.SelectedIndex = cbOutputPortNumber.FindStringExact(port);
            
                switch (operation.ToUpperInvariant())
                {
                    case "0":
                    case "OPEN":
                        cbSwitch.SelectedIndex = 0;
                        break;
                    case "1":
                    case "CLOSE":
                        cbSwitch.SelectedIndex = 1;
                        break;
                    case "2":
                    case "PULSE":
                        cbSwitch.SelectedIndex = 2;
                        break;
                }
            }

            nUDPreActionWait.Value = Math.Min(nUDPreActionWait.Maximum, info.pre_action_wait);
            nUDPostActionDelay.Value = Math.Min(nUDPostActionDelay.Maximum, info.post_action_delay);
            string pulseLogic = (info.pulse_logic ?? "").Trim();
            rbLogicPos.Checked = pulseLogic.Equals("POSITIVE", StringComparison.OrdinalIgnoreCase);
            rbLogicNeg.Checked = pulseLogic.Equals("NEGATIVE", StringComparison.OrdinalIgnoreCase);
            cbPulseMode.SelectedIndex = (info.pulse_mode == "Pulse Train") ? 1 : 0;
            nUDPulseWidth.Value = Math.Min(nUDPulseWidth.Maximum, info.pulse_width);
            nUDDutyCycle.Value = Math.Min(nUDDutyCycle.Maximum, info.dutycycle);
            nUDDuration.Value = Math.Min(nUDDuration.Maximum, info.duration);
            UpdateGPOControls();
        }
// EC001 End
        private void cbMode_SelectedIndexChanged(object sender, EventArgs e)
        {
// EC001 Begin
            /*
            if (cbMode.Text.Equals("Do Nothing (Only Show on Screen)", StringComparison.OrdinalIgnoreCase))
            {
                cbServerID.Enabled = false;
                cbReportID.Enabled = false;
            }
            else if (cbMode.Text.Equals("Batch Alert to Server", StringComparison.OrdinalIgnoreCase) || cbMode.Text.Equals("Instant Alert to Server", StringComparison.OrdinalIgnoreCase))
            {
                cbServerID.Enabled = true;
                cbReportID.Enabled = true;
            }
            */
            cbCondition_SelectedIndexChanged(this, EventArgs.Empty);
            UpdateActionModeControls();
// EC001 End 
        }
// EC001 Begin
        private void cbCondition_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool enabled = (cbCondition.Text == "Input Sensor State");
            /*
            cbInputPort.Enabled = enabled;
            rbLevelHigh.Enabled = enabled;
            rbLevelLow.Enabled = enabled;
            */
            groupBoxConditionSettings.Enabled = enabled;
        }

        private void PopulateConditionControls(RESULTANT_ACTION_INFO info)
        {
            cbCondition.Text = info.condition;
            cbInputPort.SelectedIndex = -1;
            rbLevelHigh.Checked = false;
            rbLevelLow.Checked = false;
        
            if (info.condition == "Input Sensor State" && !string.IsNullOrEmpty(info.condition_logic))
            {
                string[] parts = info.condition_logic.Trim().Split(':');
        
                if (parts.Length == 2 && parts[0].StartsWith("Sensor", StringComparison.Ordinal))
                {
                    string port = parts[0].Substring("Sensor".Length);
        
                    if (parts[1] == "0" || parts[1] == "1")
                    {
                        cbInputPort.SelectedIndex = cbInputPort.FindStringExact(port);
        
                        if (cbInputPort.SelectedIndex >= 0)
                        {
                            rbLevelHigh.Checked = (parts[1] == "0");
                            rbLevelLow.Checked = (parts[1] == "1");
                        }
                    }
                }
            }
        
            cbCondition_SelectedIndexChanged(this, EventArgs.Empty);
        }

        private void cbSwitch_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateGPOControls();
        }

        private void cbPulseMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateGPOControls();
        }
// EC001 End 
    }
}