using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dtos
{
    public class BookDtos
    {
        public int id { get; set; }
        public int BookName { get; set; }
        ICollection<CourseDtos> courseDtos { get; set; } = new List<CourseDtos>();
    }
}
