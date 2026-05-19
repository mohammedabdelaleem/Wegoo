using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Web.ViewModels;

public class UpdateProfileVM
{
    [Display(Name = "Full Name")]
    public string FullName { get; set; }

    [Display(Name = "Username")]
    public string UserName { get; set; }

    [ValidateNever] 
    public string Email { get; set; }

    [Display(Name = "Biography")]
    public string Bio { get; set; }

}