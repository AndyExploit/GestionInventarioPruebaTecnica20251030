using Microsoft.Extensions.DependencyInjection;
using PruebaTecnicaVO.Application.Interfaces.Queries;
using PruebaTecnicaVO.Infrastructure.DbContext.Interface;
using PruebaTecnicaVO.Infrastructure.DbContext;
using PruebaTecnicaVO.Infrastructure.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using System.Reflection;
using PruebaTecnicaVO.Application.Configuration.Interfaces;
using PruebaTecnicaVO.Infrastructure.Configuration;
using PruebaTecnicaVO.Infrastructure.Commands;
using PruebaTecnicaVO.Application.Interfaces.Commands;

namespace PruebaTecnicaVO.Infrastructure
{
    public static class DependencyInjection
    {
        public static void AddPersistence(this IServiceCollection services)
        {
            services.AddMediatR(Assembly.GetExecutingAssembly());
            //DB
            services.AddTransient<IAppDbContext, AppDbContext>();
            services.AddSingleton<IProperties, Properties>();
            //QUERIES
            services.AddTransient<IProductoQuery, ProductoQuery>();
            //COMMANDS
            services.AddTransient<IProductoCommand, ProductoCommand>();
        }
    }
}
