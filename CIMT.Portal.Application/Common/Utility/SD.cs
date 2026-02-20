using ImageMagick;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CIMT.Portal.Application.Common.Utility;
public static class CustomClaimTypes
{
    public const string UserId = "userId";
    public const string UId = "uniqueId";
}

public static class UserContextAccessor
{
    private static readonly AsyncLocal<string?> _currentUserId = new();
    private static readonly AsyncLocal<string?> _currentUId = new();

    public static string? UserId
    {
        get => _currentUserId.Value;
        set => _currentUserId.Value = value;
    }

    public static string? UId
    {
        get => _currentUId.Value;
        set => _currentUId.Value = value;
    }
}

public static class PrintUtility
{
    public static async Task<string> GetAddressFromCoordinates(string Latitude, string Longitude)
    {
        string Address = string.Empty;
        try
        {
            string locationName = string.Empty;
            //string url = string.Format("https://maps.googleapis.com/maps/api/geocode/xml?key=AIzaSyDKZq-jtXktd3-uW0xDF2p1xyr34rVOwQU&latlng={0},{1}&sensor=false", Latitude, Longitude);
            string url = string.Format("https://maps.googleapis.com/maps/api/geocode/xml?key=AIzaSyDihldaEs-KalugtPiyuLhOtFa8ozTHI3o&latlng={0},{1}&sensor=false", Latitude, Longitude);

            XElement xml1 = XElement.Load(url);
            if (xml1.Element("status").Value == "OK")
            {
                locationName = string.Format("{0}",
                    xml1.Element("result").Element("formatted_address").Value);
            }
            else
            {
                //string Res = string.Format("https://maps.googleapis.com/maps/api/geocode/xml?key=AIzaSyDKZq-jtXktd3-uW0xDF2p1xyr34rVOwQU&latlng={0},{1}&sensor=false", Latitude, Longitude);
                string Res = string.Format("https://maps.googleapis.com/maps/api/geocode/xml?key=AIzaSyDihldaEs-KalugtPiyuLhOtFa8ozTHI3o&latlng={0},{1}&sensor=false", Latitude, Longitude);

                XElement xml = XElement.Load(Res);
                if (xml.Element("status").Value == "OK")
                {
                    locationName = string.Format("{0}",
                        xml.Element("result").Element("formatted_address").Value);
                }
                else
                {
                    //string Res1 = string.Format("https://maps.googleapis.com/maps/api/geocode/xml?key=AIzaSyDKZq-jtXktd3-uW0xDF2p1xyr34rVOwQU&latlng={0},{1}&sensor=false", Latitude, Longitude);
                    string Res1 = string.Format("https://maps.googleapis.com/maps/api/geocode/xml?key=AIzaSyDihldaEs-KalugtPiyuLhOtFa8ozTHI3o&latlng={0},{1}&sensor=false", Latitude, Longitude);
                    XElement xml2 = XElement.Load(Res1);
                    if (xml2.Element("status").Value == "OK")
                    {
                        locationName = string.Format("{0}",
                            xml2.Element("result").Element("formatted_address").Value);
                    }
                }
            }
            Address = locationName;
            //return Address;            
        }
        catch (Exception ex)
        {
            //CatchException(ex.Message.ToString(), "PostArtworkdetailsNew", "GoogleAdressError.asmx");
            throw ex;
        }

        return Address;
    }

    //public static async Task<string> GetAddressFromCoordinates(string latitude, string longitude)
    //{
    //    try
    //    {
    //        string url = $"https://maps.googleapis.com/maps/api/geocode/xml?key=AIzaSyDKZq-jtXktd3-uW0xDF2p1xyr34rVOwQU&latlng={latitude},{longitude}&sensor=false";
    //        XElement xml = XElement.Load(url);
    //        if (xml.Element("status")?.Value == "OK")
    //        {
    //            return xml.Element("result")?.Element("formatted_address")?.Value ?? "Unknown";
    //        }
    //        return "Unknown";
    //    }
    //    catch (Exception ex)
    //    {
    //        // Log exception (implement CatchExceptions)
    //        return "Unknown";
    //    }
    //}

    public static MagickImage Base64ToImage(string base64)
    {
        MagickImage image = null;
        try
        {
            if (string.IsNullOrWhiteSpace(base64))
            {
                throw new ArgumentException("Base64 string cannot be null or empty.", nameof(base64));
            }

            byte[] imageBytes = Convert.FromBase64String(base64);

            image = new MagickImage(imageBytes);
        }
        catch (Exception ex)
        {
            throw;
        }

        return image;
    }

    public static bool IsValidBase64(string base64)
    {
        if (string.IsNullOrEmpty(base64))
            return false;
        try
        {
            Convert.FromBase64String(base64);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static string FormatDbPath(string relativePath)
    {
        string normalizedPath = relativePath.Replace('\\', '/');

        if (!normalizedPath.StartsWith("~"))
        {
            normalizedPath = $"~/{normalizedPath.TrimStart('/')}";
        }

        return normalizedPath;
    }


    public static string ExtractProjectCode(string planCode)
    {
        if (string.IsNullOrEmpty(planCode))
            return string.Empty;

        int startIndex = planCode.IndexOf("Pr");
        int endIndex = planCode.IndexOf("Pl");

        if (startIndex != -1 && endIndex != -1 && endIndex > startIndex + 2)
        {
            return planCode.Substring(startIndex + 2, endIndex - (startIndex + 2));
        }

        return string.Empty;
    }

}

public static class DateUtility
{
    public static string FormatExecutionDate(string executionDateStr)
    {
        if (string.IsNullOrEmpty(executionDateStr))
            return string.Empty;

        string[] formats = { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd" };

        if (DateTime.TryParseExact(
                executionDateStr,
                formats,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime executionDate))
        {
            return "Date: " + executionDate.ToString("yyyy-MM-dd HH:mm:ss");
        }

        return string.Empty;
    }


    public static string FormatDateOnly(string dateStr)
    {
        if (string.IsNullOrEmpty(dateStr))
            return string.Empty;

        string[] formats = { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd" };

        if (DateTime.TryParseExact(
                dateStr,
                formats,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime parsedDate))
        {
            return parsedDate.ToString("yyyy-MM-dd");
        }

        return string.Empty;
    }
}

public static class UserRoles
{
    public const string Paster = "Paster";
    public const string Supervisor = "Supervisor";
}

