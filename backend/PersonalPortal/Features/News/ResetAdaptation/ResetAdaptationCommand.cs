using MediatR;
using PersonalPortal.Features.News.Dtos;

namespace PersonalPortal.Features.News.ResetAdaptation;

public record ResetAdaptationCommand(string ProfileKey) : IRequest<AdaptationSnapshotResponse>;