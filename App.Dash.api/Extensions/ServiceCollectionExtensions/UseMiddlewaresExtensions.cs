using App.Common.Localization;

namespace App.Api.Extensions.ServiceCollectionExtensions;

public static class UseMiddlewaresExtensions
{
    public static void UseAppMiddlewares(this WebApplication app)
    {
        app.UseCors("_myAllowSpecificOrigins");

        var supported = LocalizationHelper.GetSupportedCulturesAsString();
        var localizationOptions = new RequestLocalizationOptions()
            .SetDefaultCulture(supported[0])
            .AddSupportedCultures(supported);
        app.UseRequestLocalization(localizationOptions);

        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();

    }
}
