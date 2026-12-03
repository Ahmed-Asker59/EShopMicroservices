var builder = WebApplication.CreateBuilder(args);
//services
builder.Services.AddCarter();
builder.Services.AddMediatR(congif =>
{
    congif.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

builder.Services.AddMarten(opts =>
{
    opts.Connection(builder.Configuration.GetConnectionString("Database")!);
}).UseLightweightSessions();


var app = builder.Build();
//request pipeline

app.MapCarter();
app.Run();
