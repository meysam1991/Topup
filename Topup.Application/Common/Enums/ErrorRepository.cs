 
using System.ComponentModel.DataAnnotations;
using Topup.Contract.Common.MessageResource;

namespace Topup.Application.Common.Enums;

public enum ErrorRepository
{
    [Display(Name = "None", ResourceType = typeof(ErrorMessageResource))]
    None = -1,

    [Display(Name = "Unknown", ResourceType = typeof(ErrorMessageResource))]
    Unknown = 1000,

    [Display(Name = "InvalidRequestValue", ResourceType = typeof(ErrorMessageResource))]
    InvalidRequestValue = 1013,

    [Display(Name = "InvalidMobile", ResourceType = typeof(ErrorMessageResource))]
    InvalidMobile = 1014,
}