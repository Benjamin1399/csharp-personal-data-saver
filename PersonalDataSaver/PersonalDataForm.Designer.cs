namespace PersonalDataSaver
{
    partial class PersonalDataForm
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
            this.appHeadingLabel = new System.Windows.Forms.Label();
            this.firstNameLabel = new System.Windows.Forms.Label();
            this.lastNameLabel = new System.Windows.Forms.Label();
            this.dobLabel = new System.Windows.Forms.Label();
            this.firstNameTextBox = new System.Windows.Forms.TextBox();
            this.lastNameTextBox = new System.Windows.Forms.TextBox();
            this.dobCalender = new System.Windows.Forms.MonthCalendar();
            this.SavePersonalDataButton = new System.Windows.Forms.Button();
            this.addressTitleListBox = new System.Windows.Forms.ListBox();
            this.addressDetailsListBox = new System.Windows.Forms.ListBox();
            this.AddAddress = new System.Windows.Forms.Button();
            this.addressesSavedLabel = new System.Windows.Forms.Label();
            this.addressDetailsLabel = new System.Windows.Forms.Label();
            this.usersSavedLabel = new System.Windows.Forms.Label();
            this.usersSavedListBox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // appHeadingLabel
            // 
            this.appHeadingLabel.AutoSize = true;
            this.appHeadingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.appHeadingLabel.Location = new System.Drawing.Point(344, 9);
            this.appHeadingLabel.Name = "appHeadingLabel";
            this.appHeadingLabel.Size = new System.Drawing.Size(703, 36);
            this.appHeadingLabel.TabIndex = 0;
            this.appHeadingLabel.Text = "Welcome to the Personal Data Saver Application";
            // 
            // firstNameLabel
            // 
            this.firstNameLabel.AutoSize = true;
            this.firstNameLabel.Location = new System.Drawing.Point(23, 79);
            this.firstNameLabel.Name = "firstNameLabel";
            this.firstNameLabel.Size = new System.Drawing.Size(288, 32);
            this.firstNameLabel.TabIndex = 1;
            this.firstNameLabel.Text = "Enter your First Name";
            // 
            // lastNameLabel
            // 
            this.lastNameLabel.AutoSize = true;
            this.lastNameLabel.Location = new System.Drawing.Point(23, 147);
            this.lastNameLabel.Name = "lastNameLabel";
            this.lastNameLabel.Size = new System.Drawing.Size(287, 32);
            this.lastNameLabel.TabIndex = 2;
            this.lastNameLabel.Text = "Enter your Last Name";
            // 
            // dobLabel
            // 
            this.dobLabel.AutoSize = true;
            this.dobLabel.Location = new System.Drawing.Point(24, 213);
            this.dobLabel.Name = "dobLabel";
            this.dobLabel.Size = new System.Drawing.Size(228, 32);
            this.dobLabel.TabIndex = 3;
            this.dobLabel.Text = "Enter your D.O.B";
            // 
            // firstNameTextBox
            // 
            this.firstNameTextBox.Location = new System.Drawing.Point(328, 76);
            this.firstNameTextBox.Name = "firstNameTextBox";
            this.firstNameTextBox.Size = new System.Drawing.Size(266, 38);
            this.firstNameTextBox.TabIndex = 0;
            // 
            // lastNameTextBox
            // 
            this.lastNameTextBox.Location = new System.Drawing.Point(328, 141);
            this.lastNameTextBox.Name = "lastNameTextBox";
            this.lastNameTextBox.Size = new System.Drawing.Size(266, 38);
            this.lastNameTextBox.TabIndex = 1;
            // 
            // dobCalender
            // 
            this.dobCalender.Location = new System.Drawing.Point(328, 213);
            this.dobCalender.MaxDate = new System.DateTime(2026, 12, 1, 0, 0, 0, 0);
            this.dobCalender.Name = "dobCalender";
            this.dobCalender.ShowToday = false;
            this.dobCalender.ShowTodayCircle = false;
            this.dobCalender.TabIndex = 3;
            // 
            // SavePersonalDataButton
            // 
            this.SavePersonalDataButton.Location = new System.Drawing.Point(176, 483);
            this.SavePersonalDataButton.Name = "SavePersonalDataButton";
            this.SavePersonalDataButton.Size = new System.Drawing.Size(135, 41);
            this.SavePersonalDataButton.TabIndex = 4;
            this.SavePersonalDataButton.Text = "Save Data";
            this.SavePersonalDataButton.UseVisualStyleBackColor = true;
            this.SavePersonalDataButton.Click += new System.EventHandler(this.SavePersonalDataButton_Click);
            // 
            // addressTitleListBox
            // 
            this.addressTitleListBox.FormattingEnabled = true;
            this.addressTitleListBox.ItemHeight = 31;
            this.addressTitleListBox.Location = new System.Drawing.Point(882, 89);
            this.addressTitleListBox.Name = "addressTitleListBox";
            this.addressTitleListBox.Size = new System.Drawing.Size(195, 345);
            this.addressTitleListBox.TabIndex = 5;
            this.addressTitleListBox.SelectedIndexChanged += new System.EventHandler(this.addressTitleListBox_SelectedIndexChanged);
            // 
            // addressDetailsListBox
            // 
            this.addressDetailsListBox.FormattingEnabled = true;
            this.addressDetailsListBox.ItemHeight = 31;
            this.addressDetailsListBox.Location = new System.Drawing.Point(1102, 89);
            this.addressDetailsListBox.Name = "addressDetailsListBox";
            this.addressDetailsListBox.Size = new System.Drawing.Size(387, 345);
            this.addressDetailsListBox.TabIndex = 6;
            // 
            // AddAddress
            // 
            this.AddAddress.Location = new System.Drawing.Point(774, 483);
            this.AddAddress.Name = "AddAddress";
            this.AddAddress.Size = new System.Drawing.Size(607, 41);
            this.AddAddress.TabIndex = 7;
            this.AddAddress.Text = "Proceed to Address Information";
            this.AddAddress.UseVisualStyleBackColor = true;
            this.AddAddress.Click += new System.EventHandler(this.AddAddress_Click);
            // 
            // addressesSavedLabel
            // 
            this.addressesSavedLabel.AutoSize = true;
            this.addressesSavedLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addressesSavedLabel.Location = new System.Drawing.Point(877, 57);
            this.addressesSavedLabel.Name = "addressesSavedLabel";
            this.addressesSavedLabel.Size = new System.Drawing.Size(176, 29);
            this.addressesSavedLabel.TabIndex = 8;
            this.addressesSavedLabel.Text = "Address Saved";
            // 
            // addressDetailsLabel
            // 
            this.addressDetailsLabel.AutoSize = true;
            this.addressDetailsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addressDetailsLabel.Location = new System.Drawing.Point(1097, 57);
            this.addressDetailsLabel.Name = "addressDetailsLabel";
            this.addressDetailsLabel.Size = new System.Drawing.Size(284, 29);
            this.addressDetailsLabel.TabIndex = 9;
            this.addressDetailsLabel.Text = "Selected Address Details";
            // 
            // usersSavedLabel
            // 
            this.usersSavedLabel.AutoSize = true;
            this.usersSavedLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usersSavedLabel.Location = new System.Drawing.Point(656, 57);
            this.usersSavedLabel.Name = "usersSavedLabel";
            this.usersSavedLabel.Size = new System.Drawing.Size(150, 29);
            this.usersSavedLabel.TabIndex = 11;
            this.usersSavedLabel.Text = "Users Saved";
            // 
            // usersSavedListBox
            // 
            this.usersSavedListBox.FormattingEnabled = true;
            this.usersSavedListBox.ItemHeight = 31;
            this.usersSavedListBox.Location = new System.Drawing.Point(661, 89);
            this.usersSavedListBox.Name = "usersSavedListBox";
            this.usersSavedListBox.Size = new System.Drawing.Size(195, 345);
            this.usersSavedListBox.TabIndex = 10;
            this.usersSavedListBox.SelectedIndexChanged += new System.EventHandler(this.usersSavedListBox_SelectedIndexChanged);
            // 
            // PersonalDataForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1521, 555);
            this.Controls.Add(this.usersSavedLabel);
            this.Controls.Add(this.usersSavedListBox);
            this.Controls.Add(this.addressDetailsLabel);
            this.Controls.Add(this.addressesSavedLabel);
            this.Controls.Add(this.AddAddress);
            this.Controls.Add(this.addressDetailsListBox);
            this.Controls.Add(this.addressTitleListBox);
            this.Controls.Add(this.SavePersonalDataButton);
            this.Controls.Add(this.dobCalender);
            this.Controls.Add(this.lastNameTextBox);
            this.Controls.Add(this.firstNameTextBox);
            this.Controls.Add(this.dobLabel);
            this.Controls.Add(this.lastNameLabel);
            this.Controls.Add(this.firstNameLabel);
            this.Controls.Add(this.appHeadingLabel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "PersonalDataForm";
            this.Text = "Personal Data Form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label appHeadingLabel;
        private System.Windows.Forms.Label firstNameLabel;
        private System.Windows.Forms.Label lastNameLabel;
        private System.Windows.Forms.Label dobLabel;
        private System.Windows.Forms.TextBox firstNameTextBox;
        private System.Windows.Forms.TextBox lastNameTextBox;
        private System.Windows.Forms.MonthCalendar dobCalender;
        private System.Windows.Forms.Button SavePersonalDataButton;
        private System.Windows.Forms.ListBox addressTitleListBox;
        private System.Windows.Forms.ListBox addressDetailsListBox;
        private System.Windows.Forms.Button AddAddress;
        private System.Windows.Forms.Label addressesSavedLabel;
        private System.Windows.Forms.Label addressDetailsLabel;
        private System.Windows.Forms.Label usersSavedLabel;
        private System.Windows.Forms.ListBox usersSavedListBox;
    }
}

