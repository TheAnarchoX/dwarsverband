using FluentValidation;
using FluentValidation.Results;

namespace Dwarsverband.Api.Features.Common;

internal static class EndpointValidation
{
    public static async Task<IResult?> ValidateRequestAsync<T>(
        this IValidator<T> validator,
        T request,
        CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(request, cancellationToken);
        return result.IsValid ? null : Results.ValidationProblem(ToProblemDictionary(result));
    }

    private static Dictionary<string, string[]> ToProblemDictionary(ValidationResult result)
    {
        return result.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.ErrorMessage).ToArray());
    }
}
