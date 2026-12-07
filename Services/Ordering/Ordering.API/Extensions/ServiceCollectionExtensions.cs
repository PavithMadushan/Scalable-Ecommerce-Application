using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Ordering.Application.Abstractions;
using Ordering.Application.Behaviors;
using Ordering.Application.Validators;
using Ordering.Core.Repositories;
using Ordering.Infrastructure.Data;
using Ordering.Infrastructure.Repositories;

namespace Ordering.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddOrderingServices(this IServiceCollection services, IConfiguration configuration)
        {
            // 1 Database
            services.AddDbContext<OrderContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("Ordering ConnectionString"),
                    sqloptions =>
                    {
                        sqloptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                    });
            });

            // 2 Repositories
            services.AddScoped(typeof(IAsyncRepository<>), typeof(RepositoryBase<>));
            services.AddScoped<IOrderRepository, OrderRepository>();

            // 3 CORS
            services.Scan(scan => scan
                .FromAssembliesOf(typeof(ICommandHandler<>))

                .AddClasses(c => c.AssignableTo(typeof(ICommandHandler<>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()

                .AddClasses(c => c.AssignableTo(typeof(ICommandHandler<,>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()

                .AddClasses(c => c.AssignableTo(typeof(IQueryHandler<,>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            );

            // 4.Fluent Validation
            services.AddValidatorsFromAssembly(typeof(CreateOrderCommandValidator).Assembly); // Ensure FluentValidation is referenced

            //5. Decorators Pipeline
            services.Decorate(
                typeof(ICommandHandler<,>),
                typeof(ValidationCommandHandlerDecorator<,>));

            services.Decorate(
                typeof(ICommandHandler<,>),
                typeof(UnhandledExceptionCommandHandlerDecorator<,>));


            return services; // Ensure method returns IServiceCollection
        }
    }
}