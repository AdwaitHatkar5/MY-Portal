using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.DTO.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CIMT.Portal.Application.Common.Interfaces;

public interface IAllocationRepository
{
    Task<IEnumerable<UserAllocationDTO>> UserAllocation(List<PlanAllocationCommand> command);
    Task<IEnumerable<UserAllocationDTO>> GetDataAllocation(GetDataAllocationCommand command);

}