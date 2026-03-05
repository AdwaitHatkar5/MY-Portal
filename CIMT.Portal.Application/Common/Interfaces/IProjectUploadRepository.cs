using System.Data;

public interface IProjectUploadRepository
{
    Task<string> UploadProjectData(DataTable table);
}