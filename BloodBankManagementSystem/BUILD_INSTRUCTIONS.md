# Build Instructions and Troubleshooting

## How to Build and Run

### Method 1: Visual Studio (Recommended)

1. **Open the Solution**
   - Double-click `BloodBankManagementSystem.sln`
   - Visual Studio will open

2. **Clean the Solution** (Important!)
   - Go to: Build → Clean Solution
   - Wait for it to complete

3. **Rebuild the Solution**
   - Go to: Build → Rebuild Solution
   - Or press: `Ctrl + Shift + B`

4. **Run the Application**
   - Press `F5` (with debugging)
   - Or press `Ctrl + F5` (without debugging)

### Method 2: If Build Errors Occur

If you see errors in the Error List, try these steps:

#### Step 1: Check for Missing References
- Right-click on the project → Properties
- Go to "Application" tab
- Verify Target Framework is `.NET Framework 4.7.2`

#### Step 2: Verify Image Files
All these files should exist in `Resources\Images\`:
- blood_drop_logo_1765089789352.png
- blood_donation_banner_1765089804455.png
- blood_type_chart_1765089822630.png
- donor_registration_icon_1765089837968.png
- search_donor_icon_1765089852820.png
- login_background_1765090834981.png

#### Step 3: Common Build Errors and Fixes

**Error: "The name 'LoginForm' does not exist in the current context"**
- Solution: Make sure `Forms\LoginForm.cs` exists
- Check that it's included in the .csproj file

**Error: "Could not find file 'Resources\Images\...'"**
- Solution: Images are loaded at runtime, not build time
- This error should only appear when running, not building
- Make sure to copy the Resources folder to bin\Debug after building

**Error: Emoji characters not displaying**
- Solution: This is normal - emojis may not show in some environments
- The application will still work fine

#### Step 4: Manual Copy of Resources (If Needed)

If images don't show when running:

1. After building, navigate to: `bin\Debug\`
2. Create folder: `Resources\Images\`
3. Copy all .png files from `Resources\Images\` to `bin\Debug\Resources\Images\`

Or run this PowerShell command from the project directory:
```powershell
Copy-Item -Path "Resources\Images\*" -Destination "bin\Debug\Resources\Images\" -Recurse -Force
```

### Method 3: Quick Fix Script

Create a file called `build_and_copy.ps1` with this content:

```powershell
# Clean and build
Write-Host "Cleaning solution..." -ForegroundColor Yellow
Remove-Item -Path "bin\Debug\*" -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Building project..." -ForegroundColor Yellow
dotnet build BloodBankManagementSystem.csproj

# Copy resources
Write-Host "Copying resources..." -ForegroundColor Yellow
New-Item -Path "bin\Debug\Resources\Images" -ItemType Directory -Force
Copy-Item -Path "Resources\Images\*" -Destination "bin\Debug\Resources\Images\" -Force

Write-Host "Done! You can now run the application." -ForegroundColor Green
```

Then run: `.\build_and_copy.ps1`

## Login Credentials

When the application starts:
- **Username:** `project`
- **Password:** `123`

## Common Runtime Issues

### Issue: Login screen doesn't appear
- **Fix:** Check that Program.cs starts with `LoginForm` not `MainMenuForm`

### Issue: Images don't show
- **Fix:** Copy Resources folder to bin\Debug as shown above

### Issue: Application crashes on start
- **Fix:** Check Error List in Visual Studio for specific errors
- **Fix:** Make sure all using statements are correct in all .cs files

## Verification Checklist

Before running, verify:
- [ ] Solution builds without errors (0 errors in Error List)
- [ ] All 6 image files exist in Resources\Images
- [ ] LoginForm.cs exists in Forms folder
- [ ] Program.cs references LoginForm
- [ ] .csproj includes LoginForm in compilation

## If Still Having Issues

1. **Close Visual Studio completely**
2. **Delete bin and obj folders**
3. **Reopen Visual Studio**
4. **Clean Solution**
5. **Rebuild Solution**
6. **Copy Resources folder to bin\Debug manually**
7. **Run the application**

## Contact

If errors persist, please share:
1. The exact error message from Error List
2. Which step you're at (building or running)
3. Visual Studio version

Team Members:
- Noorulain Ayesha (02-131252-014)
- Faiza Anwar (02-131252-068)
- M. Fardeel Umer (02-131252-005)
- Abdullah Asif (02-131252-097)
