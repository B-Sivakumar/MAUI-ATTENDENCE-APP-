using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Graphics;

namespace AttendanceApp;

public class Student
{
    public string RollNo { get; set; } = "";
    public string Name { get; set; } = "";
    public bool IsPresent { get; set; } = true;
}

public class AttendanceRecord
{
    public string Date { get; set; } = "";
    public string Status { get; set; } = "";

    public string Day =>
        DateTime.TryParse(Date, out var d) ? d.Day.ToString() : "-";

    public string DisplayDate =>
        DateTime.TryParse(Date, out var d) ? d.ToString("dd MMM") : Date;

    public Color StatusColor =>
        Status == "Present"
            ? Color.FromArgb("#4CAF50")
            : Color.FromArgb("#E53935");
}

public static class GoogleService
{
    private const string ScriptUrl =
        "https://script.google.com/macros/s/AKfycbxS78LBk1LHwHlemY5xAL7R38mLurcZLmfxh6R7fXrNd9ayQWg_KFRFFRd71tS3SzY/exec";

    private static readonly HttpClient client = new();

    public static async Task<List<Student>> GetStudents()
    {
        try
        {
            var json = await client.GetStringAsync(
                $"{ScriptUrl}?action=getStudents");

            var list =
                JsonConvert.DeserializeObject<List<Student>>(json) ?? new();

            foreach (var s in list)
                s.IsPresent = true;

            return list;
        }
        catch
        {
            return new();
        }
    }

    public static async Task<List<AttendanceRecord>> GetMyAttendance(string rollNo)
    {
        try
        {
            var json = await client.GetStringAsync(
                $"{ScriptUrl}?action=getAttendance&rollNo={rollNo}");

            return JsonConvert.DeserializeObject<List<AttendanceRecord>>(json) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public static async Task<string> UploadAttendance(
        List<Student> students,
        DateTime date)
    {
        var payload = students.Select(s => new
        {
            rollNo = s.RollNo,
            status = s.IsPresent ? "Present" : "Absent",
            date = date.ToString("yyyy-MM-dd")
        });

        var json = JsonConvert.SerializeObject(payload);

        var res = await client.PostAsync(
            ScriptUrl,
            new StringContent(json, Encoding.UTF8, "application/json"));

        var result = await res.Content.ReadAsStringAsync();

        return result.Contains("LOCKED") ? "LOCKED" : "SUCCESS";
    }
}
