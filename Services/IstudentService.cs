using EfcoreDto.Dtos;
using EfcoreDto.MOdels;

namespace EfcoreDto.Services
{
    public interface IstudentService
    {
        IEnumerable<ProductDto> GetAllStudents();
       
        void AddStudent(ProductDto dto);
    }
}
