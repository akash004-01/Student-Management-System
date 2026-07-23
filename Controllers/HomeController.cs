using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FirstMcvApp.Models;
using System.Reflection.Metadata.Ecma335;

namespace FirstMcvApp.Controllers;
using FirstMcvApp.Models;
using FirstMcvApp.Data;


public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }
    
   
    public IActionResult CreateStudent()
    {
        return View();
    }
    [HttpPost]
    public IActionResult CreateStudent(Student student)
    {
        if(ModelState.IsValid){
        _context.Students.Add(student);
        _context.SaveChanges();
        return RedirectToAction("StudentList");
        }
        return View(student);
    }
    public IActionResult StudentList()
    {
        var students = _context.Students.ToList();
        return View(students);        
    }
    public IActionResult Edit(int id)
    {
        var student = _context.Students.Find(id);
        if (student == null)
        {
            return NotFound();
        }
        return View(student);
    }
    [HttpPost]
    public IActionResult Edit(Student student)
    {
        _context.Students.Update(student);
        _context.SaveChanges();
        return RedirectToAction("StudentList");
    }
    public IActionResult Delete(int id)
    {
        var student = _context.Students.Find(id);
        if(student == null)
        {
            return NotFound();
        }
        _context.Students.Remove(student);
        _context.SaveChanges();
        return RedirectToAction("StudentList");
    }



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
