using CIMT.Portal.Application.Common.DTO.Auth;
using CIMT.Portal.Application.Common.DTO.ScreenMaster;
using CIMT.Portal.Application.Common.Interfaces;
using CIMT.Portal.Infrastructure.DataAccess;
using Dapper;

namespace CIMT.Portal.Infrastructure.Repositories
{
    public class ScreenMasterRepository(ISqlDataAccess _db) : IScreenMasterRepository
    {
        public async Task<dynamic> GetScreenListData(int? RoleId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Roleid", RoleId);
                var result = await _db.QueryAsync<ScreenListDto>("Stp_GetScreenDetailsByRoleId", parameters);

                return result.ToList();
            }
            catch (System.Exception ex)
            {
                return ex.Message;
            }
        }
        public async Task<dynamic> UpdateScreenData(List<ScreenMasterDto> screenLists)
        {
            try
            {
                var parameters = new DynamicParameters();
                foreach (var item in screenLists)
                {
                    parameters.Add("@Id", item.Id);
                    parameters.Add("@IsView", item.IsView);
                    parameters.Add("@IsEdit", item.IsEdit);
                    parameters.Add("@IsCreate", item.IsCreate);
                    parameters.Add("@IsDelete", item.IsDelete);
                    var data = _db.ExecuteAsync("Stp_UpdateScreenRoleMapping", parameters);
                }
                return "1";
            }
            catch (System.Exception ex)
            {
                return ex.Message;
            }
        }
    }
}