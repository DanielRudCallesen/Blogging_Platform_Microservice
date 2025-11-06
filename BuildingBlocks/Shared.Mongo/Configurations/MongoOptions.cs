using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Mongo.Configurations
{
    public sealed class MongoOptions
    {
        public const string SectionName = "Mongo";
        public string ConnectionString { get; init; } = "mongodb://localhost:27017";
        public string DatabaseName { get; init; } = "app_db";
    }
}
