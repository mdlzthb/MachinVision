using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Shared.Service
{
    public class BaseService
    {
        public static Lazy<IFreeSql> Sql = new Lazy<IFreeSql>(()=>
        new FreeSql.FreeSqlBuilder()
        .UseMonitorCommand(cmd=>Trace.WriteLine($"Command:{cmd.CommandText}"))
        .UseConnectionString(FreeSql.DataType.Sqlite,"Data Source = freedb.db")
        .UseAutoSyncStructure(true)
        .Build());
        public static IFreeSql Sqlite { get; set; } = Sql.Value;
    }
}
