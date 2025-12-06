# DebtNetting - Inter-Company Debt Settlement Calculator

> **Note:** This is a demo project created to showcase software development skills and best practices. As such, it may be over-engineered for the problem it solves, intentionally demonstrating Clean Architecture, SOLID principles, comprehensive testing, and other professional development practices.

## What is this?

DebtNetting is a desktop application that simplifies debt settlements between multiple companies. When several companies owe each other money, this tool calculates the minimum number of payments needed to settle all debts.

## The Problem it Solves

Imagine three companies with the following debts:
- Company A owes Company B: $100
- Company B owes Company C: $80
- Company C owes Company A: $50

Instead of making 3 separate transactions totaling $230, the app calculates that only 2 transactions are needed:
- Company A pays Company B: $30
- Company B pays Company C: $20

This reduces both the number of transactions and the total cash flow.

## Screenshots

### Main Window
![Main Application Window](screenshots/1.png)

### Load File Dialog
![Calculation Results](screenshots/2.png)

### Example Calculation
![Calculation Results](screenshots/4.png)

### Graph
![Calculation Results](screenshots/5.png)

### Balance Sheet
![Calculation Results](screenshots/6.png)

## How to Use

1. **Add Claims**: Enter who owes whom and how much by entering rows in data grid (or load from CSV/JSON)
2. **Calculate**: Click the 'Calculate netting' button to see optimized settlements
3. **View Results**: See the minimal set of payments needed
4. **Save/Load**: Export results to CSV or save scenarios to JSON

## Technical Details

- **Platform**: Windows desktop application (WPF)
- **Technology**: .NET 10, C# 12
- **Architecture**: Clean Architecture with 4 layers (Domain, Application, Infrastructure, Presentation)
- **Testing**: 199 unit tests with ~100% code coverage
- **Patterns**: SOLID principles, Domain-Driven Design, MVVM

## Project Structure

```
DebtNetting/
├── src/
│   ├── DebtNetting.Domain/         # Core business logic
│   ├── DebtNetting.Application/    # Application services
│   ├── DebtNetting.Infrastructure/ # File I/O
│   └── DebtNetting.Wpf/           # User interface
└── tests/                          # Unit tests for all layers
```

## Building and Running

### Prerequisites
- .NET 10 SDK
- Windows 10 or later

### Running the Application
```bash
dotnet run --project src/DebtNetting.Wpf/DebtNetting.Wpf.csproj
```

### Running Tests
```bash
dotnet test
```

## Features Demonstrated

This project showcases:
- Clean Architecture implementation
- SOLID principles in practice
- Domain-Driven Design patterns
- Comprehensive unit testing (173% test-to-code ratio)
- MVVM pattern for WPF
- Dependency Injection
- CSV and JSON file handling
- Undo/Redo functionality

## Algorithm

The application uses a bilateral netting algorithm:
1. Groups all debts by company pairs
2. Calculates net position for each company pair
3. Determines overall creditor/debtor positions
4. Generates minimal settlement instructions

Time complexity: O(n) for n claims
Space complexity: O(c) for c unique companies

## File Formats

### CSV Import/Export
```csv
FromCompany,ToCompany,Amount
CompanyA,CompanyB,100
CompanyB,CompanyC,80
```

### JSON Scenarios
```json
[
  {
    "FromCompany": "CompanyA",
    "ToCompany": "CompanyB",
    "Amount": 100
  }
]
```

## License

MIT License - See LICENSE file for details

## Contact

For questions or feedback about this demo project, please open an issue on GitHub.
