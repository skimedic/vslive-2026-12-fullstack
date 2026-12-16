// Copyright Information
// ==================================
// AutoLot - AutoLot.Services - ServicesExtensions.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Services.Utilities;

public static class ServicesExtensions
{
    extension(IMvcBuilder builder)
    {
        public IMvcBuilder AddDependencyChecking(ConfigureHostBuilder hostBuilder, bool isApi)
        {
            var mvcBuilder = (isApi)
                ? builder.AddControllersAsServices()
                : builder.AddControllersAsServices().AddViewComponentsAsServices().AddTagHelpersAsServices();

            hostBuilder.UseDefaultServiceProvider(o =>
            {
                o.ValidateOnBuild = true;
                o.ValidateScopes = true;
            });
            return mvcBuilder;
        }
    }
}