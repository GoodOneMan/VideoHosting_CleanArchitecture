using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using VideoHosting.Application.Common.Behaviours;
using VideoHosting.Application.Common.Mappings;

namespace VideoHosting.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {

            services.AddAutoMapper(typeof(MappingProfile));

            //services.AddAutoMapper(cfg =>
            //{
            //    cfg.AddProfile<MappingProfile>();
            //});


            //services.AddMediatR(cfg => {
            //    cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            //});

            //services.AddMediatR(cfg => {
            //    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            //    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
            //});

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());


            return services;
        }
    }
}
