using DiscussionBoard.Data;
using DiscussionBoard.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DiscussionBoard.Services
{
    /// <summary>
    /// Provides database operations for forums within the DiscussionBoard application.
    /// </summary>
    public class ForumService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ForumService> _logger;

        /// <summary>
        /// Initializes a new instance of the ForumService class.
        /// </summary>
        /// <param name="context">
        /// The database context used to retrieve forum data.
        /// </param>
        public ForumService(ApplicationDbContext context, ILogger<ForumService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public ForumService(ApplicationDbContext context)
            : this(context, NullLogger<ForumService>.Instance)
        {
        }

        /// <summary>
        /// Retrieves all forums that have not been marked as deleted.
        /// </summary>
        /// <returns>
        /// A task containing a list of non-deleted forums
        /// Returns an empty list if no forums are found.
        /// </returns>
        public async Task<List<Forum>> GetAllAsync()
        {
            return await _context.Forums
                .Where(f => f.IsDeleted == false)
                .ToListAsync();
        }

        public async Task AddAsync(Forum forum)
        {
            try
            {
                _context.Forums.Add(forum);
                await _context.SaveChangesAsync();

            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Failed to create forum.");
                throw;
            }
        }
    }
}
