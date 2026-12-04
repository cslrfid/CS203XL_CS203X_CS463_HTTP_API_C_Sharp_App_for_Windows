using CSL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CS463_HL_CS
{
    public partial class Form_ImportMembers : Form
    {
        CS463_HL_API reader = new CS463_HL_API();

        public Form_ImportMembers()
        {
            InitializeComponent();
            loadUserSettings();
        }

        private void Form_ImportMembers_Load(object sender, EventArgs e)
        {
// EC001 Begin
            button_AddAll.Enabled = false;
            comboBox_tagGroups.Items.Clear();
// EC001 End
            if (reader.connect() == false)
            {
// EC001 Begin
                // MessageBox.Show(String.Format("Connection failed. \n ({0})", reader.error_msg), "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show(String.Format("Connection failed.\n({0})", reader.error_msg), "Import Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // return;
            }
// EC001 Begin
            else
            {
                try
                {
// EC001 End
                    System.Collections.ArrayList tagGroups = reader.listTagGroup();
// EC001 Begin
                    if (tagGroups == null)
                    {
                        MessageBox.Show(String.Format("Cannot retrieve Tag Group IDs.\n({0})", reader.error_msg), "Import Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    // if (tagGroups.Count == 0)
                    else if (tagGroups.Count == 0)
// EC001 End
                    {
// EC001 Begin
                        // MessageBox.Show(String.Format("No Tag Group ID exists. \n ({0})", reader.error_msg), "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
						MessageBox.Show("No Tag Group ID exists.", "Import Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Warning);
// EC001 End
                    }
                    else
                    {
                        for (int i = 0; i < tagGroups.Count; i++)
                            comboBox_tagGroups.Items.Add(tagGroups[i]);
                        comboBox_tagGroups.SelectedIndex = 0;
// EC001 Begin
						button_AddAll.Enabled = true;
// EC001 End
                    }
// EC001 Begin
                }
                finally
                {
// EC001 End
                    reader.logout();
// EC001 Begin
                }
			}
// EC001 End
        }

        private void loadUserSettings()
        {
            reader.login_name = (string)Application.UserAppDataRegistry.GetValue("LoginName", "root");
            reader.login_password = (string)Application.UserAppDataRegistry.GetValue("LoginPassword", "csl");
            reader.http_timeout = (int)Application.UserAppDataRegistry.GetValue("HttpTimeout", 30000);
            reader.setURI((string)Application.UserAppDataRegistry.GetValue("URI", "http://192.168.25.208/"));
            reader.api_log_level = reader.LogLevel((string)Application.UserAppDataRegistry.GetValue("LogLevel", "Info"));
        }

        private void button_AddAll_Click(object sender, EventArgs e)
        {
// EC001 Begin
            string id = comboBox_tagGroups.Text;
			
			List<string> epcidlist = textBox_EPCID.Text .Split(new[] { ",", "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries).Select(epcid => epcid.Trim()).Where(epcid => !String.IsNullOrWhiteSpace(epcid)).Distinct(StringComparer.Ordinal).ToList();

		    if (comboBox_tagGroups.SelectedIndex < 0)
		    {
		        MessageBox.Show("Please select a Tag Group ID.", "Import Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		        comboBox_tagGroups.Focus();
		    }
		    else if (epcidlist.Count == 0)
		    {
		        MessageBox.Show("Please enter at least one EPC ID.", "Import Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		        textBox_EPCID.Focus();
		    }
		    else
		    {
		        DialogResult result = MessageBox.Show(String.Format("Import {0} EPC ID(s) into Tag Group \"{1}\"?", epcidlist.Count, id), "Import Tag Group Members", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
		
		        if (result == DialogResult.Yes)
		        {
// EC001 End
                    if (reader.connect() == false)
                    {
// EC001 Begin
                        // MessageBox.Show(String.Format("Connection failed. \n ({0})", reader.error_msg), "Add Tag Group", MessageBoxButtons.OK, MessageBoxIcon.Error);
						MessageBox.Show(String.Format("Connection failed.\n({0})", reader.error_msg), "Import Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // return;
                    }
                    else
                    {
                        try
                        {
                            // List<string> epcidlist = new List<string>(textBox_EPCID.Text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None));
                            if (reader.ImportTagGroupMembers(comboBox_tagGroups.Text, epcidlist))
                            {
                                // MessageBox.Show(String.Format("Add Tag Group Member OK.\n"), "Add Tag Group Member", MessageBoxButtons.OK);
                                MessageBox.Show(String.Format("Import completed successfully.\n" + "EPC IDs submitted: {0}", epcidlist.Count), "Import Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                // MessageBox.Show(String.Format("Cannot Add Tag Group Member.\n ({0})", reader.error_msg), "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                MessageBox.Show(String.Format("Cannot import Tag Group members.\n({0})", reader.error_msg), "Import Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        finally
                        {
// EC001 End
                            reader.logout();
// EC001 Begin
                        }
                    }
                }
			}
// EC001 End
        }

        private void button_Close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
