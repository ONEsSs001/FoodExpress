using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    internal abstract class User
    {
		public enum UserRole
		{
			Customer,
			Admin
		}


		//Id
        public int Id { get; set; }

		//Id


		//Username
		private string _username;

		public string Username
		{
			get { return _username; }
			set { _username = value; }
		}

        //Username


        //Email

        private string _email;

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

		//Email


		//Password
		private string _password;

		public string Password
		{
			get { return _password; }
			set { _password = value; }
		}

		//Password

		private UserRole _role;

		public UserRole Role
		{
			get { return _role; }
			set { _role = value; }
		}

	}
}
