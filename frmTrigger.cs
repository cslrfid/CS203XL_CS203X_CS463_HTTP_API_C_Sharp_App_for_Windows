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
    public partial class frmTrigger : Form
    {
// EC001 Begin
        private string selectedReaderModel = "";
		private CheckBox[] antennaChk = new CheckBox[16];
// EC001 End
        System.Collections.ArrayList list;

        CS463_HL_API reader = new CS463_HL_API();

        public frmTrigger()
        {
            InitializeComponent();
// EC001 Begin
            for (int i = 1; i <= 16; i++)
            {
                antennaChk[i - 1] = gAntenna.Controls["chkAnt" + i] as CheckBox;
            }
// EC001 End 
            loadUserSettings();
        }

// EC001 Begin
        public frmTrigger(string readerModel) : this()
        {
            selectedReaderModel = readerModel;
            reader.SetReaderModel(selectedReaderModel);
            this.Text += " - [" + new Uri(reader.getURI()).Host + "] (" + readerModel + ")";
        }
// EC001 End 

        private void frmTrigger_Load(object sender, EventArgs e)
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
// EC001 Begin
            /*
            if (reader.connect() == false)
            {
                MessageBox.Show(String.Format("Cannot connect to reader.\n ({0})", reader.error_msg), "Get Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            list = reader.listTriggeringLogic();
// EC001 Begin
            comboBox1.Items.Clear();
            
            System.Collections.ArrayList tagGroups = reader.listTagGroup();
            
            if (tagGroups != null)
            {
            	foreach (string groupid in tagGroups)
            	{
            		comboBox1.Items.Add(groupid);
            	}
            }
// EC001 End
            cbID.Items.Clear();
// EC001 Begin
            // if (list == null)
            if (list == null || list.Count == 0)
// EC001 End
            {
                cbID.Text = "";
                txtDesc.Text = "";
                cbMode.SelectedIndex = 0;
// EC001 Begin
                // chkAnt1.Checked = false;
                // chkAnt2.Checked = false;
                // chkAnt3.Checked = false;
                // chkAnt4.Checked = false;
                for (int i = 0; i < 16; i++)
                {
                	antennaChk[i].Checked = false;
                }
// EC001 End
            }
// EC001 Begin
            // if (list == null)
            if (list == null || list.Count == 0)
// EC001 End
            {
                reader.logout();
                return;
            }

            foreach (TRIGGER_INFO i in list)
            {
                cbID.Items.Add(i.id);
            }

            TRIGGER_INFO info = (TRIGGER_INFO) list[0];

            cbID.Text = info.id;
            txtDesc.Text = info.desc;
// EC001 Begin
            // cbMode.Text = info.mode;
            // cbMode.SelectedIndex = cbMode.FindStringExact(info.mode == "Specified Time Span elapsed" ? "Specified Time Span elapsed from start of Inventory" : info.mode);
            cbMode.SelectedIndex = GetTriggerModeIndex(info.mode);
            cbMode_SelectedIndexChanged(cbMode, EventArgs.Empty);
// EC001 End

            if (cbMode.SelectedIndex != 1)
            {
                if (info.capture_point.Contains("1"))
                    chkAnt1.Checked = true;
                else
                    chkAnt1.Checked = false;

                if (info.capture_point.Contains("2"))
                    chkAnt2.Checked = true;
                else
                    chkAnt2.Checked = false;

                if (info.capture_point.Contains("3"))
                    chkAnt3.Checked = true;
                else
                    chkAnt3.Checked = false;

                if (info.capture_point.Contains("4"))
                    chkAnt4.Checked = true;
                else
                    chkAnt4.Checked = false;
            }

            if (cbMode.SelectedIndex == 1)
            {
                try
                {
                    string temp = null;

                    if (info.logic.StartsWith("sensor", StringComparison.OrdinalIgnoreCase))
                    {
                        temp = info.logic.Substring(8, 1);
// EC001 Begin
                        // cbLevel.SelectedIndex = int.Parse(temp);
                        if (temp == "0")
						{
							rbLevelLow.Checked = true;
						}
						else if (temp == "1")
						{
							rbLevelHigh.Checked = true;
						}
						else
						{
							rbLevelLow.Checked = false;
							rbLevelHigh.Checked = false;
						}
// EC001 End
                        temp = info.logic.Substring(6, 1);
                        cbSensor.SelectedIndex = int.Parse(temp) - 1;
                    }
                }
                catch
                {
                    cbSensor.SelectedIndex = -1;
// EC001 Begin
                    // cbLevel.SelectedIndex = -1;
                    rbLevelHigh.Checked = false;
                    rbLevelLow.Checked = false;
// EC001 End
                }
            }
            
            if (cbMode.SelectedIndex == 2)
            {
                try
                {
// EC001 Begin
                    // numTimeout.Value = decimal.Parse(info.logic);
                    nUDTimeSpan.Value = decimal.Parse(info.logic);
// EC001 End
                 }
                catch
                {
// EC001 Begin
                    // numTimeout.Value = 30;
                    nUDTimeSpan.Value = 30;
// EC001 End
                 }
            }

            int firstPort = reader.getFirstAntennaPort();
            int lastPort = reader.getLastAntennaPort();
            int curPort = 0;
            
            for (int i = 0; i < 16; i++)
            {
                curPort = i + 1;
                bool supported = curPort >= firstPort && curPort <= lastPort;
                antennaChk[i].Enabled = supported;
                antennaChk[i].Checked = false;
            }
            
            if (cbMode.SelectedIndex != 1)
            {
                // Existing four-port decoding, pending API verification
                // of the capture_point format for ports 10–16.
                for (int i = 0; i < 4; i++)
                {
                    antennaChk[i].Checked = antennaChk[i].Enabled && info.capture_point != null && info.capture_point.Contains((i + 1).ToString());
                }
            }
// EC001 End
            reader.logout();
            */
            string previousID = cbID.Text;
            bool connected = reader.connect();
         
            if (connected)
            {
                try
                {
                    list = reader.listTriggeringLogic();
                    System.Collections.ArrayList tagGroups = reader.listTagGroup();
                    comboBox1.Items.Clear();
         
                    if (tagGroups != null)
                    {
                        foreach (string groupid in tagGroups)
                        {
                            comboBox1.Items.Add(groupid);
                        }
                    }
                }
                finally
                {
                    reader.logout();
                }
         
                cbID.Items.Clear();
         
                int firstPort = reader.getFirstAntennaPort();
                int lastPort = reader.getLastAntennaPort();
         
                for (int i = 0; i < 16; i++)
                {
                    int port = i + 1;
                    antennaChk[i].Enabled = port >= firstPort && port <= lastPort;
                    antennaChk[i].Checked = false;
                }
         
                if (list != null && list.Count > 0)
                {
                    foreach (TRIGGER_INFO info in list)
                    {
                        cbID.Items.Add(info.id);
                    }
         
                    int index = cbID.FindStringExact(previousID);
         
                    if (index < 0)
                    {
                        index = 0;
                    }
         
                    cbID.SelectedIndex = index;
                    cbID_SelectionChangeCommitted(cbID, EventArgs.Empty);
                }
                else
                {
                    cbID.SelectedIndex = -1;
                    cbID.Text = "";
                    txtDesc.Text = "";
                    cbMode.SelectedIndex = -1;
         
                    cbSensor.SelectedIndex = -1;
                    rbLevelHigh.Checked = false;
                    rbLevelLow.Checked = false;
                    cbStateMode.SelectedIndex = -1;
         
                    comboBox1.SelectedIndex = -1;
                    comboBox2.SelectedIndex = -1;
                    comboBox2.Text = "";
         
                    nUDTimeSpan.Value = nUDTimeSpan.Minimum;
                    nUDRSSIThd.Value = 0;
                    nUDMoistureThd.Value = nUDMoistureThd.Minimum;
                    nUDTempThd.Value = nUDTempThd.Minimum;
         
                    lblModeDescription.Text = "";
                }
            }
            else
            {
                MessageBox.Show("Cannot connect to reader.\n" + reader.error_msg, "Get Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
// EC001 End
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
// EC001 Begin
            /*
            if (cbID.Text == "")
                return;

            if (reader.connect() == false)
            {
                MessageBox.Show(String.Format("Cannot connect to reader.\n ({0})", reader.error_msg), "Set Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            */

            //if (cbID.SelectedIndex > -1)
            //{
            //    reader.delTriggeringLogic(cbID.Text);
            //}
            string validationError = "";
            bool connected = false;
            bool connectionAttempted = false;
            bool updateSucceeded = false;

            // 1. Validate user input
            if (string.IsNullOrWhiteSpace(cbID.Text))
            {
                validationError = "Please enter a Trigger ID.";
            }
            else if (cbMode.SelectedIndex < 0)
            {
                validationError = "Please select a Trigger Mode.";
            }
            else if (cbMode.SelectedIndex == 1)
            {
                if (cbSensor.SelectedIndex < 0)
                    validationError = "Please select an input sensor.";
                else if (!rbLevelHigh.Checked && !rbLevelLow.Checked)
                    validationError = "Please select High or Low.";
                else if (cbStateMode.SelectedIndex < 0)
                    validationError = "Please select a sensor state mode.";
            }

            if (validationError != "")
            {
                MessageBox.Show(validationError, "Update Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    // 2. Verify reader connection before proceeding
                    connectionAttempted = true;
                    connected = reader.connect();
        
                    if (!connected)
                    {
                        MessageBox.Show(String.Format("Cannot connect to reader.\n({0})", reader.error_msg), "Update Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        // 3. Construct trigger information
// EC001 End
                        TRIGGER_INFO info = new TRIGGER_INFO();
// EC001 Begin
                        // info.id = cbID.Text;
                        info.id = cbID.Text.Trim();
                        info.desc = txtDesc.Text;

                        // info.mode = cbMode.Text;
                        switch (cbMode.SelectedIndex)
                        {
                            case 2:
                                info.mode = "No Tag Read in Specified Time Span";
                                break;
                            case 4:
                                info.mode = "Tag Group Filtering";
                                break;
                            case 11:
                                info.mode = "Specified Time Span elapsed";
                                break;
                            default:
                                info.mode = cbMode.Text;
                                break;
                        }
// EC001 End
                        info.capture_point = "";
                        info.logic = "";

                        // 4. Antenna capture points
                        if (cbMode.SelectedIndex != 1)
                        {
// EC001 Begin
                            /*
                            if (chkAnt1.Checked)
                                info.capture_point += "1";
                            if (chkAnt2.Checked)
                                info.capture_point += "2";
                            if (chkAnt3.Checked)
                                info.capture_point += "3";
                            if (chkAnt4.Checked)
                                info.capture_point += "4";
                            */
                            for (int i = 0; i < antennaChk.Length; i++)
                            {
                                if (antennaChk[i].Enabled && antennaChk[i].Checked)
                                {
                                    if (info.capture_point.Length > 0)
                                        info.capture_point += ",";
                        
                                    info.capture_point += (i + 1).ToString();
                                }
                            }
// EC001 End
                        }

                        // 5. Sensor trigger
                        if (cbMode.SelectedIndex == 1)
                        {
// EC001 Begin
                            // info.logic = String.Format("Sensor{0}:{1}", cbSensor.SelectedIndex + 1, cbLevel.SelectedIndex);
                            info.logic = String.Format("Sensor{0}:{1}", cbSensor.SelectedIndex + 1, rbLevelLow.Checked ? 0 : 1);
                            info.state_mode = cbStateMode.SelectedIndex == 0 ? "LEVEL" : "CHANGE";
// EC001 End
                        }
                        
// EC001 Begin
                        // 6. Trigger logic according to selected mode
                        // if (cbMode.SelectedIndex == 2)
                        switch (cbMode.SelectedIndex)
                        {
                            case 2:
                            case 3:
                            case 11:
                                // info.logic = numTimeout.Value.ToString();
                                info.logic = nUDTimeSpan.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                                break;
                            case 4:
                                info.logic = comboBox1.Text;
                                break;
                            case 5:
                                info.logic = comboBox2.Text;
                                break;
                            case 6:
                                info.logic = nUDRSSIThd.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                                break;
                            case 7:
                            case 8:
                                info.logic = nUDMoistureThd.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                                break;
                            case 9:
                            case 10:
                                info.logic = nUDTempThd.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                                break;
// EC001 End
                        }

// EC001 Begin
                        // 7. Add or modify trigger
                        bool modifyExisting = false;

                        // if (cbID.SelectedIndex > -1)
                        if (cbID.SelectedIndex >= 0)
                        {
                            /*
                            if (reader.modTriggeringLogic(info))
                            {
                                MessageBox.Show("Trigger Modified.", "Modify Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show(String.Format("Fail to modify Trigger.\n ({0})", reader.error_msg), "Modify Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            */
                            string selectedID = cbID.Items[cbID.SelectedIndex].ToString();
                            modifyExisting = String.Equals(info.id, selectedID, StringComparison.Ordinal);
                        }
                        // else

                        if (modifyExisting)
                        {
                            /*            
                            if (reader.addTriggeringLogic(info))
                            {
                                MessageBox.Show("Trigger Updated.", "Set Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show(String.Format("Fail to update Trigger.\n ({0})", reader.error_msg), "Set Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            */
                            updateSucceeded = reader.modTriggeringLogic(info);
						}
						else
						{
                            updateSucceeded = reader.addTriggeringLogic(info);
// EC001 End
                        }
// EC001 Begin
                        // 8. Report result
                        if (updateSucceeded)
                        {
                            MessageBox.Show("Trigger updated successfully.", "Update Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(String.Format("Failed to update trigger.\n({0})", reader.error_msg),"Update Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Trigger update exception:\n" + ex.Message, "Update Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    // 9. Attempt cleanup even if connect() threw
                    // after partially establishing a session.
                    if (connectionAttempted)
                    {
                        try
                        {
                            reader.logout();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Reader logout exception:\n" + ex.Message, "Update Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }

                // 10. Refresh only after successful update
                if (updateSucceeded)
                {
// EC001 End
                    this.btnRefresh.PerformClick();
                }
// EC001 Begin
            }
		}
// EC001 End

        private void cbID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int index = cbID.SelectedIndex;

            if (index < 0)
                return;

            TRIGGER_INFO info = (TRIGGER_INFO)list[index];
            cbID.Text = info.id;
            txtDesc.Text = info.desc;
// EC001 Begin
/*
            switch (index)
            {
                case 2:
                    decimal timeSpan;
                    
                    if (decimal.TryParse(info.logic, out timeSpan) && timeSpan >= nUDTimeSpan.Minimum && timeSpan <= nUDTimeSpan.Maximum)
                    {
                    	nUDTimeSpan.Value = timeSpan;
                    }
                    else
                    {
                    	nUDTimeSpan.Value = nUDTimeSpan.Minimum;
                    }
    				break;
            }
*/
            // cbMode.Text = info.mode;
            // cbMode.SelectedIndex = cbMode.FindStringExact(info.mode == "Specified Time Span elapsed" ? "Specified Time Span elapsed from start of Inventory" : info.mode);
            cbMode.SelectedIndex = GetTriggerModeIndex(info.mode);
            cbMode_SelectedIndexChanged(cbMode, EventArgs.Empty);

/*
            if (cbMode.SelectedIndex != 1)
            {
                if (info.capture_point.Contains("1"))
                    chkAnt1.Checked = true;
                else
                    chkAnt1.Checked = false;

                if (info.capture_point.Contains("2"))
                    chkAnt2.Checked = true;
                else
                    chkAnt2.Checked = false;

                if (info.capture_point.Contains("3"))
                    chkAnt3.Checked = true;
                else
                    chkAnt3.Checked = false;

                if (info.capture_point.Contains("4"))
                    chkAnt4.Checked = true;
                else
                    chkAnt4.Checked = false;
            }
            else if (cbMode.SelectedIndex == 1)
            {
                try
                {
                    string temp = null;

                    if (info.logic.StartsWith("sensor", StringComparison.OrdinalIgnoreCase))
                    {
                        temp = info.logic.Substring(8, 1);
// EC001 Begin
                        // cbLevel.SelectedIndex = int.Parse(temp);
                        if (temp == "0")
						{
							rbLevelLow.Checked = true;
						}
						else if (temp == "1")
						{
							rbLevelHigh.Checked = true;
						}
						else
						{
							rbLevelLow.Checked = false;
							rbLevelHigh.Checked = false;
						}
// EC001 End
                        temp = info.logic.Substring(6, 1);
                        cbSensor.SelectedIndex = int.Parse(temp) - 1;
                    }
                }
                catch
                {
                    cbSensor.SelectedIndex = -1;
// EC001 Begin
                    // cbLevel.SelectedIndex = -1;
                    rbLevelHigh.Checked = false;
                    rbLevelLow.Checked = false;
// EC001 End
                }
            }
            else if (cbMode.SelectedIndex == 2)
            {
                try
                {
// EC001 Begin
                    // numTimeout.Value = decimal.Parse(info.logic);
                    nUDTimeSpan.Value = decimal.Parse(info.logic);
// EC001 End
                }
                catch
                {
// EC001 Begin
                    // numTimeout.Value = 30;
                    nUDTimeSpan.Value = 30;
// EC001 End
                }
            }
*/
            string[] capturePoints = (info.capture_point ?? "").Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < antennaChk.Length; i++)
            {
                antennaChk[i].Checked = false;
            }
            
            if (cbMode.SelectedIndex != 1)
            {
// EC001 Begin
                /*
                for (int i = 0; i < 4; i++)
                {
                    antennaChk[i].Checked = antennaChk[i].Enabled && !string.IsNullOrEmpty(info.capture_point) && info.capture_point.Contains((i + 1).ToString());
                }
                */
                foreach (string point in capturePoints)
                {
                    string port = point.Trim();
                    int antennaNumber;
            
                    // Support legacy compact format "34" for ports 3 and 4.
                    if (port.Length > 1 && port.Trim('1', '2', '3', '4').Length == 0)
                    {
                        foreach (char c in port)
                        {
                            int antennaIndex = c - '1';
                            if (antennaChk[antennaIndex].Enabled)
                                antennaChk[antennaIndex].Checked = true;
                        }
                    }
                    else if (int.TryParse(port, out antennaNumber) && antennaNumber >= 1 && antennaNumber <= antennaChk.Length)
                    {
                        if (antennaChk[antennaNumber - 1].Enabled)
                            antennaChk[antennaNumber - 1].Checked = true;
                    }
                }
// EC001 End
            }

            switch (cbMode.SelectedIndex)
            {
                case 0:     // Read Any Tags
                    break;
                case 1:     // Input Sensor State
                    try
                    {
                        if (info.logic.StartsWith("sensor", StringComparison.OrdinalIgnoreCase))
                        {
                            string temp = info.logic.Substring(8, 1);
            
                            rbLevelLow.Checked = (temp == "0");
                            rbLevelHigh.Checked = (temp == "1");
            
                            temp = info.logic.Substring(6, 1);
                            cbSensor.SelectedIndex = int.Parse(temp) - 1;
                        }
                    }
                    catch
                    {
                        cbSensor.SelectedIndex = -1;
                        rbLevelHigh.Checked = false;
                        rbLevelLow.Checked = false;
                    }
                    break;
                case 2:     // No Tag Read in Specified Time Span
                case 3:     // No Tag Read since last Tag
                case 11:    // Specified Time Span elapsed
                    decimal timeSpan;
            
                    if (decimal.TryParse(info.logic, out timeSpan) && timeSpan >= nUDTimeSpan.Minimum && timeSpan <= nUDTimeSpan.Maximum)
                    {
                        nUDTimeSpan.Value = timeSpan;
                    }
                    break;
                case 4:     // Trigger in Tag Group
                    comboBox1.SelectedIndex = comboBox1.FindStringExact(info.logic);
                    break;
                case 5:     // Trigger in Tag Database
                    comboBox2.Text = info.logic;
                    break;
                case 6:     // RSSI threshold
                    decimal rssi;
                    if (decimal.TryParse(info.logic, out rssi) && rssi >= nUDRSSIThd.Minimum && rssi <= nUDRSSIThd.Maximum)
                    {
                        nUDRSSIThd.Value = rssi;
                    }
                    break;
                case 7:     // Moisture >=
                case 8:     // Moisture <=
                    decimal moisture;
                    if (decimal.TryParse(info.logic, out moisture) && moisture >= nUDMoistureThd.Minimum && moisture <= nUDMoistureThd.Maximum)
                    {
                        nUDMoistureThd.Value = moisture;
                    }
                    break;
                case 9:     // Temperature >=
                case 10:    // Temperature <=
                    decimal temperature;
                    if (decimal.TryParse(info.logic, out temperature) && temperature >= nUDTempThd.Minimum && temperature <= nUDTempThd.Maximum)
                    {
                        nUDTempThd.Value = temperature;
                    }
                    break;
                case 12:    // Periodic
                case 13:    // UDP
                    // Pending Java HTTP API implementation
                    break;
            }
// EC001 End

// EC001 Begin
            cbStateMode.Items.Clear();
            cbStateMode.Items.AddRange(new object[] { "Level", "Level Change" });
            
            switch (info.state_mode)
            {
                case "LEVEL":
                    cbStateMode.SelectedIndex = 0;
                    break;
                case "CHANGE":
                    cbStateMode.SelectedIndex = 1;
                    break;
                default:
                    cbStateMode.SelectedIndex = -1;
                    break;
            }
// EC001 End
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
// EC001 Begin
            /*
			if (cbID.SelectedIndex == -1)
                return;

            if (reader.connect() == false)
            {
                MessageBox.Show(String.Format("Cannot connect to reader.\n ({0})", reader.error_msg), "Remove Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (reader.delTriggeringLogic(cbID.Text))
            {
                MessageBox.Show("Trigger Removed.", "Remove Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(String.Format("Cannot remove Trigger.\n ({0})", reader.error_msg), "Remove Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            this.btnRefresh.PerformClick();
            */
            bool success = false;
            bool confirmed = false;
            string error = "";
        
            if (cbID.SelectedIndex >= 0 && list != null && cbID.SelectedIndex < list.Count)
            {
                TRIGGER_INFO info = (TRIGGER_INFO)list[cbID.SelectedIndex];
        
                confirmed = (MessageBox.Show("Remove trigger '" + info.id + "'?", "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes);
        
                if (confirmed)
                {
                    if (reader.connect())
                    {
                        try
                        {
                            success = reader.delTriggeringLogic(info.id);
        
                            if (!success)
                                error = reader.error_msg;
                        }
                        finally
                        {
                            reader.logout();
                        }
                    }
                    else
                    {
                        error = reader.error_msg;
                    }
        
                    if (success)
                    {
                        MessageBox.Show("Trigger Removed.", "Remove Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnRefresh.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show("Cannot remove trigger.\n" + error, "Remove Trigger Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
// EC001 End
        }
// EC001 Begin
        private int GetTriggerModeIndex(string readerMode)
        {
            int index = -1;
        
            if (!string.IsNullOrWhiteSpace(readerMode))
            {
                string mode = readerMode.Trim();
        
                switch (mode)
                {
                    case "No Tag Read in Specified Time Span":
                        index = 2;
                        break;
        
                    case "Tag Group Filtering":
                        index = 4;
                        break;
        
                    case "Specified Time Span elapsed":
                        index = 11;
                        break;
        
                    default:
                        index = cbMode.FindStringExact(mode);
                        break;
                }
            }
        
            return index;
        }
// EC001 End
        private void cbMode_SelectedIndexChanged(object sender, EventArgs e)
        {
// EC001 Begin
            /*
            if (cbMode.SelectedIndex != 1)
            {
                gAntenna.Enabled = true;
                gSensor.Enabled = false;
                gTimeout.Enabled = false;
            }
            
            if (cbMode.SelectedIndex == 1)
            {
                gAntenna.Enabled = false;
                gSensor.Enabled = true;
                gTimeout.Enabled = false;
            }
            
            if (cbMode.SelectedIndex == 2)
            {
                gAntenna.Enabled = true;
                gSensor.Enabled = false;
                gTimeout.Enabled = true;
            }
            */
            int mode = cbMode.SelectedIndex;
            
            // Capture Point antennas
            gAntenna.Enabled =
                mode == 0 || mode == 2 || mode == 3 ||
                mode == 4 || mode == 5 || mode == 6 ||
                mode == 7 || mode == 8 || mode == 9 ||
                mode == 10;
        
            // Input Sensor State
            gSensor.Enabled = (mode == 1);
            lblStateMode.Enabled = (mode == 1);
            cbStateMode.Enabled = (mode == 1);
        
            // Tag Group
            lblTagGrpID.Enabled = (mode == 4);
            comboBox1.Enabled = (mode == 4);
        
            // Tag Database
            lblTagDBName.Enabled = (mode == 5);
            comboBox2.Enabled = (mode == 5);
        
            // RSSI Threshold
            lblRSSIThd.Enabled = (mode == 6);
            lblRSSIGt.Enabled = (mode == 6);
            nUDRSSIThd.Enabled = (mode == 6);
            lbldBm.Enabled = (mode == 6);
        
            // Moisture Threshold
            lblMoistureThd.Enabled = (mode == 7 || mode == 8);
            lblMoistureGt.Enabled = (mode == 7 || mode == 8);
            nUDMoistureThd.Enabled = (mode == 7 || mode == 8);
            lblPercent.Enabled = (mode == 7 || mode == 8);
        
            // Temperature Threshold
            lblTempThd.Enabled = (mode == 9 || mode == 10);
            lblTempGt.Enabled = (mode == 9 || mode == 10);
            nUDTempThd.Enabled = (mode == 9 || mode == 10);
            label7.Enabled = (mode == 9 || mode == 10);
        
            // Time Span: No Tag, Elapsed and Periodic
            bool timeSpanEnabled = mode == 2 || mode == 3 || mode == 11 || mode == 12;
        
            lblTimeSpan.Enabled = timeSpanEnabled;
            nUDTimeSpan.Enabled = timeSpanEnabled;
            lblTimsMs.Enabled = timeSpanEnabled;
        
            // UDP Trigger
            gUDP.Enabled = (mode == 13);
        
            // Comparison operators
            lblRSSIGt.Text = ">=";
        
            if (mode == 7)
                lblMoistureGt.Text = ">=";
            else if (mode == 8)
                lblMoistureGt.Text = "<=";
        
            if (mode == 9)
                lblTempGt.Text = ">=";
            else if (mode == 10)
                lblTempGt.Text = "<=";

            switch (mode)
            {
                case 12:
                case 13:
                    lblModeDescription.Text = "Inventory Enabling Trigger.";
                    break;
                case 1:
                    lblModeDescription.Text = "Inventory Enabling Trigger, Inventory Disabling Trigger.";
                    break;
                case 2:
                case 3:
                    lblModeDescription.Text = "Inventory Disabling Trigger.";
                    break;
                case 11:
                    lblModeDescription.Text = "Trigger Logic, Inventory Disabling Trigger.";
                    break;
                case -1:
                    lblModeDescription.Text = "";
                    break;
                default:
                    lblModeDescription.Text = "Trigger Logic.";
                    break;
            }
// EC001 End
        }

    }
}