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
    public partial class Form_AddMember : Form
    {
        CS463_HL_API reader = new CS463_HL_API();

        public Form_AddMember()
        {
            InitializeComponent();
            loadUserSettings();
        }

        private void Form_AddMember_Load(object sender, EventArgs e)
        {
// EC001 Begin
            button_Add.Enabled = false;
            comboBox_tagGroups.Items.Clear();
// EC001 End
            if (reader.connect() == false)
            {
                MessageBox.Show(String.Format("Connection failed. \n ({0})", reader.error_msg), "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
// EC001 Begin
                // return;
// EC001 End
            }
// EC001 Begin
            else
            {
                try
                {
// EC001 End
                System.Collections.ArrayList tagGroups = reader.listTagGroup();

                if (tagGroups == null)
                {
                    MessageBox.Show(String.Format("Cannot retrieve Tag Group IDs.\n({0})", reader.error_msg), "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
// EC001 Begin
                // if (tagGroups.Count == 0)
                else if (tagGroups.Count == 0)
// EC001 End
                {
// EC001 Begin
                    // MessageBox.Show(String.Format("No Tag Group ID exists. \n ({0})", reader.error_msg), "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show("No Tag Group ID exists.", "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
// EC001 End
                }
                else
                {
                    for (int i = 0; i < tagGroups.Count; i++)
                        comboBox_tagGroups.Items.Add(tagGroups[i]);
// EC001 Begin
						button_Add.Enabled = true;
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

        private void button_Add_Click(object sender, EventArgs e)
        {
// EC001 Begin
            string id = comboBox_tagGroups.Text;
            string epcid = textBox_EPCID.Text;

            if (comboBox_tagGroups.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a Tag Group ID.", "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox_tagGroups.Focus();
            }
            else if (String.IsNullOrWhiteSpace(epcid))
            {
                MessageBox.Show("Please enter an EPC ID.", "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_EPCID.Focus();
            }
            else
            {
// EC001 End
                if (reader.connect() == false)
                {
                    MessageBox.Show(String.Format("Connection failed. \n ({0})", reader.error_msg), "Add Tag Group", MessageBoxButtons.OK, MessageBoxIcon.Error);
// EC001 Begin
                    // return;
// EC001 End
                }
// EC001 Begin
                else
                {
                    try
                    {
// EC001 End
                        if (reader.AddTagGroupMember(comboBox_tagGroups.Text, textBox_EPCID.Text))
                        {
// EC001 Begin
                            // MessageBox.Show(String.Format("Add Tag Group Member OK.\n"), "Add Tag Group Member", MessageBoxButtons.OK);
                            MessageBox.Show("Add Tag Group Member OK.", "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Information);
// EC001 End
                        }
                        else
                        {
                            MessageBox.Show(String.Format("Cannot Add Tag Group Member.\n ({0})", reader.error_msg), "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
			}
// EC001 End
        }

        private void button_Close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
