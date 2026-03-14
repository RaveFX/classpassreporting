# Class Management System - NFC Attendance Reporter (Prototype)

This is a proof-of-concept .NET 8 Console Application that generates a daily NFC attendance report in PDF format. It uses FastReport Open Source to bind mock tabular data to an XML-based report template.

## Prerequisites

To run and modify this project, you need the following installed:
* **.NET 8.0 SDK** (The compiler and runtime)
* **Visual Studio Code** (Code editor)
* **C# Dev Kit** (Official VS Code extension for .NET)

## Project Setup

This project was initialized using the .NET CLI:
```bash
dotnet new console -n ReportTester
```

## The following NuGet packages are required for the reporting engine and PDF generation:

```bash
dotnet add package FastReport.OpenSource
dotnet add package FastReport.OpenSource.Export.PdfSimple
```