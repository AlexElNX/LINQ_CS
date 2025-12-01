using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz14
{
    internal class Company
    {
        public string CompanyName { get; set; }
        public string CompanyType { get; set; }
        public string OwnerFullName { get; set; }
        public string Address { get; set; }
        public int NumberOfEmployees { get; set; }
        public DateTime Founded { get; set; }


        public Company() : this("Undefined", "Undefined", "Undefined", "Undefined", 0, new DateTime(1900, 01, 01)) { }
        public Company(string companyName,
            string companyType, 
            string ownerFullName, 
            string address,
            int numberOfEmployees,
            DateTime founded)
        {
            CompanyName = companyName; 
            CompanyType = companyType;
            OwnerFullName = ownerFullName;
            Address = address;
            NumberOfEmployees = numberOfEmployees;
            Founded = founded;
        }

        public override string ToString()
        {
            return $"Company name: {CompanyName} \nYear of Foundation: {Founded.ToShortDateString()}" +
                $"\nCompany Type: {CompanyType}  \nOwner's Full Name: {OwnerFullName}  " +
                $"\nAddress: {Address}  \nNumber of Employees: {NumberOfEmployees}\n\n";

        }

    }
}
