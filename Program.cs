using Microsoft.EntityFrameworkCore;
using QuizApp.Data;
using QuizApp.Models.Entity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

if (!dbContext.Questions.Any())
{
    var question1Answer = Guid.NewGuid();
    var question1 = new Question()
    {

        Text = "What is my full name?",
        Options = new List<Option>()
        {
            new Option() {Id=Guid.NewGuid(), Text = "Mohamed Ammar Mohamed" },
            new Option() {Id=question1Answer, Text = "Mohamed Gomaa Mohamed" },
            new Option() {Id=Guid.NewGuid(), Text = "Mohamed Ammar Gomaa" },
            new Option() {Id=Guid.NewGuid(), Text = "Mohamed Gomaa Ammar" }
        },
        CorrectOption = question1Answer
    };

    var question2Answer = Guid.NewGuid();
    var question2 = new Question()
    {
        Text = "What is my date of birth?",
        Options = new List<Option>()
        {
            new Option() {Id=Guid.NewGuid(), Text = "12/02/2004" },
            new Option() {Id=Guid.NewGuid(), Text = "15/03/2004" },
            new Option() {Id=Guid.NewGuid(), Text = "20/10/2004" },
            new Option() {Id=question2Answer, Text = "21/02/2004" }
        },
        CorrectOption = question2Answer
    };

    var question3Answer = Guid.NewGuid();
    var question3 = new Question()
    {
        Text = "What is my favorite programming language?",
        Options = new List<Option>()
        {
            new Option() {Id=Guid.NewGuid(), Text = "Java" },
            new Option() {Id=Guid.NewGuid(), Text = "JavaScript" },
            new Option() {Id=question3Answer, Text = "C#" },
            new Option() {Id=Guid.NewGuid(), Text = "Python" }
        },
        CorrectOption = question3Answer
    };

    var question4Answer = Guid.NewGuid();
    var question4 = new Question()
    {
        Text = "What is my favorite color?",
        Options = new List<Option>()
        {
            new Option() {Id=Guid.NewGuid(), Text = "Red" },
            new Option() {Id=Guid.NewGuid(), Text = "Blue" },
            new Option() {Id=question4Answer, Text = "Green" },
            new Option() {Id=Guid.NewGuid(), Text = "Yellow" }
        },
        CorrectOption = question4Answer
    };

    dbContext.Questions.AddRange(question1, question2, question3, question4);
    dbContext.SaveChanges();

}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Quiz}/{action=Index}/{id?}");

app.Run();
