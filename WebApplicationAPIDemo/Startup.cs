using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// --- AÑADE ESTOS 3 PARA ARREGLAR TUS ERRORES ---
using Microsoft.EntityFrameworkCore; // Arregla el Error 1 (UseSqlite)
using WebAplicationAPIRestDemo.DAL.Persistence; // Arregla el Error 4 (AppDbContext)
using WebAplicationAPIRestDemo.DAL.Service;
// -----------------------------------------------

namespace WebAplicationAPIRestDemo
{
    public class Startup
    {
        // ... el resto de tu código sigue igual ...
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            // AÑADE ESTA LÍNEA PARA CONECTAR SQLITE
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(Configuration.GetConnectionString("DefaultConnection")));

            // 👇 ¡ESTA ES LA LÍNEA QUE FALTA PARA ARREGLAR EL ERROR! 👇
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<StatsService>();

            services.AddSwaggerGen(); // Si tienes Swagger configurado
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, AppDbContext context)
        {

            // Lee las clases y construye la base de datos entera
            context.Database.EnsureCreated();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebApplicationAPIDemo v1"));
            }



            app.UseHttpsRedirection();

          

            app.UseRouting();

            app.UseAuthorization();

            app.UseCors(x => x
                 .AllowAnyMethod()
                 .AllowAnyHeader()
                 .SetIsOriginAllowed(origin => true) // allow any origin
                 .AllowCredentials()); // allow credentials

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
