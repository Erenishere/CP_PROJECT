using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BloodBankManagementSystem.Models;

namespace BloodBankManagementSystem.Services
{
    /// <summary>
    /// Handles all file operations for donor data storage
    /// </summary>
    public class FileManager
    {
        private static readonly string DataFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "donors.csv");

        /// <summary>
        /// Ensure data directory and file exist
        /// </summary>
        private static void EnsureDataFileExists()
        {
            string directory = Path.GetDirectoryName(DataFilePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(DataFilePath))
            {
                File.Create(DataFilePath).Close();
            }
        }

        /// <summary>
        /// Save all donors to file
        /// </summary>
        public static void SaveDonors(List<Donor> donors)
        {
            try
            {
                EnsureDataFileExists();
                List<string> lines = new List<string>();

                foreach (Donor donor in donors)
                {
                    lines.Add(donor.ToCSV());
                }

                File.WriteAllLines(DataFilePath, lines);
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving donors to file: " + ex.Message);
            }
        }

        /// <summary>
        /// Load all donors from file
        /// </summary>
        public static List<Donor> LoadDonors()
        {
            List<Donor> donors = new List<Donor>();

            try
            {
                EnsureDataFileExists();

                if (File.Exists(DataFilePath))
                {
                    string[] lines = File.ReadAllLines(DataFilePath);

                    foreach (string line in lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            Donor donor = Donor.FromCSV(line);
                            if (donor != null)
                            {
                                donors.Add(donor);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading donors from file: " + ex.Message);
            }

            return donors;
        }

        /// <summary>
        /// Generate next unique donor ID
        /// </summary>
        public static string GetNextDonorID()
        {
            List<Donor> donors = LoadDonors();

            if (donors.Count == 0)
            {
                return "D001";
            }

            // Extract numeric part from last donor ID and increment
            string lastID = donors.Last().DonorID;
            int numericPart = int.Parse(lastID.Substring(1));
            int nextNumber = numericPart + 1;

            return "D" + nextNumber.ToString("D3");
        }

        /// <summary>
        /// Add a new donor
        /// </summary>
        public static void AddDonor(Donor donor)
        {
            List<Donor> donors = LoadDonors();
            donors.Add(donor);
            SaveDonors(donors);
        }

        /// <summary>
        /// Update an existing donor
        /// </summary>
        public static void UpdateDonor(Donor updatedDonor)
        {
            List<Donor> donors = LoadDonors();
            int index = donors.FindIndex(d => d.DonorID == updatedDonor.DonorID);

            if (index != -1)
            {
                donors[index] = updatedDonor;
                SaveDonors(donors);
            }
            else
            {
                throw new Exception("Donor not found!");
            }
        }

        /// <summary>
        /// Delete a donor by ID
        /// </summary>
        public static void DeleteDonor(string donorID)
        {
            List<Donor> donors = LoadDonors();
            donors.RemoveAll(d => d.DonorID == donorID);
            SaveDonors(donors);
        }

        /// <summary>
        /// Search donors by blood group
        /// </summary>
        public static List<Donor> SearchByBloodGroup(string bloodGroup)
        {
            List<Donor> allDonors = LoadDonors();
            return allDonors.Where(d => d.BloodGroup == bloodGroup).ToList();
        }

        /// <summary>
        /// Find donor by ID
        /// </summary>
        public static Donor FindDonorByID(string donorID)
        {
            List<Donor> donors = LoadDonors();
            return donors.FirstOrDefault(d => d.DonorID == donorID);
        }

        /// <summary>
        /// Search donors by name (partial match)
        /// </summary>
        public static List<Donor> SearchByName(string name)
        {
            List<Donor> allDonors = LoadDonors();
            return allDonors.Where(d => d.Name.ToLower().Contains(name.ToLower())).ToList();
        }
    }
}
