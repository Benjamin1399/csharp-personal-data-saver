using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserLibrary.Models;

namespace PersonalDataSaver
{
    public partial class PersonalDataForm : Form
    {
        public List<AddressModel> locallySavedAddresses = new List<AddressModel>();
        public PersonalDataForm()
        {
            InitializeComponent();

            dobCalender.MaxDate = DateTime.Now; // Set max date to current date at runtime of application
        }

        private void SavePersonalDataButton_Click(object sender, EventArgs e)
        {
            string firstName = "";
            string lastName = "";
            DateTime dob;

            firstName = firstNameTextBox.Text;
            lastName = lastNameTextBox.Text;
            dob = dobCalender.SelectionStart.Date;
    
            PersonModel person = new PersonModel()
            {
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = dob
            };

            MessageBox.Show($"Personal Data Saved {firstName}!", "Data Saved", MessageBoxButtons.OK);
        }

        private void AddAddress_Click(object sender, EventArgs e)
        {
            AddressForm addressForm = new AddressForm();

            addressForm.OnAddressSaved += AddressForm_OnAddressSaved;

            addressForm.Show();
        }

        private void AddressForm_OnAddressSaved(object sender, AddressModel e)
        {
            locallySavedAddresses.Add(e);
            addressTitleListBox.Items.Add(e.AddressID);
        }

        private void addressTitleListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            addressDetailsListBox.Items.Clear();

            int addressIndex = addressTitleListBox.SelectedIndex;

            addressDetailsListBox.Items.Add($"Street: {locallySavedAddresses[addressIndex].StreetAddress}");
            addressDetailsListBox.Items.Add($"Suburb: {locallySavedAddresses[addressIndex].Suburb}");
            addressDetailsListBox.Items.Add($"City: {locallySavedAddresses[addressIndex].City}");
            addressDetailsListBox.Items.Add($"Province: {locallySavedAddresses[addressIndex].Province}");
            addressDetailsListBox.Items.Add($"Postal Code: {locallySavedAddresses[addressIndex].PostalCode}");
        }
    }
}
