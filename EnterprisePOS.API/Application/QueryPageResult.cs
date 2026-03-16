using EnterprisePOS.API.Constants;
using EnterprisePOS.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EnterprisePOS.API.Application
{
    public class QueryPageResult<T>
    {
        public ValidationError ValidatorError { get; set; }
        public bool IsSuccess => ValidatorError == null;
        public T Response { get; set; }
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
        public ExtendedPageDetails? PageDetails { get; set; }
    }
}
