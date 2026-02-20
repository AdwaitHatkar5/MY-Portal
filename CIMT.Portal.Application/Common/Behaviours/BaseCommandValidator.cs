using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Behaviours;
public abstract class BaseCommandValidator<T> : AbstractValidator<T>
{
    protected BaseCommandValidator()
    {
        ConfigureCommonRules();
        ConfigureSpecificRules();
    }

    protected virtual void ConfigureCommonRules()
    {
        
    }

    protected abstract void ConfigureSpecificRules();

    protected static readonly string[] AllowedImageContentTypes = new[]
    {
        "image/jpeg",
        "image/png",
        "image/jpg",
    };

    protected bool BeAValidDateTime(string date)
    {
        if (string.IsNullOrWhiteSpace(date))
            return false;

        string[] formats = { "yyyy-MM-dd HH:mm:ss"};

        return DateTime.TryParseExact(
            date,
            formats,
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out _);
    }

    protected bool BeAValidDate(string date)
    {
        if (string.IsNullOrWhiteSpace(date))
            return false;

        return DateOnly.TryParseExact(
            date,
            "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out _);
    }


    protected bool BeValidImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return false;

        return AllowedImageContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase);
    }

    protected bool BeValidLatitude(string latitude)
    {
        if (string.IsNullOrEmpty(latitude) || !double.TryParse(latitude, out double lat))
            return false;
        return lat >= -90 && lat <= 90;
    }

    protected bool BeValidLongitude(string longitude)
    {
        if (string.IsNullOrEmpty(longitude) || !double.TryParse(longitude, out double lon))
            return false;
        return lon >= -180 && lon <= 180;
    }
}
