# Hotel Reservation System

Desktop application for managing a small hotel: rooms, guests, reservations, staff accounts, and operational reports.

Built as an educational project with C#, Windows Forms, .NET Framework 4.8, and SQL Server Express LocalDB.

## Features

- Role-based sign-in for **Admin** and **Receptionist** users
- Customer, room, and reservation management
- Availability checks that prevent overlapping reservations for the same room
- Room states: Available, Booked, Maintenance, and Cleaning
- Daily check-in and check-out lists
- Occupancy grid and revenue report with CSV export
- PBKDF2 password hashing and a forced password change for the initial administrator
- Optional booking-confirmation emails through SMTP
- Automatic LocalDB database creation and versioned schema migrations

## Tech stack

| Area | Technology |
| --- | --- |
| Desktop UI | Windows Forms |
| Language and runtime | C# 7.3, .NET Framework 4.8 |
| Database | SQL Server Express LocalDB |
| Data access | ADO.NET (`System.Data.SqlClient`) |
| Tests | MSTest |

## Project structure

```text
HotelReservationSystem/
├── Business/              # Date-overlap and revenue calculations
├── Data/                  # LocalDB setup, migrations, and SQL repositories
├── Models/                # Entities and report DTOs
├── Security/              # Password hashing
├── Services/              # Application use cases
├── Ui/                    # Shared WinForms styling and layout helpers
├── Validation/            # Input validation helpers
├── Scripts/Migrations/    # Versioned SQL migrations
└── *.cs                   # WinForms screens and application entry point

HotelReservationSystem.Tests/  # Unit tests
Docs/                          # UML diagram and supporting documentation
```

## Prerequisites

- Windows 10 or newer
- Visual Studio 2019 or 2022 with the **.NET desktop development** workload
- SQL Server Express LocalDB

LocalDB is normally installed with Visual Studio. If it is missing, install **SQL Server Express LocalDB** through Visual Studio Installer or SQL Server Express setup.

## Run locally

1. Clone the repository.
2. Open `HotelReservationSystem.sln` in Visual Studio.
3. Restore NuGet packages if Visual Studio prompts you.
4. Select `Debug | x86`.
5. Press <kbd>F5</kbd>.

The application creates its database automatically on the first launch.

> The initial administrator account is created with the username `admin` and password `admin123`. The application requires changing this password after the first successful sign-in.

## Database and migrations

The LocalDB files are created outside the repository, under:

```text
%LocalAppData%\HotelReservationSystem\Data\
├── HotelReservation.mdf
└── HotelReservation_log.ldf
```

Schema migrations live in `HotelReservationSystem/Scripts/Migrations/`. Applied versions are recorded in the `SchemaVersion` table.

| Version | Migration |
| --- | --- |
| 1 | Initial schema |
| 2 | Room-status normalization |
| 3 | Mandatory-password-change flag |

## Optional SMTP confirmations

Email confirmations are disabled by default. To enable them locally:

1. Open `HotelReservationSystem/App.config`.
2. Set `Email:Enabled` to `true`.
3. Fill the SMTP host, port, username, password, and sender address.

`App.config` is deliberately excluded from Git. Never commit email passwords, API keys, database files, or real customer data. See `App.config.example` for the expected settings.

## Tests

Use **Test Explorer** in Visual Studio to run the unit tests, or run the following from a Developer Command Prompt:

```bat
msbuild HotelReservationSystem.sln /p:Configuration=Debug /p:Platform=x86
vstest.console.exe HotelReservationSystem.Tests\bin\x86\Debug\HotelReservationSystem.Tests.dll
```

Current tests cover booking-date rules, revenue calculation, input validation, password hashing, and booking-email message construction.

## Repository hygiene

The `.gitignore` excludes local IDE state, build output, test output, local databases, generated configuration files, and coursework reports. This keeps source control limited to the application code and shareable project assets.

## License

Educational / coursework project.
