using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Web.ViewModels;

public class UpdateProfileVM
{
    public string FullName { get; set; }
    public string UserName { get; set; }

    [ValidateNever] 
    public string Email { get; set; }
    public string Bio { get; set; }

}