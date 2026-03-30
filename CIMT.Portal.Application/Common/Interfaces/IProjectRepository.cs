using CIMT.Portal.Application.Common.Commands.Master;

public interface IProjectRepository
{
    Task<string> CreateProject(ProjectCommand command);
    Task<string> updateProject(ProjectCommand command);
    Task<object> GetAllProjectData(int roleId, int loginId);


}