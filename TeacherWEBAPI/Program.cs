using Microsoft.EntityFrameworkCore;
using TeacherDAL;
using TeacherRepositories.Interfaces;
using TeacherServices.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<TeacherDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<TeacherDbContext>();
builder.Services.AddScoped<ITeacherRepository, TeacherRepositories.Implemaintations.TeacherRepository>();
builder.Services.AddScoped<ITeacherServices, TeacherServices.Implemanatations.TeacherServices>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
