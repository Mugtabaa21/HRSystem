using hrr.Repository.EmployeeRepo;
using hrr.Repository.DepartmentRepo;
using hrr.Service.EmployeeService;
using hrr.Service.DepartmentService;
using hrr.Repository.AttendanceRepo;
using hrr.Service.AttendanceService;
using hrr.Repository.LeaveRequestRepo;
using hrr.Service.LeaveRequestService;


namespace hrr.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            // Repos
            services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            services.AddScoped<IDepartmentRepo, DepartmentRepo>();
            services.AddScoped<IAttendanceRepo, AttendanceRepo>();
            services.AddScoped<ILeaveRequestRepo, LeaveRequestRepo>();

            // Services
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IAttendanceService, AttendanceService>();
            services.AddScoped<ILeaveRequestService, LeaveRequestService>();

        }
    }
}