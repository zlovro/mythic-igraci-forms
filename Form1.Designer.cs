namespace mythic_igraci_forms
{
    partial class Form1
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
            this.comboBoxCat1 = new System.Windows.Forms.ComboBox();
            this.label1       = new System.Windows.Forms.Label();
            this.label2       = new System.Windows.Forms.Label();
            this.comboBoxCat2 = new System.Windows.Forms.ComboBox();
            this.tablePlayers = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.tablePlayers)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBoxCat1
            // 
            this.comboBoxCat1.AutoCompleteMode     =  System.Windows.Forms.AutoCompleteMode.Suggest;
            this.comboBoxCat1.AutoCompleteSource   =  System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxCat1.FormattingEnabled    =  true;
            this.comboBoxCat1.Location             =  new System.Drawing.Point(120, 8);
            this.comboBoxCat1.Name                 =  "comboBoxCat1";
            this.comboBoxCat1.Size                 =  new System.Drawing.Size(292, 21);
            this.comboBoxCat1.TabIndex             =  0;
            this.comboBoxCat1.SelectedIndexChanged += new System.EventHandler(this.comboBoxCat1_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.Location  = new System.Drawing.Point(14, 6);
            this.label1.Name      = "label1";
            this.label1.Size      = new System.Drawing.Size(100, 23);
            this.label1.TabIndex  = 1;
            this.label1.Text      = "Category 1:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Location  = new System.Drawing.Point(14, 29);
            this.label2.Name      = "label2";
            this.label2.Size      = new System.Drawing.Size(100, 23);
            this.label2.TabIndex  = 3;
            this.label2.Text      = "Category 2:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxCat2
            // 
            this.comboBoxCat2.AutoCompleteMode     =  System.Windows.Forms.AutoCompleteMode.Suggest;
            this.comboBoxCat2.AutoCompleteSource   =  System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxCat2.FormattingEnabled    =  true;
            this.comboBoxCat2.Location             =  new System.Drawing.Point(120, 31);
            this.comboBoxCat2.Name                 =  "comboBoxCat2";
            this.comboBoxCat2.Size                 =  new System.Drawing.Size(292, 21);
            this.comboBoxCat2.TabIndex             =  2;
            this.comboBoxCat2.SelectedIndexChanged += new System.EventHandler(this.comboBoxCat2_SelectedIndexChanged);
            // 
            // tablePlayers
            // 
            this.tablePlayers.AllowUserToAddRows          = false;
            this.tablePlayers.AllowUserToDeleteRows       = false;
            this.tablePlayers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tablePlayers.Location                    = new System.Drawing.Point(14, 55);
            this.tablePlayers.Name                        = "tablePlayers";
            this.tablePlayers.ReadOnly                    = true;
            this.tablePlayers.Size                        = new System.Drawing.Size(398, 592);
            this.tablePlayers.TabIndex                    = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(419, 659);
            this.Controls.Add(this.tablePlayers);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBoxCat2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxCat1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.tablePlayers)).EndInit();
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.DataGridView tablePlayers;
        private System.Windows.Forms.ComboBox     comboBoxCat1;
        private System.Windows.Forms.Label        label2;
        private System.Windows.Forms.Label        label1;
        private System.Windows.Forms.ComboBox     comboBoxCat2;

        #endregion

    }
}