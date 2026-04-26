using DataAccess.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces
{
    public interface ICustomerService: IBaseService<Customer>
    {
        Task<bool> IsNameDuplicate(string name);
    }
}
