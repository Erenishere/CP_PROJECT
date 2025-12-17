# Blood Bank Management System

## Project Information

**Project Title:** Blood Bank Management System

**Team Members:**
- **Team Lead:** Noorulain Ayesha (02-131252-014)
- **Member 1:** Faiza Anwar (02-131252-068)
- **Member 2:** M. Fardeel Umer (02-131252-005)
- **Member 3:** Abdullah Asif (02-131252-097)

## Project Overview

The Blood Bank Management System is a beginner-level C# Windows Forms application designed to efficiently manage blood donor information. The system helps hospitals and blood banks store donor data, manage blood groups, and quickly find suitable donors during emergencies.

## Features

0. **Login System** - Secure login with username and password
1. **Add Donor** - Register new blood donors with complete information
2. **View Donors** - Display all registered donors in a data grid
3. **Search Donor** - Search for donors by blood group
4. **Update Donor** - Modify existing donor information
5. **Delete Donor** - Remove donor records from the system

**Login Credentials:**
- Username: `project`
- Password: `123`


## Technical Details

- **Platform:** C# Windows Forms Application
- **Framework:** .NET Framework 4.7.2
- **Storage:** File-based storage using CSV format
- **Color Theme:** Red and White (Medical theme)
- **Images:** Blood donation themed graphics throughout the interface

## Project Structure

```
BloodBankManagementSystem/
├── Models/
│   └── Donor.cs                    # Donor data model
├── Services/
│   └── FileManager.cs              # File operations service
├── Forms/
│   ├── LoginForm.cs                # Login authentication form
│   ├── MainMenuForm.cs             # Main menu dashboard
│   ├── AddDonorForm.cs             # Add new donor form
│   ├── ViewDonorsForm.cs           # View all donors form
│   ├── SearchDonorForm.cs          # Search donors form
│   └── UpdateDeleteDonorForm.cs    # Update/Delete donor form
├── Resources/
│   └── Images/                     # Blood donation themed images
├── Data/
│   └── donors.csv                  # Donor data file (auto-created)
├── Properties/
│   └── AssemblyInfo.cs
├── Program.cs                      # Application entry point
├── App.config
└── BloodBankManagementSystem.csproj
```

## How to Run

### Option 1: Using Visual Studio (Recommended)

1. **Open the project:**
   - Double-click `BloodBankManagementSystem.sln` to open in Visual Studio

2. **Build the project:**
   - Press `Ctrl + Shift + B` or go to Build → Build Solution

3. **Run the application:**
   - Press `F5` or click the Start button (green play button)

### Option 2: Using MSBuild (Command Line)

1. Open Developer Command Prompt for Visual Studio

2. Navigate to the project directory:
   ```
   cd C:\Users\DC\Desktop\fardeeeel\BloodBankManagementSystem
   ```

3. Build the project:
   ```
   msbuild BloodBankManagementSystem.csproj
   ```

4. Run the executable:
   ```
   bin\Debug\BloodBankManagementSystem.exe
   ```

## User Guide

### Logging In
1. When you start the application, you'll see the login screen
2. Enter username: `project`
3. Enter password: `123`
4. Click "LOGIN" button
5. You'll be taken to the main menu

### Adding a Donor
1. Click "Add Donor" from the main menu
2. Fill in all required fields (Name, Age, Gender, Blood Group, Contact)
3. Optional: Add Email, Address
4. Select Last Donation Date
5. Click "Save Donor"

### Viewing All Donors
1. Click "View Donors" from the main menu
2. All registered donors will be displayed in a table
3. Click "Refresh" to reload the data
4. Click "Close" to return to main menu

### Searching for Donors
1. Click "Search Donor" from the main menu
2. Select a blood group from the dropdown
3. Click "Search"
4. Matching donors will be displayed
5. Click "Clear" to reset the search

### Updating a Donor
1. Click "Update/Delete Donor" from the main menu
2. Enter the Donor ID and click "Search"
3. Modify the desired fields
4. Click "Update" to save changes

### Deleting a Donor
1. Click "Update/Delete Donor" from the main menu
2. Enter the Donor ID and click "Search"
3. Click "Delete"
4. Confirm the deletion

## Data Storage

- All donor data is stored in `Data/donors.csv`
- The file is automatically created on first run
- Data format: CSV (Comma-Separated Values)
- Each line represents one donor record

## Blood Groups Supported

- A+
- A-
- B+
- B-
- AB+
- AB-
- O+
- O-

## System Requirements

- Windows 7 or higher
- .NET Framework 4.7.2 or higher
- Visual Studio 2017 or higher (for development)
- Minimum 2GB RAM
- 100MB free disk space

## Color Scheme

- **Primary Color:** Crimson Red (#DC143C)
- **Secondary Color:** White (#FFFFFF)
- **Accent Color:** Light Pink (#FFB6C1)
- **Dark Red:** #8B0000

## Notes for Beginners

- This is a beginner-level project with simple file-based storage
- No database required - all data is stored in text files
- Easy to understand code structure
- Well-commented code for learning purposes
- Input validation included for data integrity

## Troubleshooting

**Issue: Application won't start**
- Ensure .NET Framework 4.7.2 is installed
- Try rebuilding the solution

**Issue: Images not showing**
- Ensure all image files are in Resources/Images folder
- Check that images are set to "Copy to Output Directory"

**Issue: Data not saving**
- Check write permissions for the Data folder
- Ensure the application has access to create files

## Future Enhancements

- Database integration (SQL Server)
- Print donor cards
- Email notifications
- Blood inventory management
- Donation history tracking
- Advanced search filters
- Export to Excel/PDF

## License

This project is created for educational purposes.

## Contact

For questions or support, contact any team member listed above.
