# PhoneBook Application

## Architecture
We have 3 executable projects

- **PhoneBook UI** - Allows user to add/delete/ view contacts
- **Contacts Service** - Microservice, adds deletes contacts
- **Reports Service** - Microservice, Lists Contacts, communicates with contacts service over HTTP.

ok
## Prerequisites

- .Net 8 SDK
- PostgreSQL

## Setup

1. Clone the repository

2. Create PostrgeSQL database:

 psql -U postgres -c "CREATE DATABASE \"ContactServiceDb\";"

3.Apply Migrations:

 dotnet ef database update \
  --project src/Services/ContactService/ContactService.Infrastructure \
  --startup-project src/Services/ContactService/ContactService.API \
  --connection "Host=localhost;Port=5432;Database=ContactServiceDb;Username=postgres;Password=postgres"

4. Run the services and UI

- Contact Service
   dotnet run --project src/Services/ContactService/ContactService.API
- Report Service
   dotnet run --project src/Services/ReportService/ReportService.API
- UI 
   dotnet run --project src/UI/PhoneBook.Web

# To access the application:

   UI:http://localhost:5000
   ContactService Swagger:http://localhost:5001/swagger
   ReportService Swagger:http://localhost:5002/swagger
  
 