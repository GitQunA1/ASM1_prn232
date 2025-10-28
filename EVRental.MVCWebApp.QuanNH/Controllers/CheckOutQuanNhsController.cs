using EVRental.Repositories.QuanNH.DBContext;
using EVRental.Repositories.QuanNH.Models;
using EVRental.Repositories.QuanNH.ModelExtensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Threading.Tasks;
using X.PagedList;

namespace EVRental.MVCWebApp.QuanNH.Controllers
{
    public class CheckOutQuanNhsController : Controller
    {
        private string APIEndPoint = "https://localhost:7245/api/";

        public CheckOutQuanNhsController()
        {
            
        }

        // GET: CheckOutQuanNhs
        public async Task<IActionResult> Index(string? note, decimal? cost, string? name, int? CurrentPage)
        {
            try
            {
                var searchRequest = new CheckOutQuanNhSearchRequest()
                {
                    CurrentPage = CurrentPage ?? 1,
                    PageSize = 5,
                    note = note,
                    cost = cost ?? 0,  // Gán 0 nếu null để search tất cả
                    name = name
                };

                ViewData["SearchRequest"] = searchRequest;

                using (var httpClient = new HttpClient())
                {
                    var tokenString = HttpContext.Request.Cookies["TokenString"];
                    if (string.IsNullOrEmpty(tokenString))
                    {
                        return RedirectToAction("Login", "Account");
                    }

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                    using (var response = await httpClient.PostAsJsonAsync(APIEndPoint + "CheckOutQuanNhs/SearchWithPaging", searchRequest))
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        System.Diagnostics.Debug.WriteLine($"API Response: {content}");
                        
                        if (response.IsSuccessStatusCode)
                        {
                            var result = JsonConvert.DeserializeObject<PaginationResult<List<CheckOutQuanNh>>>(content);

                            if (result != null && result.Items != null)
                            {                                                    
                                var pagedList = new StaticPagedList<CheckOutQuanNh>(
                                    result.Items,
                                    result.CurrentPage,
                                    result.PageSize,
                                    result.TotalItems);

                                ViewData["CheckOuts"] = pagedList;
                                return View(result.Items);
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("", $"API Error: {response.StatusCode} - {content}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                ModelState.AddModelError("", $"Error: {ex.Message}");
            }

            ViewData["CheckOuts"] = new StaticPagedList<CheckOutQuanNh>(
                new List<CheckOutQuanNh>(),
                1, 5, 0);
                
            return View(new List<CheckOutQuanNh>());
        }

        // GET: CheckOutQuanNhs/Create
        public async Task<IActionResult> Create()
        {
            await LoadReturnConditions();
            
            var item = new CheckOutQuanNh
            {
                CheckOutTime = DateTime.Now,
                ReturnDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1)),
                IsPaid = false,
                IsDamageReported = false,
                ExtraCost = 0,
                TotalCost = 0,
                LateFee = 0
            };
            
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CheckOutTime,ReturnDate,ExtraCost,TotalCost,LateFee,IsPaid,IsDamageReported,Notes,CustomerFeedback,PaymentMethod,StaffSignature,CustomerSignature,ReturnConditionId")] CheckOutQuanNh checkOutQuanNh)
        {
            try
            {
                // Remove validation cho ReturnCondition navigation property
                ModelState.Remove("ReturnCondition");
                
                // Log để debug
                System.Diagnostics.Debug.WriteLine("=== CREATE DEBUG ===");
                System.Diagnostics.Debug.WriteLine($"CheckOutTime: {checkOutQuanNh.CheckOutTime}");
                System.Diagnostics.Debug.WriteLine($"ReturnDate: {checkOutQuanNh.ReturnDate}");
                System.Diagnostics.Debug.WriteLine($"TotalCost: {checkOutQuanNh.TotalCost}");
                System.Diagnostics.Debug.WriteLine($"ReturnConditionId: {checkOutQuanNh.ReturnConditionId}");
                System.Diagnostics.Debug.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");
                
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors);
                    foreach (var error in errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"Validation Error: {error.ErrorMessage}");
                    }
                }
                
                if (ModelState.IsValid)
                {
                    using (var httpClient = new HttpClient())
                    {
                        var tokenString = HttpContext.Request.Cookies["TokenString"];
                        if (string.IsNullOrEmpty(tokenString))
                        {
                            return RedirectToAction("Login", "Account");
                        }

                        httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);
                        
                        // Serialize để xem data gửi đi
                        var jsonData = JsonConvert.SerializeObject(checkOutQuanNh);
                        System.Diagnostics.Debug.WriteLine($"Sending JSON: {jsonData}");
                        
                        var response = await httpClient.PostAsJsonAsync(APIEndPoint + "CheckOutQuanNhs", checkOutQuanNh);
                        var content = await response.Content.ReadAsStringAsync();
                        
                        System.Diagnostics.Debug.WriteLine($"Create Response Status: {response.StatusCode}");
                        System.Diagnostics.Debug.WriteLine($"Create Response Content: {content}");

                        if (response.IsSuccessStatusCode)
                        {
                            var resultContent = content?.Trim();
                            int.TryParse(resultContent, out var createdRecords);

                            if (createdRecords > 0)
                            {
                                TempData["SuccessMessage"] = "Tạo phiếu trả xe thành công!";
                                return RedirectToAction(nameof(Index));
                            }

                            ModelState.AddModelError("", "Tạo phiếu trả xe thất bại. Vui lòng thử lại.");
                        }
                        else if (response.StatusCode == HttpStatusCode.Conflict)
                        {
                            var rawMessage = content ?? string.Empty;
                            var message = string.IsNullOrWhiteSpace(rawMessage)
                                ? "Tình trạng trả xe đã được sử dụng cho phiếu khác."
                                : rawMessage.Trim('"');
                            ModelState.AddModelError("", message);
                        }
                        else
                        {
                            ModelState.AddModelError("", $"Lỗi API: {response.StatusCode} - {content}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                ModelState.AddModelError("", "Lỗi khi tạo phiếu trả xe: " + ex.Message);
            }

            await LoadReturnConditions();
            return View(checkOutQuanNh);
        }

        private async Task LoadReturnConditions()
        {
            List<ReturnCondition> conditions = new List<ReturnCondition>();
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var tokenString = HttpContext.Request.Cookies["TokenString"];
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                    var response = await httpClient.GetAsync(APIEndPoint + "ReturnCondition");
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        conditions = JsonConvert.DeserializeObject<List<ReturnCondition>>(content) ?? new List<ReturnCondition>();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading ReturnConditions: {ex.Message}");
            }
            ViewBag.ReturnConditionId = conditions
                .OrderBy(c => c.Name)
                .ToList();
        }

        // GET: CheckOutQuanNhs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                using (var httpClient = new HttpClient())
                {
                    var tokenString = HttpContext.Request.Cookies["TokenString"];
                    if (string.IsNullOrEmpty(tokenString))
                    {
                        return RedirectToAction("Login", "Account");
                    }

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                    using (var response = await httpClient.GetAsync(APIEndPoint + "CheckOutQuanNhs/" + id))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            var content = await response.Content.ReadAsStringAsync();
                            var checkOutQuanNh = JsonConvert.DeserializeObject<CheckOutQuanNh>(content);
                            
                            if (checkOutQuanNh == null)
                            {
                                return NotFound();
                            }

                            return View(checkOutQuanNh);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi tải chi tiết: " + ex.Message);
            }

            return NotFound();
        }

        // GET: CheckOutQuanNhs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                CheckOutQuanNh? checkOutQuanNh = null;

                using (var httpClient = new HttpClient())
                {
                    var tokenString = HttpContext.Request.Cookies["TokenString"];
                    if (string.IsNullOrEmpty(tokenString))
                    {
                        return RedirectToAction("Login", "Account");
                    }

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                    // Lấy thông tin CheckOut
                    var response = await httpClient.GetAsync(APIEndPoint + "CheckOutQuanNhs/" + id);
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        checkOutQuanNh = JsonConvert.DeserializeObject<CheckOutQuanNh>(content);
                    }
                }

