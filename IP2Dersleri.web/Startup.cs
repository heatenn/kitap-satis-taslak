using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IP2Dersleri.web
{
    public class Startup
    {
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();
            app.UseStaticFiles();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name:"default",
                    pattern:"{controller=Kitap}/{action=list}"
                    );
                //endpoints.MapGet("/", async context =>
                //{
                //    await context.Response.WriteAsync("Hello World!");
                //});

                //endpoints.MapControllerRoute(
                //    name: "kitaplistesi",
                //    pattern: "kitaplar",
                //    defaults: new { controller = "Kitap", action = "kitaplistesi" }
                //    );

                //    );
                //endpoints.MapControllerRoute(
                //    name: "Index",
                //    pattern: "Index",
                //    defaults: new { controller = "Home", action = "Index" }
                //    );
                //endpoints.MapControllerRoute(
                //   name: "About",
                //   pattern: "About",
                //   defaults: new { controller = "Home", action = "About" }
                //   );
                //endpoints.MapControllerRoute(
                //  name: "Contact",
                //  pattern: "Contact",
                //  defaults: new { controller = "Home", action = "Contact" }
                //  );


            });
        }
    }
}
