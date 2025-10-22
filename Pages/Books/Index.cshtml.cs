using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Scarlat_Iris_Lab2.Data;
using Scarlat_Iris_Lab2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Scarlat_Iris_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Scarlat_Iris_Lab2.Data.Scarlat_Iris_Lab2Context _context;

        public IndexModel(Scarlat_Iris_Lab2.Data.Scarlat_Iris_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync()
        {
             Book = await _context.Book
            .Include(b => b.Publisher)
            .ToListAsync();
        }
    }
}
