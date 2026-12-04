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
    public partial class frmOperationProfile : Form
    {
// EC001 Begin
        private string selectedReaderModel = "";
        private System.Collections.ArrayList operationProfiles;

        private static readonly string[] readerModes =
		{
            "103: Miller 1 640kHz Tari 6.25us",
            "302: Miller 1 640kHz Tari 7.25us",
            "120: Miller 2 640kHz Tari 6.25us",
            "104: FM0 320KHz Tari 6.25us",
            "323: Miller 2 640Hz Tari 7.5us",
            "4323: Miller 2 640Hz Tari 7.5us",
            "203: FM0 426KHz Tari 12.5us",
            "202: FM0 426KHz Tari 15us",
            "226: Miller 2 426Hz Tari 12.5us",
            "344: Miller 4 640kHz Tari 7.5us",
            "345: Miller 4 640kHz Tari 7.5us",
            "4345: Miller 4 640Hz Tari 7.5us",
            "225: Miller 2 426Hz Tari 15us",
            "326: Miller 2 320Hz Tari 12.5us",
            "325: Miller 2 320Hz Tari 15us",
            "324: Miller 2 320Hz Tari 20us",
            "4324: Miller 2 320Hz Tari 20us",
            "342: Miller 4 320Hz Tari 20us",
            "4342: Miller 4 320Hz Tari 20us",
            "343: Miller 4 250Hz Tari 20us",
            "4343: Miller 4 250Hz Tari 20us",
            "205: FM0 50KHz Tari 20us",
            "382: Miller 8 160Hz Tari 20us",
            "4382: Miller 8 160Hz Tari 20us",
            "385:",
            "4385:",
            "386:",
            "4386:",
            "1120: [103, 148, 146, 185]" ,
            "1122: [120, 148, 146, 185]" ,
            "1123: [125, 141, 146, 185]" ,
            "1220: [225, 223, 241, 285]",
            "1320: [302, 345, 343, 382]",
            "1322: [323, 345, 343, 382]",
            "1323: [325, 342, 343, 382]",
            "1420: [203, 223, 241, 285]",
            "5123: [4123, 123]",
            "5141: [4141, 141]",
            "5146: [4146, 146]",
            "5185: [4185, 185]",
            "5124: [4124, 124]",
            "5148: [4148, 148]",
            "5222: [4222, 222]",
            "5241: [4241, 241]",
            "5244: [4244, 244]",
            "5285: [4285, 285]",
            "5324: [4324, 324]",
            "5342: [4342, 342]",
            "5343: [4343, 343]",
            "5382: [4382, 382]",
            "5323: [4323, 323]",
            "5345: [4345, 345]",
            "102",
            "123",
            "222",
            "124",
            "125",
            "223",
            "126",
            "224",
            "141",
            "241",
            "146",
            "244",
            "147",
            "148",
            "185",
            "285"
		};

		private CheckBox[] antennaChk = new CheckBox[16];
		private TextBox[] txPower = new TextBox[16];
		private TextBox[] dwellTime = new TextBox[16];
		private List<string> preFilters = new List<string>();
		private List<string> postFilters = new List<string>();
		private CheckBox chkPreFilterNone;
// EC001 End
        CS463_HL_API reader = new CS463_HL_API();

        public frmOperationProfile()
        {
            InitializeComponent();
// EC001 Begin
            this.StartPosition = FormStartPosition.CenterScreen;

            for (int i = 1; i <= 16; i++)
            {
                antennaChk[i - 1] = groupBox1.Controls["chkAnt" + i] as CheckBox;
                txPower[i - 1] = groupBox1.Controls["tbTxPwrAnt" + i] as TextBox;
                dwellTime[i - 1] = groupBox1.Controls["tbDTAnt" + i] as TextBox;
            }

            cbTarget.Items.Clear();
            cbTarget.Items.AddRange(new object[] {"A", "B", "A/B Toggle"});
            cbTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            nUDRetry.Minimum = 0;
            nUDRetry.Maximum = 255;
            cbQueryAlgorithm.Items.Clear();
            cbQueryAlgorithm.Items.AddRange(new object[] {"Fixed Q", "Dynamic Q"});
            cbQueryAlgorithm.DropDownStyle = ComboBoxStyle.DropDownList;
            cbQueryAlgorithm.SelectedIndex = 1;
            cbTagModel.Items.Clear();
            cbTagModel.Items.AddRange(new object[] {"Any", "Magus-S2", "Magus-S3"});
            cbTagModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTagModel.SelectedIndex = 0;
            string[] banks =
            {
                "Security (Bank 0)",
                "EPC (Bank 1)",
                "TID (Bank 2)",
                "User (Bank 3)"
            };
            cbExtraBank1.Items.Clear();
            cbExtraBank2.Items.Clear();
            cbExtraBank1.Items.AddRange(banks);
            cbExtraBank2.Items.AddRange(banks);
            cbExtraBank1.DropDownStyle = ComboBoxStyle.DropDownList;
            cbExtraBank2.DropDownStyle = ComboBoxStyle.DropDownList;
            cbExtraBank1.SelectedIndex = -1;
            cbExtraBank2.SelectedIndex = -1;
            nUDOffsetBank1.Minimum = nUDOffsetBank2.Minimum = 0;
            nUDOffsetBank1.Maximum = nUDOffsetBank2.Maximum = 65535;
            nUDWordCntBank1.Minimum = nUDWordCntBank2.Minimum = 0;
            nUDWordCntBank1.Maximum = nUDWordCntBank2.Maximum = 65535;
            nUDOffsetBank1.Value = nUDOffsetBank2.Value = 1;
            nUDWordCntBank1.Value = nUDWordCntBank2.Value = 1;
            chkExtraBank1.Checked = false;
            chkExtraBank2.Checked = false;
            cbExtraBank1.Enabled = nUDOffsetBank1.Enabled = nUDWordCntBank1.Enabled = true;
            cbExtraBank2.Enabled = nUDOffsetBank2.Enabled = nUDWordCntBank2.Enabled = true;
// EC001 End
            loadUserSettings();
        }
// EC001 Begin
        public frmOperationProfile(string readerModel) : this()
        {
            selectedReaderModel = readerModel;
            reader.SetReaderModel(selectedReaderModel);
            LoadModulationProfiles();
            cbProfileID.SelectedIndexChanged += cbProfileID_SelectedIndexChanged;
        }

        private void LoadModulationProfiles()
        {
            cbModProfile.Items.Clear();
        
            if (selectedReaderModel == "CS203X" || selectedReaderModel == "CS463" || selectedReaderModel == "CS468XJ")
            {
                /* This was done wrong */
                // for (int i = 0; i < 4; i++)
                // {
                //    cbModProfile.Items.Add("Profile" + i);
                // }
                /* Should be done in the following way */
                cbModProfile.Items.Add("0. Multipath Interference Resistance");
                cbModProfile.Items.Add("1. Range/Dense Reader");
                cbModProfile.Items.Add("2. Range/Throughput/Dense Reader");
                cbModProfile.Items.Add("3. Max Throughput");
            }
            else if (selectedReaderModel == "CS203XL")
            {
                foreach (string mode in readerModes)
                {
                    cbModProfile.Items.Add(mode);
                }
            }
/*
            else if (selectedReaderModel == "CS468XJ")
            {
                // Supported profiles to be confirmed.
            }
*/
            this.Text += " - [" + new Uri(reader.getURI()).Host + "] (" + selectedReaderModel + ")";
        }
// EC001 End
        private void loadUserSettings()
        {
                reader.login_name = (string)Application.UserAppDataRegistry.GetValue("LoginName", "root");
                reader.login_password = (string)Application.UserAppDataRegistry.GetValue("LoginPassword", "csl");
                reader.http_timeout = (int)Application.UserAppDataRegistry.GetValue("HttpTimeout", 30000);
                reader.setURI((string)Application.UserAppDataRegistry.GetValue("URI", "http://192.168.25.208/"));
                reader.api_log_level = reader.LogLevel((string)Application.UserAppDataRegistry.GetValue("LogLevel", "Info"));
        }
// EC001 Begin
        private void BuildPreFilterCheckBoxes()
        {
            flpPreFilters.SuspendLayout();
        
            try
            {
                flpPreFilters.Controls.Clear();
        
                // First checkbox: None
                chkPreFilterNone = new CheckBox();
                chkPreFilterNone.Name = "chkPreFilterNone";
                chkPreFilterNone.Text = "None";
                chkPreFilterNone.AutoSize = true;
                chkPreFilterNone.Checked = true;
                chkPreFilterNone.CheckedChanged += PreFilter_CheckedChanged;
        
                flpPreFilters.Controls.Add(chkPreFilterNone);
        
                // One checkbox for each defined PRE_FILTER
                for (int i = 0; i < preFilters.Count; i++)
                {
                    CheckBox chk = new CheckBox();
        
                    chk.Name = "chkPreFilter" + i;
                    chk.Text = preFilters[i];
                    chk.Tag = preFilters[i];
                    chk.AutoSize = true;
                    chk.Checked = false;
                    chk.CheckedChanged += PreFilter_CheckedChanged;
        
                    flpPreFilters.Controls.Add(chk);
                }
            }
            finally
            {
                flpPreFilters.ResumeLayout();
            }
        }

        private void PreFilter_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox changed = sender as CheckBox;
        
            if (changed != null)
            {
                if (changed == chkPreFilterNone && changed.Checked)
                {
                    foreach (Control control in flpPreFilters.Controls)
                    {
                        CheckBox chk = control as CheckBox;
        
                        if (chk != null && chk != chkPreFilterNone)
                            chk.Checked = false;
                    }
                }
                else if (changed != chkPreFilterNone)
                {
                    int selectedCount = 0;
        
                    foreach (Control control in flpPreFilters.Controls)
                    {
                        CheckBox chk = control as CheckBox;
        
                        if (chk != null && chk != chkPreFilterNone && chk.Checked)
                        {
                            selectedCount++;
                        }
                    }
        
                    if (selectedCount > 7)
                    {
                        changed.Checked = false;
                        MessageBox.Show("Maximum 7 Pre-Filters are allowed.", "Pre-Filter", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        chkPreFilterNone.Checked = (selectedCount == 0);
                    }
                }
            }
        }

        private void BuildPostFilterComboBox()
        {
            cbPostFilter.Items.Clear();
            cbPostFilter.Items.Add("None");
        
            if (postFilters != null)
            {
                foreach (string id in postFilters)
                {
                    cbPostFilter.Items.Add(id);
                }
            }
        
            cbPostFilter.SelectedIndex = 0;
        }
// EC001 End
        private void OperationProfile_Load(object sender, EventArgs e)
        {
            this.btnRefresh.PerformClick();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            string[] sCapMode = new string[] {"Window Mode"};

            if (reader.connect() == false)
            {
                MessageBox.Show(String.Format("Cannot connect to reader.\n ({0})", reader.error_msg), "Get Operation Profile", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            System.Collections.ArrayList list = reader.getOperProfile();
            if (list == null)
            {
                cbProfileID.Items.Clear();
                cbSession.SelectedIndex = 0;
                cbModProfile.SelectedIndex = 0;
                cbCapMode.SelectedIndex = 0;
                cbSession.SelectedIndex = 0;
                chkAnt1.Checked = false;
                chkAnt2.Checked = false;
                chkAnt3.Checked = false;
                chkAnt4.Checked = false;
                numPopEst.Value = 64;
                // numTxPower.Value = 30;
                numWindowTime.Value = 5000;
                chkEnable.Checked = false;
                cbTrigger.SelectedIndex = 0;
                return;
            }
// EC001 Begin
            List<string>[] filters = reader.listTagFilter();
            
            if (filters != null)
            {
                preFilters = filters[0];
                postFilters = filters[1];
                BuildPreFilterCheckBoxes();
                BuildPostFilterComboBox();
                /* Debug only
                StringBuilder sb = new StringBuilder();
                
                sb.AppendLine("PRE-FILTER (" + preFilters.Count + "):");
                foreach (string id in preFilters)
                    sb.AppendLine("  " + id);
                
                sb.AppendLine();
                sb.AppendLine("POST-FILTER (" + postFilters.Count + "):");
                foreach (string id in postFilters)
                    sb.AppendLine("  " + id);
                
                MessageBox.Show(sb.ToString(), "listTagFilter() Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                */
            }
            else
            {
                MessageBox.Show("Cannot retrieve Tag Filters.\n" + reader.error_msg, "List Tag Filter", MessageBoxButtons.OK, MessageBoxIcon.Error);
                reader.logout();
                return;
            }

            chkReconfigAntennaPortError.Checked = false;
            nUDRetryErrorAntennaPortTime.Value = 0;

            operationProfiles = list;
            cbProfileID.Items.Clear();
            
            foreach (OPERATION_PROFILE profile in operationProfiles)
            {
                cbProfileID.Items.Add(profile.profile_id);
            }
            
            if (cbProfileID.Items.Count > 0)
            {
                cbProfileID.SelectedIndexChanged -= cbProfileID_SelectedIndexChanged;

                try
                {
                    cbProfileID.SelectedIndex = 0;
                }
                finally
                {
                    cbProfileID.SelectedIndexChanged += cbProfileID_SelectedIndexChanged;
                }

				cbProfileID_SelectedIndexChanged(cbProfileID, EventArgs.Empty);
            }
/*
            //Add profile id to combobox.
            cbProfileID.Items.Clear();
            foreach (OPERATION_PROFILE profile in list)
            {
                cbProfileID.Items.Add(profile.profile_id);
            }

            OPERATION_PROFILE op = (OPERATION_PROFILE) list[0];

            cbProfileID.Text = op.profile_id;
            chkEnable.Checked = op.profile_enable;
            cbSession.SelectedIndex = op.session_no-1;
            cbModProfile.Text = op.modulation_profile;
            cbCapMode.Text = op.capture_mode;
            numPopEst.Value = op.population;
            numTxPower.Value = decimal.Parse(op.transmit_power);
            numWindowTime.Value = op.window_time;
            chkAnt1.Text = String.Format("Antenna1: {0}", op.ant1_name);
            chkAnt2.Text = String.Format("Antenna2: {0}", op.ant2_name);
            chkAnt3.Text = String.Format("Antenna3: {0}", op.ant3_name);
            chkAnt4.Text = String.Format("Antenna4: {0}", op.ant4_name);
            chkAnt1.Checked = op.ant1_enable;
            chkAnt2.Checked = op.ant2_enable;
            chkAnt3.Checked = op.ant3_enable;
            chkAnt4.Checked = op.ant4_enable;
            cbTrigger.Text = op.trigger;
*/
// EC001 End
            reader.logout();
        }
// EC001 Begin
        private void cbProfileID_SelectedIndexChanged(object sender, EventArgs e)
        {
            int curPort = 0; 
            int firstPort = reader.getFirstAntennaPort();
            int lastPort = reader.getLastAntennaPort();
            double maxTxPower = reader.getMaxTxPower();
            double defaultTxPower = reader.getDefaultTxPower();
            System.Diagnostics.Debug.WriteLine($"Model={selectedReaderModel}, First={firstPort}, Last={lastPort}");

            if (operationProfiles != null && cbProfileID.SelectedIndex >= 0 && cbProfileID.SelectedIndex < operationProfiles.Count)
            {
				OPERATION_PROFILE op = (OPERATION_PROFILE)operationProfiles[cbProfileID.SelectedIndex];
                cbProfileID.Text = op.profile_id;
                /* No such setting intended for an operation profile */
                chkEnable.Checked = false;
                chkEnable.Enabled = false;

                if (op.session_no >= 0 && op.session_no < cbSession.Items.Count)
				{
					cbSession.SelectedIndex = op.session_no;
				}
				else
				{
					cbSession.SelectedIndex = -1;
				}
// EC001 Begin
                if (op.target >= 0 && op.target < cbTarget.Items.Count)
				{
					cbTarget.SelectedIndex = op.target;
				}
				else
				{
					cbTarget.SelectedIndex = -1;
				}

				nUDRetry.Value = Math.Max(nUDRetry.Minimum, Math.Min(nUDRetry.Maximum, op.retry));
				chkTagFocus.Checked = op.tagFocus;
				chkFastID.Checked = op.fastId;

				int queryIndex = op.queryAlgorithm == "FixedQ" ? 0 : 1;

                if (queryIndex >= 0 && queryIndex < cbQueryAlgorithm.Items.Count)
				{
					cbQueryAlgorithm.SelectedIndex = queryIndex;
				}
				else
				{
					cbQueryAlgorithm.SelectedIndex = -1;
				}

				numPopEst.Value = Math.Max(numPopEst.Minimum, Math.Min(numPopEst.Maximum, op.population));

				switch (op.tagModel)
				{
					case "Magus-S2":
						cbTagModel.SelectedIndex = 1;
						break;
					case "Magus-S3":
						cbTagModel.SelectedIndex = 2;
						break;
					default:
						cbTagModel.SelectedIndex = 0;
						break;
				}

				System.Diagnostics.Debug.WriteLine($"Bank1={op.extraBank1}, Offset1={op.offsetBank1}, Count1={op.wordCntBank1}, Enabled1={op.extraBank1Enabled}");
				System.Diagnostics.Debug.WriteLine($"Bank2={op.extraBank2}, Offset2={op.offsetBank2}, Count2={op.wordCntBank2}, Enabled2={op.extraBank2Enabled}");
				// First Extra Bank
				cbExtraBank1.SelectedIndex = int.TryParse(op.extraBank1?.Replace("Bank", ""), out int bank1) && bank1 >= 0 && bank1 <= 3 ? bank1 : 0;
				nUDOffsetBank1.Value = Math.Max(nUDOffsetBank1.Minimum, Math.Min(nUDOffsetBank1.Maximum, op.offsetBank1));
				nUDWordCntBank1.Value = Math.Max(nUDWordCntBank1.Minimum, Math.Min(nUDWordCntBank1.Maximum, op.wordCntBank1));
				// Second Extra Bank
				cbExtraBank2.SelectedIndex = int.TryParse(op.extraBank2?.Replace("Bank", ""), out int bank2) && bank2 >= 0 && bank2 <= 3 ? bank2 : 0;
				nUDOffsetBank2.Value = Math.Max(nUDOffsetBank2.Minimum, Math.Min(nUDOffsetBank2.Maximum, op.offsetBank2));
				nUDWordCntBank2.Value = Math.Max(nUDWordCntBank2.Minimum, Math.Min(nUDWordCntBank2.Maximum, op.wordCntBank2));
				// Checkbox states
				chkExtraBank1.Checked = op.extraBank1Enabled;
				chkExtraBank2.Checked = op.extraBank2Enabled;
// EC001 End
                if (op.link_profile >= 0 && op.link_profile < cbModProfile.Items.Count)
                {
                    cbModProfile.SelectedIndex = op.link_profile;
                }
                else
                {
                    cbModProfile.SelectedIndex = -1;
                }

                cbCapMode.Text = op.capture_mode;
                numPopEst.Value = op.population;
                // numTxPower.Value = decimal.Parse(op.transmit_power);
                nUDReflectedPwrThd.Value = op.reflectedPowerThreshold;
                numWindowTime.Value = op.window_time;
                chkAnt1.Text = String.Format("Antenna1: {0}", op.ant1_name);
                chkAnt2.Text = String.Format("Antenna2: {0}", op.ant2_name);
                chkAnt3.Text = String.Format("Antenna3: {0}", op.ant3_name);
                chkAnt4.Text = String.Format("Antenna4: {0}", op.ant4_name);
                switch (selectedReaderModel)
                {
                    case "CS203XL":
                        antennaChk[0].Text = antennaChk[0].Text.Replace(":", " (External):");
                        antennaChk[1].Text = antennaChk[1].Text.Replace(":", " (Internal):");
                        break;
                    case "CS203X":
                        antennaChk[2].Text = antennaChk[2].Text.Replace(":", " (External):");
                        antennaChk[3].Text = antennaChk[3].Text.Replace(":", " (Internal):");
                        break;
                }
                chkAnt1.Checked = op.ant1_enable;
                chkAnt2.Checked = op.ant2_enable;
                chkAnt3.Checked = op.ant3_enable;
                chkAnt4.Checked = op.ant4_enable;
/*
                for (int i = 0; i < 16; i++)
                {
                    if (txPower[i] != null)
                        txPower[i].Text = op.antennaPower[i] ?? "";
                
                    if (dwellTime[i] != null)
                        dwellTime[i].Text = op.antennaDwell[i] ?? "";
                }
*/
                for (int i = 0; i < 16; i++)
                {
                    curPort = i + 1;
                    bool supported = (curPort >= firstPort && curPort <= lastPort);
                
                    // Antenna checkbox
                    if (antennaChk[i] != null)
					{
                        antennaChk[i].Enabled = supported;
					}
                
                    // Tx Power textbox
                    if (txPower[i] != null)
                    {
                        txPower[i].Enabled = supported;
                
                        if (supported)
                        {
                            double power;
                
                            if (!double.TryParse(op.antennaPower[i], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out power) || power < 0 || power > maxTxPower)
                            {
                                power = defaultTxPower;
                            }
                
                            txPower[i].Text = power.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            txPower[i].Clear();
                        }
                    }
                
                    // Dwell textbox
                    if (dwellTime[i] != null)
                    {
                        dwellTime[i].Enabled = supported;
                
                        if (supported)
                        {
                            int dwell;
                
                            if (op.antennaDwell == null || i >= op.antennaDwell.Length || op.antennaDwell[i] == null)
                            {
                                dwell = 1000;
                            }
                            else if (!int.TryParse(op.antennaDwell[i], out dwell) || dwell < 0)
                            {
                                dwell = 2000;
                            }
                
                            dwellTime[i].Text = dwell.ToString();
                        }
                        else
                        {
                            dwellTime[i].Clear();
                        }
                    }
                }

                chkNonContinuousInventory.Checked = op.nonContinuousInventory;
                cbTrigger.Text = op.trigger;
 
                // Restore Pre-Filters
                flpPreFilters.SuspendLayout();
                
                try
                {
                    // Temporarily disconnect events during bulk updates
                    foreach (Control control in flpPreFilters.Controls)
                    {
                        CheckBox chk = control as CheckBox;
                
                        if (chk != null)
                            chk.CheckedChanged -= PreFilter_CheckedChanged;
                    }
                
                    int selectedCount = 0;
                
                    foreach (Control control in flpPreFilters.Controls)
                    {
                        CheckBox chk = control as CheckBox;
                
                        if (chk != null && chk != chkPreFilterNone)
                        {
                            string id = chk.Tag as string;
                
                            chk.Checked = op.preFilters != null && op.preFilters.Contains(id);
                
                            if (chk.Checked)
                                selectedCount++;
                        }
                    }
                
                    chkPreFilterNone.Checked = (selectedCount == 0);
                }
                finally
                {
                    foreach (Control control in flpPreFilters.Controls)
                    {
                        CheckBox chk = control as CheckBox;
                
                        if (chk != null)
                            chk.CheckedChanged += PreFilter_CheckedChanged;
                    }
                
                    flpPreFilters.ResumeLayout();
                }
                
                // Restore Post-Filter
                int postIndex = cbPostFilter.Items.IndexOf(op.postFilter);
                cbPostFilter.SelectedIndex = postIndex > 0 ? postIndex : 0;

                chkReconfigAntennaPortError.Checked = op.reconfigAntennaPortError;
                nUDRetryErrorAntennaPortTime.Value = Math.Min(nUDRetryErrorAntennaPortTime.Maximum, Math.Max(nUDRetryErrorAntennaPortTime.Minimum, op.retryErrorAntennaPortTime));
           }
        }
// EC001 End
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (reader.connect() == false)
            {
                MessageBox.Show(String.Format("Cannot connect to reader.\n ({0})", reader.error_msg), "Get Operation Profile", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            OPERATION_PROFILE profile = new OPERATION_PROFILE();

            profile.profile_id = cbProfileID.Text;
            profile.profile_enable = chkEnable.Checked;
// EC001 Begin
            // profile.modulation_profile = cbModProfile.Text;
            profile.modulation_profile = ((OPERATION_PROFILE)operationProfiles[cbProfileID.SelectedIndex]).modulation_profile;
            profile.link_profile = cbModProfile.SelectedIndex;
// EC001 End
            profile.population = (int) numPopEst.Value;
// EC001 Begin
            // profile.session_no = cbSession.SelectedIndex+1;
            profile.session_no = cbSession.SelectedIndex;
            profile.target = cbTarget.SelectedIndex;
            profile.retry = (int)nUDRetry.Value;
            profile.tagFocus = chkTagFocus.Checked;
            profile.fastId = chkFastID.Checked;
            profile.queryAlgorithm = cbQueryAlgorithm.SelectedIndex == 0 ? "FixedQ" : "DynamicQ";

            switch (cbTagModel.SelectedIndex)
            {
            	case 1:
	            	profile.tagModel = "Magus-S2";
	            	break;
            	case 2:
	            	profile.tagModel = "Magus-S3";
	            	break;
            	default:
	            	profile.tagModel = "Any";
	            	break;
            }

            profile.extraBank1Enabled = chkExtraBank1.Checked;
            profile.extraBank1 = chkExtraBank1.Checked && cbExtraBank1.SelectedIndex >= 0 ? "Bank" + cbExtraBank1.SelectedIndex : null;
            profile.offsetBank1 = (int)nUDOffsetBank1.Value;
            profile.wordCntBank1 = (int)nUDWordCntBank1.Value;
            profile.extraBank2Enabled = chkExtraBank2.Checked;
            profile.extraBank2 = chkExtraBank2.Checked && cbExtraBank2.SelectedIndex >= 0 ? "Bank" + cbExtraBank2.SelectedIndex : null;
            profile.offsetBank2 = (int)nUDOffsetBank2.Value;
            profile.wordCntBank2 = (int)nUDWordCntBank2.Value;
            profile.reflectedPowerThreshold = nUDReflectedPwrThd.Value;
// EC001 End
            // profile.transmit_power = numTxPower.Value.ToString();
            profile.window_time = (int) numWindowTime.Value;
            profile.capture_mode = cbCapMode.Text;
            profile.ant1_enable = chkAnt1.Checked;
            profile.ant2_enable = chkAnt2.Checked;
            profile.ant3_enable = chkAnt3.Checked;
            profile.ant4_enable = chkAnt4.Checked;
            profile.trigger = cbTrigger.Text;
// EC001 Begin
            profile.preFilters = new List<string>();
            
            foreach (Control control in flpPreFilters.Controls)
            {
                CheckBox chk = control as CheckBox;
            
                if (chk != null && chk != chkPreFilterNone && chk.Checked)
                {
                    profile.preFilters.Add(chk.Tag.ToString());
                }
            }

            profile.postFilter = cbPostFilter.SelectedIndex > 0 ? cbPostFilter.SelectedItem.ToString() : "";

            profile.reconfigAntennaPortError = chkReconfigAntennaPortError.Checked;
            profile.retryErrorAntennaPortTime = Decimal.ToInt32(nUDRetryErrorAntennaPortTime.Value);
// EC001 End
            if (reader.setOperProfile(profile))
            {
                this.btnRefresh.PerformClick();
                MessageBox.Show("Profile updated.", "Set Operation Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(String.Format("Cannot update profile.\n ({0})", reader.error_msg), "Set Operation Profile", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            this.btnRefresh.PerformClick();
        }
/*
        private void numTxPower_ValueChanged(object sender, EventArgs e)
        {
            double value = (double) numTxPower.Value;

            double i = (double)((int)value);
            double d = value - (double)i;

            if ((d == 0) || (d==0.25) || (d==0.5) || (d==0.75))
            {
                return;
            }
            else if (d <= 0.25)
            {
                value = i + 0.25;
            }
            else if (d <= 0.5)
            {
                value = i + 0.5;
            }
            else if (d <= 0.75)
            {
                value = i + 0.75;
            }
            else
            {
                value = i + 1.0;
            }
            numTxPower.Value = (decimal)value;
        }
*/
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbTrigger_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTrigger.SelectedIndex == 0)
            {
                numWindowTime.Enabled = true;
            }
            else
            {
                numWindowTime.Enabled = false;
            }
        }
// EC001 Begin
        private void chkTagFocus_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTagFocus.Checked)
            {
            	cbSession.SelectedIndex = 1;	// S1
            	cbTarget.SelectedIndex = 0;		// A
            }
            
            cbSession.Enabled = !chkTagFocus.Checked;
            cbTarget.Enabled = !chkTagFocus.Checked;
        }

        private void numPopEst_ValueChanged(object sender, EventArgs e)
        {
            int p = (int)numPopEst.Value;
            int q = p == 0 ? 0 : (int)(Math.Log(p * 2.0) / Math.Log(2.0));
            lblQValue.Text = $"Q = {q}";
        }

        private void chkExtraBank1_CheckedChanged(object sender, EventArgs e)
        {
            cbExtraBank1.Enabled = chkExtraBank1.Checked;
            nUDOffsetBank1.Enabled = chkExtraBank1.Checked;
            nUDWordCntBank1.Enabled = chkExtraBank1.Checked;
        }

        private void chkExtraBank2_CheckedChanged(object sender, EventArgs e)
        {
            cbExtraBank2.Enabled = chkExtraBank2.Checked;
            nUDOffsetBank2.Enabled = chkExtraBank2.Checked;
            nUDWordCntBank2.Enabled = chkExtraBank2.Checked;
        }
        // EC001 End
    }
}