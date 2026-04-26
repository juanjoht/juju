using Business.Interfaces;
using Business.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using PostEntity = DataAccess.Data.Post;

namespace API.Controllers.Post
{
    [Route("[controller]")]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;
        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpGet()]
        public IQueryable<PostEntity> GetAll()
        {
            return _postService.GetAll();
        }

        [HttpPost()]
        public async Task<IActionResult> Create([FromBody] PostEntity entity, [FromServices] IValidator<PostEntity> validator)
        {
            var newPost = await _postService.Create(entity);
            return Ok(newPost);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PostEntity entity)
        {
            if (id != entity.CustomerId) return BadRequest("El ID no coincide.");
            var updated = await _postService.Update(id, entity);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _postService.GetAll().FirstOrDefaultAsync(c => c.PostId == id);
            if (post == null)
            {
                return NotFound(new { mensaje = $"No se encontró el post con ID {id}" });
            }
            var deleted = await _postService.Delete(post);
            return Ok(deleted);
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> CreateBulk([FromBody] List<PostEntity> posts)
        {
            var result = await _postService.CreateBulkAsync(posts);
            return Ok(result);
            
        }




    }
}
