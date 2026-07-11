using SecurityGateway.LearningUi.Components;
using SecurityGateway.LearningUi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
var learningLabOptions = builder.Configuration.GetSection(LearningLabOptions.SectionName).Get<LearningLabOptions>() ?? new LearningLabOptions();
builder.Services.AddSingleton(learningLabOptions);
builder.Services.AddHttpClient<SecurityLabClient>(client => client.BaseAddress = new Uri(learningLabOptions.ApiBaseUrl));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
