using Application.Interface;
using Domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class EnrollCourseService : IEnrollCourseInterface
    {
        IEnrollCourseRepositryInterface _repo;
        public EnrollCourseService(IEnrollCourseRepositryInterface repo) {

            _repo=repo;


        }
        public async Task<bool> Add(EnrollDtos course)
        {
          await  _repo.Add(course);
            return true;
        }

        public async Task<bool> Delete(int Id)
        {
            await _repo.Delete(Id);
            return true;
        }

        public async Task<List<CourseDtos>> Get(int Id)
        {
            var resp= await _repo.Get(Id);
            return resp;
        }

        public async Task<bool> Update(int Id)
        {
             await _repo.Update(Id);
            return true;
        }
    }
}
