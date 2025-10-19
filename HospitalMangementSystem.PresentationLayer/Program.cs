
using HospitalManagmentSystem.BussinessLogicLayer.Service;
using HospitalMangmentSystem.DataAccessLayer.Context;
using HospitalMangmentSystem.DataAccessLayer.Repo;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace HospitalMangementSystem.PresentationLayer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            //=====================
            builder.Services.AddDbContext<ApplicationDbContext>(c => c.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            //=============================

            builder.Services.AddScoped<IDoctorRepo, DoctorRepo>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();

            builder.Services.AddScoped<IpatientRepo, patientRepo>();
            builder.Services.AddScoped<IPatientService, PatientService>();

            //builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            //builder.Services.AddScoped<IEmployeeService, EmployeeService>();

            builder.Services.AddScoped<IClinicRepo, ClinicRepo>();
            builder.Services.AddScoped<IClinicService, ClinicService>();

            builder.Services.AddScoped<IReserVationRepo, ReservationRepo>();
            builder.Services.AddScoped<IReservationService, ReservationService>();


            //======================
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
