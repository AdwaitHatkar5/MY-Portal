using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Services.Implementation;
using CIMT.Portal.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExcelDataReader;
using System.Data;
using System.Text;
using CIMT.Portal.Domain.Common;

namespace CIMT.Portal.API.Controllers;

[Authorize]
public class CimtPrintsController(IServiceManager serviceManager,
    IServiceProvider serviceProvider) : BaseApiController(serviceProvider)
{
    private readonly IServiceManager _serviceManager = serviceManager;
}