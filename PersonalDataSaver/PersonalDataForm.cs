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
            addressForm.Show();
        }
    }
}
