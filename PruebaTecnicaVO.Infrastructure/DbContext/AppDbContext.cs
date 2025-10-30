using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Polly;
using PruebaTecnicaVO.Application.Configuration.Interfaces;
using PruebaTecnicaVO.Infrastructure.DbContext.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaVO.Infrastructure.DbContext
{
    public class AppDbContext : IAppDbContext
    {
        private readonly IProperties _properties;
        private IDbConnection _dbConnection;

        public AppDbContext(IProperties properties)
        {
            _properties = properties;
        }

        public IDbConnection GetConnection()
        {
            if (_dbConnection == null)
            {
                var connectionString = _properties.SqlServerConnection;
                _dbConnection = new SqlConnection(connectionString);
            }

            var retryPolicy = Policy
                .Handle<Exception>()
                .WaitAndRetry(
                    retryCount: 7,
                    sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (exception, timeSpan) =>
                    {
                        Console.WriteLine("Problema con la conexión a SQL Server: " + exception.Message);
                    });

            var connection = retryPolicy.ExecuteAndCapture(() =>
            {
                if (_dbConnection.State != ConnectionState.Open)
                {
                    try
                    {
                        _dbConnection.Open();
                    }
                    catch (Exception)
                    {
                        var connectionString = _properties.SqlServerConnection;
                        _dbConnection = new SqlConnection(connectionString);
                        _dbConnection.Open();
                    }
                }

                return _dbConnection;
            });

            return connection.Result!;
        }
    }
}
