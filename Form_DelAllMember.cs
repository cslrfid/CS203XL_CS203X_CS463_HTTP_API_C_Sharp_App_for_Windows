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
    public partial class Form_DelAllMember : Form
    {
        CS463_HL_API reader = new CS463_HL_API();

        public Form_DelAllMember()
        {
            InitializeComponent();
            loadUserSettings();
        }

        private void Form_DelAllMember_Load(object sender, EventArgs e)
        {
// EC001 Begin
            button_DelAllMember.Enabled = false;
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
// EC001 Begin
                    if (tagGroups == null)
                    {
                        MessageBox.Show(String.Format("Cannot retrieve Tag Group IDs.\n({0})", reader.error_msg), "Delete All Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    // if (tagGroups.Count == 0)
                    else if (tagGroups.Count == 0)
// EC001 End
                    {
// EC001 Begin
                        // MessageBox.Show(String.Format("No Tag Group ID exists. \n ({0})", reader.error_msg), "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(String.Format("No Tag Group ID exists. \n ({0})", reader.error_msg), "Add Tag Group Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
// EC001 End
                    }
                    else
                    {
                        for (int i = 0; i < tagGroups.Count; i++)
                            comboBox_tagGroups.Items.Add(tagGroups[i]);
                        comboBox_tagGroups.SelectedIndex = 0;
// EC001 Begin
                        button_DelAllMember.Enabled = true;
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
// EC001 End
            }
		}

        private void loadUserSettings()
        {
            reader.login_name = (string)Application.UserAppDataRegistry.GetValue("LoginName", "root");
            reader.login_password = (string)Application.UserAppDataRegistry.GetValue("LoginPassword", "csl");
            reader.http_timeout = (int)Application.UserAppDataRegistry.GetValue("HttpTimeout", 30000);
            reader.setURI((string)Application.UserAppDataRegistry.GetValue("URI", "http://192.168.25.208/"));
            reader.api_log_level = reader.LogLevel((string)Application.UserAppDataRegistry.GetValue("LogLevel", "Info"));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
// EC001 Begin
            if (comboBox_tagGroups.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a Tag Group ID.", "Delete All Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string id = comboBox_tagGroups.Text;
        
                DialogResult result = MessageBox.Show( String.Format("Delete all members of Tag Group \"{0}\"?\n\n" + "This operation cannot be undone.", id), "Delete All Tag Group Members", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        
                if (result == DialogResult.Yes)
                {
// EC001 End
                    if (reader.connect() == false)
                    {
// EC001 Begin
                        // MessageBox.Show(String.Format("Connection failed. \n ({0})", reader.error_msg), "Delete Tag Group All Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(String.Format("Connection failed.\n({0})", reader.error_msg), "Delete All Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // return;
// EC001 End
                    }
// EC001 Begin
                    else
                    {
                        try
                        {
                            // if (reader.DelAllMembers(comboBox_tagGroups.Text))
                            if (reader.DelAllMembers(id))
// EC001 End
                            {
// EC001 Begin
                                // MessageBox.Show(String.Format("Delet Tag Group All Member OK.\n"), "Delete Tag Group All Member", MessageBoxButtons.OK);
                                MessageBox.Show("All Tag Group members deleted successfully.", "Delete All Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Information);
// EC001 End
                            }
                            else
                            {
// EC001 Begin
                                // MessageBox.Show(String.Format("Cannot Delet Tag Group All Member.\n ({0})", reader.error_msg), "Delete Tag Group All Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                MessageBox.Show(String.Format("Cannot delete all Tag Group members.\n({0})", reader.error_msg), "Delete All Tag Group Members", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                }
            }
// EC001 End
        }
    }
}