using LinkUpPro.Application.Mappings.EntityToDto;
using LinkUpPro.Application;
using LinkUpPro.Application.Validators.User;
using LinkUpPro.Infrastructure.Identity;
using LinkUpPro.Infrastructure.Persistence;
using LinkUpPro.Shared;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSharedLayer(builder.Configuration);
builder.Services.AddInfrastructureIdentity(builder.Configuration);
builder.Services.AddInfrastructurePersistence(builder.Configuration);
builder.Services.AddApplicationLayer();

// Registrar AutoMapper escaneando todos los Profiles de los ensamblados de Application y Web
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(AccountProfile).Assembly);
    cfg.AddMaps(typeof(LinkUpPro.Web.Mappings.AccountProfile).Assembly);
});

// Registrar validadores de FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<UpdateUserValidator>();

var app = builder.Build();

//inyección para seeds
await app.Services.RunIdentitySeedAsync();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
