using CIMT.Portal.Application.Common.Commands.Master;
using CIMT.Portal.Domain.Common;

public interface IProjectService
{
    Task<Result<object>> CreateProject(ProjectCommand command);
    Task<Result<object>> updateProject(ProjectCommand command);
    Task<Result<object>> GetAllProjectData(int roleId, int loginId);

}