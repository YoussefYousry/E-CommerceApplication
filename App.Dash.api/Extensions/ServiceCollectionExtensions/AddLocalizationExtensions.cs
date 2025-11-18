using App.Common.Localization;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;

namespace App.Api.Extensions.ServiceCollectionExtensions
{
    public static class AddLocalizationExtensions
    {
        public static IServiceCollection AddAppLocalization(this IServiceCollection services)
        {
            services.AddLocalization();

            services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();

            services.AddSingleton(typeof(IStringLocalizer<>), typeof(StringLocalizer<>));
            services.AddSingleton<IStringLocalizer>(sp =>
            {
                var factory = sp.GetRequiredService<IStringLocalizerFactory>();
                return factory.Create(null);
            });

            services.AddHttpContextAccessor();

            services.AddMvc().AddDataAnnotationsLocalization(opts =>
            {
                opts.DataAnnotationLocalizerProvider = (type, factory)
                    => factory.Create(typeof(JsonStringLocalizerFactory));
            });

            var supportedCultures = LocalizationHelper.GetSupportedCultures();
            services.Configure<RequestLocalizationOptions>(opts =>
            {
                opts.DefaultRequestCulture = new RequestCulture(culture: supportedCultures[0]);
                opts.SupportedCultures = supportedCultures;
                opts.SupportedUICultures = supportedCultures;
            });

            return services;
        }
    }
}
