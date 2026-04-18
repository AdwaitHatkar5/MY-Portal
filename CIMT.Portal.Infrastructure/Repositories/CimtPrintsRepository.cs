using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Infrastructure.DataAccess;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CIMT.Portal.Domain.Common;
using DocumentFormat.OpenXml.Office2010.CustomUI;

namespace CIMT.Portal.Infrastructure.Repositories;

public class CimtPrintsRepository(ISqlDataAccess _db) : ICimtPrintsRepository
{
}