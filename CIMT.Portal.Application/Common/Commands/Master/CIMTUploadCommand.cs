using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CIMT.Portal.Application.Common.Commands.Master;
    public record ExcelUploadRequest
    {
        public IFormFile file { get; set; }
        public string PersonType { get; set; }
    }