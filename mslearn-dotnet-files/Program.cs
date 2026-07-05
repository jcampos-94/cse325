using Newtonsoft.Json;
using System.Text;
using System.Globalization; // Added for forcing US Dollar currency layout

var currentDirectory = Directory.GetCurrentDirectory();
var storesDirectory = Path.Combine(currentDirectory, "stores");

var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");
Directory.CreateDirectory(salesTotalDir);

var salesFiles = FindFiles(storesDirectory);

// Create a StringBuilder to hold the detailed report lines
StringBuilder detailsBuilder = new StringBuilder();

// Pass the builder into the calculation method so it can fill it up
var salesTotal = CalculateSalesTotal(salesFiles, detailsBuilder, storesDirectory);

// Create the specific US Culture object
var usCulture = new CultureInfo("en-US");

// Construct the final report layout
StringBuilder finalReport = new StringBuilder();
finalReport.AppendLine("Sales Summary");
finalReport.AppendLine("----------------------------");
finalReport.AppendLine($" Total Sales: {salesTotal.ToString("C", usCulture)}");
finalReport.AppendLine();
finalReport.AppendLine(" Details:");
finalReport.Append(detailsBuilder.ToString()); // This adds the individual files collected during the loop

// Save the formatted summary report to a new file
File.WriteAllText(Path.Combine(salesTotalDir, "salesSummary.txt"), finalReport.ToString());

IEnumerable<string> FindFiles(string folderName)
{
  List<string> salesFiles = new List<string>();

  var foundFiles = Directory.EnumerateFiles(folderName, "sales.json", SearchOption.AllDirectories);

  foreach (var file in foundFiles)
  {
    var extension = Path.GetExtension(file);
    if (extension == ".json")
    {
      salesFiles.Add(file);
    }
  }

  return salesFiles;
}

double CalculateSalesTotal(IEnumerable<string> salesFiles, StringBuilder detailsReport, string storesFolder)
{
  double salesTotal = 0;
  var usCulture = new CultureInfo("en-US");

  // Loop over each file path in salesFiles
  foreach (var file in salesFiles)
  {
    // Read the contents of the file
    string salesJson = File.ReadAllText(file);

    // Parse the contents as JSON
    SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);

    // Add the amount found in the Total field to the salesTotal variable
    double fileTotal = data?.Total ?? 0;
    salesTotal += fileTotal;

    // This changes 'C:\...\stores\201\sales.json' into just '201\sales.json'
    string relativePath = Path.GetRelativePath(storesFolder, file);

    // Explicitly passing usCulture so it uses '$' and periods
    detailsReport.AppendLine($"  {relativePath}: {fileTotal.ToString("C", usCulture)}");
  }

  return salesTotal;
}

record SalesData(double Total);