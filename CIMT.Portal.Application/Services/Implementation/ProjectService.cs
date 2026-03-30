using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Application.Services.Interface;
using CIMT.Portal.Domain.Common;

public class ProjectService(IUnitOfWork unitOfWork) : IProjectService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result<object>> CreateProject(ProjectCommand command)
    {
        var result = await _unitOfWork.ProjectRepository.CreateProject(command);

        if (result is null)
        {
            return Result<object>.Failure("Project creation failed.");
        }

        return Result<object>.Success(result);
    }
    public async Task<Result<object>> updateProject(ProjectCommand command)
    {
        var result = await _unitOfWork.ProjectRepository.updateProject(command);

        if (result is null)
        {
            return Result<object>.Failure("Project Update failed.");
        }

        return Result<object>.Success(result);
    }
    public async Task<Result<object>> GetAllProjectData(int roleId, int loginId)
    {
        var result = await _unitOfWork.ProjectRepository.GetAllProjectData(roleId, loginId);

        if (result == null)
        {
            return Result<object>.Failure("No project data found.");
        }

        return Result<object>.Success(result);
    }
}