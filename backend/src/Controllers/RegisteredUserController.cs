using Microsoft.AspNetCore.Mvc;

namespace IWantMovies.Api.Controllers;

// Use cases for signed-in users (UC-001P, UC-008, UC-011..UC-016, UC-019, UC-020).
// No actions yet: they depend on authentication, which is not implemented.
[ApiController]
[Route("me")]
public class RegisteredUserController : ControllerBase
{
}
