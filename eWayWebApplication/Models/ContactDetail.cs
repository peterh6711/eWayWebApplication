using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace eWayWebApplication.Models
{
    public class ContactDetail
    {
        public Guid ContactId { get; set; }

        public string FileAs { get; set; }

        public string BusinessAddressCity { get; set; }
        public string BusinessAddressCountryEn { get; set; }
        public string BusinessAddressPostalCode { get; set; }
        public string BusinessAddressState { get; set; }
        public string BusinessAddressStreet { get; set; }
        public string Company { get; set; }
        public string Department { get; set; }
        public string Email1Address { get; set; }
        public string FirstName { get; set; }
        public string HomeAddressCity { get; set; }
        public string HomeAddressCountryEn { get; set; }
        public string HomeAddressPostalCode { get; set; }
        public string HomeAddressState { get; set; }
        public string HomeAddressStreet { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Note { get; set; }
        public string ProfilePicture { get; set; }
        public string TelephoneNumber1 { get; set; }
        public string TelephoneNumber1Normalized { get; set; }
        public string Title { get; set; }
        public string TypeEn { get; set; }
        public string WebPage { get; set; }

    }
}