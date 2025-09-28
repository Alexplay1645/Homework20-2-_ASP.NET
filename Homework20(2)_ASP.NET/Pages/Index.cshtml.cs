using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homework20_2__ASP.NET.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public double FirstNumber { get; set; }

        [BindProperty]
        public double SecondNumber { get; set; }

        [BindProperty]
        public string Operation { get; set; } = "Add";

        public double? Result { get; set; }
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            try
            {
                switch (Operation)
                {
                    case "Add":
                        Result = FirstNumber + SecondNumber;
                        break;
                    case "Subtract":
                        Result = FirstNumber - SecondNumber;
                        break;
                    case "Multiply":
                        Result = FirstNumber * SecondNumber;
                        break;
                    case "Divide":
                        if (SecondNumber == 0)
                            ErrorMessage = "Ошибка: деление на ноль!";
                        else
                            Result = FirstNumber / SecondNumber;
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка: {ex.Message}";
            }
        }
    }
}
