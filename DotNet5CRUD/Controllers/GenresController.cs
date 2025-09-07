using DotNet5CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotNet5CRUD.Controllers
{
    public class GenresController : Controller
    {
        

      
        
        public IActionResult Index()
        {
            return View();
        }
    }
}
