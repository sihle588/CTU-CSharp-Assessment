using System;

namespace HomeAffairsDigitalIdentityProcessor
{
    class CitizenProfile
    {
        // Properties
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; private set; }
        public string CitizenshipStatus { get; set; }

        // Constructor
        public CitizenProfile(string name, string id, string citizenship)
        {
            FullName = name;
            IDNumber = id;
            CitizenshipStatus = citizenship;
            Age = CalculateAge();
        }

        // Age calculation method
        private int CalculateAge()
        {
            string birthPart = IDNumber.Substring(0, 6);

            int year = int.Parse(birthPart.Substring(0, 2));
            int month = int.Parse(birthPart.Substring(2, 2));
            int day = int.Parse(birthPart.Substring(4, 2));

            int fullYear = (year <= DateTime.Now.Year % 100)
                ? 2000 + year
                : 1900 + year;

            DateTime birthDate = new DateTime(fullYear, month, day);
            int age = DateTime.Now.Year - birthDate.Year;

            if (birthDate > DateTime.Now.AddYears(-age))
                age--;

            return age;
        }

        // ID validation
        public string ValidateID()
        {
            if (IDNumber.Length != 13)
                return "Invalid ID: Must contain 13 digits.";

            if (!long.TryParse(IDNumber, out _))
                return "Invalid ID: Must contain numeric digits only.";

            if (Age < 0 || Age > 120)
                return "Invalid ID: Age calculation failed.";

            return "Valid ID. Citizen is " + Age + " years old.";
        }
    }
}