// Copyright Information
// ==================================
// AutoLot - AutoLot.Services - ServicesExtensions.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/25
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

    extension(IServiceCollection services)
    {
        public IServiceCollection AddAndConfigureWebOptimizer()
        {
            return services.AddWebOptimizer(options =>
            {
                //options.MinifyCssFiles(); //Minifies all CSS files
                options.MinifyCssFiles("css/**/*.css");
                //options.MinifyJsFiles(); //Minifies all JS files
                options.MinifyJsFiles("js/site.js");

                //options.MinifyJsFiles("js/**/*.js");
                options.AddJavaScriptBundle("js/validations/validationCode.js", "js/validations/**/*.js");
                //This is another format to bundle and minify the files
                //options.AddJavaScriptBundle("js/validations/validationCode.js",
                //  "js/validations/validators.js", "js/validations/errorFormatting.js");
            });
        }
        public IServiceCollection AddAndConfigureCookieOptions()
        {
            return services.Configure<CookiePolicyOptions>(options =>
                {
                    // This lambda determines whether user consent for non-essential cookies is
                    // needed for a given request.
                    options.CheckConsentNeeded = context => true;
                    options.MinimumSameSitePolicy = SameSiteMode.None;
                })
                // The TempData provider cookie is not essential. Make it essential
                // so TempData is functional when tracking is disabled.
                .Configure<CookieTempDataProviderOptions>(options => { options.Cookie.IsEssential = true; })
                .AddSession(options => { options.Cookie.IsEssential = true; });
        }
    }
}