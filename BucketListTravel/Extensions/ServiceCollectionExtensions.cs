using BucketListTravel.Repository.Common;
using BucketListTravel.Repository.Contracts.Common;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BucketListTravel.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterRepositoriesFromAssembly(
            this IServiceCollection serviceCollection,
            Assembly repositoryAssembly)
        {
            IEnumerable<Type> repositoryImplTypes = repositoryAssembly
                .GetTypes()
                .Where(t => t.BaseType != null &&
                            t.BaseType.IsGenericType &&
                            t.IsAbstract == false &&
                            (t.BaseType.GetGenericTypeDefinition() == 
                             typeof(BaseRepository<>) ||
                             t.BaseType.GetGenericTypeDefinition() == 
                             typeof(BaseSoftDeletableRepository<>)))
                .ToArray();

            foreach (Type repositoryType in repositoryImplTypes)
            {
                Type? interfaceType = repositoryType
                    .GetInterfaces()
                    .SingleOrDefault(it => !it.IsGenericType &&
                                           it.GetInterfaces().Any(bit => bit.IsGenericType &&
                                                                         (bit.GetGenericTypeDefinition() ==
                                                                          typeof(IRepository<>) ||
                                                                          bit.GetGenericTypeDefinition() ==
                                                                          typeof(ISoftDeletableRepository<>))));


                if (interfaceType != null)
                {
                    serviceCollection.AddScoped(interfaceType, repositoryType);
                }
            }

            return serviceCollection;
        }

        public static IServiceCollection RegisterServicesFromAssembly(
            this IServiceCollection serviceCollection,
            Assembly serviceAssembly)
        {
            Type[] serviceImplTypes = serviceAssembly
                .GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Service"))
                .ToArray();

            foreach (Type serviceType in serviceImplTypes)
            {
                Type? interfaceType = serviceType
                    .GetInterfaces()
                    .FirstOrDefault(i => i.Name == $"I{serviceType.Name}");

                if (interfaceType != null)
                {
                    serviceCollection.AddScoped(interfaceType, serviceType);
                }
            }

            return serviceCollection;
        }
    }
}