using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;
using PersonalPortal.Features.News.Dtos;
using PersonalPortal.Features.News.GetPersonalizedNews;
using PersonalPortal.Models.Entities;

namespace PersonalPortal.Features.News.ResetAdaptation;

public class ResetAdaptationCommandHandler(AppDbContext db)
    : IRequestHandler<ResetAdaptationCommand, AdaptationSnapshotResponse>
{
    public async Task<AdaptationSnapshotResponse> Handle(
        ResetAdaptationCommand request,
        CancellationToken cancellationToken)
    {
        var feedbacks = await db.NewsFeedbacks
            .Where(f => f.ProfileKey == request.ProfileKey)
            .ToListAsync(cancellationToken);

        if (feedbacks.Count > 0)
        {
            db.NewsFeedbacks.RemoveRange(feedbacks);
        }

        var state = await db.NewsAdaptationStates
            .FirstOrDefaultAsync(a => a.ProfileKey == request.ProfileKey, cancellationToken);

        if (state != null)
        {
            db.NewsAdaptationStates.Remove(state);
        }

        var freshState = new NewsAdaptationState
        {
            ProfileKey = request.ProfileKey,
            UpdatedAt = DateTime.UtcNow
        };
        db.NewsAdaptationStates.Add(freshState);

        await db.SaveChangesAsync(cancellationToken);

        return GetPersonalizedNewsQueryHandler.BuildSnapshot(freshState, []);
    }
}