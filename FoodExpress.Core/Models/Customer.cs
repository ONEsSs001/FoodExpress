using System;
using System.Collections.Generic;
using System.Text;
using static FoodExpress.Core.Models.Enum.Enums;

namespace FoodExpress.Core.Models
{
    public class Customer : User
    {
        private Gender _gender;
        public Gender Gender
        {
            get { return _gender; }
            set { _gender = value; }
        }

        private AvatarType _profilePicture;
        public AvatarType ProfilePicture
        {
            get { return _profilePicture; }
            set { _profilePicture = value; }
        }

        public override string ToString()
        {
            return base.ToString() + $"|{Gender}|{ProfilePicture}";
        }
    }
}
