# Simple Banking Application

A simple .NET Core MVC banking application that allows users to manage accounts, send money, deposit, withdraw, and view transaction history.

## Features

- **Multi-Account Support**: Each customer (identified by ID number) can register up to 5 phone number accounts
- **Money Transfer**: Send money between accounts using phone numbers
- **Deposit & Withdrawal**: Add or remove money from accounts
- **Transaction History**: View all account transactions with pagination
- **Seed Data**: Pre-loaded with sample accounts for Steve and Agnes

## Technology Stack

- **Framework**: ASP.NET Core MVC
- **Database**: SQLite with Entity Framework Core
- **Language**: C# 
- **UI**: Razor Views with Bootstrap

## Project Structure

```
BankingApp/
├── Controllers/
│   └── AccountsController.cs          # Handles banking operations
├── Data/
│   └── ApplicationDbContext.cs        # EF Core context
├── Models/
│   ├── Customer.cs                    # Customer entity
│   ├── Account.cs                     # Account entity
│   ├── Transaction.cs                 # Transaction entity
│   └── TransactionType.cs             # Transaction enum
├── Services/
│   ├── IAccountService.cs             # Service interface
│   └── AccountService.cs              # Business logic implementation
├── ViewModels/
│   ├── TransferViewModel.cs           # Transfer form model
│   ├── DepositViewModel.cs            # Deposit form model
│   └── WithdrawViewModel.cs           # Withdrawal form model
├── Views/
│   └── Accounts/                      # Banking operation views
├── appsettings.json                   # Configuration
└── Program.cs                         # Application startup
```

## Business Rules

- Maximum 5 accounts per customer identification number
- Phone numbers must be unique across all accounts
- All monetary operations are protected by database transactions
- Concurrency control using Entity Framework row versioning
- Transfer requires sufficient balance validation

## Sample Data

The application comes with pre-seeded data:

**Steve**
- ID: 38881818
- Phone: 0757790687
- Balance: KSH 1,000.00

**Agnes**
- ID: 38881819
- Phone: 0725679200
- Balance: KSH 500.00

## Getting Started

### Prerequisites

- .NET 6.0 or later
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd BankingApp
   ```

2. Restore packages:
   ```bash
   dotnet restore
   ```

3. Install Entity Framework tools (if not already installed):
   ```bash
   dotnet tool install --global dotnet-ef
   ```

4. Create the database:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

5. Run the application:
   ```bash
   dotnet run
   ```

6. Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000`

### Database Configuration

The application uses SQLite by default. The connection string is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=bankingapp.db"
  }
}
```

## API Operations

The application supports the following banking operations:

### Transfer Money
- **Route**: `POST /Accounts/Transfer`
- **Purpose**: Send money from one phone number to another
- **Fields**: FromPhone, ToPhone, Amount, Notes (optional)

### Deposit Money
- **Route**: `POST /Accounts/Deposit`
- **Purpose**: Add money to an account
- **Fields**: PhoneNumber, Amount, Notes (optional)

### Withdraw Money
- **Route**: `POST /Accounts/Withdraw`
- **Purpose**: Remove money from an account
- **Fields**: PhoneNumber, Amount, Notes (optional)

### View Transactions
- **Route**: `GET /Accounts/Transactions?phoneNumber={phone}&page={page}`
- **Purpose**: Display transaction history for an account
- **Features**: Pagination support (50 transactions per page)

## Key Components

### AccountService
Central business logic service that handles:
- Account creation with validation
- Balance management
- Transaction recording
- Concurrency control
- Business rule enforcement

### ApplicationDbContext
Entity Framework context managing:
- Database connections
- Entity relationships
- Seed data configuration
- Index definitions

### Models
- **Customer**: Represents a person with unique identification
- **Account**: Phone-based account linked to a customer
- **Transaction**: Records all money movements
- **TransactionType**: Enum for Deposit, Withdrawal, Transfer

## Error Handling

The application includes comprehensive error handling for:
- Insufficient funds
- Account not found
- Maximum account limits exceeded
- Duplicate phone numbers
- Database concurrency conflicts

## Development Notes

### Known Limitations
- No authentication system (simplified for demonstration)
- No role-based access control
- Basic UI without advanced styling
- SQLite database (not production-ready for scale)

### Potential Enhancements
- Add user authentication and authorization
- Implement account statements and reporting
- Add transaction categories and descriptions
- Include audit logging
- Add REST API endpoints
- Implement real-time notifications
- Add transaction limits and daily caps

## Troubleshooting

### Common Issues

1. **Build Errors**: Ensure all namespaces are correctly formatted with proper braces
2. **Migration Issues**: Verify Entity Framework tools are installed globally
3. **Database Connection**: Check SQLite file permissions and path
4. **Missing References**: Run `dotnet restore` to restore all packages

### Required NuGet Packages

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="7.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="7.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="7.0.0" />
```

## Contributing

This is a learning project demonstrating basic banking operations with ASP.NET Core MVC. Feel free to fork and enhance with additional features.

## License

This project is for educational purposes only and should not be used in production without proper security, compliance, and regulatory considerations.