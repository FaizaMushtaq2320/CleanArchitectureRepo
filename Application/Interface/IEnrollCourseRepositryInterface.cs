using Domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
   public interface IEnrollCourseRepositryInterface
    {
        Task<bool> Add(EnrollDtos course);
       Task<List<CourseDtos>> Get(int Id);
        Task<bool> Delete(int Id);
        Task<bool> Update(int Id);
    }
}
