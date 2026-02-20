using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Supervisor;
public record PostReccaPrintsUploadCommand(
    string PrintId,
    string PrintNo,
    string PlanCode,
    IFormFile NearImage,
    string Near_Latitude,
    string Near_Longitude,
    IFormFile FarImage,
    string Far_Latitude,
    string Far_Longitude,
    string VillageCode,
    string Remark,
    string ExecutionDate,
    string UploadDate
);

public record PostReccaPrintsUploadCommandWithPaths(
    string PrintId,
    string PlanCode,
    string NearImagePath,
    string Near_Latitude,
    string Near_Longitude,
    string FarImagePath,
    string Far_Latitude,
    string Far_Longitude,
    string VillageCode,
    string Remark,
    string ExecutionDate,
    string UploadDate
);
