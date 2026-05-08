using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Topup.Api.Apis.Common.Controllers;

[ApiController]
 
[Route("api/[controller]")]
public class BaseController : ControllerBase;