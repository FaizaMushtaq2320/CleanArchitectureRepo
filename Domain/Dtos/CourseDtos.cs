using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dtos
{
    public class CourseDtos
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        ICollection<BookDtos> BookDtos { get; set; } = new List<BookDtos>();
       
    }
}
