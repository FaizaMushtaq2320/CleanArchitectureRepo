using Application.Interface;
using Domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositroy
{
    public class EnrollRepository : IEnrollCourseRepositryInterface
    {
        IEnrollCourseRepositryInterface _enroll;
        public EnrollRepository(IEnrollCourseRepositryInterface enroll) {

            _enroll = enroll;
        }

        public async Task<bool> Add(EnrollDtos course)
        {
           await _enroll.Add(course);
            return true;
        }

        public async Task<bool> Delete(int Id)
        {
            await _enroll.Delete(Id);
            return true;
        }

        public async Task<List<CourseDtos>> Get(int Id)
        {
           var resp= await _enroll.Get(Id);
            return resp;
        }

        public async Task<bool> Update(int Id)
        {
            await _enroll.Update(Id);
            return true;
        }
    }
}
