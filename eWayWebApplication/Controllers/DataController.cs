using eWayCRM.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace eWayWebApplication
{
    public class DataController
    {
        internal static string lastEmail = string.Empty;

        /// <summary>
        /// Search Contacts
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public static Dictionary<string, string> SearchContacts(string email)
        {
            var result = string.Empty;
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();

            if (ValidateEmail(email) == false)
            {
                keyValuePairs.Add("Error", "Entered email is not valid email address.");
                return keyValuePairs;
            }

            Connection wcfConnection = new Connection(
                "https://free.eway-crm.com/31994",
                "api",
                Connection.HashPassword("ApiTrial@eWay-CRM"),
                "ExampleApplication101",
                "MachineExampleApplication101"
            );

            string json = @"{
                    transmitObject:
                    { Email1Address: '" + email + "' }," +
                    "includeProfilePictures: false }";

            try
            {
                Newtonsoft.Json.Linq.JObject jObject = Newtonsoft.Json.Linq.JObject.Parse(json);

                Newtonsoft.Json.Linq.JObject jresult = wcfConnection.CallMethod("SearchContacts", jObject);

                if (jresult != null)
                {
                    object[] resultData = jresult["Data"].ToArray();
                    Newtonsoft.Json.Linq.JToken[] array = jresult["Data"].ToArray();

                    if (resultData.Length > 0)
                    {
                        var data = resultData[0];

                        foreach (var item in array[0])
                        {
                            Newtonsoft.Json.Linq.JProperty propObj = (Newtonsoft.Json.Linq.JProperty)item;
                            keyValuePairs.Add(propObj.Name, propObj.Value.ToString());
                        }
                    }
                    else
                    {
                        keyValuePairs.Add("Error", jresult["Description"].ToString());
                    }
                    result = jresult.ToString();
                }
            }
            catch (Exception exception)
            {
                keyValuePairs.Add("Error", exception.Message);
            }

            lastEmail = email;
            //
            wcfConnection.LogOut();

            return keyValuePairs;
        }

        private static bool ValidateEmail(string email)
        {
            Regex reg = new Regex("^([a-zA-Z0-9_\\-\\.]+)@([a-zA-Z0-9_\\-\\.]+)\\.([a-zA-Z]{2,5})$");
            if (!reg.IsMatch(email))
            {
                return false;
            }
            return true;
        }
    }
}