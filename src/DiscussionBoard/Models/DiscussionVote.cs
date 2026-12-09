namespace DiscussionBoard.Models
{
    /// <summary>
    /// Represents a user's vote on a discussion thread.
    /// </summary>
    public class DiscussionVote
    {
        /// <summary>
        /// Gets or sets the identifier of the discussion thread.
        /// </summary>
        public int DiscussionThreadId { get; set; }

        /// <summary>
        /// Gets or sets the discussion thread associated with the vote.
        /// </summary>
        public DiscussionThread DiscussionThread { get; set; } = null!;

        /// <summary>
        /// Gets or sets the identifier of the user who voted.
        /// </summary>
        public string ApplicationUserId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user associated with the vote.
        /// </summary>
        public ApplicationUser ApplicationUser { get; set; } = null!;

        /// <summary>
        /// Gets or sets the vote value.
        /// A value of 1 represents an upvote and -1 represents a downvote
        /// and -2 represents a strong disapproval
        /// </summary>
        public int Value { get; set; }
    }
}
