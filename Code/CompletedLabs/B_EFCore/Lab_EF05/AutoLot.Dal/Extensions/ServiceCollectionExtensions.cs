// Copyright Information
// ==================================
// AutoLot - AutoLot.Dal - ServiceCollectionExtensions.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/24
// ==================================

namespace AutoLot.Dal.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddAutoLotDal(string connectionString)
        {
            services.AddDbContextPool<ApplicationDbContext>(options =>
            {
                options.ConfigureWarnings(wc => wc.Ignore(RelationalEventId.BoolWithDefaultWarning));
                options.UseSqlServer(connectionString,
                    sqlOptions => sqlOptions.EnableRetryOnFailure().CommandTimeout(60));
            });
            services.AddScoped<ICarDriverRepo, CarDriverRepo>();
            services.AddScoped<ICarRepo, CarRepo>();
            services.AddScoped<IDriverRepo, DriverRepo>();
            services.AddScoped<IMakeRepo, MakeRepo>();
            services.AddScoped<IRadioRepo, RadioRepo>();
            return services;
        }
    }
}