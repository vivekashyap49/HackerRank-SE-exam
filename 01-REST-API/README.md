# REST API — C# Study Module
Goal: consume an API and calculate the requested result. You do not need to build an ASP.NET server for these exercises.

## Read in order
1. [HTTP and JSON basics](01-HTTP-and-JSON.md)
2. [Fetch a response with HttpClient](02-HttpClient.cs)
3. [Parse a JSON array](03-JsonDocument.cs)
4. [Deserialize into classes](04-Deserialization.cs)
5. [Pagination explained](05-Pagination.md)
6. [Paginated API solution](06-Paginated-Products.cs)
7. [Five exam-style exercises](07-Practice-Questions.md)
8. [Solutions with test cases](08-Practice-Solutions.cs)
9. [Quick revision and common mistakes](09-Cheat-Sheet.md)

Each .cs file is independent (except the solution functions file, which has its own test Main). Copy one at a time into Program.cs of a console project:
```sh
dotnet new console -n ApiPractice
cd ApiPractice
dotnet run
```
Replace Program.cs before running. Modern .NET (6 or later) is recommended for the local examples. Do not add all files into one console project, because they contain independent entry points. Live examples require internet; the offline examples do not. System.Text.Json is built into modern .NET; check the actual assessment's runtime and permitted libraries.
