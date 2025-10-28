using EVRental.Repositories.QuanNH;
using EVRental.Repositories.QuanNH.ModelExtensions;
using EVRental.Repositories.QuanNH.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVRental.Services.QuanNH
{
    public class CheckOutQuanNhService : ICheckOutQuanNhService
    {
        private readonly CheckOutQuanNhRepository _repo;
        public CheckOutQuanNhService() => _repo = new CheckOutQuanNhRepository();

        public async Task<int> CreateAsync(CheckOutQuanNh entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            try
            {
                return await _repo.CreateAsync(entity);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Không thể tạo phiếu trả xe. Vui lòng kiểm tra dữ liệu nhập vào.", ex);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                if (!await _repo.ExistsAsync(id))
                {
                    throw new KeyNotFoundException("Không tìm thấy phiếu trả xe để xóa.");
                }

                var item = await _repo.GetByIdAsync(id);

                if (item == null)
                {
                    throw new KeyNotFoundException("Không tìm thấy phiếu trả xe để xóa.");
                }

                return await _repo.RemoveAsync(item);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Không thể xóa phiếu trả xe. Vui lòng kiểm tra lại dữ liệu.", ex);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
        }

        public async Task<List<CheckOutQuanNh>> GetAllAsync()
        {
            try
            {
                return await _repo.GetAllAsync();
            }
            catch (Exception ex)
            {
                throw new Exception();
            }

            //return new List<CheckOutQuanNh>();
        }

        public async Task<CheckOutQuanNh> GetByIdAsync(int id)
        {
            try
            {
                return await _repo.GetByIdAsync(id);
            }
            catch (Exception ex) { }

            return new CheckOutQuanNh();
        }

        public async Task<List<CheckOutQuanNh>> SearchAsync(string note, decimal cost, string name)
        {
            try
            {
                return await _repo.SearchAsync(note, cost, name);
            }
            catch (Exception ex) { }

            return new List<CheckOutQuanNh>();
        }

        public async Task<PaginationResult<List<CheckOutQuanNh>>> SearchWithPaginationAsync(CheckOutQuanNhSearchRequest searchRequest)
        {
            try
            {
                return await _repo.SearchWithPagingAsync(searchRequest);
            }
            catch (Exception ex) { }

            return new PaginationResult<List<CheckOutQuanNh>>();
        }

        public async Task<int> UpdateAsync(CheckOutQuanNh entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            if (!await _repo.ExistsAsync(entity.CheckOutQuanNhid))
            {
                throw new KeyNotFoundException("Không tìm thấy phiếu trả xe để cập nhật.");
            }

            try
            {
                return await _repo.UpdateAsync(entity);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new InvalidOperationException("Dữ liệu đã bị chỉnh sửa bởi người dùng khác. Vui lòng tải lại và thử lại.", ex);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Không thể cập nhật phiếu trả xe. Vui lòng kiểm tra dữ liệu nhập vào.", ex);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
        }
    }
}
