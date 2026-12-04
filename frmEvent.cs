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
    public partial class frmEvent : Form
    {
        System.Collections.ArrayList profileList;
        System.Collections.ArrayList triggerList;
        System.Collections.ArrayList actionList;
        System.Collections.ArrayList eventList;

        CS463_HL_API reader = new CS463_HL_API();
// EC001 Begin
        private string selectedReaderModel = "";
// EC001 End

        public frmEvent()
        {
            InitializeComponent();
// EC001 Begin
            cbResultantAction1.SelectionChangeCommitted += (s, e) => UpdateEventControls();
            cbResultantAction2.SelectionChangeCommitted += (s, e) => UpdateEventControls();
// EC001 End
            loadUserSettings();
        }
// EC001 Begin
        public frmEvent(string readerModel) : this()
        {
            selectedReaderModel = readerModel;
            reader.SetReaderModel(selectedReaderModel);
            this.Text += " - [" + new Uri(reader.getURI()).Host + "] (" + readerModel + ")";
        }
// EC001 End
        private void frmEvent_Load(object sender, EventArgs e)
        {
            this.btnRefresh.PerformClick();
        }

        private void loadUserSettings()
        {
            reader.login_name = (string)Application.UserAppDataRegistry.GetValue("LoginName", "root");
            reader.login_password = (string)Application.UserAppDataRegistry.GetValue("LoginPassword", "csl");
            reader.http_timeout = (int)Application.UserAppDataRegistry.GetValue("HttpTimeout", 30000);
            reader.setURI((string)Application.UserAppDataRegistry.GetValue("URI", "http://192.168.25.208/"));
            reader.api_log_level = reader.LogLevel((string)Application.UserAppDataRegistry.GetValue("LogLevel", "Info"));
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (reader.connect() == false)
            {
                MessageBox.Show(String.Format("Cannot connect to reader.\n ({0})", reader.error_msg), "Get Event", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            profileList = reader.getOperProfile();
            cbProfile.Items.Clear();
            if (profileList != null)
            {
                foreach (OPERATION_PROFILE o in profileList)
                {
                    cbProfile.Items.Add(o.profile_id);
                }
            }

            triggerList = reader.listTriggeringLogic();
            cbTriggerLogic.Items.Clear();
            cbEnablingTrigger.Items.Clear();
            cbDisablingTrigger.Items.Clear();
            cbEnablingTrigger.Items.Add("Always On");
            cbDisablingTrigger.Items.Add("Never Stop");
            if (triggerList != null)
            {
                foreach (TRIGGER_INFO t in triggerList)
                {
                    if (t.mode.Equals("Input Sensor State", StringComparison.OrdinalIgnoreCase))
                    {
                        cbTriggerLogic.Items.Add(t.id);
                        cbEnablingTrigger.Items.Add(t.id);
                        cbDisablingTrigger.Items.Add(t.id);
                    }
                    else if (t.mode.Equals("No Tag Read in Specified Time Span", StringComparison.OrdinalIgnoreCase))
                    {
                        cbDisablingTrigger.Items.Add(t.id);
                    }
                    else if (t.mode.Equals("Read Any Tags (any ID, 1 trigger per tag)", StringComparison.OrdinalIgnoreCase))
                    {
                        cbTriggerLogic.Items.Add(t.id);
                    }
                    else if (t.mode.Equals("No Tag Read during Inventory Enabling Cycle", StringComparison.OrdinalIgnoreCase))
                    {
                        cbTriggerLogic.Items.Add(t.id);
                    }
                    else if (t.mode.Equals("Read Any Tags (any ID, 1 trigger on first tag of inventory enabling cycle)", StringComparison.OrdinalIgnoreCase))
                    {
                        cbTriggerLogic.Items.Add(t.id);
                    }
                    else if (t.mode.Equals("Read Any Tags (any ID, 1 trigger at the end of inventory enabling cycle)", StringComparison.OrdinalIgnoreCase))
                    {
                        cbTriggerLogic.Items.Add(t.id);
                    }
                    else if (t.mode.Equals("Read Any Tags", StringComparison.OrdinalIgnoreCase))
                    {
                        cbTriggerLogic.Items.Add(t.id);
                    }
// EC001 Begin
                    if (!cbTriggerLogic.Items.Contains(t.id))
                    {
                        cbTriggerLogic.Items.Add(t.id);
                    }
// EC001 End
                }
            }

            actionList = reader.listResultantAction();
// EC001 Begin
            // cbResultantAction1.Items.Clear();
            // cbResultantAction1.Items.Add("NONE");
            ComboBox[] actionBoxes =
            {
                cbEnablingAction1, cbEnablingAction2,
                cbResultantAction1, cbResultantAction2,
                cbDisablingAction1, cbDisablingAction2
            };

            foreach (ComboBox cb in actionBoxes)
            {
                cb.Items.Clear();
                cb.Items.Add("None");
                cb.SelectedIndex = 0;
            }
// EC001 End
            if (actionList != null)
            {
                foreach (RESULTANT_ACTION_INFO r in actionList)
                {
// EC001 Begin
                    // cbResultantAction1.Items.Add(r.action_id);
                    string mode = r.action_mode;
                    
                    bool inventoryAction = (mode == "Output Port") || (mode == "Low Latency Alert to Server") || (mode == "Send UDP");
                    bool resultantAction = true;
                    
                    if (inventoryAction)
                    {
                        cbEnablingAction1.Items.Add(r.action_id);
                        cbEnablingAction2.Items.Add(r.action_id);
                        cbDisablingAction1.Items.Add(r.action_id);
                        cbDisablingAction2.Items.Add(r.action_id);
                    }
                    
                    if (resultantAction)
                    {
                        cbResultantAction1.Items.Add(r.action_id);
                        cbResultantAction2.Items.Add(r.action_id);
                    }
// EC001 End
                }
            }
// EC001 Begin
            ComboBox[] correlations =
            {
                cbEnaActCon, cbResActCon, cbDisActCon
            };
            
            foreach (ComboBox cb in correlations)
            {
                cb.Items.Clear();
                cb.Items.Add("AND");
                cb.Items.Add("THEN");
                cb.SelectedItem = "AND";
            }
            
            nUDTDEWMin.Minimum = 0;
            nUDTDEWMin.Maximum = 59;
            nUDTDEWSec.Minimum = 0;
            nUDTDEWSec.Maximum = 59;
            nUDTDEWMs.Minimum = 0;
            nUDTDEWMs.Maximum = 999;
            nUDTDEWMin.Value = 0;
            nUDTDEWSec.Value = 0;
            nUDTDEWMs.Value = 0;
// EC001 End
            eventList = reader.listEvent();

            cbID.Items.Clear();
// EC001 Begin
            // if (eventList == null)
            if (eventList == null || eventList.Count == 0)
// EC001 End
            {
                cbID.Text = "";
                txtDesc.Text = "";
                cbProfile.Text = "";
                cbTriggerLogic.Text = "";
                cbResultantAction1.Text = "";
                cbEnablingTrigger.SelectedIndex = 0;
                cbDisablingTrigger.SelectedIndex = 0;
                chkEnable.Checked = false;
                chkLog.Checked = false;
// EC001 Begin
                // return;
// EC001 End
            }
// EC001 Begin
            else
            {
// EC001 End
                foreach (EVENT_INFO ei in eventList)
                {
                    cbID.Items.Add(ei.event_id);
                }
    
                EVENT_INFO info = (EVENT_INFO)eventList[0];
                cbID.SelectedIndex = 0;
                txtDesc.Text = info.desc;
                cbProfile.Text = info.operProfile_id;
                cbTriggerLogic.Text = info.triggering_logic;
// EC001 Begin
                // cbResultantAction1.Text = info.resultant_action;
                cbResultantAction1.Text = string.Equals(info.resultant_action, "none", StringComparison.OrdinalIgnoreCase) ? "None" : info.resultant_action;
// EC001 End
                chkEnable.Checked = info.enable;
                chkLog.Checked = info.event_log;
// EC001 Begin
                cbEnablingTrigger.Text = info.inventoryEnablingTrigger.Equals("alwayson", StringComparison.OrdinalIgnoreCase) ? "Always On" : info.inventoryEnablingTrigger;
                cbDisablingTrigger.Text = info.inventoryDisablingTrigger.Equals("neverstop", StringComparison.OrdinalIgnoreCase) ? "Never Stop" : info.inventoryDisablingTrigger;
                rbExclusive.Checked = info.exclusivity.Equals("true", StringComparison.OrdinalIgnoreCase) || info.exclusivity.Equals("Exclusive", StringComparison.OrdinalIgnoreCase);
                rbNonExclusive.Checked = !rbExclusive.Checked;
                cbEnablingAction1.Text = string.IsNullOrEmpty(info.inventoryEnablingAction) || info.inventoryEnablingAction.Equals("none", StringComparison.OrdinalIgnoreCase) ? "None" : info.inventoryEnablingAction;
                cbDisablingAction1.Text = string.IsNullOrEmpty(info.inventoryDisablingAction) || info.inventoryDisablingAction.Equals("none", StringComparison.OrdinalIgnoreCase) ? "None" : info.inventoryDisablingAction;
                cbEnablingAction2.Text = string.IsNullOrEmpty(info.inventoryEnablingAction2) || info.inventoryEnablingAction2.Equals("none", StringComparison.OrdinalIgnoreCase) ? "None" : info.inventoryEnablingAction2;
                cbResultantAction2.Text = string.IsNullOrEmpty(info.resultant_action2) || info.resultant_action2.Equals("none", StringComparison.OrdinalIgnoreCase) ? "None" : info.resultant_action2;
                cbDisablingAction2.Text = string.IsNullOrEmpty(info.inventoryDisablingAction2) || info.inventoryDisablingAction2.Equals("none", StringComparison.OrdinalIgnoreCase) ? "None" : info.inventoryDisablingAction2;
                cbEnaActCon.Text = string.IsNullOrEmpty(info.inventoryEnablingActionCorrelation) ? "AND" : info.inventoryEnablingActionCorrelation;
                cbResActCon.Text = string.IsNullOrEmpty(info.resultant_action_correlation) ? "AND" : info.resultant_action_correlation;
                cbDisActCon.Text = string.IsNullOrEmpty(info.inventoryDisablingActionCorrelation) ? "AND" : info.inventoryDisablingActionCorrelation;
                int milliseconds = Math.Max(0, info.duplicateEliminationWindow);
                nUDTDEWMin.Value = Math.Min(milliseconds / 60000, 59);
                nUDTDEWSec.Value = Math.Min((milliseconds % 60000) / 1000, 59);
                nUDTDEWMs.Value = milliseconds % 1000;
                chkTagDupElimAntDiff.Checked = info.antennaDifferentiation;
                UpdateEventControls();
            }
// EC001 End
            reader.logout();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cbID.Text == "")
            {
                MessageBox.Show("Event ID cannot be empty.", "Set Event", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (reader.connect() == false)
            {
                MessageBox.Show("Cannot connect to reader.", "Set Event", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            EVENT_INFO info = new EVENT_INFO();
            info.event_id = cbID.Text;
            info.desc = txtDesc.Text;
            info.operProfile_id = cbProfile.Text;
            info.triggering_logic = cbTriggerLogic.Text;
            info.resultant_action = cbResultantAction1.Text;
            info.event_log = chkLog.Checked;
            info.enable = chkEnable.Checked;
// EC001 Begin
            info.inventoryEnablingTrigger = cbEnablingTrigger.Text == "Always On" ? "alwayson" : cbEnablingTrigger.Text;
            info.inventoryDisablingTrigger = cbDisablingTrigger.Text == "Never Stop" ? "neverstop" : cbDisablingTrigger.Text;
            info.inventoryEnablingAction = cbEnablingAction1.Text == "None" ? "none" : cbEnablingAction1.Text;
            info.inventoryDisablingAction = cbDisablingAction1.Text == "None" ? "none" : cbDisablingAction1.Text;
            info.exclusivity = rbExclusive.Checked ? "true" : "false";
            info.inventoryEnablingAction2 = cbEnablingAction2.Text;
            info.resultant_action2 = cbResultantAction2.Text;
            info.inventoryDisablingAction2 = cbDisablingAction2.Text;
            info.inventoryEnablingActionCorrelation = cbEnaActCon.Text;
            info.resultant_action_correlation = cbResActCon.Text;
            info.inventoryDisablingActionCorrelation = cbDisActCon.Text;
// EC001 End
            if (cbID.SelectedIndex > -1)
            {
                if (reader.modEvent(info))
                {
                    MessageBox.Show("Event Modified", "Modify Event", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(String.Format("Fail to modify Event.\n ({0})", reader.error_msg), "Modify Event", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {

                if (reader.addEvent(info))
                {
                    MessageBox.Show("Event Updated", "Set Event", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(String.Format("Fail to update Event.\n ({0})", reader.error_msg), "Set Event", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            this.btnRefresh.PerformClick();
        }

        private void cbID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int index = cbID.SelectedIndex;

            if (index < 0)
                return;

            EVENT_INFO info = (EVENT_INFO)eventList[index];
            cbID.Text = info.event_id;
            txtDesc.Text = info.desc;
            cbProfile.Text = info.operProfile_id;
            cbTriggerLogic.Text = info.triggering_logic;
            cbResultantAction1.Text = string.Equals(info.resultant_action, "none", StringComparison.OrdinalIgnoreCase) ? "None" : info.resultant_action;
            chkEnable.Checked = info.enable;
            chkLog.Checked = info.event_log;
// EC001 Begin
            // cbEnablingTrigger.Text = info.inventoryEnablingTrigger;
            // cbDisablingTrigger.Text = info.inventoryDisablingTrigger;
            cbEnablingTrigger.Text = string.Equals(info.inventoryEnablingTrigger, "alwayson", StringComparison.OrdinalIgnoreCase) ? "Always On" : info.inventoryEnablingTrigger;
            cbDisablingTrigger.Text = string.Equals(info.inventoryDisablingTrigger, "neverstop", StringComparison.OrdinalIgnoreCase) ? "Never Stop" : info.inventoryDisablingTrigger;
            rbExclusive.Checked = string.Equals(info.exclusivity, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(info.exclusivity, "Exclusive", StringComparison.OrdinalIgnoreCase);
            rbNonExclusive.Checked = !rbExclusive.Checked;
            // Inventory Enabling Actions
            cbEnablingAction1.Text = string.IsNullOrEmpty(info.inventoryEnablingAction) || string.Equals(info.inventoryEnablingAction, "none", StringComparison.OrdinalIgnoreCase) ? "None" : info.inventoryEnablingAction;
            cbEnablingAction2.Text = string.IsNullOrEmpty(info.inventoryEnablingAction2) || string.Equals(info.inventoryEnablingAction2, "none", StringComparison.OrdinalIgnoreCase) ? "None" : info.inventoryEnablingAction2;
            cbEnaActCon.Text = string.IsNullOrEmpty(info.inventoryEnablingActionCorrelation) ? "AND" : info.inventoryEnablingActionCorrelation;
            // Resultant Actions
            cbResultantAction2.Text = string.IsNullOrEmpty(info.resultant_action2) || string.Equals(info.resultant_action2, "none", StringComparison.OrdinalIgnoreCase) ? "None" : info.resultant_action2;
            cbResActCon.Text = string.IsNullOrEmpty(info.resultant_action_correlation) ? "AND" : info.resultant_action_correlation;
            // Inventory Disabling Actions
            cbDisablingAction1.Text = string.IsNullOrEmpty(info.inventoryDisablingAction) || string.Equals(info.inventoryDisablingAction, "none", StringComparison.OrdinalIgnoreCase) ? "None" : info.inventoryDisablingAction;
            cbDisablingAction2.Text = string.IsNullOrEmpty(info.inventoryDisablingAction2) || string.Equals(info.inventoryDisablingAction2, "none", StringComparison.OrdinalIgnoreCase) ? "None" : info.inventoryDisablingAction2;
            cbDisActCon.Text = string.IsNullOrEmpty(info.inventoryDisablingActionCorrelation) ? "AND" : info.inventoryDisablingActionCorrelation;
            int milliseconds = Math.Max(0, info.duplicateEliminationWindow);
            nUDTDEWMin.Value = Math.Min(milliseconds / 60000, 59);
            nUDTDEWSec.Value = Math.Min((milliseconds % 60000) / 1000, 59);
            nUDTDEWMs.Value = milliseconds % 1000;
            chkTagDupElimAntDiff.Checked = info.antennaDifferentiation;
            UpdateEventControls();
// EC001 End
        }
// EC001 Begin
        private void UpdateEventControls()
        {
            bool noDuplicateElimination = false;
        
            if (actionList != null)
            {
                foreach (RESULTANT_ACTION_INFO action in actionList)
                {
                    if (action.action_id == cbResultantAction1.Text || action.action_id == cbResultantAction2.Text)
                    {
                        if (action.action_mode == "Instant Alert to Server (No Duplicate Elimination)" || action.action_mode == "Debug Serial Port (No Duplicate Elimination)")
                        {
                            noDuplicateElimination = true;
                        }
                    }
                }
            }
        
            if (noDuplicateElimination)
            {
                nUDTDEWMin.Value = 0;
                nUDTDEWSec.Value = 0;
                nUDTDEWMs.Value = 0;
            }
        
            nUDTDEWMin.Enabled = !noDuplicateElimination;
            nUDTDEWSec.Enabled = !noDuplicateElimination;
            nUDTDEWMs.Enabled = !noDuplicateElimination;
        }
// EC001 End
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (cbID.SelectedIndex == -1)
                return;

            if (reader.connect() == false)
            {
                MessageBox.Show(String.Format("Cannot connect to reader.\n ({0})", reader.error_msg), "Remove Event", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (reader.delEvent(cbID.Text))
            {
                MessageBox.Show("Event Removed.", "Remove Event", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(String.Format("Cannot remove Event.\n ({0})", reader.error_msg), "Remove Event", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            this.btnRefresh.PerformClick();

        }
    }
}