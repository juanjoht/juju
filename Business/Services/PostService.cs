using Business.Interfaces;
using DataAccess;
using DataAccess.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class PostService : BaseService<Post>, IPostService
    {
                private readonly IValidator<Post> _validator;

                public PostService(IBaseModel<Post> baseModel, IValidator<Post> validator) : base(baseModel)
                {
                    _validator = validator;
                }
                public override async Task<Post> Create(Post entity)
                {
                    await ValidateAndPrepare(entity);
                    return await base.Create(entity);
                }

                public async Task<List<Post>> CreateBulkAsync(List<Post> posts)
                {
                    foreach (var post in posts)
                    {
                        await ValidateAndPrepare(post);
                    }
                    await base.CreateRangeAsync(posts);
                    return posts;
                }

                private async Task ValidateAndPrepare(Post entity)
                {
                    var result = await _validator.ValidateAsync(entity);
                    if (!result.IsValid)
                    {
                        throw new ValidationException(result.Errors);
                    }
                    entity.PostId = 0;
                    if (!string.IsNullOrEmpty(entity.Body) && entity.Body.Length > 20)
                    {
                        string truncated = entity.Body.Length > 97 ? entity.Body.Substring(0, 97) : entity.Body;
                        entity.Body = $"{truncated}...";
                    }

                    entity.Category = entity.Type switch
                    {
                        1 => "Farándula",
                        2 => "Política",
                        3 => "Futbol",
                        _ => entity.Category
                    };
                }

    }
}
