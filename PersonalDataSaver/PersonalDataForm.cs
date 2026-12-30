using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserLibrary.Interfaces;
using UserLibrary.Models;

namespace PersonalDataSaver
{
    public partial class PersonalDataForm : Form, ISaveAddress
    {
        List<PersonModel> people = new List<PersonModel>();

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

            people.Add(person);
            usersSavedListBox.Items.Add(person.FirstName);

            MessageBox.Show($"Personal Data Saved {firstName}!", "Data Saved", MessageBoxButtons.OK);
        }

        private void AddAddress_Click(object sender, EventArgs e)
        {
            AddressForm addressForm = new AddressForm(this);

            //addressForm.OnAddressSaved += AddressForm_OnAddressSaved;

            addressForm.Show();
        }

        /*private void AddressForm_OnAddressSaved(object sender, AddressModel e)
        {
            int person;

            for (person = 0; person < people.Count; person++)
            {
                if (people[person].FirstName.Equals(firstNameTextBox.Text))
                {
                    break;
                }
            }

            if (person < people.Count)
            {
                people[person].Addresses.Add(e);
                addressTitleListBox.Items.Add(e.AddressID);
            }
            else
            {
                MessageBox.Show("No user has been added to system as yet.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }*/

        private void usersSavedListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            addressTitleListBox.Items.Clear();
            addressDetailsListBox.Items.Clear();

            int personIndex = usersSavedListBox.SelectedIndex;

            foreach (AddressModel address in people[personIndex].Addresses)
            {
                addressTitleListBox.Items.Add(address.AddressID);
            }
        }

        private void addressTitleListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            addressDetailsListBox.Items.Clear();

            int personIndex = usersSavedListBox.SelectedIndex;

            if (personIndex == -1)
            {
                MessageBox.Show("Please select user", "User not selected", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                int addressIndex = addressTitleListBox.SelectedIndex;

                addressDetailsListBox.Items.Add($"Street: {people[personIndex].Addresses[addressIndex].StreetAddress}");
                addressDetailsListBox.Items.Add($"Suburb: {people[personIndex].Addresses[addressIndex].Suburb}");
                addressDetailsListBox.Items.Add($"City: {people[personIndex].Addresses[addressIndex].City}");
                addressDetailsListBox.Items.Add($"Province: {people[personIndex].Addresses[addressIndex].Province}");
                addressDetailsListBox.Items.Add($"Postal Code: {people[personIndex].Addresses[addressIndex].PostalCode}");
            }
        }

        public void SaveAddress(AddressModel address)
        {
            int person;

            for (person = 0; person < people.Count; person++)
            {
                if (people[person].FirstName.Equals(firstNameTextBox.Text))
                {
                    break;
                }
            }

            if (person < people.Count)
            {
                people[person].Addresses.Add(address);
                addressTitleListBox.Items.Add(address.AddressID);
            }
            else
            {
                MessageBox.Show("No user has been added to system as yet.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
