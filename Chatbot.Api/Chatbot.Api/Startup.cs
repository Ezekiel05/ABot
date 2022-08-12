using Chatbot.DatabaseMigration;
using Chatbot.Service;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Chatbot.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(
                    policy =>
                    {
                        policy.WithOrigins(
                                "http://localhost",
                                "http://localhost:8080",
                                "https://pythonclusters-84676-0.cloudclusters.net",
                                "https://phpclusters-85089-0.cloudclusters.net",
                                "https://abot.live",
                                "https://api.abot.live",
                                "https://testlang.abot.live",
                                "http://*:5200"
                              )
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            string connString = "Server=mssql-84154-0.cloudclusters.net,10034;Database=Chatbot;User ID=cbdbl_rwx;Password=Baz1nga123;";
            services.AddDbContext<ChatbotDbContext>(options => options.UseSqlServer(Configuration.GetConnectionString("Chatbot-DB") ?? connString));
            services.AddScoped<ChatbotDbContext>();

            services.RegisterServices();
            services.AddControllers().AddNewtonsoftJson();
            services.AddSwaggerGen();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                
            }

            app.UseDeveloperExceptionPage();

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("../swagger/v1/swagger.json", "v1");
            });
        }
    }
}
