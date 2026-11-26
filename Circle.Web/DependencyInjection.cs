using Wegoo.Web.Areas.Admin.Infrastructure;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Wegoo.Application.Interfaces;
using Wegoo.Domain.Entities;
using Wegoo.Infrastructure.Persistance;
using Wegoo.Infrastructure.Repository;
using Wegoo.Infrastructure.Services;
using Wegoo.Utilities.Abstractions.Consts;
using Wegoo.Utilities.Extensions;


namespace Wegoo.Mvc;

public static class DependencyInjection
{
	public static IServiceCollection AddDependencies(this IServiceCollection services, IConfiguration configuration)
	{

		services.AddControllersWithViews();

		services.AddAuthConfig(configuration);

		services
			.AddSessionConfig()
			.AddDatabaseConfig(configuration).
			AddMappsterrConfig();


        services.AddApplicationCookieConfig();


        // adding external authentication like google - github - facebook
        services.AddExternalAuthentication(configuration);

        services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ApplicationClaimsPrincipalFactory>(); //Now every sign-in automatically includes these claims.

        services.AddSignalR();

        // admin panel: modules, permissions, audit log, settings
        services.AddAdminPanel();

        services.AddOptions<EmailSettings>()
					.BindConfiguration(nameof(EmailSettings))
					.ValidateDataAnnotations()
					.ValidateOnStart();


		#region Adding Custome Services
		services.AddTransient<IEmailService, EmailService>();
		services.AddScoped<IFileService, FileService>();

        services.AddScoped<IFriendshipService, FriendshipService>();
        services.AddScoped<IFollowService, FollowService>();


        services.AddScoped<IUserService, UserService>();

        services.AddScoped<IPostService, PostService>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<INotificationService, NotificationService>();

        services.AddScoped<IAdminDashboardService, AdminDashboardService>();
		services.AddScoped<AuthService>();


        #endregion




        return services;
	}

	private static IServiceCollection AddAuthConfig(this IServiceCollection services, IConfiguration configuration)
	{
		//services.ConfigureApplicationCookie(

		services.AddIdentity<ApplicationUser, ApplicationRole>()
			.AddEntityFrameworkStores<AppDbContext>()
				.AddDefaultTokenProviders();
		/* enabling features like: password reset,email confirmation,change email,2FA codes*/

		services.Configure<IdentityOptions>(options =>
		{

			options.User.RequireUniqueEmail = true;
			options.SignIn.RequireConfirmedAccount = false;
			options.SignIn.RequireConfirmedEmail = false;
			options.SignIn.RequireConfirmedPhoneNumber = false;

			options.Password.RequiredLength = 8;
			options.SignIn.RequireConfirmedEmail = true; // todo 
			options.User.RequireUniqueEmail = true;

			options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
			options.Lockout.MaxFailedAccessAttempts = 3;
			options.Lockout.AllowedForNewUsers = true;

			
		});




		return services;
	}

	private static IServiceCollection AddDatabaseConfig(this IServiceCollection services, IConfiguration configuration)
	{

		var constr = configuration.GetConnectionString("constr") ??
			throw new InvalidOperationException("There is no Connection String For The 'constr' Key ");

		services.AddDbContext<AppDbContext>(options =>
		{
			options.UseSqlServer(constr);
		});

		return services;
	}

	private static IServiceCollection AddSessionConfig(this IServiceCollection services)
	{
		services.AddSession();
		services.AddHttpContextAccessor();
		services.AddDistributedMemoryCache(); // if any error happend at client , caching the session info at server not client

		return services;
	}

	private static IServiceCollection AddApplicationCookieConfig(this IServiceCollection services )
	{
		services.ConfigureApplicationCookie(option =>
		{
			option.LoginPath = "/Auth/Login";
			option.AccessDeniedPath = "/Auth/AccessDenied";

			option.Cookie.Name = "Cookie";
			option.Cookie.HttpOnly = true;
			option.ExpireTimeSpan = TimeSpan.FromDays(7);
			option.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
			option.SlidingExpiration = true;
		});

		return services;
	}


    private static IServiceCollection AddExternalAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
			.AddGoogle(options =>
			{
                options.ClientId = configuration["Auth:Google:ClientId"]??"";
				options.ClientSecret = configuration["Auth:Google:ClientSecret"] ??"";
				options.CallbackPath = "/signin-google";
			})
			.AddGitHub(options =>
            {

				//var id = configuration["Auth:GitHub:ClientId"] ?? "";
				//var id2 = configuration["Auth:GitHub:ClientSecret"] ?? "";

                options.ClientId = configuration["Auth:GitHub:ClientId"] ?? "";
                options.ClientSecret = configuration["Auth:GitHub:ClientSecret"] ?? "";
                options.CallbackPath = "/signin-github";
            })
			.AddFacebook(options =>
            {

                //var id = configuration["Auth:GitHub:ClientId"] ?? "";
                //var id2 = configuration["Auth:GitHub:ClientSecret"] ?? "";

                options.ClientId = configuration["Auth:Facebook:ClientId"] ?? "";
                options.ClientSecret = configuration["Auth:Facebook:ClientSecret"] ?? "";
                options.CallbackPath = "/signin-facebook";
            });

        return services;
    }

    private static IServiceCollection AddMappsterrConfig(this IServiceCollection services)
	{
		var mappingConfigurations = TypeAdapterConfig.GlobalSettings;
		mappingConfigurations.Scan(Assembly.GetExecutingAssembly());

		services.AddSingleton<IMapper>(new Mapper(mappingConfigurations));

		return services;
	}
}
