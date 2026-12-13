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
			set { _username = value; }
		}



		private string _email;

		public string Email
		{
			get { return _email; }
			set { _email = value; }
		}


		private string _password;

		public string Password
		{
			get { return _password; }
			set { _password = value; }
		}

		private bool _isActive;

		public bool IsActive
		{
			get { return _isActive; }
			set { _isActive = value; }
		}

		private int _verificationCode;

		public int VerificationCode
		{
			get { return _verificationCode; }
			set { _verificationCode = value; }
		}


		private bool _isVerified;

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
			return $"{Id}|{_username}|{_email}|{_password}|{_isActive}|{_isVerified}|{_role}";

		}
	}
}
