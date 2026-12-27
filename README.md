# AnimalManagment

My internship project: a small app for managing animals. The client is WPF, the backend is split into several ASP.NET Core APIs.

You can add and edit animals, close and reopen them, register and log in. There are two roles, Admin and User.

Built with .NET 10, EF Core, SQL Server LocalDB, ASP.NET Core Identity and JWT.

## Projects

- WPF – desktop client, talks to Admin.API
- Admin.API (7126) – calls the other APIs
- API (7190) – animals
- User.API (7223) – users, also creates the roles and admin account
- Authentication.API (7071) – register and login
- EnumTranslation.API (7132) – enum translations
- Application, Domain, Infrastructure – shared logic, entities, database

## How to run

1. Put your own JWT key (32+ characters) in appsettings.json of Admin.API, Authentication.API and User.API. It has to be the same in all three.
2. Create the database:

```
cd AnimalManagment.API
dotnet ef database update --project ../AnimalManagment.Infrastructure
```

3. Start all the APIs (https profile), then the WPF app.

A test admin (admin@animalmanagement.com) is created on the first run. The password is in IdentitySeeder.cs, for local use only.
