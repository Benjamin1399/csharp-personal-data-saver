namespace PersonalDataSaver
{
    partial class AddressForm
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
            this.appAddressHeadingLabel = new System.Windows.Forms.Label();
            this.streetAddressLabel = new System.Windows.Forms.Label();
            this.suburbLabel = new System.Windows.Forms.Label();
            this.cityLabel = new System.Windows.Forms.Label();
            this.provinceLabel = new System.Windows.Forms.Label();
            this.postalCodeLabel = new System.Windows.Forms.Label();
            this.streetAddressTextBox = new System.Windows.Forms.TextBox();
            this.suburbTextBox = new System.Windows.Forms.TextBox();
            this.cityTextBox = new System.Windows.Forms.TextBox();
            this.provinceTextBox = new System.Windows.Forms.TextBox();
            this.postalCodeTextBox = new System.Windows.Forms.TextBox();
            this.SavePersonalDataButton = new System.Windows.Forms.Button();
            this.addressIDLabel = new System.Windows.Forms.Label();
            this.addressIdTextBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // appAddressHeadingLabel
            // 
            this.appAddressHeadingLabel.AutoSize = true;
            this.appAddressHeadingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.appAddressHeadingLabel.Location = new System.Drawing.Point(105, 9);
            this.appAddressHeadingLabel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.appAddressHeadingLabel.Name = "appAddressHeadingLabel";
            this.appAddressHeadingLabel.Size = new System.Drawing.Size(703, 36);
            this.appAddressHeadingLabel.TabIndex = 1;
            this.appAddressHeadingLabel.Text = "Welcome to the Personal Data Saver Application";
            // 
            // streetAddressLabel
            // 
            this.streetAddressLabel.AutoSize = true;
            this.streetAddressLabel.Location = new System.Drawing.Point(116, 132);
            this.streetAddressLabel.Name = "streetAddressLabel";
            this.streetAddressLabel.Size = new System.Drawing.Size(338, 32);
            this.streetAddressLabel.TabIndex = 2;
            this.streetAddressLabel.Text = "Enter your Street Address";
            // 
            // suburbLabel
            // 
            this.suburbLabel.AutoSize = true;
            this.suburbLabel.Location = new System.Drawing.Point(116, 185);
            this.suburbLabel.Name = "suburbLabel";
            this.suburbLabel.Size = new System.Drawing.Size(243, 32);
            this.suburbLabel.TabIndex = 3;
            this.suburbLabel.Text = "Enter your Suburb";
            // 
            // cityLabel
            // 
            this.cityLabel.AutoSize = true;
            this.cityLabel.Location = new System.Drawing.Point(116, 236);
            this.cityLabel.Name = "cityLabel";
            this.cityLabel.Size = new System.Drawing.Size(200, 32);
            this.cityLabel.TabIndex = 4;
            this.cityLabel.Text = "Enter your City";
            // 
            // provinceLabel
            // 
            this.provinceLabel.AutoSize = true;
            this.provinceLabel.Location = new System.Drawing.Point(116, 285);
            this.provinceLabel.Name = "provinceLabel";
            this.provinceLabel.Size = new System.Drawing.Size(262, 32);
            this.provinceLabel.TabIndex = 5;
            this.provinceLabel.Text = "Enter your Province";
            // 
            // postalCodeLabel
            // 
            this.postalCodeLabel.AutoSize = true;
            this.postalCodeLabel.Location = new System.Drawing.Point(116, 340);
            this.postalCodeLabel.Name = "postalCodeLabel";
            this.postalCodeLabel.Size = new System.Drawing.Size(306, 32);
            this.postalCodeLabel.TabIndex = 6;
            this.postalCodeLabel.Text = "Enter your Postal Code";
            // 
            // streetAddressTextBox
            // 
            this.streetAddressTextBox.Location = new System.Drawing.Point(460, 129);
            this.streetAddressTextBox.Name = "streetAddressTextBox";
            this.streetAddressTextBox.Size = new System.Drawing.Size(266, 38);
            this.streetAddressTextBox.TabIndex = 7;
            // 
            // suburbTextBox
            // 
            this.suburbTextBox.Location = new System.Drawing.Point(460, 182);
            this.suburbTextBox.Name = "suburbTextBox";
            this.suburbTextBox.Size = new System.Drawing.Size(266, 38);
            this.suburbTextBox.TabIndex = 8;
            // 
            // cityTextBox
            // 
            this.cityTextBox.Location = new System.Drawing.Point(460, 233);
            this.cityTextBox.Name = "cityTextBox";
            this.cityTextBox.Size = new System.Drawing.Size(266, 38);
            this.cityTextBox.TabIndex = 9;
            // 
            // provinceTextBox
            // 
            this.provinceTextBox.Location = new System.Drawing.Point(460, 282);
            this.provinceTextBox.Name = "provinceTextBox";
            this.provinceTextBox.Size = new System.Drawing.Size(266, 38);
            this.provinceTextBox.TabIndex = 10;
            // 
            // postalCodeTextBox
            // 
            this.postalCodeTextBox.Location = new System.Drawing.Point(460, 337);
            this.postalCodeTextBox.Name = "postalCodeTextBox";
            this.postalCodeTextBox.Size = new System.Drawing.Size(266, 38);
            this.postalCodeTextBox.TabIndex = 11;
            // 
            // SavePersonalDataButton
            // 
            this.SavePersonalDataButton.Location = new System.Drawing.Point(122, 405);
            this.SavePersonalDataButton.Name = "SavePersonalDataButton";
            this.SavePersonalDataButton.Size = new System.Drawing.Size(135, 41);
            this.SavePersonalDataButton.TabIndex = 12;
            this.SavePersonalDataButton.Text = "Save Data";
            this.SavePersonalDataButton.UseVisualStyleBackColor = true;
            this.SavePersonalDataButton.Click += new System.EventHandler(this.SavePersonalDataButton_Click);
            // 
            // addressIDLabel
            // 
            this.addressIDLabel.AutoSize = true;
            this.addressIDLabel.Location = new System.Drawing.Point(116, 77);
            this.addressIDLabel.Name = "addressIDLabel";
            this.addressIDLabel.Size = new System.Drawing.Size(152, 32);
            this.addressIDLabel.TabIndex = 13;
            this.addressIDLabel.Text = "Address ID";
            // 
            // addressIdTextBox
            // 
            this.addressIdTextBox.Location = new System.Drawing.Point(460, 74);
            this.addressIdTextBox.Name = "addressIdTextBox";
            this.addressIdTextBox.Size = new System.Drawing.Size(266, 38);
            this.addressIdTextBox.TabIndex = 14;
            // 
            // AddressForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(925, 467);
            this.Controls.Add(this.addressIdTextBox);
            this.Controls.Add(this.addressIDLabel);
            this.Controls.Add(this.SavePersonalDataButton);
            this.Controls.Add(this.postalCodeTextBox);
            this.Controls.Add(this.provinceTextBox);
            this.Controls.Add(this.cityTextBox);
            this.Controls.Add(this.suburbTextBox);
            this.Controls.Add(this.streetAddressTextBox);
            this.Controls.Add(this.postalCodeLabel);
            this.Controls.Add(this.provinceLabel);
            this.Controls.Add(this.cityLabel);
            this.Controls.Add(this.suburbLabel);
            this.Controls.Add(this.streetAddressLabel);
            this.Controls.Add(this.appAddressHeadingLabel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "AddressForm";
            this.Text = "Address Form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label appAddressHeadingLabel;
        private System.Windows.Forms.Label streetAddressLabel;
        private System.Windows.Forms.Label suburbLabel;
        private System.Windows.Forms.Label cityLabel;
        private System.Windows.Forms.Label provinceLabel;
        private System.Windows.Forms.Label postalCodeLabel;
        private System.Windows.Forms.TextBox streetAddressTextBox;
        private System.Windows.Forms.TextBox suburbTextBox;
        private System.Windows.Forms.TextBox cityTextBox;
        private System.Windows.Forms.TextBox provinceTextBox;
        private System.Windows.Forms.TextBox postalCodeTextBox;
        private System.Windows.Forms.Button SavePersonalDataButton;
        private System.Windows.Forms.Label addressIDLabel;
        private System.Windows.Forms.TextBox addressIdTextBox;
    }
}