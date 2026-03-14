using System;
using System.Data;
using System.IO;
using FastReport;
using FastReport.Export.PdfSimple;

Console.WriteLine("Preparing NFC tap data...");

// 1. Prepare the Data (Removed the DataSet wrapper)
DataTable table = new DataTable("AttendanceLog");

// Define the columns
table.Columns.Add("NfcTagId", typeof(string));
table.Columns.Add("StudentName", typeof(string));
table.Columns.Add("TapTime", typeof(DateTime));
table.Columns.Add("PaymentStatus", typeof(string));

// Add some mock data
table.Rows.Add("04:A1:B2:C3", "Kamal Perera", DateTime.Today.AddHours(7).AddMinutes(45), "Paid");
table.Rows.Add("04:X9:Y8:Z7", "Nimali Fernando", DateTime.Today.AddHours(7).AddMinutes(50), "Pending");
table.Rows.Add("04:11:22:33", "Kasun Silva", DateTime.Today.AddHours(8).AddMinutes(5), "Paid");

Console.WriteLine("Generating PDF Report...");

// 2. Load the Template and Generate the PDF
using (Report report = new Report())
{
    // Load the visual template 
    report.Load("NfcAttendanceReport.frx");
    
    // FIX 1: Bind the DataTable directly instead of the DataSet
    report.RegisterData(table, "AttendanceLog");

    // FIX 2: Explicitly enable the data source so the engine connects the dots
    report.GetDataSource("AttendanceLog").Enabled = true;

    // Process the layout
    if (report.Prepare())
    {
        using (PDFSimpleExport pdfExport = new PDFSimpleExport())
        {
            // Export the final file
            report.Export(pdfExport, "DailyAttendance.pdf");
            Console.WriteLine("Success! Check your project folder for DailyAttendance.pdf");
        }
    }
    else
    {
        Console.WriteLine("Failed to prepare the report.");
    }
}