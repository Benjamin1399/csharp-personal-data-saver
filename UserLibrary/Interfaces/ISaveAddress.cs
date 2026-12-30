using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserLibrary.Models;

namespace UserLibrary.Interfaces
{
    public interface ISaveAddress
    {
        void SaveAddress(AddressModel address);
    }
}
