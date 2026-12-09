
using DiscussionBoard.Data;
using DiscussionBoard.Models;
using Microsoft.EntityFrameworkCore;

namespace DiscussionBoard.Services;

/// <summary>
/// Holds the total votes and the user's current vote.
/// </summary>
/// <param name="Upvotes">Total upvotes.</param>
/// <param name="Downvotes">Total downvotes.</param>
/// <param name="StrongDisapprovals">Total strong disapproval votes.</param>
/// <param name="CurrentVote">The user's vote, or 0 if they haven't voted.</param>
public record VoteSummary(
    int Upvotes,
    int Downvotes,
    int StrongDisapprovals,
    int CurrentVote);

/// <summary>
/// Handles voting on discussion threads and posts.
/// </summary>
public class VoteService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<VoteService> _logger;

    /// <summary>
    /// Sets up the voting service with the database and logger.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <param name="logger">Used to log voting activity and errors.</param>
    public VoteService(
        ApplicationDbContext context,
        ILogger<VoteService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Allows a user to add, change, or remove a vote on a discussion.
    /// </summary>
    /// <param name="discussionId">The ID of the discussion.</param>
    /// <param name="userId">The ID of the user voting.</param>
    /// <param name="value">The vote selected by the user.</param>
    /// <returns>True if successful, otherwise false.</returns>
    public async Task<bool> VoteDiscussionAsync(
        int discussionId, string userId, int value)
    {
        if (!await IsValidVoteAsync(userId, value) ||
            !await IsDiscussionVisibleAsync(discussionId))
        {
            return false;
        }

        // Check if the user has already voted.
        var existing = await _context.DiscussionVotes
            .FirstOrDefaultAsync(v =>
                v.DiscussionThreadId == discussionId &&
                v.ApplicationUserId == userId);

        if (existing == null)
        {
            _context.DiscussionVotes.Add(new DiscussionVote
            {
                DiscussionThreadId = discussionId,
                ApplicationUserId = userId,
                Value = value
            });
        }
        else if (existing.Value == value)
        {
            // Clicking the same vote again removes it.
            _context.DiscussionVotes.Remove(existing);
        }
        else
        {
            existing.Value = value;
        }

        return await SaveVoteAsync("Discussion", discussionId);
    }

    /// <summary>
    /// Allows a user to add, change, or remove a vote on a post.
    /// </summary>
    /// <param name="postId">The ID of the post.</param>
    /// <param name="userId">The ID of the user voting.</param>
    /// <param name="value">The vote selected by the user.</param>
    /// <returns>True if successful, otherwise false.</returns>
    public async Task<bool> VotePostAsync(
        int postId, string userId, int value)
    {
        if (!await IsValidVoteAsync(userId, value) ||
            !await IsPostVisibleAsync(postId))
        {
            return false;
        }

        // Check if the user has already voted.
        var existing = await _context.PostVotes
            .FirstOrDefaultAsync(v =>
                v.PostId == postId &&
                v.ApplicationUserId == userId);

        if (existing == null)
        {
            _context.PostVotes.Add(new PostVote
            {
                PostId = postId,
                ApplicationUserId = userId,
                Value = value
            });
        }
        else if (existing.Value == value)
        {
            // Clicking the same vote again removes it.
            _context.PostVotes.Remove(existing);
        }
        else
        {
            existing.Value = value;
        }

        return await SaveVoteAsync("Post", postId);
    }

    /// <summary>
    /// Gets the vote totals for a discussion and the user's current vote.
    /// </summary>
    /// <param name="discussionId">The ID of the discussion.</param>
    /// <param name="userId">The current user's ID, if logged in.</param>
    /// <returns>The vote totals or null if the discussion is unavailable.</returns>
    public async Task<VoteSummary?> GetDiscussionVotesAsync(
        int discussionId, string? userId)
    {
        if (!await IsDiscussionVisibleAsync(discussionId))
            return null;

        return await _context.DiscussionVotes
            .Where(v => v.DiscussionThreadId == discussionId)
            .GroupBy(v => 1)
            .Select(g => new VoteSummary(
                g.Count(v => v.Value == 1),
                g.Count(v => v.Value == -1),
                g.Count(v => v.Value == -2),
                g.Sum(v => v.ApplicationUserId == userId ? v.Value : 0)))
            .SingleOrDefaultAsync()
            ?? new VoteSummary(0, 0, 0, 0);
    }

    /// <summary>
    /// Gets the vote totals for a post and the user's current vote.
    /// </summary>
    /// <param name="postId">The ID of the post.</param>
    /// <param name="userId">The current user's ID, if logged in.</param>
    /// <returns>The vote totals or null if the post is unavailable.</returns>
    public async Task<VoteSummary?> GetPostVotesAsync(
        int postId, string? userId)
    {
        if (!await IsPostVisibleAsync(postId))
            return null;

        return await _context.PostVotes
            .Where(v => v.PostId == postId)
            .GroupBy(v => 1)
            .Select(g => new VoteSummary(
                g.Count(v => v.Value == 1),
                g.Count(v => v.Value == -1),
                g.Count(v => v.Value == -2),
                g.Sum(v => v.ApplicationUserId == userId ? v.Value : 0)))
            .SingleOrDefaultAsync()
            ?? new VoteSummary(0, 0, 0, 0);
    }

    private async Task<bool> IsValidVoteAsync(
        string userId, int value)
    {
        if (string.IsNullOrWhiteSpace(userId) ||
            value is not (1 or -1 or -2))
        {
            _logger.LogWarning("Invalid voting request rejected.");
            return false;
        }

        return await _context.Users.AnyAsync(u => u.Id == userId);
    }

    private async Task<bool> IsDiscussionVisibleAsync(int discussionId)
    {
        return await _context.DiscussionThreads.AnyAsync(d =>
            d.Id == discussionId &&
            !d.IsDeleted &&
            !d.Forum.IsDeleted);
    }

    // Make sure the post and its discussion still exist.
    private async Task<bool> IsPostVisibleAsync(int postId)
    {
        var post = await _context.Posts
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == postId);

        if (post == null || post.IsDeleted ||
            !await IsDiscussionVisibleAsync(post.DiscussionThreadId))
        {
            return false;
        }

        var threadId = post.DiscussionThreadId;
        var visited = new HashSet<int> { post.Id };

        // Check each parent post to make sure none have been deleted.
        while (post.ParentPostId is int parentId)
        {

            if (!visited.Add(parentId))
                return false;

            post = await _context.Posts
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == parentId);

            if (post == null || post.IsDeleted ||
                post.DiscussionThreadId != threadId)
            {
                return false;
            }
        }

        return true;
    }

    // Save the vote and log any database errors.
    private async Task<bool> SaveVoteAsync(string targetType, int targetId)
    {
        try
        {
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Vote updated for {TargetType} {TargetId}.",
                targetType, targetId);

            return true;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex,
                "Error updating vote for {TargetType} {TargetId}.",
                targetType, targetId);

            return false;
        }
    }
}
