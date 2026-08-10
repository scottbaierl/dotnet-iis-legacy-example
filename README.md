# dotnet-iis-legacy-example

A QorVertex test fixture: a classic **ASP.NET Framework (net48) MVC** app hosted
on **IIS**. Exercises .NET deployment-target detection (Web.config
`system.webServer` + `Global.asax` + `Microsoft.AspNet.Mvc`) and the Web.config
`<connectionStrings>` → SQL Server (`legacy-sql.internal/Orders`) DB wiring, plus
an EF `Order` entity mapping the `orders` table.
