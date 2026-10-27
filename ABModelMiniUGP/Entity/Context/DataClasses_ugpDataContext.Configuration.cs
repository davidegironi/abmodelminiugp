using System.Configuration;
using Microsoft.EntityFrameworkCore;

namespace AB.ModelMini.UGP.Entity
{
    public partial class DataClasses_ugpDataContext
    {
        private readonly string _connectionString;

        public DataClasses_ugpDataContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var configuredConnectionString = ConfigurationManager.ConnectionStrings["abs_ugpConnectionString"]?.ConnectionString
                    ?? ConfigurationManager.AppSettings["abs_ugpConnectionString"];
                optionsBuilder.UseSqlServer(_connectionString ?? configuredConnectionString);
            }
        }
    }
}
