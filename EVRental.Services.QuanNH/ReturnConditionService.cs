using EVRental.Repositories.QuanNH;
using EVRental.Repositories.QuanNH.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVRental.Services.QuanNH
{
    public class ReturnConditionService
    {
        private readonly ReturnConditionRepository _repo;
        public ReturnConditionService() => _repo = new ReturnConditionRepository();
        public async Task<List<ReturnCondition>> GetAllAsync()
        {
            try
            {
                return await _repo.GetAllAsync();
            }
            catch (Exception ex) { }

            return new List<ReturnCondition>();
        }
    }
}
