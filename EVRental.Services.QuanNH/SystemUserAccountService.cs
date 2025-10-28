using EVRental.Repositories.QuanNH;
using EVRental.Repositories.QuanNH.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVRental.Services.QuanNH
{
    public class SystemUserAccountService
    {
        private readonly SystemUserAccountRepository _repo;
        public SystemUserAccountService() => _repo = new SystemUserAccountRepository();

        public async Task<SystemUserAccount> GetUserAccount(string username, string password)
        {
            try
            {
                return await _repo.GetUserAccount(username, password);
            } catch (Exception ex) { }

            return null;
        }
    }
}
