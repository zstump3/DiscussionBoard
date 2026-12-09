using DiscussionBoard.Services;

namespace DiscussionBoard.Pages.Shared;

/// <summary>
/// Holds the information needed to display the voting buttons.
/// </summary>
/// <param name="ThreadId">The ID of the discussion.</param>
/// <param name="PostId">The ID of the post, if voting on a post.</param>
/// <param name="Votes">The current vote totals.</param>
public record VoteButtonsModel(
    int ThreadId,
    int? PostId,
    VoteSummary Votes);
