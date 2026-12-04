using EmployeeManagement.API;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
var employees = new List<Employee>
{
    new Employee { Id = 1, Department = "HR", Name = "Dolly" },
    new Employee { Id = 2, Department = "IT", Name = "Eme" },
};
app.MapGet("/api/employees", () => employees);
app.MapGet("/api/employees/{id}", (int id)=>
{
    var employee = employees.FirstOrDefault(employees => employees.Id == id);
    if (employee != null)
    {
        return Results.Ok(employee);
    }
    else
    {
        return Results.NotFound();
    }
});
app.MapPost("/api/employees", (Employee newEmployee) =>
{
    if (string.IsNullOrWhiteSpace(newEmployee.Name) || string.IsNullOrWhiteSpace(newEmployee.Department))
    {
        return Results.BadRequest("Name and department should be valid ");
    }
    else if (employees.Any(employee => employee.Id == newEmployee.Id))
    {
        return Results.Conflict("Id already exists");
    }
    else
    {
        employees.Add(newEmployee);
        return Results.Ok(newEmployee);
    }
});
app.MapPut("/api/employees/{id}", (int id, Employee updateEmployee) =>
{
    var employee = employees.FirstOrDefault(employees=>employees.Id == id);
    if (employee != null)
    {
        employee.Name = updateEmployee.Name;
        employee.Department = updateEmployee.Department;
        return Results.Ok(employee);
    }
    else
    {
        return Results.NotFound();
    }
});
app.MapDelete("/api/employees/{id}", (int id) =>
{
    var employee = employees.FirstOrDefault(employee => employee.Id == id);
    if (employee != null)
    {
        employees.Remove(employee);
        return Results.Ok(employee);
    }
    else
    {
        return Results.NotFound();
    }
});
app.MapGet("/api/departments", () =>
{
    return Results.Ok( employees.Select(e => e.Department).Distinct());
});
app.MapGet("/api/employees/department/{department}", (string department) =>
{
   var department1 = employees.Where(employees=>employees.Department == department).ToList();
   if (department1 != null)
   {
       return Results.Ok(department1);
   }
   else
   {
       return Results.NotFound();
   }
});
app.MapGet("/hello", () => "Welcome to employee management system");
app.UseSwagger();
app.UseSwaggerUI();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();