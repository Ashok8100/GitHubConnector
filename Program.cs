using GitHubConnector.Configurations;
using GitHubConnector.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<GitHubSettings>
    (builder.Configuration.GetSection("GitHub"));

builder.Services.AddHttpClient<GitHubService>();
builder.Services.AddScoped<GitHubService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
