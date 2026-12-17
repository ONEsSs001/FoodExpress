using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    public enum UserRole
    {
        Customer,
        Admin
    }

    public abstract class User
	{




        public int Id { get; set; }

        private string _username;
        public string Username
        {
            get { return _username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username არ შეიძლება იყოს ცარიელი");

                if (value.Length < 3)
                    throw new ArgumentException("Username მინიმუმ 3 სიმბოლო უნდა იყოს");

                if (value.Contains('|'))
                    throw new ArgumentException("Username-ში სიმბოლო '|' დაუშვებელია");

                _username = value.Trim();
            }
        }

        private string _email;
        public string Email
        {
            get { return _email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email Can't Be Empty");

                if (!IsValidEmail(value))
                    throw new ArgumentException("Email Format is Incorect");

                _email = value.Trim();
            }
        }

        private string _password;
        public string Password
        {
            get { return _password; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("");

                if (value.Length < 8)
                    throw new ArgumentException("");

                if (!value.Any(char.IsUpper))
                    throw new ArgumentException("");

                if (!value.Any(char.IsDigit))
                    throw new ArgumentException("");

                if (!value.Any(c => !char.IsLetterOrDigit(c)))
                    throw new ArgumentException("");

                _password = value;
            }
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var address = new System.Net.Mail.MailAddress(email);
                return address.Address == email.Trim();
            }
            catch
            {
                return false;
            }
        }

        private bool _isActive = false;

		public bool IsActive
		{
			get { return _isActive; }
			set { _isActive = value; }
		}

        private string _verificationCode;

		public string VerificationCode
		{
			get { return _verificationCode; }
			set { _verificationCode = value; }
		}


		private bool _isVerified = false;

		public bool IsVerified
		{
			get { return _isVerified; }
			set { _isVerified = value; }
		}



		private UserRole _role;

		public UserRole Role
		{
			get { return _role; }
			set { _role = value; }
		}

	



		//Methods

		public override string? ToString()
		{
			return $"{Id}|{_username}|{_email}|{_password}|{_isActive}|{_verificationCode}|{_isVerified}|{_role}";

		}
	}
}
