using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Topup.Application.Common.Extensions;

public static class EnumExtensions
{
    public static string Description(this Enum enumValue)
    {
        var description = enumValue.ToString();
        var fieldInfo = enumValue.GetType().GetField(description);

        if (fieldInfo == null) return description;

        var attrs = fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), true);
        if (attrs.Length > 0)
            description = ((DescriptionAttribute)attrs[0]).Description;

        return description;
    }

    public static string DisplayName(this Enum value)
    {
        var enumType = value.GetType();
        var enumValue = Enum.GetName(enumType, value);
        if (enumValue == null)
            return string.Empty;

        var member = enumType.GetMember(enumValue)[0];

        var attrs = member.GetCustomAttributes(typeof(DisplayAttribute), false);
        var outString = ((DisplayAttribute)attrs[0]).Name;

        if (((DisplayAttribute)attrs[0]).ResourceType != null)
            outString = ((DisplayAttribute)attrs[0]).GetName();

        return outString ?? "";
    }
}