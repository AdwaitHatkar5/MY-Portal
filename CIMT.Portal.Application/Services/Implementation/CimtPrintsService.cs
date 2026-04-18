using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Services.Interface;
using CIMT.Portal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CIMT.Portal.Application.Services.Implementation;

public class CimtPrintsService(IUnitOfWork unitOfWork) : ICimtPrintsService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
}