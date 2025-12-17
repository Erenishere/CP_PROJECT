using System;

namespace BloodBankManagementSystem.Models
{
    /// <summary>
    /// Represents a blood donor in the system
    /// </summary>
    public class Donor
    {
        public string DonorID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string BloodGroup { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime LastDonationDate { get; set; }
        public DateTime RegistrationDate { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Donor()
        {
            RegistrationDate = DateTime.Now;
            LastDonationDate = DateTime.Now;
        }

        /// <summary>
        /// Constructor with parameters
        /// </summary>
        public Donor(string donorID, string name, int age, string gender, string bloodGroup, 
                     string contactNumber, string email, string address, DateTime lastDonationDate)
        {
            DonorID = donorID;
            Name = name;
            Age = age;
            Gender = gender;
            BloodGroup = bloodGroup;
            ContactNumber = contactNumber;
            Email = email;
            Address = address;
            LastDonationDate = lastDonationDate;
            RegistrationDate = DateTime.Now;
        }

        /// <summary>
        /// Convert donor to CSV format for file storage
        /// </summary>
        public string ToCSV()
        {
            return $"{DonorID},{Name},{Age},{Gender},{BloodGroup},{ContactNumber},{Email},{Address},{LastDonationDate:yyyy-MM-dd},{RegistrationDate:yyyy-MM-dd}";
        }

        /// <summary>
        /// Create donor from CSV string
        /// </summary>
        public static Donor FromCSV(string csvLine)
        {
            string[] parts = csvLine.Split(',');
            if (parts.Length != 10)
                return null;

            return new Donor
            {
                DonorID = parts[0],
                Name = parts[1],
                Age = int.Parse(parts[2]),
                Gender = parts[3],
                BloodGroup = parts[4],
                ContactNumber = parts[5],
                Email = parts[6],
                Address = parts[7],
                LastDonationDate = DateTime.Parse(parts[8]),
                RegistrationDate = DateTime.Parse(parts[9])
            };
        }

        public override string ToString()
        {
            return $"{DonorID} - {Name} ({BloodGroup})";
        }
    }
}
