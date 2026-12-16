rem create the ASP.NET Core RESTful Service project, add it to the solution
dotnet new webapi -lang c# -n AutoLot.Api -au none -o .\AutoLot.Api --use-controllers -f net11.0
dotnet sln AutoLot.slnx add AutoLot.Api
rem add project references
dotnet add AutoLot.Api reference AutoLot.Models
dotnet add AutoLot.Api reference AutoLot.Dal
dotnet add AutoLot.Api reference AutoLot.Services

rem add packages
dotnet add AutoLot.Api package Asp.Versioning.Mvc -v 10.* 
dotnet add AutoLot.Api package Asp.Versioning.Mvc.ApiExplorer -v 10.*
dotnet add AutoLot.Api package Asp.Versioning.OpenApi -v 10.*
dotnet add AutoLot.Api package Microsoft.OpenApi -v 3.*
dotnet add AutoLot.Api package Microsoft.AspNetCore.OpenApi -v 11.*
dotnet add AutoLot.Api package Microsoft.Extensions.ApiDescription.Server -v 11.*
dotnet add AutoLot.Api package Microsoft.EntityFrameworkCore.SqlServer -v 11.*
dotnet add AutoLot.Api package Microsoft.EntityFrameworkCore.Design -v 11.*
dotnet add AutoLot.Api package Microsoft.VisualStudio.Threading.Analyzers -v 18.*
dotnet add AutoLot.Api package Swashbuckle.AspNetCore.SwaggerUI -v 11.*
dotnet add AutoLot.Api package Scalar.AspNetCore -v 3.*
dotnet add AutoLot.Api package Scalar.AspNetCore.Microsoft -v 3.*

rem create the ASP.NET Core RESTful Service project using minimal APIs, add it to the solution
dotnet new webapi -lang c# -n AutoLot.MinimalApi -au none -o .\AutoLot.MinimalApi --use-minimal-apis -f net11.0
dotnet sln AutoLot.slnx add AutoLot.MinimalApi

dotnet add AutoLot.MinimalApi package Asp.Versioning.Http -v 10.* 
dotnet add AutoLot.MinimalApi package Asp.Versioning.Mvc.ApiExplorer -v 10.*
dotnet add AutoLot.MinimalApi package Asp.Versioning.OpenApi -v 10.*
dotnet add AutoLot.MinimalApi package Microsoft.AspNetCore.OpenApi -v 11.*
dotnet add AutoLot.MinimalApi package Microsoft.OpenApi -v 3.*
dotnet add AutoLot.MinimalApi package Scalar.AspNetCore -v 3.*
dotnet add AutoLot.MinimalApi package Scalar.AspNetCore.Microsoft -v 3.*

pause
