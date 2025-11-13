# Product Sorting Console Application

## Overview
A C# console application that reads CSV files containing product data and provides multiple sorting options.

## Features
Supports reading product data from CSV files with columns for Product Name, Price (ZAR), and Quantity
- **Multiple Sorting Options**:
  1. Sort by Price (ascending)
  2. Sort by Quantity (ascending) 
  3. Sort alphabetically by Product Name (ascending)
  4. Group by Product Name and sort each group by Price (ascending)
- handles missing files, invalid CSV formats, and data validation errors
- Clear prompts, formatted output, and intuitive menu system
- Full test coverage for all components

## Project Structure
```
ProductSortingApp/
├── src/
│   ├── Models/
│   │   └── Product.cs                  
│   ├── Services/
│   │   ├── CsvReaderService.cs                
│   │   └── ProductSortingApp.cs 
│   ├── ProductList.csv                
│   ├── ProductList_2.csv   
│   ├── Program.cs               
│   ├── ProductSortingApp.csproj                 
└── tests/
    ├── Models/
    │   └── ProductTests.cs              
    ├── Services/
    │   ├── CsvReaderServiceTests.cs     
    └── ├── ProductSortingAppTests.cs       
```

## Requirements
- This app was built on .NET 10, Please have that version installed on your machine or
 Edit the version in the ProductSortingApp.csproj to your installed version. Thanks
- .NET 10.0.0
- No external NuGet packages

## CSV File Format
The application supports two CSV formats:

### Format 1: Basic (ProductList.csv)
```csv
Product Name,Price (ZAR),Quantity
Widget A,10.99,100
Gadget B,24.95,50
```

### Format 2: With Category (ProductList_2.csv)
```csv
Product Name,Category,Price (ZAR),Quantity
Widget,A,10.99,100
Gadget,B,24.95,50
```

## Getting Started

### Building the Application
1. Navigate to the `src` directory:
   ```bash
   cd src
   ```

2. Build the application:
   ```bash
   dotnet build
   ```

### Running the Application
1. From the `src` directory:
   ```bash
   dotnet run
   ```

2. Follow the on-screen prompts:
   - Choose a CSV file to load or provide your own CSV file's path
   - Select sorting options from the menu
   - View formatted results

### Running Tests
1. Navigate to the `tests` directory:
   ```bash
   cd tests
   ```

2. Run all unit tests:
   ```bash
   dotnet test
   ```

## Usage Instructions

### Menu Options
1. **Sort by Price**: Displays all products sorted by price in ascending order
2. **Sort by Quantity**: Displays all products sorted by quantity in ascending order
3. **Sort by Product Name**: Displays all products sorted alphabetically by name
4. **Group by Product Name**: Groups similar products together and sorts within each group by price
5. **Exit**: Closes the application

### CSV File Selection
The application provides three options for CSV file input:
1. Use the default `ProductList.csv`
2. Use the alternative `ProductList_2.csv`
3. Enter a custom file path

### Best Practices
- **SOLID Principles**: Single responsibility, dependency inversion
- **Exception Handling**: Specific exception types and meaningful messages
- **Input Validation**: Comprehensive data validation and sanitization
- **Memory Management**: Proper disposal of resources

