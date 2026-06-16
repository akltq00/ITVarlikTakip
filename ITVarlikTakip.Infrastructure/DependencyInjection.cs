using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Infrastructure.Configuration;
using ITVarlikTakip.Infrastructure.Identity;
using ITVarlikTakip.Infrastructure.Persistence;
using ITVarlikTakip.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ITVarlikTakip.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("VarsayilanBaglanti")));

        services.AddIdentityCore<UygulamaKullanici>(opt =>
            {
                opt.User.RequireUniqueEmail = true;
                opt.Password.RequireDigit = true;
                opt.Password.RequireLowercase = true;
                opt.Password.RequireUppercase = true;
                opt.Password.RequiredLength = 8;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services.Configure<JwtAyarlar>(configuration.GetSection("Jwt"));

        services.AddScoped<IVarlikService, VarlikService>();
        services.AddScoped<IKategoriService, KategoriService>();
        services.AddScoped<IDurumService, DurumService>();
        services.AddScoped<ITedarikciService, TedarikciService>();
        services.AddScoped<ILokasyonService, LokasyonService>();
        services.AddScoped<IDepartmanService, DepartmanService>();
        services.AddScoped<IVarlikNotService, VarlikNotService>();
        services.AddScoped<IBakimKaydiService, BakimKaydiService>();
        services.AddScoped<IVarlikAtamaService, VarlikAtamaService>();
        services.AddScoped<IVarlikOzelAlanService, VarlikOzelAlanService>();
        services.AddScoped<ILisansService, LisansService>();
        services.AddScoped<IAgKaydiService, AgKaydiService>();
        services.AddScoped<IRaporService, RaporService>();
        services.AddScoped<IKimlikService, KimlikService>();

        return services;
    }
}
