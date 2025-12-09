using eWayWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace eWayWebApplication
{
    public partial class ContactPerson : System.Web.UI.Page
    {
        //private string lastEmail = string.Empty;

        private ContactDetail currentContact;

        protected void Page_Load(object sender, EventArgs e)
        {
            base.OnInit(e);
            btnSearch.Click += BtnSearch_Click; 
        }

        /// <summary>
        /// BtnSearch_Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(personEmail.Value))
            {
                //var data = DataController.SearchContacts(personemail.Value);
                GetContactByEmail(personEmail.Value);
            }
            //if (!string.IsNullOrWhiteSpace(inputemail.Value))
            //{
            //    //string selValue = inputemail.Value;
            //    GetContactByEmail(inputemail.Value);
            //}
        }

        /// <summary>
        /// Search contact by email
        /// </summary>
        /// <param name="_email"></param>
        /// <returns></returns>
        public ContactDetail GetContactByEmail(string _email)
        {
            ContactDetail contactDetail = new ContactDetail();

            if (!string.IsNullOrWhiteSpace(DataController.lastEmail) && string.IsNullOrEmpty(this.personEmail.Value))
            {
                _email = DataController.lastEmail;
                this.personEmail.Value = DataController.lastEmail;
                this.inputemail.Value = DataController.lastEmail;
            }

            if (!string.IsNullOrWhiteSpace(_email))
            {
                var data = DataController.SearchContacts(_email);
                if (data != null)
                {
                    if (data.Count > 1)
                    {
                        contactDetail.FirstName = data["FirstName"];
                        contactDetail.LastName = data["LastName"];
                        contactDetail.FileAs = data["FileAs"];
                        contactDetail.Email1Address = data["Email1Address"];
                        contactDetail.TelephoneNumber1 = data["TelephoneNumber1"];
                        contactDetail.Title = data["Title"];
                        contactDetail.Note = data["Note"];
                        contactDetail.HomeAddressCity = data["HomeAddressCity"];
                        contactDetail.HomeAddressStreet = data["HomeAddressStreet"];
                        contactDetail.HomeAddressPostalCode = data["HomeAddressPostalCode"];
                        contactDetail.HomeAddressState = data["HomeAddressState"];
                        contactDetail.BusinessAddressCity = data["BusinessAddressCity"];
                        contactDetail.BusinessAddressStreet = data["BusinessAddressStreet"];
                        contactDetail.BusinessAddressPostalCode = data["BusinessAddressPostalCode"];
                        contactDetail.BusinessAddressState = data["BusinessAddressState"];
                        //
                        this.contactDetail.DataBind();
                    }
                    else
                    {
                        contactDetail.FileAs = data["Error"];
                        this.contactDetail.DataBind();
                    }
                }
                //lastEmail = _email;
            }
            else
            {
                contactDetail.FileAs = "Please enter email address to input textbox to search contact.";
            }
            return contactDetail;
        }

        /// <summary>
        /// Get initial contact
        /// </summary>
        /// <returns></returns>
        public ContactDetail GetContact()
        {
            ContactDetail contactDetail = new ContactDetail();
            string _email;
            if (!string.IsNullOrWhiteSpace(DataController.lastEmail) && string.IsNullOrEmpty(this.personEmail.Value))
            {
                _email = DataController.lastEmail;
                this.personEmail.Value = DataController.lastEmail;
            }
            else
            {
                _email = personEmail.Value;
            }

            if (!string.IsNullOrWhiteSpace(_email))
            {
                var data = DataController.SearchContacts(personEmail.Value);
                if (data != null)
                {
                    if (data.Count > 1)
                    {
                        contactDetail.FirstName = data["FirstName"];
                        contactDetail.LastName = data["LastName"];
                        contactDetail.FileAs = data["FileAs"];
                        contactDetail.Email1Address = data["Email1Address"];
                        contactDetail.TelephoneNumber1 = data["TelephoneNumber1"];
                        contactDetail.Title = data["Title"];
                        contactDetail.Note = data["Note"];
                        contactDetail.HomeAddressCity = data["HomeAddressCity"];
                        contactDetail.HomeAddressStreet = data["HomeAddressStreet"];
                        contactDetail.HomeAddressPostalCode = data["HomeAddressPostalCode"];
                        contactDetail.HomeAddressState = data["HomeAddressState"];
                        contactDetail.BusinessAddressCity = data["BusinessAddressCity"];
                        contactDetail.BusinessAddressStreet = data["BusinessAddressStreet"];
                        contactDetail.BusinessAddressPostalCode = data["BusinessAddressPostalCode"];
                        contactDetail.BusinessAddressState = data["BusinessAddressState"];
                        currentContact = contactDetail;
                    }
                    else
                    {
                        contactDetail.FileAs = data["Error"];
                    }
                }
                //lastEmail = _email;
            }
            else
            {
                contactDetail.FileAs = "Please enter email address to input textbox to search contact.";
            }
            return contactDetail;
        }

        protected void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        protected void emails_Changed(object sender, EventArgs e)
        {

        }

    }
}