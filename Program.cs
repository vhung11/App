using App.Infrastructure.Context;
using App.Infrastructure.Implementations;
using App.Infrastructure.Repositories;
using App.Services.Implementations;
using App.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// database
var connectionString = builder.Configuration.GetConnectionString("OracleConnection");
builder.Services.AddDbContext<ApplicationDbContext>(option => option.UseOracle(connectionString));

// dependencies
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IAccountBalanceRepository, AccountBalanceRepository>();
builder.Services.AddScoped<IInterestTypeRepository, InterestTypeRepository>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();

var app = builder.Build();

app.MapControllers();

app.UseSwagger();
app.UseSwaggerUI();

app.Run();