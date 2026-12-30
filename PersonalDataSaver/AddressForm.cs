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
    public partial class AddressForm : Form
    {
        //public event EventHandler<AddressModel> OnAddressSaved;
        ISaveAddress _parent;

        public AddressForm(ISaveAddress parent)
        {
            InitializeComponent();

            _parent = parent;
        }

        private void SavePersonalDataButton_Click(object sender, EventArgs e)
        {
            string addressId = "";
            string streetAddress = "";
            string suburb = "";
            string city = "";
            string province = "";
            string postalCode = "";

            addressId = addressIdTextBox.Text;
            streetAddress = streetAddressTextBox.Text;
            suburb = suburbTextBox.Text;
            city = cityTextBox.Text;
            province = provinceTextBox.Text;
            postalCode = postalCodeTextBox.Text;

            AddressModel address = new AddressModel();
            address.AddressID = addressId;
            address.StreetAddress = streetAddress;
            address.Suburb = suburb;
            address.City = city;
            address.Province = province;
            address.PostalCode = postalCode;

            MessageBox.Show($"Address {addressId} Saved", "Saved Address Information", MessageBoxButtons.OK);

            //OnAddressSaved?.Invoke(this, address);

            _parent.SaveAddress(address);

            this.Close();
        }
    }
}
