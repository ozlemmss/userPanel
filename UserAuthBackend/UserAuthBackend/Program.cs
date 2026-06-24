using Microsoft.Data.SqlClient;
using Dapper;
using System.Net;
using System.Net.Mail;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp",
        policy => policy.WithOrigins("http://localhost:5173")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowVueApp");

app.MapPost("/api/register", async (RegisterDto request, IConfiguration config) =>
{
    string connectionString = "Server=localhost;Database=UserPanelDB;Trusted_Connection=True;TrustServerCertificate=True;";
    using var connection = new SqlConnection(connectionString);

    string checkEmailSql = "SELECT COUNT(1) FROM USERS WHERE USERS_email = @Email";
    int exists = await connection.ExecuteScalarAsync<int>(checkEmailSql, new { Email = request.Email });

    if (exists > 0)
        return Results.BadRequest(new { Message = "This email address is already registered." });

    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);
    string verificationToken = Guid.NewGuid().ToString();

    string insertSql = @"
        INSERT INTO USERS (USERS_name, USERS_company, USERS_email, USERS_passwordHash, USERS_isVerified, USERS_verificationToken)
        VALUES ('Not specified', 'Not specified', @Email, @PasswordHash, 0, @Token)";

    await connection.ExecuteAsync(insertSql, new
    {
        Email = request.Email,
        PasswordHash = hashedPassword,
        Token = verificationToken
    });

    string verificationLink = $"https://localhost:5173/api/verify?token={verificationToken}";

    /*
    try
    {
        string senderEmail = "COMPANY_EMAIL_ADDRESS@gmail.com";
        string appPassword = "COMPANY_APP_PASSWORD";

        var smtpClient = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            Credentials = new NetworkCredential(senderEmail, appPassword),
            EnableSsl = true,
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(senderEmail, "System Management"),
            Subject = "Account Verification",
            Body = $"Hello,\n\nPlease click the link below to complete your registration and verify your account:\n\n{verificationLink}\n\nHave a great day.",
            IsBodyHtml = false,
        };
        mailMessage.To.Add(request.Email);

        await smtpClient.SendMailAsync(mailMessage);
    }
    catch (Exception)
    {
        return Results.Problem("Registration successful, but a server error occurred while sending the verification email.");
    }
    */

    return Results.Ok(new { Message = "Registration successful. Please click the verification link sent to your email." });
});

app.Run();

public class RegisterDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}