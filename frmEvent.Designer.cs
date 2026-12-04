namespace CS463_HL_CS
{
    partial class frmEvent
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
            this.lblEventID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTriggerLogic = new System.Windows.Forms.Label();
            this.lblInvEnablingAction = new System.Windows.Forms.Label();
            this.cbID = new System.Windows.Forms.ComboBox();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.cbProfile = new System.Windows.Forms.ComboBox();
            this.cbTriggerLogic = new System.Windows.Forms.ComboBox();
            this.cbEnablingAction1 = new System.Windows.Forms.ComboBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.chkEnable = new System.Windows.Forms.CheckBox();
            this.chkLog = new System.Windows.Forms.CheckBox();
            this.lblInvEnablingTrigger = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cbEnablingTrigger = new System.Windows.Forms.ComboBox();
            this.cbDisablingTrigger = new System.Windows.Forms.ComboBox();
            this.lblExclusivity = new System.Windows.Forms.Label();
            this.rbExclusive = new System.Windows.Forms.RadioButton();
            this.rbNonExclusive = new System.Windows.Forms.RadioButton();
            this.groupBoxTagDupElimWnd = new System.Windows.Forms.GroupBox();
            this.lblTDEWMs = new System.Windows.Forms.Label();
            this.nUDTDEWMs = new System.Windows.Forms.NumericUpDown();
            this.lblTDEWSec = new System.Windows.Forms.Label();
            this.nUDTDEWSec = new System.Windows.Forms.NumericUpDown();
            this.nUDTDEWMin = new System.Windows.Forms.NumericUpDown();
            this.lblTDEWMin = new System.Windows.Forms.Label();
            this.chkTagDupElimAntDiff = new System.Windows.Forms.CheckBox();
            this.groupBoxEventStart = new System.Windows.Forms.GroupBox();
            this.lblResultantAction = new System.Windows.Forms.Label();
            this.cbResultantAction2 = new System.Windows.Forms.ComboBox();
            this.cbResActCon = new System.Windows.Forms.ComboBox();
            this.cbResultantAction1 = new System.Windows.Forms.ComboBox();
            this.cbEnablingAction2 = new System.Windows.Forms.ComboBox();
            this.cbEnaActCon = new System.Windows.Forms.ComboBox();
            this.lblInvDisablingAction = new System.Windows.Forms.Label();
            this.cbDisablingAction1 = new System.Windows.Forms.ComboBox();
            this.cbDisActCon = new System.Windows.Forms.ComboBox();
            this.cbDisablingAction2 = new System.Windows.Forms.ComboBox();
            this.groupBoxTagDupElimWnd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTDEWMs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTDEWSec)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTDEWMin)).BeginInit();
            this.groupBoxEventStart.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblEventID
            // 
            this.lblEventID.AutoSize = true;
            this.lblEventID.Location = new System.Drawing.Point(20, 26);
            this.lblEventID.Name = "lblEventID";
            this.lblEventID.Size = new System.Drawing.Size(52, 13);
            this.lblEventID.TabIndex = 0;
            this.lblEventID.Text = "Event ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Description:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Operation Profile";
            // 
            // lblTriggerLogic
            // 
            this.lblTriggerLogic.AutoSize = true;
            this.lblTriggerLogic.Location = new System.Drawing.Point(6, 103);
            this.lblTriggerLogic.Name = "lblTriggerLogic";
            this.lblTriggerLogic.Size = new System.Drawing.Size(72, 13);
            this.lblTriggerLogic.TabIndex = 3;
            this.lblTriggerLogic.Text = "Trigger Logic:";
            // 
            // lblInvEnablingAction
            // 
            this.lblInvEnablingAction.AutoSize = true;
            this.lblInvEnablingAction.Location = new System.Drawing.Point(6, 48);
            this.lblInvEnablingAction.Name = "lblInvEnablingAction";
            this.lblInvEnablingAction.Size = new System.Drawing.Size(131, 13);
            this.lblInvEnablingAction.TabIndex = 4;
            this.lblInvEnablingAction.Text = "Inventory Enabling Action:";
            // 
            // cbID
            // 
            this.cbID.FormattingEnabled = true;
            this.cbID.Location = new System.Drawing.Point(126, 24);
            this.cbID.Name = "cbID";
            this.cbID.Size = new System.Drawing.Size(370, 21);
            this.cbID.TabIndex = 0;
            this.cbID.SelectionChangeCommitted += new System.EventHandler(this.cbID_SelectionChangeCommitted);
            // 
            // txtDesc
            // 
            this.txtDesc.Location = new System.Drawing.Point(126, 51);
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.Size = new System.Drawing.Size(370, 20);
            this.txtDesc.TabIndex = 1;
            // 
            // cbProfile
            // 
            this.cbProfile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProfile.FormattingEnabled = true;
            this.cbProfile.Location = new System.Drawing.Point(126, 77);
            this.cbProfile.Name = "cbProfile";
            this.cbProfile.Size = new System.Drawing.Size(370, 21);
            this.cbProfile.TabIndex = 2;
            // 
            // cbTriggerLogic
            // 
            this.cbTriggerLogic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTriggerLogic.FormattingEnabled = true;
            this.cbTriggerLogic.Location = new System.Drawing.Point(143, 100);
            this.cbTriggerLogic.Name = "cbTriggerLogic";
            this.cbTriggerLogic.Size = new System.Drawing.Size(320, 21);
            this.cbTriggerLogic.TabIndex = 3;
            // 
            // cbEnablingAction1
            // 
            this.cbEnablingAction1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEnablingAction1.FormattingEnabled = true;
            this.cbEnablingAction1.Location = new System.Drawing.Point(143, 46);
            this.cbEnablingAction1.Name = "cbEnablingAction1";
            this.cbEnablingAction1.Size = new System.Drawing.Size(320, 21);
            this.cbEnablingAction1.TabIndex = 4;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(53, 490);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 26);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(145, 490);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(80, 26);
            this.btnRemove.TabIndex = 6;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(237, 490);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(80, 26);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(329, 490);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 26);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // chkEnable
            // 
            this.chkEnable.AutoSize = true;
            this.chkEnable.Location = new System.Drawing.Point(520, 26);
            this.chkEnable.Name = "chkEnable";
            this.chkEnable.Size = new System.Drawing.Size(65, 17);
            this.chkEnable.TabIndex = 9;
            this.chkEnable.Text = "Enabled";
            this.chkEnable.UseVisualStyleBackColor = true;
            // 
            // chkLog
            // 
            this.chkLog.AutoSize = true;
            this.chkLog.Location = new System.Drawing.Point(520, 54);
            this.chkLog.Name = "chkLog";
            this.chkLog.Size = new System.Drawing.Size(75, 17);
            this.chkLog.TabIndex = 10;
            this.chkLog.Text = "Event Log";
            this.chkLog.UseVisualStyleBackColor = true;
            // 
            // lblInvEnablingTrigger
            // 
            this.lblInvEnablingTrigger.AutoSize = true;
            this.lblInvEnablingTrigger.Location = new System.Drawing.Point(6, 22);
            this.lblInvEnablingTrigger.Name = "lblInvEnablingTrigger";
            this.lblInvEnablingTrigger.Size = new System.Drawing.Size(134, 13);
            this.lblInvEnablingTrigger.TabIndex = 11;
            this.lblInvEnablingTrigger.Text = "Inventory Enabling Trigger:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 184);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(136, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Inventory Disabling Trigger:";
            // 
            // cbEnablingTrigger
            // 
            this.cbEnablingTrigger.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEnablingTrigger.FormattingEnabled = true;
            this.cbEnablingTrigger.Location = new System.Drawing.Point(143, 19);
            this.cbEnablingTrigger.Name = "cbEnablingTrigger";
            this.cbEnablingTrigger.Size = new System.Drawing.Size(320, 21);
            this.cbEnablingTrigger.TabIndex = 13;
            // 
            // cbDisablingTrigger
            // 
            this.cbDisablingTrigger.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDisablingTrigger.FormattingEnabled = true;
            this.cbDisablingTrigger.Location = new System.Drawing.Point(143, 181);
            this.cbDisablingTrigger.Name = "cbDisablingTrigger";
            this.cbDisablingTrigger.Size = new System.Drawing.Size(320, 21);
            this.cbDisablingTrigger.TabIndex = 14;
            // 
            // lblExclusivity
            // 
            this.lblExclusivity.AutoSize = true;
            this.lblExclusivity.Location = new System.Drawing.Point(20, 105);
            this.lblExclusivity.Name = "lblExclusivity";
            this.lblExclusivity.Size = new System.Drawing.Size(59, 13);
            this.lblExclusivity.TabIndex = 15;
            this.lblExclusivity.Text = "Exclusivity:";
            // 
            // rbExclusive
            // 
            this.rbExclusive.AutoSize = true;
            this.rbExclusive.Location = new System.Drawing.Point(23, 120);
            this.rbExclusive.Name = "rbExclusive";
            this.rbExclusive.Size = new System.Drawing.Size(70, 17);
            this.rbExclusive.TabIndex = 16;
            this.rbExclusive.TabStop = true;
            this.rbExclusive.Text = "Exclusive";
            this.rbExclusive.UseVisualStyleBackColor = true;
            // 
            // rbNonExclusive
            // 
            this.rbNonExclusive.AutoSize = true;
            this.rbNonExclusive.Location = new System.Drawing.Point(23, 138);
            this.rbNonExclusive.Name = "rbNonExclusive";
            this.rbNonExclusive.Size = new System.Drawing.Size(92, 17);
            this.rbNonExclusive.TabIndex = 17;
            this.rbNonExclusive.TabStop = true;
            this.rbNonExclusive.Text = "Non-exclusive";
            this.rbNonExclusive.UseVisualStyleBackColor = true;
            // 
            // groupBoxTagDupElimWnd
            // 
            this.groupBoxTagDupElimWnd.Controls.Add(this.lblTDEWMs);
            this.groupBoxTagDupElimWnd.Controls.Add(this.nUDTDEWMs);
            this.groupBoxTagDupElimWnd.Controls.Add(this.lblTDEWSec);
            this.groupBoxTagDupElimWnd.Controls.Add(this.nUDTDEWSec);
            this.groupBoxTagDupElimWnd.Controls.Add(this.nUDTDEWMin);
            this.groupBoxTagDupElimWnd.Controls.Add(this.lblTDEWMin);
            this.groupBoxTagDupElimWnd.Location = new System.Drawing.Point(126, 105);
            this.groupBoxTagDupElimWnd.Name = "groupBoxTagDupElimWnd";
            this.groupBoxTagDupElimWnd.Size = new System.Drawing.Size(370, 57);
            this.groupBoxTagDupElimWnd.TabIndex = 18;
            this.groupBoxTagDupElimWnd.TabStop = false;
            this.groupBoxTagDupElimWnd.Text = "Tag Duplicate Elimination Window";
            // 
            // lblTDEWMs
            // 
            this.lblTDEWMs.AutoSize = true;
            this.lblTDEWMs.Location = new System.Drawing.Point(300, 26);
            this.lblTDEWMs.Name = "lblTDEWMs";
            this.lblTDEWMs.Size = new System.Drawing.Size(63, 13);
            this.lblTDEWMs.TabIndex = 21;
            this.lblTDEWMs.Text = "milliseconds";
            // 
            // nUDTDEWMs
            // 
            this.nUDTDEWMs.Location = new System.Drawing.Point(235, 24);
            this.nUDTDEWMs.Name = "nUDTDEWMs";
            this.nUDTDEWMs.Size = new System.Drawing.Size(62, 20);
            this.nUDTDEWMs.TabIndex = 20;
            // 
            // lblTDEWSec
            // 
            this.lblTDEWSec.AutoSize = true;
            this.lblTDEWSec.Location = new System.Drawing.Point(187, 26);
            this.lblTDEWSec.Name = "lblTDEWSec";
            this.lblTDEWSec.Size = new System.Drawing.Size(47, 13);
            this.lblTDEWSec.TabIndex = 19;
            this.lblTDEWSec.Text = "seconds";
            // 
            // nUDTDEWSec
            // 
            this.nUDTDEWSec.Location = new System.Drawing.Point(122, 24);
            this.nUDTDEWSec.Name = "nUDTDEWSec";
            this.nUDTDEWSec.Size = new System.Drawing.Size(62, 20);
            this.nUDTDEWSec.TabIndex = 18;
            // 
            // nUDTDEWMin
            // 
            this.nUDTDEWMin.Location = new System.Drawing.Point(12, 24);
            this.nUDTDEWMin.Name = "nUDTDEWMin";
            this.nUDTDEWMin.Size = new System.Drawing.Size(62, 20);
            this.nUDTDEWMin.TabIndex = 17;
            // 
            // lblTDEWMin
            // 
            this.lblTDEWMin.AutoSize = true;
            this.lblTDEWMin.Location = new System.Drawing.Point(77, 26);
            this.lblTDEWMin.Name = "lblTDEWMin";
            this.lblTDEWMin.Size = new System.Drawing.Size(43, 13);
            this.lblTDEWMin.TabIndex = 16;
            this.lblTDEWMin.Text = "minutes";
            // 
            // chkTagDupElimAntDiff
            // 
            this.chkTagDupElimAntDiff.AutoSize = true;
            this.chkTagDupElimAntDiff.Location = new System.Drawing.Point(23, 170);
            this.chkTagDupElimAntDiff.Name = "chkTagDupElimAntDiff";
            this.chkTagDupElimAntDiff.Size = new System.Drawing.Size(243, 17);
            this.chkTagDupElimAntDiff.TabIndex = 19;
            this.chkTagDupElimAntDiff.Text = "Tag Duplicate Eliminate Antenna Differetiation";
            this.chkTagDupElimAntDiff.UseVisualStyleBackColor = true;
            // 
            // groupBoxEventStart
            // 
            this.groupBoxEventStart.Controls.Add(this.cbDisablingAction2);
            this.groupBoxEventStart.Controls.Add(this.cbDisActCon);
            this.groupBoxEventStart.Controls.Add(this.cbDisablingAction1);
            this.groupBoxEventStart.Controls.Add(this.lblInvDisablingAction);
            this.groupBoxEventStart.Controls.Add(this.lblResultantAction);
            this.groupBoxEventStart.Controls.Add(this.cbResultantAction2);
            this.groupBoxEventStart.Controls.Add(this.cbResActCon);
            this.groupBoxEventStart.Controls.Add(this.cbResultantAction1);
            this.groupBoxEventStart.Controls.Add(this.cbEnablingAction2);
            this.groupBoxEventStart.Controls.Add(this.cbEnaActCon);
            this.groupBoxEventStart.Controls.Add(this.lblInvEnablingTrigger);
            this.groupBoxEventStart.Controls.Add(this.cbEnablingTrigger);
            this.groupBoxEventStart.Controls.Add(this.lblInvEnablingAction);
            this.groupBoxEventStart.Controls.Add(this.cbEnablingAction1);
            this.groupBoxEventStart.Controls.Add(this.label7);
            this.groupBoxEventStart.Controls.Add(this.cbDisablingTrigger);
            this.groupBoxEventStart.Controls.Add(this.lblTriggerLogic);
            this.groupBoxEventStart.Controls.Add(this.cbTriggerLogic);
            this.groupBoxEventStart.Location = new System.Drawing.Point(20, 200);
            this.groupBoxEventStart.Name = "groupBoxEventStart";
            this.groupBoxEventStart.Size = new System.Drawing.Size(565, 275);
            this.groupBoxEventStart.TabIndex = 20;
            this.groupBoxEventStart.TabStop = false;
            this.groupBoxEventStart.Text = "Event Start";
            // 
            // lblResultantAction
            // 
            this.lblResultantAction.AutoSize = true;
            this.lblResultantAction.Location = new System.Drawing.Point(6, 130);
            this.lblResultantAction.Name = "lblResultantAction";
            this.lblResultantAction.Size = new System.Drawing.Size(88, 13);
            this.lblResultantAction.TabIndex = 19;
            this.lblResultantAction.Text = "Resultant Action:";
            // 
            // cbResultantAction2
            // 
            this.cbResultantAction2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbResultantAction2.FormattingEnabled = true;
            this.cbResultantAction2.Location = new System.Drawing.Point(143, 154);
            this.cbResultantAction2.Name = "cbResultantAction2";
            this.cbResultantAction2.Size = new System.Drawing.Size(320, 21);
            this.cbResultantAction2.TabIndex = 18;
            // 
            // cbResActCon
            // 
            this.cbResActCon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbResActCon.FormattingEnabled = true;
            this.cbResActCon.Location = new System.Drawing.Point(469, 127);
            this.cbResActCon.Name = "cbResActCon";
            this.cbResActCon.Size = new System.Drawing.Size(71, 21);
            this.cbResActCon.TabIndex = 17;
            // 
            // cbResultantAction1
            // 
            this.cbResultantAction1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbResultantAction1.FormattingEnabled = true;
            this.cbResultantAction1.Location = new System.Drawing.Point(143, 127);
            this.cbResultantAction1.Name = "cbResultantAction1";
            this.cbResultantAction1.Size = new System.Drawing.Size(320, 21);
            this.cbResultantAction1.TabIndex = 16;
            // 
            // cbEnablingAction2
            // 
            this.cbEnablingAction2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEnablingAction2.FormattingEnabled = true;
            this.cbEnablingAction2.Location = new System.Drawing.Point(143, 73);
            this.cbEnablingAction2.Name = "cbEnablingAction2";
            this.cbEnablingAction2.Size = new System.Drawing.Size(320, 21);
            this.cbEnablingAction2.TabIndex = 15;
            // 
            // cbEnaActCon
            // 
            this.cbEnaActCon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEnaActCon.FormattingEnabled = true;
            this.cbEnaActCon.Location = new System.Drawing.Point(469, 46);
            this.cbEnaActCon.Name = "cbEnaActCon";
            this.cbEnaActCon.Size = new System.Drawing.Size(71, 21);
            this.cbEnaActCon.TabIndex = 14;
            // 
            // lblInvDisablingAction
            // 
            this.lblInvDisablingAction.AutoSize = true;
            this.lblInvDisablingAction.Location = new System.Drawing.Point(6, 210);
            this.lblInvDisablingAction.Name = "lblInvDisablingAction";
            this.lblInvDisablingAction.Size = new System.Drawing.Size(133, 13);
            this.lblInvDisablingAction.TabIndex = 20;
            this.lblInvDisablingAction.Text = "Inventory Disabling Action:";
            // 
            // cbDisablingAction1
            // 
            this.cbDisablingAction1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDisablingAction1.FormattingEnabled = true;
            this.cbDisablingAction1.Location = new System.Drawing.Point(143, 208);
            this.cbDisablingAction1.Name = "cbDisablingAction1";
            this.cbDisablingAction1.Size = new System.Drawing.Size(320, 21);
            this.cbDisablingAction1.TabIndex = 21;
            // 
            // cbDisActCon
            // 
            this.cbDisActCon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDisActCon.FormattingEnabled = true;
            this.cbDisActCon.Location = new System.Drawing.Point(469, 208);
            this.cbDisActCon.Name = "cbDisActCon";
            this.cbDisActCon.Size = new System.Drawing.Size(71, 21);
            this.cbDisActCon.TabIndex = 22;
            // 
            // cbDisablingAction2
            // 
            this.cbDisablingAction2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDisablingAction2.FormattingEnabled = true;
            this.cbDisablingAction2.Location = new System.Drawing.Point(143, 235);
            this.cbDisablingAction2.Name = "cbDisablingAction2";
            this.cbDisablingAction2.Size = new System.Drawing.Size(320, 21);
            this.cbDisablingAction2.TabIndex = 23;
            // 
            // frmEvent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(604, 541);
            this.Controls.Add(this.groupBoxEventStart);
            this.Controls.Add(this.chkTagDupElimAntDiff);
            this.Controls.Add(this.groupBoxTagDupElimWnd);
            this.Controls.Add(this.rbNonExclusive);
            this.Controls.Add(this.rbExclusive);
            this.Controls.Add(this.lblExclusivity);
            this.Controls.Add(this.chkLog);
            this.Controls.Add(this.chkEnable);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.cbProfile);
            this.Controls.Add(this.txtDesc);
            this.Controls.Add(this.cbID);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblEventID);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmEvent";
            this.Text = "Event";
            this.Load += new System.EventHandler(this.frmEvent_Load);
            this.groupBoxTagDupElimWnd.ResumeLayout(false);
            this.groupBoxTagDupElimWnd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTDEWMs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTDEWSec)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDTDEWMin)).EndInit();
            this.groupBoxEventStart.ResumeLayout(false);
            this.groupBoxEventStart.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEventID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTriggerLogic;
        private System.Windows.Forms.Label lblInvEnablingAction;
        private System.Windows.Forms.ComboBox cbID;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.ComboBox cbProfile;
        private System.Windows.Forms.ComboBox cbTriggerLogic;
        private System.Windows.Forms.ComboBox cbEnablingAction1;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.CheckBox chkEnable;
        private System.Windows.Forms.CheckBox chkLog;
        private System.Windows.Forms.Label lblInvEnablingTrigger;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbEnablingTrigger;
        private System.Windows.Forms.ComboBox cbDisablingTrigger;
        private System.Windows.Forms.Label lblExclusivity;
        private System.Windows.Forms.RadioButton rbExclusive;
        private System.Windows.Forms.RadioButton rbNonExclusive;
        private System.Windows.Forms.GroupBox groupBoxTagDupElimWnd;
        private System.Windows.Forms.NumericUpDown nUDTDEWSec;
        private System.Windows.Forms.NumericUpDown nUDTDEWMin;
        private System.Windows.Forms.Label lblTDEWMin;
        private System.Windows.Forms.NumericUpDown nUDTDEWMs;
        private System.Windows.Forms.Label lblTDEWSec;
        private System.Windows.Forms.Label lblTDEWMs;
        private System.Windows.Forms.CheckBox chkTagDupElimAntDiff;
        private System.Windows.Forms.GroupBox groupBoxEventStart;
        private System.Windows.Forms.ComboBox cbEnaActCon;
        private System.Windows.Forms.ComboBox cbEnablingAction2;
        private System.Windows.Forms.ComboBox cbResultantAction2;
        private System.Windows.Forms.ComboBox cbResActCon;
        private System.Windows.Forms.ComboBox cbResultantAction1;
        private System.Windows.Forms.Label lblResultantAction;
        private System.Windows.Forms.Label lblInvDisablingAction;
        private System.Windows.Forms.ComboBox cbDisablingAction1;
        private System.Windows.Forms.ComboBox cbDisablingAction2;
        private System.Windows.Forms.ComboBox cbDisActCon;
    }
}