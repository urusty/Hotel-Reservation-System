"""Generate the Fall 2025-2026 project report for Hotel Reservation System."""

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Pt, Inches


def add_title_page(doc):
    for line in [
        "FACULTY OF ENGINEERING",
        "FINAL INTERNATIONAL UNIVERSITY",
        "2025-2026 FALL SEMESTER",
        "Engineering Design I",
        "Software Engineering Program",
        "",
        "Project Title:",
        "Hotel Reservation System",
        "",
        "Prepared By",
        "2303060301 – Aleksei Chernov",
        "",
        "Supervised by",
        "Asst. Prof. Dr. Mostafa Ayoubi Mobarhan",
        "",
        "May, 2026",
    ]:
        p = doc.add_paragraph(line)
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        if line in ("FACULTY OF ENGINEERING", "Project Title:", "Hotel Reservation System"):
            for run in p.runs:
                run.bold = True


def add_heading(doc, text, level=1):
    doc.add_heading(text, level=level)


def add_body(doc, text):
    doc.add_paragraph(text)


def build_report(output_path):
    doc = Document()
    style = doc.styles["Normal"]
    style.font.name = "Times New Roman"
    style.font.size = Pt(12)

    add_title_page(doc)
    doc.add_page_break()

    add_heading(doc, "Table of Contents", 1)
    toc = [
        "Acknowledgement ................................ II",
        "Abstract ....................................... III",
        "1 Introduction ................................. 1",
        "   1.1 Background of the Problem",
        "   1.2 Purpose of the Project",
        "   1.3 Scope and Limitations",
        "2 Methodology .................................... 2",
        "   2.1 Development Approach",
        "   2.2 Architectural Design",
        "   2.3 Class Diagram Explanation",
        "3 Hardware and Software Requirements ............... 4",
        "4 Project Management Plan and Achievements ......... 5",
        "5 Conclusion .................................... 10",
        "6 References .................................... 11",
    ]
    for line in toc:
        doc.add_paragraph(line)
    doc.add_page_break()

    add_heading(doc, "Acknowledgement", 1)
    add_body(
        doc,
        "I would like to express my sincere gratitude to my course instructor, "
        "Asst. Prof. Dr. Mostafa Ayoubi Mobarhan, for providing guidance throughout "
        "the semester and for defining clear project requirements. This project helped "
        "me better understand how theoretical concepts from software design and "
        "programming are applied in real desktop applications.",
    )
    add_body(
        doc,
        "I would also like to thank my classmates and friends for discussions and "
        "feedback during development, which helped me identify design flaws and improve "
        "the overall quality of the system.",
    )
    add_body(
        doc,
        "Finally, I acknowledge the use of development tools, official Microsoft "
        "documentation, and testing utilities that supported the implementation, "
        "validation, and documentation of this project.",
    )
    doc.add_page_break()

    add_heading(doc, "Abstract", 1)
    add_body(
        doc,
        "This project presents the development of a Hotel Reservation System, a desktop "
        "application designed to manage customers, rooms, bookings, users, and operational "
        "reports in a structured and reliable way. The system was implemented using C# and "
        "Windows Forms on .NET Framework 4.8, with SQL Server Express LocalDB as the "
        "database engine.",
    )
    add_body(
        doc,
        "The application supports user authentication with role-based access (Admin and "
        "Receptionist), customer and room management, booking creation with date overlap "
        "validation, reporting (check-ins/check-outs, occupancy, revenue with CSV export), "
        "schema migrations, unit testing, a modern UI theme, and optional SMTP email "
        "confirmations for guests.",
    )
    add_body(
        doc,
        "The project demonstrates layered architecture, repository-based data access, "
        "password hashing (PBKDF2), input validation, and incremental development. It "
        "provides a working reservation system suitable for small hotels and a foundation "
        "for future enhancements such as web APIs and online payments.",
    )
    doc.add_page_break()

    add_heading(doc, "1 Introduction", 1)
    add_heading(doc, "1.1 Background of the Problem", 2)
    add_body(
        doc,
        "Managing hotel reservations manually or with unstructured tools such as spreadsheets "
        "often leads to data inconsistencies, duplicate bookings, and difficulty tracking "
        "guest information. Even small hotels need a centralized system to store customer "
        "details, room inventory, booking dates, and daily operational reports.",
    )
    add_body(
        doc,
        "The Hotel Reservation System addresses these problems by providing a desktop-based "
        "solution that centralizes data, validates user input, enforces booking rules, and "
        "restricts functionality based on user roles. The application runs offline on a "
        "standard Windows PC using a local SQL Server database.",
    )

    add_heading(doc, "1.2 Purpose of the Project", 2)
    add_body(
        doc,
        "The purpose of this project is to develop a hotel reservation system capable of "
        "managing customers, rooms, bookings, and users while emphasizing data correctness, "
        "preventing invalid operations (such as overlapping bookings), and providing a "
        "clear interface for hotel staff.",
    )
    add_body(
        doc,
        "Unlike large web-based property management systems, this application is designed as "
        "a standalone desktop program for environments that require simplicity, offline "
        "operation, and direct control over local data storage.",
    )

    add_heading(doc, "1.3 Scope and Limitations", 2)
    add_body(
        doc,
        "The project scope includes user authentication, customer management, room management, "
        "booking management with availability checks, role-based UI restrictions, operational "
        "reports, CSV export, database schema versioning, unit tests for core business logic, "
        "UI theming, and optional guest email confirmations via SMTP.",
    )
    add_body(
        doc,
        "Deliberate limitations include: no online payment processing, no public web booking "
        "portal, no multi-property support, and no real-time channel manager integration. "
        "These features are identified as possible future work.",
    )

    add_heading(doc, "2 Methodology", 1)
    add_heading(doc, "2.1 Development Approach", 2)
    add_body(
        doc,
        "The project was developed incrementally in defined phases rather than implementing "
        "all functionality at once. Early phases established database connectivity and core "
        "CRUD operations; later phases added search, editing, user roles, reports, "
        "repositories, migrations, UI improvements, and email notifications. This approach "
        "allowed early error detection and continuous refinement based on testing feedback.",
    )

    add_heading(doc, "2.2 Architectural Design", 2)
    add_body(
        doc,
        "A layered architecture was chosen to separate concerns and improve maintainability. "
        "The application is organized into the following layers:",
    )
    layers = [
        "Presentation Layer – Windows Forms (LoginForm, Form1, ReportsForm, Add/Edit dialogs)",
        "Services Layer – AuthService, CustomerService, RoomService, BookingService, UserService, ReportService, SmtpEmailService",
        "Business Layer – BookingRules (date overlap), RevenueCalculator",
        "Data Layer – Repositories (ICustomerRepository, IRoomRepository, IBookingRepository, IUserRepository) and SQL implementations",
        "Infrastructure – Database initialization, SchemaMigrator, App.config settings",
    ]
    for item in layers:
        doc.add_paragraph(item, style="List Bullet")

    add_body(
        doc,
        "This design keeps SQL out of UI forms, concentrates business rules in services and "
        "business classes, and makes unit testing possible without a live database for pure "
        "logic components.",
    )
    add_body(doc, "[Insert Figure 1: Project folder structure in Visual Studio Solution Explorer]")

    add_heading(doc, "2.3 Class Diagram Explanation", 2)
    add_body(
        doc,
        "The main domain entities are Customer, Room, Booking, and User. A Customer has "
        "contact details and payment preference. A Room has number, type, price per night, "
        "floor, and status (Available, Booked, Maintenance, Cleaning). A Booking links a "
        "Customer to a Room with check-in and check-out dates. Users authenticate with "
        "username, hashed password, and role (Admin or Receptionist).",
    )
    add_body(
        doc,
        "Service classes orchestrate operations: for example, BookingService checks room "
        "availability through repositories before inserting a booking and updating room "
        "status. Repository interfaces allow the service layer to remain independent of "
        "specific SQL implementation details.",
    )
    add_body(doc, "[Insert Figure 2: UML Class Diagram – Customer, Room, Booking, User, Services, Repositories]")

    add_heading(doc, "3 Hardware and Software Requirements", 1)
    add_heading(doc, "3.1 Hardware Requirements", 2)
    for item in [
        "Standard personal computer or laptop",
        "Minimum 4 GB RAM (8 GB recommended for Visual Studio)",
        "x86/x64 processor capable of running Windows 10 or later",
        "Approximately 500 MB free disk space for application, database, and IDE",
    ]:
        doc.add_paragraph(item, style="List Bullet")

    add_heading(doc, "3.2 Software Requirements", 2)
    for item in [
        "Operating System: Windows 10 or later",
        "Programming Language: C# 7.3",
        "Framework: .NET Framework 4.8",
        "UI: Windows Forms",
        "Database: SQL Server Express LocalDB",
        "IDE: Microsoft Visual Studio 2019/2022 with .NET desktop development workload",
        "Testing: MSTest 2.2.10",
        "Email (optional): SMTP provider (Gmail App Password, SendGrid, or Mailtrap for testing)",
    ]:
        doc.add_paragraph(item, style="List Bullet")

    add_body(
        doc,
        "LocalDB was chosen because it provides full SQL Server compatibility without "
        "requiring a separate database server installation. Data files are stored under "
        "%LocalAppData%\\HotelReservationSystem\\Data\\. C# and Windows Forms were selected "
        "for stability, rapid desktop UI development, and strong integration with the .NET "
        "ecosystem on Windows.",
    )

    add_heading(doc, "4 Project Management Plan and Completed Activities and Achievements", 1)
    add_heading(doc, "4.1 Development Phases", 2)
    add_body(
        doc,
        "Development was organized into the phases described below. Each phase built on the "
        "previous one while allowing adjustments based on testing and new requirements.",
    )

    phases = [
        (
            "4.1.1 Database Design and Migration Phase",
            "The database schema defines Users, Customers, Rooms, Bookings, and SchemaVersion "
            "tables. Primary keys and foreign keys enforce referential integrity. Versioned SQL "
            "migration scripts (001–003) are applied automatically by SchemaMigrator on startup. "
            "The system migrated from an earlier SQLite prototype to LocalDB with attachable "
            ".mdf files for improved reliability and SQL Server feature support.",
        ),
        (
            "4.1.2 User Interface Design Phase",
            "Windows Forms were used for all screens. A unified UI theme (AppTheme, "
            "ThemeApplicator) provides consistent colors, fonts (Segoe UI), styled buttons, "
            "and DataGridView appearance. Form1 uses a search panel, main data grid, and "
            "scroll-free sidebar for actions. LoginForm includes a branded header. Dialog sizes "
            "are standardized through FormLayoutStandards.",
        ),
        (
            "4.1.3 Authentication and Security Phase",
            "Users log in through LoginForm. Passwords are stored as PBKDF2 hashes "
            "(PasswordHasher). Default admin account (admin/admin123) requires mandatory "
            "password change on first login. Admin users can add users, reset passwords, and "
            "access all features; Receptionist role has restricted delete and user-management "
            "capabilities.",
        ),
        (
            "4.1.4 Business Logic and Repository Phase",
            "Business rules were extracted into BookingRules and RevenueCalculator. SQL access "
            "was moved into repository classes (SqlCustomerRepository, SqlRoomRepository, "
            "SqlBookingRepository, SqlUserRepository). Services coordinate validation, "
            "orchestration, and calls to repositories. Booking overlap is prevented using "
            "date-range logic before insert.",
        ),
        (
            "4.1.5 Validation and Testing Phase",
            "ValidationHelper checks email format and phone numbers. Fourteen MSTest unit tests "
            "cover booking overlap rules, revenue calculation, password hashing, email template "
            "building, and validation helpers. Manual testing verified login flows, role "
            "restrictions, booking conflicts, reports, and CSV export.",
        ),
        (
            "4.1.6 Customer Management Module",
            "Staff can add, edit, search, and delete customers. Fields include full name, phone, "
            "email, and payment method. Email validation is enforced on save. Customers are "
            "displayed in Form1 DataGridView with search support.",
        ),
        (
            "4.1.7 Booking Management Module",
            "Bookings are created through AddBookingForm with customer and room combo boxes and "
            "date pickers. Only rooms available for the selected date range are shown. On "
            "success, room status becomes Booked. Cancel booking restores Available when no "
            "other active booking exists. Optional SMTP confirmation email is sent asynchronously.",
        ),
        (
            "4.1.8 Reports Module",
            "ReportsForm provides three tabs: Today (check-ins and check-outs), Occupancy "
            "(room-by-day grid), and Revenue (nights × price with period total and CSV export). "
            "Revenue calculation uses overlap nights within the selected reporting period.",
        ),
        (
            "4.1.9 Email Notification Module",
            "After a successful booking, SmtpEmailService sends a confirmation email to the "
            "guest if Email:Enabled is true in App.config and the customer has an email address. "
            "SMTP settings support Gmail, SendGrid, and test inboxes such as Mailtrap. Booking "
            "is never rolled back if email delivery fails.",
        ),
        (
            "4.1.10 Challenges and Solutions",
            "Key challenges included migrating from SQLite to LocalDB without data loss, "
            "preventing null reference errors in search logic, aligning UI layout (search bar and "
            "sidebar sizing), and configuring Gmail SMTP (16-character App Password requirement). "
            "Solutions included SchemaMigrator, repository refactoring, MainFormLayoutHelper, "
            "TableLayoutPanel for search controls, and improved SMTP error messages.",
        ),
    ]
    for title, text in phases:
        add_heading(doc, title, 3)
        add_body(doc, text)
        if "Customer Management" in title:
            add_body(doc, "[Insert Figure 3: Add Customer form]")
            add_body(doc, "[Insert Figure 4: Customers displayed in DataGridView]")
        if "Booking Management" in title:
            add_body(doc, "[Insert Figure 5: Add Booking form]")
        if "Reports Module" in title:
            add_body(doc, "[Insert Figure 6: Reports form – Occupancy or Revenue tab]")
        if "User Interface" in title or title.endswith("UI Design Phase"):
            add_body(doc, "[Insert Figure 7: Main form (Form1) with themed UI]")

    add_heading(doc, "5 Conclusion", 1)
    add_body(
        doc,
        "In conclusion, this project resulted in a functional and well-structured Hotel "
        "Reservation System that meets and extends the original course requirements. The system "
        "demonstrates layered architecture, LocalDB integration, role-based security, reporting, "
        "repository pattern, schema migrations, unit testing, modern UI design, and optional "
        "email notifications.",
    )
    add_body(
        doc,
        "Challenges encountered during development—database migration, booking validation, "
        "UI layout, and SMTP configuration—provided practical experience in real-world software "
        "engineering problem solving.",
    )
    add_body(
        doc,
        "Future enhancements may include a REST API for online bookings, PDF reports, automated "
        "cloud backup, audit logging, and payment gateway integration. The current system "
        "provides a solid foundation for these extensions.",
    )

    add_heading(doc, "6 References", 1)
    refs = [
        "Microsoft Documentation – C# and .NET Desktop. https://learn.microsoft.com/dotnet/desktop/",
        "Microsoft Documentation – SQL Server Express LocalDB. https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb",
        "Microsoft Documentation – ADO.NET SqlClient. https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/",
        "Microsoft Documentation – Unit testing with MSTest. https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-mstest",
        "Google Account Help – App Passwords. https://support.google.com/accounts/answer/185833",
        "Sommerville, I. Software Engineering, Pearson Education.",
    ]
    for ref in refs:
        doc.add_paragraph(ref, style="List Bullet")

    doc.save(output_path)
    print("Saved:", output_path)


if __name__ == "__main__":
    build_report(
        r"c:\Users\Professional\source\repos\HotelReservationSystem\Report-HotelReservationSystem-Fall-2025-2026.docx"
    )
