using KadirInvoiceCase.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace KadirInvoiceCase.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public InvoiceController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] User input)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserName == input.UserName && u.Password == input.Password);
            if (user == null)
                return Unauthorized(new { message = "Kullanıcı adı veya şifre hatalı!" });

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[] {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim("userId", user.UserId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(_config["Jwt:Issuer"],
              _config["Jwt:Audience"],
              claims,
              expires: DateTime.Now.AddHours(2),
              signingCredentials: credentials);

            var generatedToken = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new { message = "Başarılı", token = generatedToken, userId = user.UserId, userName = user.UserName });
        }

        [Authorize]
        [HttpGet("GetCustomers")]
        public IActionResult GetCustomers()
        {
            var customers = _context.Customers
                .Select(c => new {
                    id = c.CustomerId,
                    name = c.Title
                }).ToList();

            return Ok(customers);
        }

        [Authorize]
        [HttpGet("GetDashboardStats")]
        public IActionResult GetDashboardStats()
        {
            var invoices = _context.Invoices.ToList();
            var stats = new
            {
                totalCount = invoices.Count,
                totalAmount = invoices.Sum(i => i.TotalAmount),
                lastInvoiceDate = invoices.OrderByDescending(i => i.InvoiceDate).FirstOrDefault()?.InvoiceDate.ToString("dd.MM.yyyy") ?? "-"
            };
            return Ok(stats);
        }

        [Authorize]
        [HttpPost("InvoiceSave")]
        public IActionResult InvoiceSave([FromBody] Invoice input)
        {
            input.RecordDate = DateTime.Now;
            _context.Invoices.Add(input);
            _context.SaveChanges();
            return Ok(new { message = "Fatura başarıyla kaydedildi." });
        }

        [Authorize]
        [HttpPut("InvoiceUpdate")]
        public IActionResult InvoiceUpdate([FromBody] Invoice input)
        {
            input.RecordDate = DateTime.Now;
            _context.Invoices.Update(input);
            _context.SaveChanges();
            return Ok(new { message = "Fatura başarıyla güncellendi." });
        }

        [Authorize]
        [HttpDelete("InvoiceDelete")]
        public IActionResult InvoiceDelete([FromQuery] int id)
        {
            var invoice = _context.Invoices.Find(id);
            if (invoice == null) return NotFound();

            _context.Invoices.Remove(invoice);
            _context.SaveChanges();
            return Ok(new { message = "Silindi" });
        }

        [Authorize]
        [HttpGet("InvoiceList")]
        public IActionResult InvoiceList([FromQuery] int customerId = 0)
        {
            var query = _context.Invoices.AsQueryable();

            if (customerId > 0)
            {
                query = query.Where(x => x.CustomerId == customerId);
            }

            
            var invoices = query.Select(x => new {
                id = x.InvoiceId,
                invoiceNumber = x.InvoiceNumber,
                customerName = _context.Customers.FirstOrDefault(c => c.CustomerId == x.CustomerId).Title ?? "Bilinmiyor",
                invoiceDate = x.InvoiceDate.ToString("yyyy-MM-dd"),
                totalAmount = x.TotalAmount
            }).ToList();

            return Ok(invoices);
        }

        [Authorize]
        [HttpPost("CustomerSave")]
        public IActionResult CustomerSave([FromBody] Customer input)
        {
            
            input.RecordDate = DateTime.Now;
            input.UserId = 1;

            if (string.IsNullOrEmpty(input.Address)) input.Address = "Adres girilmedi";
            if (string.IsNullOrEmpty(input.EMail)) input.EMail = "info@firma.com";

            _context.Customers.Add(input);
            _context.SaveChanges();
            return Ok(new { message = "Başarılı" });
        }

        [Authorize]
        [HttpGet("GetInvoiceById")]
        public IActionResult GetInvoiceById([FromQuery] int id)
        {
            var invoice = _context.Invoices.Find(id);
            if (invoice == null) return NotFound();

            return Ok(new
            {
                invoiceId = invoice.InvoiceId,
                invoiceNumber = invoice.InvoiceNumber,
                invoiceDate = invoice.InvoiceDate.ToString("yyyy-MM-dd"),
                totalAmount = invoice.TotalAmount,
                customerId = invoice.CustomerId,
                userId = invoice.UserId
            });
        }
    }
}