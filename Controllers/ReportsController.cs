using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using projeto.Models;
using projeto.Repository;
using projeto.Security;
using projeto.Service;

namespace projeto.Controllers;

public class ReportsController(
    ReportsService reportsService,
    UserRepository userRepository,
    Jwt jwt) : Controller
{
    private readonly ReportsService _reports = reportsService;
    private readonly UserRepository _users = userRepository;
    private readonly Jwt _jwt = jwt;

    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult Filters()
    {
        var user = GetAuthenticatedUser();
        return user == null
            ? Unauthorized(new ProblemDetails { Detail = "Autenticação necessária para consultar os relatórios." })
            : Json(_reports.GetOptions(user.Id!, user.Name));
    }

    [HttpGet]
    public IActionResult Data(
        [FromQuery] string? relatorio,
        [FromQuery] ReportQuery query)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        if (string.IsNullOrWhiteSpace(relatorio))
            return BadRequest(new ProblemDetails { Detail = "Informe o tipo de relatório." });

        if (query.Periodo is not ("mensal" or "anual"))
            return BadRequest(new ProblemDetails { Detail = "O agrupamento deve ser mensal ou anual." });

        if (query.Inicio.HasValue && query.Fim.HasValue && query.Inicio.Value.Date > query.Fim.Value.Date)
        {
            return BadRequest(new ProblemDetails
            {
                Detail = "A data inicial não pode ser posterior à data final."
            });
        }

        var user = GetAuthenticatedUser();
        if (user == null)
        {
            return Unauthorized(new ProblemDetails { Detail = "Autenticação necessária para consultar os relatórios." });
        }

        return relatorio.Trim().ToLowerInvariant() switch
        {
            "propriedades" => Json(_reports.GetProperties(user.Id!, user.Name, query)),
            "plantios" => Json(_reports.GetPlantings(user.Id!, query)),
            "colheitas" => Json(_reports.GetHarvests(user.Id!, query)),
            "insumos" => Json(_reports.GetInputs(user.Id!, query)),
            "custos" => Json(_reports.GetCosts(user.Id!, query)),
            _ => BadRequest(new ProblemDetails { Detail = "Tipo de relatório inválido." })
        };
    }

    private User? GetAuthenticatedUser()
    {
        var authorization = Request.Headers.Authorization.ToString();
        if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return null;

        var token = authorization["Bearer ".Length..].Trim();
        if (token.Length == 0 || !_jwt.ValidateJwtToken(token))
            return null;

        var email = new JwtSecurityTokenHandler().ReadJwtToken(token).Subject;
        if (string.IsNullOrWhiteSpace(email))
            return null;

        var user = _users.FindByEmail(email);
        return user?.Id == null ? null : user;
    }
}
