namespace Integration.AI2.PublicApi.Controllers;

[ApiController]
[Route("integrations/ai2/setup")]
public class SetupController : ControllerBase
{
    [HttpPost("")]
    public async Task SetupAsync(SetupAiIntegrationDto dto)
    {
    }
}
