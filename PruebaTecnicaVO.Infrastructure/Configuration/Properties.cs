using Microsoft.Extensions.Configuration;
using PruebaTecnicaVO.Application.Configuration.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaVO.Infrastructure.Configuration
{
    public class Properties : IProperties
    {
        private readonly string? _SqlServerConnection;

        public Properties(IConfiguration configuration) 
        {
            _SqlServerConnection = configuration["ConnectionStrings:SqlServerConnection"];
        }

        public string SqlServerConnection => _SqlServerConnection ?? "";
    }
}
