using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.UI.Menus
{

   
    internal class MainMenu
    {
        public void ShowMenu()
        {
            string Exit = "";
            while (Exit != "3")
            {
                Console.WriteLine("Log in");
                Console.WriteLine("Register");
                Console.WriteLine("Exit");
                Exit = Console.ReadLine();

            }
        }





        
    }








}