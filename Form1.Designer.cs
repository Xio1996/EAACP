namespace EAACP
{
    partial class frmCP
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCP));
            this.flpMain = new System.Windows.Forms.FlowLayoutPanel();
            this.btnQuickObs = new System.Windows.Forms.Button();
            this.btnStelSync = new System.Windows.Forms.Button();
            this.btnDSA = new System.Windows.Forms.Button();
            this.panelDSOOptions = new System.Windows.Forms.Panel();
            this.chkDSS = new System.Windows.Forms.CheckBox();
            this.chkMBM = new System.Windows.Forms.CheckBox();
            this.chkDSOImage = new System.Windows.Forms.CheckBox();
            this.chkAllDSO = new System.Windows.Forms.CheckBox();
            this.btnAddtoAP = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.btnSearchOptions = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnInfoTextOption = new System.Windows.Forms.Button();
            this.btnSetInfoText = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnTelescopeTrackingOptions = new System.Windows.Forms.Button();
            this.btnTelescopeTracking = new System.Windows.Forms.Button();
            this.btnShowTelescope = new System.Windows.Forms.Button();
            this.btnConfig = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.flpMain.SuspendLayout();
            this.panelDSOOptions.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // flpMain
            // 
            this.flpMain.Controls.Add(this.btnQuickObs);
            this.flpMain.Controls.Add(this.btnStelSync);
            this.flpMain.Controls.Add(this.btnDSA);
            this.flpMain.Controls.Add(this.panelDSOOptions);
            this.flpMain.Controls.Add(this.btnAddtoAP);
            this.flpMain.Controls.Add(this.panel1);
            this.flpMain.Controls.Add(this.panel2);
            this.flpMain.Controls.Add(this.panel3);
            this.flpMain.Controls.Add(this.btnShowTelescope);
            this.flpMain.Controls.Add(this.btnConfig);
            this.flpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMain.Location = new System.Drawing.Point(0, 0);
            this.flpMain.Name = "flpMain";
            this.flpMain.Size = new System.Drawing.Size(164, 490);
            this.flpMain.TabIndex = 0;
            // 
            // btnQuickObs
            // 
            this.btnQuickObs.BackColor = System.Drawing.SystemColors.Control;
            this.btnQuickObs.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuickObs.Location = new System.Drawing.Point(3, 3);
            this.btnQuickObs.Name = "btnQuickObs";
            this.btnQuickObs.Size = new System.Drawing.Size(146, 42);
            this.btnQuickObs.TabIndex = 0;
            this.btnQuickObs.Text = "Quick Observation";
            this.btnQuickObs.UseVisualStyleBackColor = true;
            this.btnQuickObs.Click += new System.EventHandler(this.btnQuickObs_Click);
            // 
            // btnStelSync
            // 
            this.btnStelSync.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStelSync.Location = new System.Drawing.Point(3, 51);
            this.btnStelSync.Name = "btnStelSync";
            this.btnStelSync.Size = new System.Drawing.Size(146, 42);
            this.btnStelSync.TabIndex = 1;
            this.btnStelSync.Text = "Stellarium Sync";
            this.btnStelSync.UseVisualStyleBackColor = true;
            this.btnStelSync.Click += new System.EventHandler(this.btnStelSync_Click);
            // 
            // btnDSA
            // 
            this.btnDSA.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDSA.Location = new System.Drawing.Point(3, 99);
            this.btnDSA.Name = "btnDSA";
            this.btnDSA.Size = new System.Drawing.Size(146, 42);
            this.btnDSA.TabIndex = 2;
            this.btnDSA.Text = "SharpCap DSA";
            this.btnDSA.UseVisualStyleBackColor = true;
            this.btnDSA.Click += new System.EventHandler(this.btnDSA_Click);
            // 
            // panelDSOOptions
            // 
            this.panelDSOOptions.Controls.Add(this.chkDSS);
            this.panelDSOOptions.Controls.Add(this.chkMBM);
            this.panelDSOOptions.Controls.Add(this.chkDSOImage);
            this.panelDSOOptions.Controls.Add(this.chkAllDSO);
            this.panelDSOOptions.Location = new System.Drawing.Point(3, 147);
            this.panelDSOOptions.Name = "panelDSOOptions";
            this.panelDSOOptions.Size = new System.Drawing.Size(146, 45);
            this.panelDSOOptions.TabIndex = 5;
            // 
            // chkDSS
            // 
            this.chkDSS.AutoSize = true;
            this.chkDSS.Location = new System.Drawing.Point(72, 3);
            this.chkDSS.Name = "chkDSS";
            this.chkDSS.Size = new System.Drawing.Size(48, 17);
            this.chkDSS.TabIndex = 3;
            this.chkDSS.Text = "DSS";
            this.chkDSS.UseVisualStyleBackColor = true;
            // 
            // chkMBM
            // 
            this.chkMBM.AutoSize = true;
            this.chkMBM.Location = new System.Drawing.Point(3, 28);
            this.chkMBM.Name = "chkMBM";
            this.chkMBM.Size = new System.Drawing.Size(51, 17);
            this.chkMBM.TabIndex = 2;
            this.chkMBM.Text = "MBM";
            this.chkMBM.UseVisualStyleBackColor = true;
            this.chkMBM.CheckedChanged += new System.EventHandler(this.chkMBM_CheckedChanged);
            // 
            // chkDSOImage
            // 
            this.chkDSOImage.AutoSize = true;
            this.chkDSOImage.Checked = true;
            this.chkDSOImage.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDSOImage.Location = new System.Drawing.Point(71, 25);
            this.chkDSOImage.Name = "chkDSOImage";
            this.chkDSOImage.Size = new System.Drawing.Size(69, 17);
            this.chkDSOImage.TabIndex = 1;
            this.chkDSOImage.Text = "DSO Img";
            this.chkDSOImage.UseVisualStyleBackColor = true;
            this.chkDSOImage.CheckedChanged += new System.EventHandler(this.chkDSOImage_CheckedChanged);
            // 
            // chkAllDSO
            // 
            this.chkAllDSO.AutoSize = true;
            this.chkAllDSO.Location = new System.Drawing.Point(3, 3);
            this.chkAllDSO.Name = "chkAllDSO";
            this.chkAllDSO.Size = new System.Drawing.Size(63, 17);
            this.chkAllDSO.TabIndex = 0;
            this.chkAllDSO.Text = "All DSO";
            this.chkAllDSO.UseVisualStyleBackColor = true;
            this.chkAllDSO.CheckedChanged += new System.EventHandler(this.chkAllDSO_CheckedChanged);
            // 
            // btnAddtoAP
            // 
            this.btnAddtoAP.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddtoAP.Location = new System.Drawing.Point(3, 198);
            this.btnAddtoAP.Name = "btnAddtoAP";
            this.btnAddtoAP.Size = new System.Drawing.Size(146, 42);
            this.btnAddtoAP.TabIndex = 3;
            this.btnAddtoAP.Text = "Add to AP";
            this.btnAddtoAP.UseVisualStyleBackColor = true;
            this.btnAddtoAP.Click += new System.EventHandler(this.btnAddtoAP_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnClearSearch);
            this.panel1.Controls.Add(this.btnSearchOptions);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Location = new System.Drawing.Point(3, 246);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(149, 42);
            this.panel1.TabIndex = 6;
            // 
            // btnClearSearch
            // 
            this.btnClearSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearSearch.Location = new System.Drawing.Point(71, 0);
            this.btnClearSearch.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(34, 42);
            this.btnClearSearch.TabIndex = 8;
            this.btnClearSearch.Text = "X";
            this.btnClearSearch.UseVisualStyleBackColor = true;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);
            // 
            // btnSearchOptions
            // 
            this.btnSearchOptions.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchOptions.Location = new System.Drawing.Point(106, 0);
            this.btnSearchOptions.Margin = new System.Windows.Forms.Padding(0);
            this.btnSearchOptions.Name = "btnSearchOptions";
            this.btnSearchOptions.Size = new System.Drawing.Size(40, 42);
            this.btnSearchOptions.TabIndex = 7;
            this.btnSearchOptions.Text = "Opt";
            this.btnSearchOptions.UseVisualStyleBackColor = true;
            this.btnSearchOptions.Click += new System.EventHandler(this.btnSearchOptions_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(0, 0);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(69, 42);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnInfoTextOption);
            this.panel2.Controls.Add(this.btnSetInfoText);
            this.panel2.Location = new System.Drawing.Point(3, 294);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(149, 42);
            this.panel2.TabIndex = 7;
            // 
            // btnInfoTextOption
            // 
            this.btnInfoTextOption.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInfoTextOption.Location = new System.Drawing.Point(106, 0);
            this.btnInfoTextOption.Margin = new System.Windows.Forms.Padding(0);
            this.btnInfoTextOption.Name = "btnInfoTextOption";
            this.btnInfoTextOption.Size = new System.Drawing.Size(40, 42);
            this.btnInfoTextOption.TabIndex = 7;
            this.btnInfoTextOption.Text = "Opt";
            this.btnInfoTextOption.UseVisualStyleBackColor = true;
            this.btnInfoTextOption.Click += new System.EventHandler(this.btnInfoTextOption_Click);
            // 
            // btnSetInfoText
            // 
            this.btnSetInfoText.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetInfoText.Location = new System.Drawing.Point(0, 0);
            this.btnSetInfoText.Margin = new System.Windows.Forms.Padding(0);
            this.btnSetInfoText.Name = "btnSetInfoText";
            this.btnSetInfoText.Size = new System.Drawing.Size(105, 42);
            this.btnSetInfoText.TabIndex = 6;
            this.btnSetInfoText.Text = "Object Text";
            this.btnSetInfoText.UseVisualStyleBackColor = true;
            this.btnSetInfoText.Click += new System.EventHandler(this.btnSetInfoText_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnTelescopeTrackingOptions);
            this.panel3.Controls.Add(this.btnTelescopeTracking);
            this.panel3.Location = new System.Drawing.Point(3, 342);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(149, 42);
            this.panel3.TabIndex = 8;
            // 
            // btnTelescopeTrackingOptions
            // 
            this.btnTelescopeTrackingOptions.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTelescopeTrackingOptions.Location = new System.Drawing.Point(106, 0);
            this.btnTelescopeTrackingOptions.Margin = new System.Windows.Forms.Padding(0);
            this.btnTelescopeTrackingOptions.Name = "btnTelescopeTrackingOptions";
            this.btnTelescopeTrackingOptions.Size = new System.Drawing.Size(40, 42);
            this.btnTelescopeTrackingOptions.TabIndex = 7;
            this.btnTelescopeTrackingOptions.Text = "Opt";
            this.btnTelescopeTrackingOptions.UseVisualStyleBackColor = true;
            this.btnTelescopeTrackingOptions.Click += new System.EventHandler(this.btnTelescopeTrackingOptions_Click);
            // 
            // btnTelescopeTracking
            // 
            this.btnTelescopeTracking.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTelescopeTracking.Location = new System.Drawing.Point(0, 0);
            this.btnTelescopeTracking.Margin = new System.Windows.Forms.Padding(0);
            this.btnTelescopeTracking.Name = "btnTelescopeTracking";
            this.btnTelescopeTracking.Size = new System.Drawing.Size(105, 42);
            this.btnTelescopeTracking.TabIndex = 6;
            this.btnTelescopeTracking.Text = "Telescope Trailing OFF";
            this.btnTelescopeTracking.UseVisualStyleBackColor = true;
            this.btnTelescopeTracking.Click += new System.EventHandler(this.btnTelescopeTracking_Click);
            // 
            // btnShowTelescope
            // 
            this.btnShowTelescope.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowTelescope.Location = new System.Drawing.Point(3, 390);
            this.btnShowTelescope.Name = "btnShowTelescope";
            this.btnShowTelescope.Size = new System.Drawing.Size(146, 42);
            this.btnShowTelescope.TabIndex = 9;
            this.btnShowTelescope.Text = "Show Scope Location";
            this.btnShowTelescope.UseVisualStyleBackColor = true;
            this.btnShowTelescope.Click += new System.EventHandler(this.btnShowTelescope_Click);
            // 
            // btnConfig
            // 
            this.btnConfig.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfig.Location = new System.Drawing.Point(3, 438);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(146, 42);
            this.btnConfig.TabIndex = 4;
            this.btnConfig.Text = "Configuration";
            this.btnConfig.UseVisualStyleBackColor = true;
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            // 
            // frmCP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(164, 490);
            this.Controls.Add(this.flpMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1243, 529);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(169, 85);
            this.Name = "frmCP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "EAA CP (0.7)";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmCP_FormClosing);
            this.Load += new System.EventHandler(this.frmCP_Load);
            this.flpMain.ResumeLayout(false);
            this.panelDSOOptions.ResumeLayout(false);
            this.panelDSOOptions.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpMain;
        private System.Windows.Forms.Button btnQuickObs;
        private System.Windows.Forms.Button btnStelSync;
        private System.Windows.Forms.Button btnDSA;
        private System.Windows.Forms.Panel panelDSOOptions;
        private System.Windows.Forms.CheckBox chkAllDSO;
        private System.Windows.Forms.CheckBox chkDSOImage;
        private System.Windows.Forms.CheckBox chkMBM;
        private System.Windows.Forms.CheckBox chkDSS;
        private System.Windows.Forms.Button btnAddtoAP;
        private System.Windows.Forms.Button btnConfig;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSearchOptions;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnInfoTextOption;
        private System.Windows.Forms.Button btnSetInfoText;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnTelescopeTrackingOptions;
        private System.Windows.Forms.Button btnTelescopeTracking;
        private System.Windows.Forms.Button btnShowTelescope;
    }
}

