# Land Registry Management System

VB.NET Windows Forms + MySQL. Manages land parcels, ownership transfers, title searches and land disputes.

## Phase One (this submission)
- Project structure, Git repository, `.gitignore`, `variables.txt`
- MySQL database script (`database/create_database.sql`)
- `frmSplash`: animated splash that performs a real MySQL connection check
- `frmLogin`: login screen design (credential validation comes in a later phase)
- Modules: `modConstants`, `modDatabase`, `modSession`

## Requirements
- Visual Studio 2022 with the .NET desktop workload, .NET 8 target
- MySQL Server + MySQL Workbench
- NuGet packages: `MySql.Data`, `dotenv.net` (restored automatically)

## Setup
1. Start MySQL (Services -> MySQL80 -> Start, or XAMPP -> MySQL -> Start).
2. In MySQL Workbench, connect as root and run `database/create_database.sql`
   (creates the `land_registry` database, its tables, and `app_user`).
3. Check `.env` in the solution folder (next to `LandRegistry.sln`). Keys:
   `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER`, `DB_PASS`. `DB_PASS` must match the
   `app_user` password in the SQL script. Use `.env.example` as a template.
4. Open `LandRegistry.sln`, choose Build -> Rebuild Solution, then press F5.
   The app finds `.env` next to the exe or in any parent folder.
5. Never commit `.env`. Change the password in the SQL script before pushing to GitHub.

## Troubleshooting
If the splash shows "We could not connect to the database", read the **Details:**
line in the message. It names the cause (missing `.env`, access denied, unknown database,
MySQL not running).

## Team
Add group member names here.

## Screenshots
Add to `screenshots/`.
