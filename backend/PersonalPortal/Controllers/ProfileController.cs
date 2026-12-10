using MediatR;
using Microsoft.AspNetCore.Mvc;
using PersonalPortal.Features.Profile.GetProfile;
using PersonalPortal.Features.Profile.UpdateProfile;

namespace PersonalPortal.Controllers;

[ApiController]
[Route("api/profile")]
public class ProfileController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var result = await sender.Send(new GetProfileQuery(GetProfileKey()), ct);
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken ct)
    {
        var command = new UpdateProfileCommand(
            GetProfileKey(),
            request.DisplayName,
            request.BirthDate,
            request.Interests
        );

        var result = await sender.Send(command, ct);
        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        return Ok(result.Profile);
    }
}