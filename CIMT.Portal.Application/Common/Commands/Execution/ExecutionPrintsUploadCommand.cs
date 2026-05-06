using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Commands.Execution;
public record ExecutionPrintsUploadCommand
(
    int ServerPlanId,
    string PlanCode,
    string PrintNo,
    string VillageCode,
    string Address,
    string ExecutionDate,
    string UploadDate,
    IFormFile CleanImage,
    string Clean_Latitude,
    string Clean_Longitude,
    IFormFile WBImage,
    string WB_Latitude,
    string WB_Longitude,
    IFormFile SprayImage,
    string Spray_Latitude,
    string Spray_Longitude,
    IFormFile NearImage,
    string Near_Latitude,
    string Near_Longitude,
    IFormFile FarImage,
    string Far_Latitude,
    string Far_Longitude,
    IFormFile NewImage6,
    string New6_Latitude,
    string New6_Longitude,
    IFormFile NewImage7,
    string New7_Latitude,
    string New7_Longitude,
    string NetworkStatus,
    string? PrintId,
    string? LocateId
);

public record ExecutionPrintsUploadCommandDTOWithPaths
(
    int ServerPlanId,
    string PlanCode,
    string PrintNo,
    string Address,
    string ExecutionDate,
    string UploadDate,
    string CleanImagePath,
    string Clean_Latitude,
    string Clean_Longitude,
    string WBImagePath,
    string WB_Latitude,
    string WB_Longitude,
    string SprayImagePath,
    string Spray_Latitude,
    string Spray_Longitude,
    string NearImagePath,
    string Near_Latitude,
    string Near_Longitude,
    string FarImagePath,
    string Far_Latitude,
    string Far_Longitude,
    string NewImage6Path,
    string New6_Latitude,
    string New6_Longitude,
    string NewImage7Path,
    string New7_Latitude,
    string New7_Longitude,
    string NetworkStatus,
    string? PrintId,
    string? LocateId
);
