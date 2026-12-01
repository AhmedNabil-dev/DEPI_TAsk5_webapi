using Depi_S5_Authentication.Domain;
using Depi_S5_Authentication.Infrestraction.Data;
using Depi_S5_Authentication.Services;
using DEPI_Session3_Web.Infrestraction.Interceptor;
using DEPI_Session3_Web.Repositories;
using DEPI_WebApi_Session2.Helper;
using DEPI_WebApi_Session2.Infrestraction.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DEPI_Session3_Web.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServies(this IServiceCollection Services, IConfiguration configuration)
        {
            // IoC
            Services.AddEndpointsApiExplorer();
            Services.AddSwaggerGen();
            Services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<DoctorProfile>();
                cfg.AddProfile<patientProfile>();
                cfg.AddProfile<AppointmentProfile>();
            });

            Services.AddDbContext<ApplicationDBContext>(option =>
              {
                  option.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
                  option.AddInterceptors(new CreatedAtInterceptor(), new ModifiedAtInterceptor(), new SoftDeleteInterceptor());
              });
            Services.AddScoped<IPatientRepo, PatientRepo>();
            Services.AddScoped<IDoctorRepo, DoctorRepo>();
            Services.AddScoped<IAppointmentRepo, AppointmentRepo>();
            Services.AddScoped(typeof(IGenericRepositroy<>), typeof(GenericRepository<>));

            // Authentication & Authorization
            Services.AddDbContext<AuthenticationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("AuthenticationConnection")));

            Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<AuthenticationDbContext>()
                .AddDefaultTokenProviders();

            Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                };
            });

            Services.AddAuthorization();
            Services.AddScoped<IJwtService, JwtService>();

            return Services;
        }
    }
}
