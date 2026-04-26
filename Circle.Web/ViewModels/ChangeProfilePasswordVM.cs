using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Web.ViewModels;

public class ChangeProfilePasswordVM
{
    [Display(Name = "Current Password")]
    public string CurrentPassword { get; set; }

    [Display(Name = "New Password")]
    public string NewPassword { get; set; }

    [Display(Name = "Confirmed Password")]
    [Compare(nameof(NewPassword))]
    public string ConfirmedPassword { get; set; }

}