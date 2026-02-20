using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Interface;
public interface IUserContext
{
    string? UserId { get; }
    string? UId { get; }
}

