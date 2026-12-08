# EmailTool

A Windows Forms desktop application (C#, Visual Studio 2022) for sending customer communications by account number, built for an electricity distribution utility. It consumes an internal ASP.NET Core Web API backed by an Informix database.

## Features

- **Send Email by Account** - enter an account number, fetch the customer's email address from the API, then compose and send a message with an optional attachment.
- **Testing mode** - a "Send to Customer / Testing" switch. In Testing mode the fetched customer address is overridden with a manually entered test address and the subject is prefixed with `[TEST]`, so no real customer is contacted. Sending to a real customer requires an explicit confirmation.
- **Send SMS** - enter an account number, pick from a dynamically loaded list of the customer's mobile numbers, write a message and send it.
- **Bulk e-Bill sending** - select an area and bill cycle, load the PDF bills from a folder and send them to customers in parallel, with a progress indicator and success/error log files.
- **Central configuration** - SMTP settings are loaded from a company configuration API at runtime instead of being hard-coded.
- **Consistent UI** - all forms share one style (navy header, green/red action buttons, placeholder text in inputs) with a menu form for navigation between tools.

## Tech Stack

- C# / .NET, Windows Forms
- `HttpClient` for REST calls, `System.Text.Json` / `Newtonsoft.Json` for parsing
- `System.Net.Mail` (SMTP) for email, NLog for logging
- Backend: ASP.NET Core Web API with Informix (`IfxConnection`) in model / service / controller layers

## Project Structure

```
EmailTool/
 +-- MenuForm        # Main menu / navigation
 +-- Form5           # Send email by account (with Testing mode)
 +-- SMS form        # Send SMS by account
 +-- Form2           # Bulk e-Bill sender
 +-- Models/         # Shared model classes
```

## Getting Started

1. Clone the repository and open the solution in Visual Studio 2022.
2. Start the backend Web API (check the port in `launchSettings.json`).
3. Update the API base URLs in the form source files to match your environment.
4. Build and run. Use **Testing** mode first before sending to real customers.

## Configuration Notes

- API endpoints and SMTP settings are environment-specific; do not commit credentials or internal addresses.
- The localhost SSL certificate bypass in `Form5` is for development only and should be removed in production.

## Author

Viraj Pasindu - developed during a six-month internship at the Ceylon Electricity Board.
