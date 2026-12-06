using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Jcaa.UsersManagement.Infrastructure.Security;

/// <summary>
/// Aplica de forma centralizada la matriz de roles por ruta y método HTTP definida en SecurityConfig.java:
/// - POST   /api/users          -> público ([AllowAnonymous])
/// - GET    /api/users/**       -> ADMIN, REVIEWER
/// - PUT    /api/users/**       -> ADMIN
/// - DELETE /api/users/**       -> ADMIN
/// - POST   /api/contratos      -> ADMIN
/// - GET    /api/contratos/**   -> ADMIN, REVIEWER
/// - PUT    /api/contratos/**   -> ADMIN
/// - DELETE /api/contratos/**   -> ADMIN
/// </summary>
public sealed class SecurityAuthorizationConvention : IControllerModelConvention
{
    private const string UsersRoute = "api/users";
    private const string ContratosRoute = "api/contratos";

    public void Apply(ControllerModel controller)
    {
        var routeTemplate = controller.Selectors
            .Select(selector => selector.AttributeRouteModel?.Template?.Trim('/'))
            .FirstOrDefault(template => !string.IsNullOrWhiteSpace(template));

        if (string.IsNullOrWhiteSpace(routeTemplate))
        {
            return;
        }

        if (routeTemplate.Equals(UsersRoute, StringComparison.OrdinalIgnoreCase))
        {
            ApplyUsersPolicies(controller);
        }
        else if (routeTemplate.Equals(ContratosRoute, StringComparison.OrdinalIgnoreCase))
        {
            ApplyContratosPolicies(controller);
        }
    }

    private static void ApplyUsersPolicies(ControllerModel controller)
    {
        foreach (var action in controller.Actions)
        {
            if (HasAllowAnonymous(action))
            {
                continue;
            }

            var methods = GetHttpMethods(action);

            if (methods.Contains("GET", StringComparer.OrdinalIgnoreCase))
            {
                action.Filters.Add(new AuthorizeFilter(AuthorizationPolicies.AdminOrReviewer));
            }
            else if (methods.Contains("PUT", StringComparer.OrdinalIgnoreCase)
                     || methods.Contains("DELETE", StringComparer.OrdinalIgnoreCase))
            {
                action.Filters.Add(new AuthorizeFilter(AuthorizationPolicies.AdminOnly));
            }
        }
    }

    private static void ApplyContratosPolicies(ControllerModel controller)
    {
        foreach (var action in controller.Actions)
        {
            if (HasAllowAnonymous(action))
            {
                continue;
            }

            var methods = GetHttpMethods(action);

            if (methods.Contains("GET", StringComparer.OrdinalIgnoreCase))
            {
                action.Filters.Add(new AuthorizeFilter(AuthorizationPolicies.AdminOrReviewer));
            }
            else if (methods.Contains("POST", StringComparer.OrdinalIgnoreCase)
                     || methods.Contains("PUT", StringComparer.OrdinalIgnoreCase)
                     || methods.Contains("DELETE", StringComparer.OrdinalIgnoreCase))
            {
                action.Filters.Add(new AuthorizeFilter(AuthorizationPolicies.AdminOnly));
            }
        }
    }

    private static bool HasAllowAnonymous(ActionModel action) =>
        action.Attributes.OfType<IAllowAnonymous>().Any();

    private static HashSet<string> GetHttpMethods(ActionModel action) =>
        action.Attributes
            .OfType<HttpMethodAttribute>()
            .SelectMany(attribute => attribute.HttpMethods)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
}
