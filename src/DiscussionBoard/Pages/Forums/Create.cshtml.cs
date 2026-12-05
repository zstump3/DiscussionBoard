using System.ComponentModel.DataAnnotations;
using DiscussionBoard.Authorization;
using DiscussionBoard.Models;
using DiscussionBoard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace DiscussionBoard.Pages.Forums
{
    [Authorize(Roles = ApplicationRoles.Admin)]
    public class CreateModel : PageModel
    {
        [BindProperty]
        public ForumInput Input { get; set; } = new();

        /// <summary>
        /// Represents the validated input required to create a forum
        /// </summary>
        public class ForumInput
        {
            [Required]
            [StringLength(100)]
            public string Name { get; set; } = string.Empty;

            [Required]
            [StringLength(100)]
            public string Description { get; set; } = string.Empty;
        }

        private readonly ILogger<CreateModel> _logger;
        private readonly ForumService _forumService;

        public CreateModel(ILogger<CreateModel> logger, ForumService forumService)
        {
            _logger = logger;
            _forumService = forumService;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var forum = new Forum
            {
                Name = Input.Name,
                Description = Input.Description
            };

            await _forumService.AddAsync(forum);

            _logger.LogInformation(
                "Forum {ForumId} was created successfully by {UserName}",
                forum.Id, User.Identity?.Name);

            return RedirectToPage("/Forums/Details", new { id = forum.Id });
        }
    }
}
