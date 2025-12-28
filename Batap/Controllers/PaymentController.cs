using Batap.Data;
using Batap.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Batap.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;
    private readonly IConfiguration _configuration;

    // Bank Configuration
    private const string MB_BANK_ACCOUNT = "39397939686879";
    private const string MB_BANK_NAME = "MB";
    private const string MB_BIN = "970422";

    public PaymentController(
        ApplicationDbContext context,
        UserManager<User> userManager,
        IConfiguration configuration)
    {
        _context = context;
        _userManager = userManager;
        _configuration = configuration;
    }

    /// <summary>
    /// Lấy QR code để nạp tiền - Mỗi user có mã chuyển khoản riêng
    /// </summary>
    [Authorize]
    [HttpGet("qr")]
    public async Task<IActionResult> GetQrCode(
        [FromQuery] decimal amount,
        [FromQuery] string? content = null,
        [FromQuery] string bank = "mb")
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        try
        {
            // Generate hoặc lấy payment account number của user
            if (string.IsNullOrEmpty(user.PaymentAccountNumber))
            {
                // Generate account number từ userId
                var userIdHash = Math.Abs(user.Id.GetHashCode());
                var hashString = userIdHash.ToString().PadLeft(10, '0');
                if (hashString.Length > 10) hashString = hashString.Substring(0, 10);
                user.PaymentAccountNumber = $"39397939{hashString}";
                user.PaymentAccountName = user.FullName ?? user.Email ?? "USER";
                await _userManager.UpdateAsync(user);
            }

            // Generate reference code cho transaction này
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            var userIdPrefix = user.Id.Length >= 8 ? user.Id.Substring(0, 8) : user.Id.PadRight(8, '0').Substring(0, 8);
            var referenceCode = $"TOPUP-{userIdPrefix}-{timestamp}-{random}";

            // Tạo nội dung chuyển khoản (mỗi user có mã riêng)
            var transferContent = content ?? referenceCode;

            // VietQR API URL - Sử dụng VietQR service để generate QR code
            var qrImageUrl = $"https://img.vietqr.io/image/{MB_BIN}-{MB_BANK_ACCOUNT}-compact2.png?amount={amount}&addInfo={Uri.EscapeDataString(transferContent)}";
            
            // Generate EMV QR Code data string (chuẩn VietQR/EMV)
            var qrData = GenerateEmvQrCode(MB_BIN, MB_BANK_ACCOUNT, amount, transferContent);

            return Ok(new
            {
                qrCode = qrData,
                qrImageUrl = qrImageUrl,
                accountName = MB_BANK_NAME,
                accountNumber = MB_BANK_ACCOUNT,
                bank = "MB",
                bin = MB_BIN,
                amount = amount,
                referenceCode = referenceCode,
                transferContent = transferContent,
                userAccountNumber = user.PaymentAccountNumber, // Số tài khoản riêng của user
                userAccountName = user.PaymentAccountName,
                note = $"Mỗi user có mã chuyển khoản riêng: {referenceCode}. Vui lòng chuyển khoản với nội dung này để hệ thống tự động nhận diện."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error generating QR code", error = ex.Message });
        }
    }

    /// <summary>
    /// Lấy thông tin tài khoản thanh toán của user hiện tại
    /// </summary>
    [Authorize]
    [HttpGet("account")]
    public async Task<IActionResult> GetPaymentAccount()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        try
        {
            // Generate hoặc lấy payment account number của user
            if (string.IsNullOrEmpty(user.PaymentAccountNumber))
            {
                var userIdHash = Math.Abs(user.Id.GetHashCode());
                var hashString = userIdHash.ToString().PadLeft(10, '0');
                if (hashString.Length > 10) hashString = hashString.Substring(0, 10);
                user.PaymentAccountNumber = $"39397939{hashString}";
                user.PaymentAccountName = user.FullName ?? user.Email ?? "USER";
                await _userManager.UpdateAsync(user);
            }

            return Ok(new
            {
                userAccountNumber = user.PaymentAccountNumber,
                userAccountName = user.PaymentAccountName,
                bankAccount = new
                {
                    name = MB_BANK_NAME,
                    number = MB_BANK_ACCOUNT,
                    bin = MB_BIN,
                    bank = "MB"
                },
                note = "Mỗi user có số tài khoản riêng để nhận diện khi nạp tiền"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error getting payment account", error = ex.Message });
        }
    }

    /// <summary>
    /// Generate EMV QR Code data string theo chuẩn VietQR
    /// Format: EMV QR Code (ISO 18004)
    /// </summary>
    private string GenerateEmvQrCode(string bin, string accountNumber, decimal amount, string addInfo)
    {
        // Payload Format Indicator
        var payload = "000201";
        
        // Point of Initiation Method (12 = dynamic)
        payload += "010212";
        
        // Merchant Account Information (VietQR)
        var merchantInfo = "";
        // GUID (00) - VietQR service identifier
        merchantInfo += "0010A000000775";
        // Bank BIN (01)
        merchantInfo += $"01{bin.Length:D2}{bin}";
        // Account Number (02)
        merchantInfo += $"02{accountNumber.Length:D2}{accountNumber}";
        
        payload += $"38{merchantInfo.Length:D2}{merchantInfo}";
        
        // Transaction Currency (704 = VND)
        payload += "5303704";
        
        // Transaction Amount (convert to cents, no decimals)
        var amountStr = ((long)amount).ToString();
        payload += $"54{amountStr.Length:D2}{amountStr}";
        
        // Country Code (VN)
        payload += "5802VN";
        
        // Additional Data Field Template
        var additionalData = "";
        // Reference Code (08) - nội dung chuyển khoản
        if (!string.IsNullOrEmpty(addInfo))
        {
            additionalData += $"08{addInfo.Length:D2}{addInfo}";
        }
        
        if (!string.IsNullOrEmpty(additionalData))
        {
            payload += $"62{additionalData.Length:D2}{additionalData}";
        }
        
        // CRC (Cyclic Redundancy Check) - 4 digits
        // Calculate CRC16-CCITT
        var crc = CalculateCrc16(payload + "6304");
        payload += $"6304{crc:X4}";
        
        return payload;
    }
    
    /// <summary>
    /// Calculate CRC16-CCITT for EMV QR Code
    /// </summary>
    private ushort CalculateCrc16(string data)
    {
        ushort crc = 0xFFFF;
        ushort polynomial = 0x1021;
        
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(data);
        foreach (byte b in bytes)
        {
            for (int i = 0; i < 8; i++)
            {
                bool bit = ((b >> (7 - i) & 1) == 1);
                bool c15 = ((crc >> 15 & 1) == 1);
                crc <<= 1;
                if (c15 ^ bit) crc ^= polynomial;
            }
        }
        
        crc &= 0xFFFF;
        return crc;
    }

}

