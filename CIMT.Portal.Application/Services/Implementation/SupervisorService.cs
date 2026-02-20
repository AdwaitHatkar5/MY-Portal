using CIMT.Portal.Application.Common.Commands.Execution;
using CIMT.Portal.Application.Common.Commands.Supervisor;
using CIMT.Portal.Application.Common.DTO.Execution;
using CIMT.Portal.Application.Common.DTO.Supervisor;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Application.Services.Interface;
using CIMT.Portal.Domain.Common;
using ImageMagick;
using ImageMagick.Drawing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Implementation;
public class SupervisorService(IUnitOfWork unitOfWork, IConfiguration configuration) : ISupervisorService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly string _imageStoragePath = configuration["ImageConfig:ImagePath"];
    private const string UploadPath = "UploadImagesNew";
    public async Task<Result<IEnumerable<ExecutedPlanDTO>>> GetExecutedPlansAsync(ExecutedPlanCommand command)
    {
        var result = await _unitOfWork.SupervisorRepository.GetExecutedPlansAsync(command);

        if (result is null || !result.Any())
        {
            return Result<IEnumerable<ExecutedPlanDTO>>.Failure("No execution plans found.");
        }

        return Result<IEnumerable<ExecutedPlanDTO>>.Success(result);
    }

    public async Task<Result<string>> PostReccaPrintsUpload(PostReccaPrintsUploadCommand command)
    {
        if (command is null || string.IsNullOrEmpty(command.PrintId) || string.IsNullOrEmpty(command.PlanCode))
            return Result<string>.Failure("Invalid command, PrintId, or PlanCode.");

        CheckClientSupervisorDTO checkClient = await _unitOfWork
            .SupervisorRepository.CheckClientSupervisorAsync(Convert.ToInt32(command.PrintId));

        if (checkClient is null)
            return Result<string>.Failure("Failed to retrieve client data.");

        string watermark = checkClient.watermark;
        string tehsil = checkClient.Tehsil;

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HH_mm_ss");

        if (command.NearImage is null || command.FarImage is null)
            return Result<string>.Failure("Image file(s) missing.");

        var imageMap = new List<(string PropName, IFormFile File, string Name, string Lat, string Lng)>
        {
            (nameof(command.NearImage), command.NearImage, "NearImage", command.Near_Latitude, command.Near_Longitude),
            (nameof(command.FarImage), command.FarImage, "FarImage", command.Far_Latitude, command.Far_Longitude),
        };

        string nearImagePath = string.Empty;
        string farImagePath = string.Empty;

        var projectCode = PrintUtility.ExtractProjectCode(command.PlanCode);

        foreach (var (propName, file, name, lat, lng) in imageMap)
        {
            //string propName = kvp.Key;
            //IFormFile file = kvp.Value.file;
            //string name = kvp.Value.name;

            string fileName = $"S_{name}{command.PrintId}_{command.PlanCode}_{timestamp}";
            string originalPath = Path.Combine(UploadPath, projectCode, command.PlanCode, command.VillageCode, command.PrintNo, $"{fileName}.png");
            string watermarkedPath = Path.Combine(UploadPath, projectCode, command.PlanCode, command.VillageCode, command.PrintNo, $"{fileName}_W.jpeg");

            string resultPath = await ProcessImage(file, originalPath, watermarkedPath, watermark, command, tehsil, lat, lng);

            if (string.IsNullOrEmpty(resultPath))
            {
                return Result<string>.Failure($"Failed to process {name} image.");
            }

            string formattedPath = PrintUtility.FormatDbPath(resultPath);

            if (propName == nameof(command.NearImage))
                nearImagePath = formattedPath;
            else if (propName == nameof(command.FarImage))
                farImagePath = formattedPath;
        }

        var commandWithPaths = new PostReccaPrintsUploadCommandWithPaths(
            command.PrintId,
            command.PlanCode,
            nearImagePath,
            command.Near_Latitude,
            command.Near_Longitude,
            farImagePath,
            command.Far_Latitude,
            command.Far_Longitude,
            command.VillageCode,
            command.Remark,
            command.ExecutionDate,
            command.UploadDate
        );

        string result = await _unitOfWork.SupervisorRepository.PostReccaPrintsUpload(commandWithPaths);

        var response = result switch
        {
            "Success" => Result<string>.Success(null, "Images uploaded successfully."),
            "Fail" => Result<string>.Failure("An error occurred while uploading images."),
            "User Disabled" => Result<string>.Failure("User Disabled."),
            _ => Result<string>.Failure("Unexpected response from the repository.")
        };

        return response;
    }

    private async Task<string> ProcessImage(IFormFile file, string path, string watermarkPath, string watermark,
        PostReccaPrintsUploadCommand obj, string tehsil, string lat, string lng)
    {
        if (file is null || file.Length == 0)
            return string.Empty;

        string fullPath = Path.Combine(_imageStoragePath, path);
        string directoryPath = Path.GetDirectoryName(fullPath)!;

        if (!Directory.Exists(directoryPath))
            Directory.CreateDirectory(directoryPath);


        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        string Address = await GetAddressIfNeeded(lat, lng);

        if (watermark == "Yes")
        {
            string watermarkFullPath = Path.Combine(_imageStoragePath, watermarkPath);
            string watermarkDirectory = Path.GetDirectoryName(watermarkFullPath)!;

            if (!Directory.Exists(watermarkDirectory))
                Directory.CreateDirectory(watermarkDirectory);

            await WatermarkImage(path, watermarkPath, obj.ExecutionDate, lat, lng, tehsil, obj.VillageCode, Address);
            return watermarkPath;
        }

        return path;
    }

    private static async Task<string> GetAddressIfNeeded(string lat, string lng)
    {
        return await PrintUtility.GetAddressFromCoordinates(lat, lng);
    }

    private Task WatermarkImage(string InputImage, string OutputImage, string ExecutionDate, string Latitude,
        string Longitude, string CDBlockName, string VillageCode, string Address)
    {
        string formattedExecutionDate = DateUtility.FormatExecutionDate(ExecutionDate);        

        //ExecutionDate = "Date: " + ExecutionDate;

        //string text = ExecutionDate + ", \nCD Block Name: " + CDBlockName + ", \nCode: " + VillageCode;
        string text = $"Latitude: {Latitude}, Longitude: {Longitude}, {formattedExecutionDate}, \nCode: {VillageCode}, \nCD Block Name: {CDBlockName}, \nAddress: {Address}";
        var regex = new Regex(@".{80}");
        string text1 = regex.Replace(text, "$&" + Environment.NewLine);


        using (var image = new MagickImage(Path.Combine(_imageStoragePath, InputImage)))
        {
            int fontSize = (int)(Math.Min(image.Width, image.Height) / 30 * 0.75f);

            // Manual text outline (like System.Drawing)
            var drawables = new Drawables()
                .Font("Arial", FontStyleType.Normal, FontWeight.Bold, FontStretch.Normal)
                .FontPointSize(fontSize)
                .TextAlignment(ImageMagick.TextAlignment.Left)
                .EnableTextAntialias();

            float x = 15;
            float y = 15 + fontSize;

            // Draw white outline offsets
            for (int dx = -2; dx <= 2; dx++)
            {
                for (int dy = -2; dy <= 2; dy++)
                {
                    if (dx != 0 || dy != 0)
                    {
                        drawables.FillColor(MagickColors.White)
                                 .Text(x + dx, y + dy, text1);
                    }
                }
            }

            // Draw main black text
            drawables.FillColor(MagickColors.Black)
                     .Text(x, y, text1);

            image.Draw(drawables);
            image.Write(Path.Combine(_imageStoragePath, OutputImage));
        }

        return Task.CompletedTask;
    }
}
