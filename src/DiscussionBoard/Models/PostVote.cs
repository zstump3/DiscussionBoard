namespace DiscussionBoard.Models
{
    /// <summary>
    /// Represents a user's vote on a post or reply.
    /// </summary>
    public class PostVote
    {
        /// <summary>
        /// Gets or sets the identifier of the post.
        /// </summary>
        public int PostId { get; set; }

        /// <summary>
        /// Gets or sets the post associated with the vote.
        /// </summary>
        public Post Post { get; set; } = null!;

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
        /// and -2 represents a strong disapproval.
        /// </summary>
        public int Value { get; set; }
    }
}
