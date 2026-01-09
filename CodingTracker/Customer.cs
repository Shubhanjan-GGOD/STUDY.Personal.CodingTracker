using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingTracker
{
    public class Customer
    {
        public int? Id { get; set; }
        public string? Name { get; set; }



        public T Map<T> (IMapper<Customer,T> mapper )
        {
            return mapper.Map(this);
        }
        
    }
}
