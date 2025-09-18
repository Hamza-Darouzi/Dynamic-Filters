using System;
using System.Text;

namespace GSTASK.Application;

public static class Extensions
{
    public static async Task<PaginationResponseDTO<T>> PaginateAsync<T>(
    this IEnumerable<T> source,
    int page = 1,
    int size = 10
)
    where T : class
    {
        if (page <= 0)
        {
            page = 1;
        }

        if (size <= 0)
        {
            size = 10;
        }
        var total = await CountAsync(source);
        var pages = (int)Math.Ceiling((decimal)total / size);
        var result = source.Skip((page - 1) * size).Take(size).ToList();

        return new PaginationResponseDTO<T>(Values: result, Pages: pages);
    }
    public static async Task<PaginationResponseDTO<T>> PaginateAsync<T>(
    this IQueryable<T> source,
    int page = 1,
    int size = 10
)
    where T : class
    {
        if (page <= 0)
        {
            page = 1;
        }

        if (size <= 0)
        {
            size = 10;
        }
        var total = await CountAsync(source);
        var pages = (int)Math.Ceiling((decimal)total / size);
        var result = source.Skip((page - 1) * size).Take(size).ToList();

        return new PaginationResponseDTO<T>(Values: result, Pages: pages);
    }
    private static async Task<int> CountAsync<T>(IEnumerable<T> source)
    {
        var count = 0;
        foreach (var item in source)
        {
            count++;
            await Task.Yield();
        }
        return count;
    }
    private static async Task<int> CountAsync<T>(IQueryable<T> source)
    {
        var count = 0;
        foreach (var item in source)
        {
            count++;
            await Task.Yield();
        }
        return count;
    }
    public static async Task ForEachAsync<T>(this List<T> list, Func<T, Task> func)
    {
        foreach (var value in list)
        {
            await func(value);
        }
    }
    public static void CleanFiles(this string folderName)
    {
        folderName = $"wwwroot/{folderName}";
        if (Directory.Exists(folderName))
        {
            var files = Directory.GetFiles(folderName);
            var directories = Directory.GetDirectories(folderName);
            foreach (var directory in directories)
            {
                Directory.Delete(directory, true);
            }
            foreach (var file in files)
            {
                File.Delete(file);
            }
            Directory.Delete(folderName);
        }
    }
    

    public static string NormalizePhoneNumber(string phoneNumber)
    {
        // Normalize the phone number
        if (phoneNumber.StartsWith("+963"))
            phoneNumber = phoneNumber[4..]; // Remove the "+963" prefix

        else if (phoneNumber.StartsWith("00963"))
            phoneNumber = phoneNumber[2..]; // Remove the "00963" prefix

        else if (phoneNumber.StartsWith("09"))
            phoneNumber = "963" + phoneNumber[1..]; // Remove the leading "0" and prepend "963"

        // Check if the number starts with "963"
        if (!phoneNumber.StartsWith("963"))
            phoneNumber = "963" + phoneNumber;

        if (phoneNumber.Length != 12)
            return null;    // Invalid phone number

        return phoneNumber;
    }
   
    public static string GenerateNumericCodes(int codeLength = 6, int numberOfCodes = 1)
    {
        var _random = new Random();
        var code = new StringBuilder();
        for (int j = 0; j < codeLength; j++)
            code.Append(_random.Next(9));

        return code.ToString();
    }
    public static string GenerateRandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        Random random = new Random();
        return new string(Enumerable.Repeat(chars, length)
                                    .Select(s => s[random.Next(s.Length)]).ToArray());
    }
    public static double CalculateDistanceByLatLong(double lat1, double lon1, double lat2, double lon2)
    {
        var R = 6371; // Radius of the Earth in km
        var dLat = (lat2 - lat1) * (Math.PI / 180);
        var dLon = (lon2 - lon1) * (Math.PI / 180);
        var a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(lat1 * (Math.PI / 180)) * Math.Cos(lat2 * (Math.PI / 180)) *
            Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        var distance = R * c; // Distance in km
        return distance;
    }
    public static (double minLat, double maxLat, double minLon, double maxLon) CalculateBoundingBox(double lat, double lon, double radiusKm)
    {
        const double earthRadius = 6371; // Earth radius in kilometers
        // Convert to radians
        var latRad = lat * (Math.PI / 180);
        var lonRad = lon * (Math.PI / 180);
        // Angular distance in radians
        var angularDistance = radiusKm / earthRadius;
        var minLat = latRad - angularDistance;
        var maxLat = latRad + angularDistance;
        // Calculate longitude boundaries
        var minLon = lonRad - angularDistance / Math.Cos(latRad);
        var maxLon = lonRad + angularDistance / Math.Cos(latRad);
        // Convert back to degrees
        return (
            minLat * (180 / Math.PI),
            maxLat * (180 / Math.PI),
            minLon * (180 / Math.PI),
            maxLon * (180 / Math.PI)
        );
    }
}
