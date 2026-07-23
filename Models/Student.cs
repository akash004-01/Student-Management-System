using System.ComponentModel.DataAnnotations;
namespace FirstMcvApp.Models;
public class Student
{
    public int ID{get;set;}
    [Required(ErrorMessage ="Null not allowed")]
    public string Name {get;set;} = string.Empty;
    [Range(1,100,ErrorMessage ="Enter valid Age")]
    public int Age {get;set;}
    [Required(ErrorMessage ="Enter a Course")]
    public string Course {get;set;} = string.Empty;
}