var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();


app.UseHttpsRedirection();

app.UseRouting();

//Read
app.MapGet("/students", () =>
{
    return "To get all Students. GET Method successfully runned and read from the database";
});


app.MapGet("/students/{id}", (int id) =>
{
    return $"The student with id: {id} has been found. GET Method successfully runned with parameter and read from the database";
});


//Create
app.MapPost("/students", () =>
{
    return "This is to ensure that the MapPost is using the POST Method or not, and Post method is used to create something in the database";
});


//Update
app.MapPut("/students", () =>
{
    return "Database updated successfully, with PUT Method";
});

app.MapPut("/students/{id}", (int id) =>
{
    return $"Student with id: {id} was successfully updated in the database";
});

//Delete
app.MapDelete("/students/{id}", (int id) =>
{
    return $"Student with id: {id}, was successfully deleted";
});


app.Run();
