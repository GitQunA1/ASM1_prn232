using EVRental.Repositories.QuanNH.ModelExtensions;
using EVRental.Repositories.QuanNH.Models;
using EVRental.Services.QuanNH;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using System.Collections.Generic;

namespace EVRental.WebAPI.QuanNH.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CheckOutQuanNhsController : ControllerBase
    {
        private readonly ICheckOutQuanNhService _service;
        public CheckOutQuanNhsController(ICheckOutQuanNhService service) => _service = service;

        [EnableQuery]
        [HttpGet]
        [Authorize(Roles = "1, 2")]
        public async Task<IEnumerable<CheckOutQuanNh>> Get()
        {
            return await _service.GetAllAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "1, 2")]
        public async Task<CheckOutQuanNh> Get(int id)
        {
            return await _service.GetByIdAsync(id);
        }

        [HttpPost]
        [Authorize(Roles = "1, 2")]
        public async Task<ActionResult<int>> Post(CheckOutQuanNh checkOutQuanNh)
        {
            try
            {
                var result = await _service.CreateAsync(checkOutQuanNh);

                if (result > 0)
                {
                    return Ok(result);
                }

                return StatusCode(StatusCodes.Status500InternalServerError, "Tạo phiếu trả xe thất bại.");
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "1, 2")]
        public async Task<ActionResult<int>> Put(int id, CheckOutQuanNh checkOutQuanNh)
        {
            if (checkOutQuanNh == null)
            {
                return BadRequest("Dữ liệu cập nhật không hợp lệ.");
            }

            if (id != checkOutQuanNh.CheckOutQuanNhid)
            {
                return BadRequest("Mã phiếu trả xe không khớp với dữ liệu gửi lên.");
            }

            try
            {
                var result = await _service.UpdateAsync(checkOutQuanNh);

                if (result >= 0)
                {
                    return Ok(result);
                }
                return StatusCode(StatusCodes.Status500InternalServerError, "Cập nhật phiếu trả xe thất bại.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles ="1")]
        // DELETE api/<CheckOutQuanNhsController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);

                if (deleted)
                {
                    return NoContent();
                }

                return StatusCode(StatusCodes.Status500InternalServerError, "Xóa phiếu trả xe thất bại.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("Search")]
        [Authorize(Roles = "1, 2")]
        public async Task<IEnumerable<CheckOutQuanNh>> Search(string note, decimal cost, string name)
        {
            return await _service.SearchAsync(note, cost, name);
        }

        [HttpPost("SearchWithPaging")]
        [Authorize(Roles = "1, 2")]
        public async Task<PaginationResult<List<CheckOutQuanNh>>> SearchWithPaging(CheckOutQuanNhSearchRequest request)
        {
            return await _service.SearchWithPaginationAsync(request);
        }
    }
}
