using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Interfaces;
using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using static FoodExpress.Core.Models.Enum.Enums;

namespace FoodExpress.Aplication.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        public UserService(IUserRepository userRepository, IEmailService emailService)
        {
            _userRepository = userRepository;
            _emailService = emailService;

        }

        public void Registration(User user)
        {
            var existingUser = _userRepository.FindUserByEmail(user.Email);
            if (existingUser != null)
            {
                throw new Exception("User with this email already exists.");
            }

            user.VerificationCode = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

            #region Html 
            string emailBody = $@"
<!DOCTYPE html>
<html lang='ka'>
<head>
  <meta charset='UTF-8'>
  <meta name='viewport' content='width=device-width, initial-scale=1.0'>
  <title>Food Express - Verification Code</title>
</head>

<body style='
  margin:0;
  padding:0;
  background-color:#f5f5f5;
  font-family:Arial,Helvetica,sans-serif;
'>

<table width='100%' cellpadding='0' cellspacing='0'
  style='background:#f5f5f5;padding:40px 15px;'>
  <tr>
    <td align='center'>

      <table width='100%' cellpadding='0' cellspacing='0'
        style='
          max-width:480px;
          background:#ffffff;
          border-radius:20px;
          overflow:hidden;
        '>

        <!-- Header -->
        <tr>
          <td align='center'
            style='background:#ff6b35;padding:35px 20px;'>

            <div style='font-size:38px;'>🍔</div>

            <h1 style='
              color:#ffffff;
              font-size:27px;
              margin:12px 0 5px;
              font-weight:800;
            '>
              Food Express
            </h1>

            <p style='
              color:#fff0e9;
              font-size:14px;
              margin:0;
            '>
              Delicious moments start here!
            </p>

          </td>
        </tr>

        <!-- Content -->
        <tr>
          <td align='center'
            style='padding:35px 25px 20px;'>

            <h2 style='
              color:#222222;
              font-size:23px;
              margin:0 0 15px;
            '>
              Verify Your Email 🍕
            </h2>

            <p style='
              color:#777777;
              font-size:15px;
              line-height:24px;
              margin:0 0 25px;
            '>
              Thank you for joining Food Express!
              Use the verification code below
              to complete your registration.
            </p>

            <!-- OTP Code -->
            <div style='
              background:#fff4ef;
              border:2px dashed #ff6b35;
              border-radius:14px;
              padding:22px 10px;
              margin:0 0 25px;
            '>

              <p style='
                color:#888888;
                font-size:12px;
                letter-spacing:2px;
                margin:0 0 10px;
              '>
                YOUR VERIFICATION CODE
              </p>

              <h1 style='
                color:#ff6b35;
                font-size:36px;
                letter-spacing:10px;
                margin:0;
              '>
                {user.VerificationCode}
              </h1>

            </div>

            <p style='
              color:#777777;
              font-size:14px;
              line-height:22px;
              margin:0 0 25px;
            '>
              ⏰ This code expires in
              <strong>5 minutes.</strong>
            </p>

            <div style='
              height:1px;
              background:#eeeeee;
              margin:10px 0 20px;
            '></div>

            <p style='
              color:#999999;
              font-size:12px;
              line-height:20px;
              margin:0;
            '>
              If you didn't request this code,
              you can safely ignore this email.
              Never share your verification code
              with anyone.
            </p>

          </td>
        </tr>

        <!-- Footer -->
        <tr>
          <td align='center'
            style='
              background:#fafafa;
              padding:22px 15px;
            '>

            <p style='
              color:#ff6b35;
              font-size:14px;
              font-weight:bold;
              margin:0 0 8px;
            '>
              Made with ❤️ for food lovers
            </p>

            <p style='
              color:#aaaaaa;
              font-size:11px;
              margin:0;
            '>
              © 2026 Food Express. All rights reserved.
            </p>

          </td>
        </tr>

      </table>

    </td>
  </tr>
</table>

</body>
</html>
";
            #endregion

            _emailService.SendEmail(user.Email, "Welcome to the Cinema Application", emailBody);

            if (user is Customer customer)
            {
                customer.ProfilePicture = GetDefaultAvatar(customer.Gender);
            }
            _userRepository.Register(user);
        }


        public void LogIn(string email, string password)
        {
            var user = _userRepository.FindUserByEmail(email);


            if (user.IsVerified)
            {
                if (BCrypt.Net.BCrypt.Verify(password, user.Password))
                {
                    Console.WriteLine("Loged In Successfully");
                }
            }
            else
            {
                Console.WriteLine("first you need to verify");
            }




        }

        public void UpdateUser(User user)
        {
            _userRepository.UpdateUser(user);
        }

        public User FindUserByEmail(string email)
        {
            return _userRepository.FindUserByEmail(email);
        }

        private AvatarType GetDefaultAvatar(Gender gender)
        {
            switch (gender)
            {
                case Gender.Male:
                    return AvatarType.DefaultBoy;
                case Gender.Female:
                    return AvatarType.DefaultGirl;
                default:
                    return AvatarType.DefaultNeutral;
            }

        }

       
    }
}
