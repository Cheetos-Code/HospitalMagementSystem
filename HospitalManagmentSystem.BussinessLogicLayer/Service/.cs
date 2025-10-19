//using HospitalManagmentSystem.BussinessLogicLayer.Employee;
//using HospitalMangmentSystem.DataAccessLayer.Entities;
//using HospitalMangmentSystem.DataAccessLayer.Repo;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace HospitalManagmentSystem.BussinessLogicLayer.Service
//{
//    public class EmployeeService
//    {
//        private readonly IEmployeeRepo _EmployeeRepo;
//        public EmployeeService(IEmployeeRepo employeeRepo)
//        //{
//            _EmployeeRepo = employeeRepo;
//        }

//        public async Task<IEnumerable<GetAllEmployeeDto>> GetAll()
//        {
//            var EmployeeDb = await _EmployeeRepo.GetAll();
//            var EmployeeDTO = EmployeeDb.Select(employee => new GetAllEmployeeDto()
//            {
//                Id = employee.Id,
//                Name = employee.Name,
//            });
//            return EmployeeDTO;
//        }
//        public async Task Add(AddEmployeeDto employee)
//        {
//            var employeeDb = new Employee();
//            {
//                Name = employee.Name,
//            };
//            await _EmployeeRepo.Add(employeeDb);
//        }
//    }
//}
