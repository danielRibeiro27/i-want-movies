using Microsoft.AspNetCore.Mvc;

namespace IWantMovies.Api.Controllers;

// Use cases UC-006 Register, UC-007 Authenticate, UC-017 Logout, UC-018 Refresh Token.
// No actions yet: authentication is not implemented.
[ApiController]
[Route("auth")]
public class AuthenticationController : ControllerBase
{
}
