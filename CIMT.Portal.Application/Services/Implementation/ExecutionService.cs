using CIMT.Portal.Application.Common.Commands.Execution;
using CIMT.Portal.Application.Common.Commands.Reallocation;
using CIMT.Portal.Application.Common.Commands.Shared;
using CIMT.Portal.Application.Common.DTO.Execution;
using CIMT.Portal.Application.Common.DTO.Master;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Common.Utility;
using CIMT.Portal.Application.Services.Interface;
using CIMT.Portal.Domain.Common;
using ImageMagick;
using ImageMagick.Drawing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Services.Implementation;
public class ExecutionService(IUnitOfWork unitOfWork, IConfiguration configuration) : IExecutionService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly string _imageStoragePath = configuration["ImageConfig:ImagePath"];
    private const string UploadPath = "UploadImagesNew";
    //This function is used for getting execution plan
    public async Task<Result<IEnumerable<PendingPlanDTO>>> GetPendingPlansAsync(PendingPlanCommand command)
    {
        var result = await _unitOfWork.ExecutionRepository.GetPendingPlansAsync(command);

        if (!result.Any())
        {
            return Result<IEnumerable<PendingPlanDTO>>.Failure("No pending plans found.");
        }

        return Result<IEnumerable<PendingPlanDTO>>.Success(result);
    }
    //This is used for rework plan
    public async Task<Result<IEnumerable<ReallocationPlanDTO>>> GetReworkPlan(ReworkPlanCommand command)
    {
        var result = await _unitOfWork.ExecutionRepository.GetReworkPlan(command);

        if (!result.Any())
        {
            return Result<IEnumerable<ReallocationPlanDTO>>.Failure("No Rework plans found.");
        }

        return Result<IEnumerable<ReallocationPlanDTO>>.Success(result);
    }

    public async Task<Result<ExecutionPrintsUploadDTO>> PostExecutionPrintsUpload(ExecutionPrintsUploadCommand command)
        => await HandlePrintsUpload(command, _unitOfWork.ExecutionRepository.PostExecutionPrintsUpload);

    public async Task<Result<ExecutionPrintsUploadDTO>> ResendPostExecutionPrintsUpload(ExecutionPrintsUploadCommand command)
        => await HandlePrintsUpload(command, _unitOfWork.ExecutionRepository.ResendPostExecutionPrintsUpload);
    //Used to send the prints of rework
    public async Task<Result<ExecutionPrintsUploadDTO>> ReworkExecutionPrintsUpload(ExecutionPrintsUploadCommand command)
        => await HandlePrintsUpload(command, _unitOfWork.ExecutionRepository.ReworkExecutionPrintsUpload);

    private async Task<Result<ExecutionPrintsUploadDTO>> HandlePrintsUpload(
        ExecutionPrintsUploadCommand command,
        Func<ExecutionPrintsUploadCommandDTOWithPaths, Task<ExecutionPrintsUploadDTO>> repositoryMethod)
    {
        var projectCode = PrintUtility.ExtractProjectCode(command.PlanCode);
        if (string.IsNullOrEmpty(projectCode))
            return Result<ExecutionPrintsUploadDTO>.Failure("Invalid PlanCode format.");

        var dataSet = await _unitOfWork.ExecutionRepository.CheckClientExecutionAsync(command.ServerPlanId);
        if (dataSet is null)
            return Result<ExecutionPrintsUploadDTO>.Failure("Failed to retrieve client data.");

        var folderPath = PrepareFolderPath(projectCode, command.PlanCode, command.VillageCode, command.PrintNo);
        var googleAddress = await GetAddressIfNeeded(command.Clean_Latitude, command.Clean_Longitude);

        var imagePaths = await ProcessImages(command, dataSet.watermark, dataSet.Tehsil, folderPath);
        if (imagePaths is null)
            return Result<ExecutionPrintsUploadDTO>.Failure("Failed to process one or more images.");

        var dtoWithPaths = BuildDto(command, googleAddress, imagePaths);

        var result = await repositoryMethod(dtoWithPaths);
        await HandleDuplicateFiles(result.Message, imagePaths);

        return MapResponse(result);
    }

    private string PrepareFolderPath(string projectCode, string planCode, string villageCode, string printNo)
    {
        var folderPath = Path.Combine(UploadPath, projectCode, planCode, villageCode, printNo);
        var fullFolderPath = Path.Combine(_imageStoragePath, folderPath.TrimStart('/'));
        if (!Directory.Exists(fullFolderPath))
            Directory.CreateDirectory(fullFolderPath);
        return folderPath;
    }

    private static async Task<string> GetAddressIfNeeded(string lat, string lng)
    {
        return await PrintUtility.GetAddressFromCoordinates(lat, lng);
    }

    private async Task<Dictionary<string, string>> ProcessImages(
        ExecutionPrintsUploadCommand command, string watermark, string tehsil, string folderPath)
    {
        var imageMap = new List<(string Key, IFormFile File, string Lat, string Lng)>
    {
        (nameof(command.CleanImage), command.CleanImage, command.Clean_Latitude, command.Clean_Longitude),
        (nameof(command.WBImage), command.WBImage, command.WB_Latitude, command.WB_Longitude),
        (nameof(command.SprayImage), command.SprayImage, command.Spray_Latitude, command.Spray_Longitude),
        (nameof(command.NearImage), command.NearImage, command.Near_Latitude, command.Near_Longitude),
        (nameof(command.FarImage), command.FarImage, command.Far_Latitude, command.Far_Longitude),
        (nameof(command.NewImage6), command.NewImage6, command.New6_Latitude, command.New6_Longitude),
        (nameof(command.NewImage7), command.NewImage7, command.New7_Latitude, command.New7_Longitude)
    };

        var paths = new Dictionary<string, string>();
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HH_mm_ss");

        foreach (var (key, file, lat, lng) in imageMap)
        {
            if (file is null) continue;
            string name = key.Replace("Image", "Image");
            string original = Path.Combine(folderPath, $"{name}{command.ServerPlanId}_{command.PlanCode}_{timestamp}.png");
            string watermarked = Path.Combine(folderPath, $"{name}{command.ServerPlanId}_{command.PlanCode}_{timestamp}_W.jpeg");

            string result = await ProcessImage(file, original, watermarked, watermark, command, tehsil, lat, lng);
            if (string.IsNullOrEmpty(result)) return null;

            paths[key] = PrintUtility.FormatDbPath(result);
        }
        return paths;
    }

    private ExecutionPrintsUploadCommandDTOWithPaths BuildDto(
        ExecutionPrintsUploadCommand command, string address, Dictionary<string, string> paths)
    {
        return new ExecutionPrintsUploadCommandDTOWithPaths(
            command.ServerPlanId, command.PlanCode, command.PrintNo, address,
            command.ExecutionDate, command.UploadDate,
            paths.GetValueOrDefault(nameof(command.CleanImage)), command.Clean_Latitude, command.Clean_Longitude,
            paths.GetValueOrDefault(nameof(command.WBImage)), command.WB_Latitude, command.WB_Longitude,
            paths.GetValueOrDefault(nameof(command.SprayImage)), command.Spray_Latitude, command.Spray_Longitude,
            paths.GetValueOrDefault(nameof(command.NearImage)), command.Near_Latitude, command.Near_Longitude,
            paths.GetValueOrDefault(nameof(command.FarImage)), command.Far_Latitude, command.Far_Longitude,
            paths.GetValueOrDefault(nameof(command.NewImage6)), command.New6_Latitude, command.New6_Longitude,
            paths.GetValueOrDefault(nameof(command.NewImage7)), command.New7_Latitude, command.New7_Longitude,
            command.NetworkStatus,
            command.PrintId,
            command.LocateId
        );
    }

    private async Task HandleDuplicateFiles(string message, Dictionary<string, string> paths)
    {
        if (message != "Duplicate") return;

        foreach (var path in paths.Values.Where(p => !string.IsNullOrEmpty(p)))
        {
            string fullPath = Path.Combine(_imageStoragePath, path);
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
    }

    private static Result<ExecutionPrintsUploadDTO> MapResponse(ExecutionPrintsUploadDTO result) =>
        result.Message switch
        {
            "Success" => Result<ExecutionPrintsUploadDTO>.Success(result, "Images uploaded successfully."),
            "Duplicate" => Result<ExecutionPrintsUploadDTO>.Failure("Duplicate images."),
            "Already Executed" => Result<ExecutionPrintsUploadDTO>.Failure("Already Executed."),
            "All Executed" => Result<ExecutionPrintsUploadDTO>.Failure("All Executed."),
            "User Disabled" => Result<ExecutionPrintsUploadDTO>.Failure("User Disabled."),
            _ => Result<ExecutionPrintsUploadDTO>.Failure(result.Message)
        };

    private async Task<string> ProcessImage(IFormFile file, string path, string watermarkPath,
        string watermark, ExecutionPrintsUploadCommand command, string tehsil, string lat, string lng)
    {
        if (file is null || file.Length == 0)
            return string.Empty;

        string fullPath = Path.Combine(_imageStoragePath, path);
        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        string Address = await GetAddressIfNeeded(lat, lng);

        if (watermark == "Yes")
        {
            await WatermarkImage(path, watermarkPath, command.ExecutionDate, lat, lng, Address, tehsil, command.VillageCode);
            return watermarkPath;
        }

        return path;
    }

    private Task WatermarkImage(string InputImage, string OutputImage, string ExecutionDate, string Latitude,
        string Longitude, string Address, string CDBlockName, string VillageCode)
    {
        if (string.IsNullOrEmpty(_imageStoragePath))
        {
            throw new InvalidOperationException("WebRootPath is not set.");
        }

        InputImage = InputImage.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                              .Replace("/", Path.DirectorySeparatorChar.ToString())
                              .Replace("\\", Path.DirectorySeparatorChar.ToString());
        OutputImage = OutputImage.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                                .Replace("/", Path.DirectorySeparatorChar.ToString())
                                .Replace("\\", Path.DirectorySeparatorChar.ToString());

        string fullInputPath = Path.Combine(_imageStoragePath, InputImage);
        string fullOutputPath = Path.Combine(_imageStoragePath, OutputImage);

        if (!File.Exists(fullInputPath))
        {
            throw new FileNotFoundException($"Input image not found at: {fullInputPath}");
        }

        string outputDir = Path.GetDirectoryName(fullOutputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        string formattedExecutionDate = DateUtility.FormatExecutionDate(ExecutionDate);

        //string text = $"Latitude: {Latitude}, Longitude: {Longitude}, {formattedExecutionDate}\n{Address}, \nCD Block Name: {CDBlockName}, \nCode: {VillageCode}";
        string text = $"Latitude: {Latitude}, Longitude: {Longitude}, {formattedExecutionDate}, \nCode: {VillageCode}, \nCD Block Name: {CDBlockName}, \nAddress: {Address}";
        var regex = new Regex(@".{80}");
        string text1 = regex.Replace(text, "$&" + Environment.NewLine);

        using (var image = new MagickImage(fullInputPath))
        {
            int fontSize = (int)(Math.Min(image.Width, image.Height) / 30 * 0.75f);

            // Manual text outline (like System.Drawing)
            var drawables = new Drawables()
                .Font("Arial")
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
            image.Write(fullOutputPath);
        }

        return Task.CompletedTask;
    }
    public async Task<object> GetPlanPointers(MapPointerCommand command)
    {

        var result = await _unitOfWork.ExecutionRepository.GetPlanPointers(command);

        if (result is null)
        {
            return Result<object>.Failure("No Data found for GetPlanPointers API");
        }

        return Result<object>.Success(result);
    }
    public async Task<object> PostPrintPointers(PrintMapPointerCommand command)
    {

        var result = await _unitOfWork.ExecutionRepository.PostPrintPointers(command);

        if (result is null)
        {
            return Result<object>.Failure("No Data found for GetPlanPointers API");
        }

        return Result<object>.Success(result);
    }
}
