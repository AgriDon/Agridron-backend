using System.Globalization;
using Agridron.Backend.API.IAM.Domain.Model.Errors;
using Agridron.Backend.API.Shared.Interfaces.Rest.ProblemDetails;
using Agridron.Backend.API.Shared.Resources;
using Agridron.Backend.API.Shared.Resources.Errors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace Agridron.Backend.API.Tests.IAM.Interfaces.Rest;

public class IamErrorLocalizationTests
{
    private static ProblemDetailsFactory BuildFactory()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLocalization();
        var provider = services.BuildServiceProvider();

        return new ProblemDetailsFactory(
            provider.GetRequiredService<IStringLocalizer<ErrorMessages>>(),
            provider.GetRequiredService<IStringLocalizer<CommonMessages>>(),
            null!);
    }

    [Theory]
    [InlineData("en", "Invalid email or password.")]
    [InlineData("es", "Correo electrónico o contraseña incorrectos.")]
    public void CreateProblemDetails_WithIamError_ShouldResolveLocalizedDetail(string culture, string expectedDetail)
    {
        var previousUiCulture = CultureInfo.CurrentUICulture;
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            var targetCulture = new CultureInfo(culture);
            CultureInfo.CurrentUICulture = targetCulture;
            CultureInfo.CurrentCulture = targetCulture;

            var factory = BuildFactory();
            var controller = new TestController
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
            };

            var actionResult = factory.CreateProblemDetails(controller, IamErrors.InvalidCredentials);

            var objectResult = actionResult.Should().BeOfType<ObjectResult>().Subject;
            var problem = objectResult.Value.Should().BeOfType<ProblemDetails>().Subject;
            problem.Detail.Should().Be(expectedDetail);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previousUiCulture;
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    private sealed class TestController : ControllerBase;
}
