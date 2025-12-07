using Gym.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym.Interface
{
    public interface IAdmin
    {
        string Insert(Admin ad);
        string Update(Admin ad);
        string Delete(Admin ad);
    }
  
}
