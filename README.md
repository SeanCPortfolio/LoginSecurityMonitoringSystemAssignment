# Login Security Monitoring System

## System Purpose

The purpose of this system is to monitor login activity and identify suspicious login attempts. The system detects repeated failed logins, successful logins following repeated failures and excessive login attempts from 
the same IP address. Users can also search and sort login data and view security reports.

## How to Run

- Download the GitHub repository.
- Open the solution in Visual Studio 2026.
- Build the solution.
- Run the application.
- Select option 1 to load the login data.
- Use the numbered menu to access the system's features.

## Design Choices

- Object-Oriented Programming: Separate classes are used to keep the system organised and easier to maintain.
- Linear Search: Used to search login attempts by username or IP address because it is simple and suitable for small datasets.
- Bubble Sort: Used to sort login data because its straightforward to implement.
- JSON: Used to store login data in a structured and readable format.
- TXT Logging: Used to record security alerts and retain previous reports.
