1. We have install 4 package.
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Sqlserver --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.tools --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.design --version 8.0.0

We have use build and Run commond
dotnet build
dotnet Run
dotnet watch Run

There are multiple ways to apply CI/CD specially for github actions.
1. Using GitHub actions(Template) //niot recommded
2. Azure app Service


