using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using InterviewWinfromsApp.dataAccess;

namespace InterviewWinfromsApp.model
{
    internal class Class1
    {
        public static void AddNewPeople(string jsonText)
        {
            List<PersonJson> people = JsonSerializer.Deserialize<List<PersonJson>>(jsonText);

            foreach (PersonJson p in people)
            {
                Db.AddNewPerson(p);
            }

        }
    }

    internal class PersonJson
    {
        public string FName { get; set; }
        public string LName { get; set; }
        public string NickName { get; set; }
        public string email { get; set; }
        public string Add1 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
    }

}
