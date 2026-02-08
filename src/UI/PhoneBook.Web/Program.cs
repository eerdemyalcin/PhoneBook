using PhoneBook.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Register HttpClient for ContactService
builder.Services.AddHttpClient<ContactApiService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ContactService:BaseUrl"] ?? "http://localhost:5001");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();