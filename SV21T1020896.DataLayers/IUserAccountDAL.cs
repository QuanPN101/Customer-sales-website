using SV21T1020896.DomainModels;

namespace SV21T1020896.DataLayers
{
    public interface IUserAccountDAL
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        UserAccount? Authorize(string username, string password);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        bool ChangePassword(string username, string newpassword);

        int RegisterCustomer(string customername,string email, string password);
    }
}
