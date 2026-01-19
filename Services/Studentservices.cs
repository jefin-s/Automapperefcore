using AutoMapper;
using EfcoreDto.Data;
using EfcoreDto.Dtos;
using EfcoreDto.MOdels;

namespace EfcoreDto.Services
{
    public class Studentservices: IstudentService
    {
        private readonly AppDbContext _context;

        private readonly IMapper _mapper;
        public Studentservices(AppDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public IEnumerable<ProductDto> GetAllStudents()
        {
            var p= _context.Products.ToList();
            return _mapper.Map<IEnumerable<ProductDto>>(p);
                }
        //.Select(
        //p=>new ProductDto
        //{
        //    name=p.name,
        //    price=p.price,
        //    description=p.description,

        //}
        //).ToList();

        //public void AddStudent(ProductDto dto)
        //{
        //    var products = new Products     
        //    {
        //        name = dto.name,
        //        price = dto.price,
        //        description = dto.description,
        //        Products_makers=dto.Products_makers

        //    };
        //    _context.Products.Add(products);
        //    _context.SaveChanges();
        //}   
        public void AddStudent(ProductDto dto)
        {
            var product = _mapper.Map<Products>(dto);
            _context.Products.Add(product);
            _context.SaveChanges();
        }

    }
}