                if (checkOutQuanNh == null)
                {
                    return NotFound();
                }

                await LoadReturnConditions();
                return View(checkOutQuanNh);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
                ModelState.AddModelError("", "Lỗi khi tải dữ liệu: " + ex.Message);
            }

            return NotFound();
        }

        // POST: CheckOutQuanNhs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CheckOutQuanNhid,CheckOutTime,ReturnDate,ExtraCost,TotalCost,LateFee,IsPaid,IsDamageReported,Notes,CustomerFeedback,PaymentMethod,StaffSignature,CustomerSignature,ReturnConditionId")] CheckOutQuanNh checkOutQuanNh)
        {
            if (id != checkOutQuanNh.CheckOutQuanNhid)
            {
                return NotFound();
            }

            try
            {
                // Remove validation cho ReturnCondition navigation property
                ModelState.Remove("ReturnCondition");
                
                // Log để debug
                System.Diagnostics.Debug.WriteLine("=== UPDATE DEBUG ===");
                System.Diagnostics.Debug.WriteLine($"ID: {id}");
                System.Diagnostics.Debug.WriteLine($"CheckOutQuanNhid: {checkOutQuanNh.CheckOutQuanNhid}");
                System.Diagnostics.Debug.WriteLine($"CheckOutTime: {checkOutQuanNh.CheckOutTime}");
                System.Diagnostics.Debug.WriteLine($"ReturnDate: {checkOutQuanNh.ReturnDate}");
                System.Diagnostics.Debug.WriteLine($"TotalCost: {checkOutQuanNh.TotalCost}");
                System.Diagnostics.Debug.WriteLine($"ReturnConditionId: {checkOutQuanNh.ReturnConditionId}");
                System.Diagnostics.Debug.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");
                
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors);
                    foreach (var error in errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"Validation Error: {error.ErrorMessage}");
                    }
                }
                
                if (ModelState.IsValid)
                {
                    using (var httpClient = new HttpClient())
                    {
                        var tokenString = HttpContext.Request.Cookies["TokenString"];
                        if (string.IsNullOrEmpty(tokenString))
                        {
                            return RedirectToAction("Login", "Account");
                        }

                        httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                        // Serialize để xem data gửi đi
                        var jsonData = JsonConvert.SerializeObject(checkOutQuanNh);
                        System.Diagnostics.Debug.WriteLine($"Sending JSON: {jsonData}");
                        
                        var response = await httpClient.PutAsJsonAsync(APIEndPoint + "CheckOutQuanNhs/" + id, checkOutQuanNh);
                        var content = await response.Content.ReadAsStringAsync();
                        
                        System.Diagnostics.Debug.WriteLine($"Update Response Status: {response.StatusCode}");
                        System.Diagnostics.Debug.WriteLine($"Update Response Content: {content}");

                        if (response.IsSuccessStatusCode)
                        {
                            if (int.TryParse(content, out var updatedRecords) && updatedRecords > 0)
                            {
                                TempData["SuccessMessage"] = "Cập nhật phiếu trả xe thành công!";
                                return RedirectToAction(nameof(Index));
                            }

                            ModelState.AddModelError("", "Không có bản ghi nào được cập nhật. Vui lòng kiểm tra lại dữ liệu.");
                        }
                        else if (response.StatusCode == HttpStatusCode.Conflict)
                        {
                            var message = string.IsNullOrWhiteSpace(content) ? "Dữ liệu cập nhật không hợp lệ." : content.Trim('"');
                            ModelState.AddModelError("", message);
                        }
                        else if (response.StatusCode == HttpStatusCode.NotFound)
                        {
                            ModelState.AddModelError("", "Không tìm thấy phiếu trả xe để cập nhật.");
                        }
                        else
                        {
                            ModelState.AddModelError("", $"Lỗi khi cập nhật: {response.StatusCode} - {content}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                ModelState.AddModelError("", "Lỗi khi cập nhật phiếu trả xe: " + ex.Message);
            }

            await LoadReturnConditions();
            return View(checkOutQuanNh);
        }

        // GET: CheckOutQuanNhs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                using (var httpClient = new HttpClient())
                {
                    var tokenString = HttpContext.Request.Cookies["TokenString"];
                    if (string.IsNullOrEmpty(tokenString))
                    {
                        return RedirectToAction("Login", "Account");
                    }

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                    using (var response = await httpClient.GetAsync(APIEndPoint + "CheckOutQuanNhs/" + id))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            var content = await response.Content.ReadAsStringAsync();
                            var checkOutQuanNh = JsonConvert.DeserializeObject<CheckOutQuanNh>(content);

                            if (checkOutQuanNh == null)
                            {
                                return NotFound();
                            }

                            return View(checkOutQuanNh);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi tải dữ liệu: " + ex.Message);
            }

            return NotFound();
        }

        // POST: CheckOutQuanNhs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var tokenString = HttpContext.Request.Cookies["TokenString"];
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                    using (var response = await httpClient.DeleteAsync(APIEndPoint + "CheckOutQuanNhs/" + id))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            TempData["SuccessMessage"] = "Xóa phiếu trả xe thành công!";
                            return RedirectToAction(nameof(Index));
                        }

                        var errorContent = await response.Content.ReadAsStringAsync();

                        if (response.StatusCode == HttpStatusCode.NotFound)
                        {
                            TempData["ErrorMessage"] = string.IsNullOrWhiteSpace(errorContent)
                                ? "Không tìm thấy phiếu trả xe để xóa."
                                : errorContent.Trim('"');
                        }
                        else if (response.StatusCode == HttpStatusCode.Conflict)
                        {
                            TempData["ErrorMessage"] = string.IsNullOrWhiteSpace(errorContent)
                                ? "Không thể xóa phiếu trả xe vì có xung đột dữ liệu."
                                : errorContent.Trim('"');
                        }
                        else
                        {
                            TempData["ErrorMessage"] = string.IsNullOrWhiteSpace(errorContent)
                                ? $"Lỗi khi xóa: {response.StatusCode}."
                                : errorContent.Trim('"');
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa phiếu trả xe: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
