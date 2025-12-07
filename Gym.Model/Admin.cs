using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym.Model
{
    public class Admin
    {
       

            public int BlogId { get; set; }        
            public string Title { get; set; }
        public string Description { get; set; }
        public string Imagepath { get; set; }
        public int CreatedBY { get; set; }
            public int UpdatedBy { get; set; }


       
    }
}
