using DataAccess.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces
{
    public interface IPostService: IBaseService<Post>
    {
        Task<List<Post>> CreateBulkAsync(List<Post> posts);
    }
}
