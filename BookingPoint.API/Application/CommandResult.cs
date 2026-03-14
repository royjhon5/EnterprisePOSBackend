using EnterprisePOS.API.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EnterprisePOS.API.Application
{
    public class CommandResult<T>
    {
        public ValidationError ValidatorError { get; set; }
        public bool IsSuccess => ValidatorError == null;
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
        public T Response { get; set; }
    }
}
