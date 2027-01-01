#### 2027.1.0 - 01.01.2027
* Create Azure SQL Database and configure firewall rules
* Create User and Role tables with foreign key constraints
* Insert default User, Professor and Admin roles
* Configure a dedicated database account for the application
* Update database connection using .NET User Secrets
* Enable registration and login through Azure SQL

#### 2026.4.4 - 26.12.2026
* Simplify login labels and remove Cancel button

#### 2026.4.3 - 26.12.2026
* Fix release workflow location and solution reference

#### 2026.4.2 - 26.12.2026
* Test the pipeline (release notes and Git tags)

#### 2026.4.1 - 26.12.2026
* Automate Git tag creation after merging into main
* Prevent reuse of previously released versions
* Validate release versions against existing Git tags and main branch release notes
* Organize GitHub workflows and solution items in Visual Studio

#### 2026.4.0 - 26.12.2026
* Upgrade the application to .NET 11
* Implement password hashing and verification using ASP.NET Core Identity
* Implement cookie-based authentication with user claims
* Introduce role-based authorization with a dedicated Role entity and EF Core relationships
* Protect restricted pages using the [Authorize] attribute
* Implement secure logout with cookie removal and confirmation modal
* Implement password recovery using time-limited email verification codes
* Integrate MailKit with Gmail SMTP for email delivery
* Move application configuration to .NET User Secrets
* Resolve the Microsoft.Bcl.Cryptography security vulnerability
* Improve login page responsiveness across different screen sizes
* Display user initials, full name and role in the application header
* Improve sidebar and content scrolling behaviour
* Add password recovery and verification dialogs
* Replace the default Blazor favicon with the unibz logo
* Configure GitHub Actions for continuous integration and warning-free Release builds
* Implement automated release notes validation and duplicate Git tag detection
* Introduce a development and main branch workflow
* Protect the main branch by requiring pull requests and successful CI checks
* Resolve compilation warnings

#### 2026.2.0 - 21.04.2026
* Initial commit
* Add a sign-up modal and display a confirmation message after registration