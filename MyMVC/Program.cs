using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyMVC.Data;
using System.Text;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConn")));
        builder.Services.AddControllersWithViews();

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(x =>
        {
            x.RequireHttpsMetadata = false;
            x.SaveToken = true;

            x.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("EeZGgp1w9aTNdhzm7vMngrkj86pr0xkH2BSZa9NaCR3"))//
            };

            x.Events = new JwtBearerEvents
            { //JwtBearerEvents
                OnMessageReceived = context =>//OnMessageReceived is an event that is triggered when a message is received. It is used to extract the token from the request and set it in the context. The token is then validated and the user is authenticated.
                {
                    var token = context.Request.Cookies["jwt_key"];//The token is extracted from the cookie named "jwt_key". The cookie
                    if (!string.IsNullOrEmpty(token))//If the token is not null or empty, it is set in the context. The token is then validated and the user is authenticated.
                    {
                        context.Token = token;//The token is set in the context. The token is then validated and the user is authenticated.
                    }

                    return Task.CompletedTask;//The task is completed and the event is finished. The token is then validated and the user is authenticated.
                },
                OnChallenge = context =>//OnChallenge is an event that is triggered when the user is not authenticated. It is used to handle the response and redirect the user to the login page. The response is then sent to the client and the user is redirected to the login page.
                {
                     context.HandleResponse();//The response is handled and the event is finished. The response is then sent to the client and the user is redirected to the login page.
                    context.Response.Redirect("/");//The user is redirected to the login page. The response is then sent to the client and the user is redirected to the login page.
                    return Task.CompletedTask;//The task is completed and the event is finished. The response is then sent to the client and the user is redirected to the login page.
                }
            };
        });

        var app = builder.Build();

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
            pattern: "{controller=Auth}/{action=Login}/{id?}")
            .WithStaticAssets();


        app.Run();
    }
}