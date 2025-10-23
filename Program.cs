using Razorpageexample.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add services to the container.
builder.Services.AddRazorPages();

// ✅ Register repository for dependency injection
builder.Services.AddScoped<IEventRepository, EventRepository>();

// ✅ Make configuration available (needed for connection string)
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts(); // The default HSTS value is 30 days.
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
