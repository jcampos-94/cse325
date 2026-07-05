# CSE 325 Assignment Submission Notes

## Item 1: Web API Module Evidence

Below is the verification of the JSON response from the `GET /Pizza` endpoint, showing the two default records alongside my custom third record:

```json
[
  {
    "id": 1,
    "name": "Classic Italian",
    "isGlutenFree": false
  },
  {
    "id": 2,
    "name": "Veggie",
    "isGlutenFree": true
  },
  {
    "id": 3,
    "name": "BBQ Chicken",
    "isGlutenFree": false
  }
]
```

## Item 2: Working sales summary function

```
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
```
