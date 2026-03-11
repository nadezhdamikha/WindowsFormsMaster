namespace WindowsFormsMaster.AppForms
{
    partial class CreateUpdatePartnerForm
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
            System.Windows.Forms.Label partnerNameLabel;
            System.Windows.Forms.Label partnerTypeIdLabel;
            System.Windows.Forms.Label ratingLabel;
            System.Windows.Forms.Label addressLabel;
            System.Windows.Forms.Label ceoLabel;
            System.Windows.Forms.Label phoneLabel;
            System.Windows.Forms.Label emailLabel;
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.newPartnerAttentionBackground = new System.Windows.Forms.Button();
            this.titleLabelAttentionFont = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.master_pol_mikhailova_nadezhdaDataSet = new WindowsFormsMaster.master_pol_mikhailova_nadezhdaDataSet();
            this.partnerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.partnerTableAdapter = new WindowsFormsMaster.master_pol_mikhailova_nadezhdaDataSetTableAdapters.PartnerTableAdapter();
            this.tableAdapterManager = new WindowsFormsMaster.master_pol_mikhailova_nadezhdaDataSetTableAdapters.TableAdapterManager();
            this.partnerNameTextBox = new System.Windows.Forms.TextBox();
            this.partnerTypeIdComboBox = new System.Windows.Forms.ComboBox();
            this.ratingTextBox = new System.Windows.Forms.TextBox();
            this.addressTextBox = new System.Windows.Forms.TextBox();
            this.ceoTextBox = new System.Windows.Forms.TextBox();
            this.phoneMaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.saveAttentionBackground = new System.Windows.Forms.Button();
            this.ratingHintAttentionFont = new System.Windows.Forms.Label();
            this.partnerTypeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.partnerTypeTableAdapter = new WindowsFormsMaster.master_pol_mikhailova_nadezhdaDataSetTableAdapters.PartnerTypeTableAdapter();
            partnerNameLabel = new System.Windows.Forms.Label();
            partnerTypeIdLabel = new System.Windows.Forms.Label();
            ratingLabel = new System.Windows.Forms.Label();
            addressLabel = new System.Windows.Forms.Label();
            ceoLabel = new System.Windows.Forms.Label();
            phoneLabel = new System.Windows.Forms.Label();
            emailLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.master_pol_mikhailova_nadezhdaDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.partnerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.partnerTypeBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer
            // 
            this.splitContainer.BackColor = System.Drawing.Color.Transparent;
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer.Location = new System.Drawing.Point(0, 0);
            this.splitContainer.Margin = new System.Windows.Forms.Padding(0);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.newPartnerAttentionBackground);
            this.splitContainer.Panel1.Controls.Add(this.titleLabelAttentionFont);
            this.splitContainer.Panel1.Controls.Add(this.pictureBox1);
            this.splitContainer.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer_Panel1_Paint);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.AutoScroll = true;
            this.splitContainer.Panel2.Controls.Add(this.ratingHintAttentionFont);
            this.splitContainer.Panel2.Controls.Add(this.saveAttentionBackground);
            this.splitContainer.Panel2.Controls.Add(partnerNameLabel);
            this.splitContainer.Panel2.Controls.Add(this.partnerNameTextBox);
            this.splitContainer.Panel2.Controls.Add(partnerTypeIdLabel);
            this.splitContainer.Panel2.Controls.Add(this.partnerTypeIdComboBox);
            this.splitContainer.Panel2.Controls.Add(ratingLabel);
            this.splitContainer.Panel2.Controls.Add(this.ratingTextBox);
            this.splitContainer.Panel2.Controls.Add(addressLabel);
            this.splitContainer.Panel2.Controls.Add(this.addressTextBox);
            this.splitContainer.Panel2.Controls.Add(ceoLabel);
            this.splitContainer.Panel2.Controls.Add(this.ceoTextBox);
            this.splitContainer.Panel2.Controls.Add(phoneLabel);
            this.splitContainer.Panel2.Controls.Add(this.phoneMaskedTextBox);
            this.splitContainer.Panel2.Controls.Add(emailLabel);
            this.splitContainer.Panel2.Controls.Add(this.emailTextBox);
            this.splitContainer.Panel2.Padding = new System.Windows.Forms.Padding(20, 0, 20, 20);
            this.splitContainer.Size = new System.Drawing.Size(415, 442);
            this.splitContainer.SplitterDistance = 90;
            this.splitContainer.TabIndex = 2;
            // 
            // newPartnerAttentionBackground
            // 
            this.newPartnerAttentionBackground.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.newPartnerAttentionBackground.Location = new System.Drawing.Point(89, 40);
            this.newPartnerAttentionBackground.Name = "newPartnerAttentionBackground";
            this.newPartnerAttentionBackground.Size = new System.Drawing.Size(150, 30);
            this.newPartnerAttentionBackground.TabIndex = 3;
            this.newPartnerAttentionBackground.Text = "Новый партнер";
            this.newPartnerAttentionBackground.UseVisualStyleBackColor = false;
            this.newPartnerAttentionBackground.Click += new System.EventHandler(this.newPartnerAttentionBackground_Click);
            // 
            // titleLabelAttentionFont
            // 
            this.titleLabelAttentionFont.AutoSize = true;
            this.titleLabelAttentionFont.Location = new System.Drawing.Point(86, 20);
            this.titleLabelAttentionFont.Margin = new System.Windows.Forms.Padding(0);
            this.titleLabelAttentionFont.Name = "titleLabelAttentionFont";
            this.titleLabelAttentionFont.Size = new System.Drawing.Size(127, 16);
            this.titleLabelAttentionFont.TabIndex = 1;
            this.titleLabelAttentionFont.Text = "НОВЫЙ ПАРТНЕР";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsMaster.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(20, 20);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(50, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // master_pol_mikhailova_nadezhdaDataSet
            // 
            this.master_pol_mikhailova_nadezhdaDataSet.DataSetName = "master_pol_mikhailova_nadezhdaDataSet";
            this.master_pol_mikhailova_nadezhdaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // partnerBindingSource
            // 
            this.partnerBindingSource.DataMember = "Partner";
            this.partnerBindingSource.DataSource = this.master_pol_mikhailova_nadezhdaDataSet;
            // 
            // partnerTableAdapter
            // 
            this.partnerTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.MaterialTypeTableAdapter = null;
            this.tableAdapterManager.PartnerProductTableAdapter = null;
            this.tableAdapterManager.PartnerTableAdapter = this.partnerTableAdapter;
            this.tableAdapterManager.PartnerTypeTableAdapter = this.partnerTypeTableAdapter;
            this.tableAdapterManager.ProductTableAdapter = null;
            this.tableAdapterManager.ProductTypeTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = WindowsFormsMaster.master_pol_mikhailova_nadezhdaDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // partnerNameLabel
            // 
            partnerNameLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            partnerNameLabel.AutoSize = true;
            partnerNameLabel.Location = new System.Drawing.Point(12, 27);
            partnerNameLabel.Name = "partnerNameLabel";
            partnerNameLabel.Size = new System.Drawing.Size(106, 16);
            partnerNameLabel.TabIndex = 0;
            partnerNameLabel.Text = "Наименование";
            // 
            // partnerNameTextBox
            // 
            this.partnerNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.partnerNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.partnerBindingSource, "PartnerName", true));
            this.partnerNameTextBox.Location = new System.Drawing.Point(120, 24);
            this.partnerNameTextBox.Name = "partnerNameTextBox";
            this.partnerNameTextBox.Size = new System.Drawing.Size(217, 22);
            this.partnerNameTextBox.TabIndex = 1;
            // 
            // partnerTypeIdLabel
            // 
            partnerTypeIdLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            partnerTypeIdLabel.AutoSize = true;
            partnerTypeIdLabel.Location = new System.Drawing.Point(11, 52);
            partnerTypeIdLabel.Name = "partnerTypeIdLabel";
            partnerTypeIdLabel.Size = new System.Drawing.Size(32, 16);
            partnerTypeIdLabel.TabIndex = 2;
            partnerTypeIdLabel.Text = "Тип";
            // 
            // partnerTypeIdComboBox
            // 
            this.partnerTypeIdComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.partnerTypeIdComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.partnerBindingSource, "PartnerTypeId", true));
            this.partnerTypeIdComboBox.DataSource = this.partnerTypeBindingSource;
            this.partnerTypeIdComboBox.DisplayMember = "PartnerTypeName";
            this.partnerTypeIdComboBox.FormattingEnabled = true;
            this.partnerTypeIdComboBox.Location = new System.Drawing.Point(120, 52);
            this.partnerTypeIdComboBox.Name = "partnerTypeIdComboBox";
            this.partnerTypeIdComboBox.Size = new System.Drawing.Size(217, 24);
            this.partnerTypeIdComboBox.TabIndex = 3;
            this.partnerTypeIdComboBox.ValueMember = "IdPartnerType";
            // 
            // ratingLabel
            // 
            ratingLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            ratingLabel.AutoSize = true;
            ratingLabel.Location = new System.Drawing.Point(12, 82);
            ratingLabel.Name = "ratingLabel";
            ratingLabel.Size = new System.Drawing.Size(61, 16);
            ratingLabel.TabIndex = 4;
            ratingLabel.Text = "Рейтинг";
            // 
            // ratingTextBox
            // 
            this.ratingTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ratingTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.partnerBindingSource, "Rating", true));
            this.ratingTextBox.Location = new System.Drawing.Point(120, 82);
            this.ratingTextBox.Name = "ratingTextBox";
            this.ratingTextBox.Size = new System.Drawing.Size(217, 22);
            this.ratingTextBox.TabIndex = 5;
            // 
            // addressLabel
            // 
            addressLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            addressLabel.AutoSize = true;
            addressLabel.Location = new System.Drawing.Point(12, 141);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new System.Drawing.Size(47, 16);
            addressLabel.TabIndex = 6;
            addressLabel.Text = "Адрес";
            // 
            // addressTextBox
            // 
            this.addressTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.addressTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.partnerBindingSource, "Address", true));
            this.addressTextBox.Location = new System.Drawing.Point(120, 138);
            this.addressTextBox.Name = "addressTextBox";
            this.addressTextBox.Size = new System.Drawing.Size(217, 22);
            this.addressTextBox.TabIndex = 7;
            // 
            // ceoLabel
            // 
            ceoLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            ceoLabel.AutoSize = true;
            ceoLabel.Location = new System.Drawing.Point(12, 169);
            ceoLabel.Name = "ceoLabel";
            ceoLabel.Size = new System.Drawing.Size(70, 16);
            ceoLabel.TabIndex = 8;
            ceoLabel.Text = "Директор";
            // 
            // ceoTextBox
            // 
            this.ceoTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ceoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.partnerBindingSource, "Ceo", true));
            this.ceoTextBox.Location = new System.Drawing.Point(120, 166);
            this.ceoTextBox.Name = "ceoTextBox";
            this.ceoTextBox.Size = new System.Drawing.Size(217, 22);
            this.ceoTextBox.TabIndex = 9;
            // 
            // phoneLabel
            // 
            phoneLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            phoneLabel.AutoSize = true;
            phoneLabel.Location = new System.Drawing.Point(12, 197);
            phoneLabel.Name = "phoneLabel";
            phoneLabel.Size = new System.Drawing.Size(67, 16);
            phoneLabel.TabIndex = 10;
            phoneLabel.Text = "Телефон";
            // 
            // phoneMaskedTextBox
            // 
            this.phoneMaskedTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.phoneMaskedTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.partnerBindingSource, "Phone", true));
            this.phoneMaskedTextBox.Location = new System.Drawing.Point(120, 194);
            this.phoneMaskedTextBox.Mask = "+ 0 000 000 00 00";
            this.phoneMaskedTextBox.Name = "phoneMaskedTextBox";
            this.phoneMaskedTextBox.Size = new System.Drawing.Size(217, 22);
            this.phoneMaskedTextBox.TabIndex = 11;
            // 
            // emailLabel
            // 
            emailLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            emailLabel.AutoSize = true;
            emailLabel.Location = new System.Drawing.Point(12, 225);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new System.Drawing.Size(41, 16);
            emailLabel.TabIndex = 12;
            emailLabel.Text = "Email";
            // 
            // emailTextBox
            // 
            this.emailTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.emailTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.partnerBindingSource, "Email", true));
            this.emailTextBox.Location = new System.Drawing.Point(120, 222);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(217, 22);
            this.emailTextBox.TabIndex = 13;
            // 
            // saveAttentionBackground
            // 
            this.saveAttentionBackground.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.saveAttentionBackground.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.saveAttentionBackground.Location = new System.Drawing.Point(15, 259);
            this.saveAttentionBackground.Name = "saveAttentionBackground";
            this.saveAttentionBackground.Size = new System.Drawing.Size(353, 48);
            this.saveAttentionBackground.TabIndex = 14;
            this.saveAttentionBackground.Text = "Сохранить";
            this.saveAttentionBackground.UseVisualStyleBackColor = false;
            this.saveAttentionBackground.Click += new System.EventHandler(this.saveAttentionBackground_Click);
            // 
            // ratingHintAttentionFont
            // 
            this.ratingHintAttentionFont.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ratingHintAttentionFont.AutoSize = true;
            this.ratingHintAttentionFont.Location = new System.Drawing.Point(127, 107);
            this.ratingHintAttentionFont.Margin = new System.Windows.Forms.Padding(0);
            this.ratingHintAttentionFont.Name = "ratingHintAttentionFont";
            this.ratingHintAttentionFont.Size = new System.Drawing.Size(210, 16);
            this.ratingHintAttentionFont.TabIndex = 15;
            this.ratingHintAttentionFont.Text = "Целое неотрицательное число";
            this.ratingHintAttentionFont.Click += new System.EventHandler(this.ratingHintAttentionFont_Click);
            // 
            // partnerTypeBindingSource
            // 
            this.partnerTypeBindingSource.DataMember = "PartnerType";
            this.partnerTypeBindingSource.DataSource = this.master_pol_mikhailova_nadezhdaDataSet;
            // 
            // partnerTypeTableAdapter
            // 
            this.partnerTypeTableAdapter.ClearBeforeFill = true;
            // 
            // CreateUpdatePartnerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(415, 442);
            this.Controls.Add(this.splitContainer);
            this.Name = "CreateUpdatePartnerForm";
            this.Text = "CreateUpdatePartnerForm";
            this.Load += new System.EventHandler(this.CreateUpdatePartnerForm_Load);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel1.PerformLayout();
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.master_pol_mikhailova_nadezhdaDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.partnerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.partnerTypeBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.Label titleLabelAttentionFont;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button newPartnerAttentionBackground;
        private master_pol_mikhailova_nadezhdaDataSet master_pol_mikhailova_nadezhdaDataSet;
        private System.Windows.Forms.BindingSource partnerBindingSource;
        private master_pol_mikhailova_nadezhdaDataSetTableAdapters.PartnerTableAdapter partnerTableAdapter;
        private master_pol_mikhailova_nadezhdaDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox partnerNameTextBox;
        private System.Windows.Forms.ComboBox partnerTypeIdComboBox;
        private System.Windows.Forms.TextBox ratingTextBox;
        private System.Windows.Forms.TextBox addressTextBox;
        private System.Windows.Forms.TextBox ceoTextBox;
        private System.Windows.Forms.MaskedTextBox phoneMaskedTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.Button saveAttentionBackground;
        private System.Windows.Forms.Label ratingHintAttentionFont;
        private master_pol_mikhailova_nadezhdaDataSetTableAdapters.PartnerTypeTableAdapter partnerTypeTableAdapter;
        private System.Windows.Forms.BindingSource partnerTypeBindingSource;
    }
}