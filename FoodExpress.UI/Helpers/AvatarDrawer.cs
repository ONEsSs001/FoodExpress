using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;
using static FoodExpress.Core.Models.Enum.Enums;

namespace FoodExpress.UI.Helpers
{
    public class AvatarDrawer
    {
      

            // 0 = ცარიელი, 1 = კანი, 2 = თვალი, 3 = პირი, 4 = თმა
          private static readonly Dictionary<AvatarType, string[]> Pictures = new()
{
              [AvatarType.DefaultBoy] = new[]
{
    "..KKKKK..",
    ".KHHHHHK.",
    "KHHHHHHHK",
    "KHSSSSSHK",
    "KSSSSSSSK",
    "KSKSSSKSK",
    "KSKSSSKSK",
    "KSSKSKSSK",
    ".KSSSSSK.",
    "..KSSSK..",
    ".TTTTTTT.",
},
              [AvatarType.Pizza] = new[]
   {

    ".HHHHHHH.",
    "KHHHHHHHK",
    "KCCCCCCCK",
    ".KCCRCCK.",
    ".KCCCCCK.",
    "..KCRCK..",
    "..KCCCK..",
    "...KCK...",
    "...KCK...",
    "....K....",
    "........."

  },
              [AvatarType.Robot] = new[]
{
    "....K....",
    "...KMK...",
    ".KKKKKKK.",
    "KMMMMMMMK",
    "KMYK.KYMK",
    "KMMMMMMMK",
    "KMMKKKMMK",
    ".KKKKKKK.",
    "..KTTTK..",
    ".KTTTTTK.",
    ".KKKKKKK."
              }

};

          

            // Spectre-ის ფერები (GetCanvas-სთვის)
            private static Spectre.Console.Color? ArtColor(char code)
            {
                switch (code)
                {
                    case 'K': return new Spectre.Console.Color(0, 0, 0);
                    case 'M': return new Spectre.Console.Color(175, 185, 195);
                  
                    case 'H': return new Spectre.Console.Color(110, 60, 40);
                    case 'C': return new Spectre.Console.Color(255, 215, 60);  
                    case 'Y': return new Spectre.Console.Color(255, 220, 50);
                  
                    case 'R': return new Spectre.Console.Color(210, 45, 45);
                    case 'S': return new Spectre.Console.Color(250, 200, 170);
                    case 'T': return new Spectre.Console.Color(80, 190, 210);
                    default: return null;
                }
            }
          

            private static Canvas BuildRoundCanvas(string[] art)
            {
                const int size = 18;
                double center = (size - 1) / 2.0;
                int offsetX = (size - art[0].Length) / 2;
                int offsetY = (size - art.Length) / 2;

                var canvas = new Canvas(size, size);

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        double distance = Math.Sqrt(Math.Pow(x - center, 2) + Math.Pow(y - center, 2));

                        if (distance > center + 0.5)
                            continue;                                           // წრის გარეთ

                        if (distance > center - 0.5)
                        {
                            canvas.SetPixel(x, y, Spectre.Console.Color.White); // თეთრი რგოლი
                            continue;
                        }

                        var color = new Spectre.Console.Color(60, 60, 60);      // მუქი ნაცრისფერი ფონი

                        int ax = x - offsetX;
                        int ay = y - offsetY;
                        if (ax >= 0 && ax < art[0].Length && ay >= 0 && ay < art.Length)
                        {
                            var pixel = ArtColor(art[ay][ax]);
                            if (pixel != null) color = pixel.Value;
                        }

                        canvas.SetPixel(x, y, color);
                    }
                }

                return canvas;
            }

            // აბრუნებს Spectre-ის Canvas-ს, რომელიც პანელში ჩაჯდება
            public static Canvas GetCanvas(AvatarType type)
            {

                if (!Pictures.TryGetValue(type, out var art))
                    art = Pictures[AvatarType.DefaultBoy];

                return BuildRoundCanvas(art);
            }
        }
    }
