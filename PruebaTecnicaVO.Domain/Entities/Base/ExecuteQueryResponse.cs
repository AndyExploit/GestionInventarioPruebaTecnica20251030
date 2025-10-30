using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaVO.Domain.Entities.Base
{
    public class ExecuteQueryResponse<T>
    {
        public int RowsAffected { get; set; }
        public string Message { get; set; }
        public T ReturnValue { get; set; }
    }
}
