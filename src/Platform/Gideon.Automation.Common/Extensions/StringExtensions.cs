using System.Text;

namespace Gideon.Automation.Model.Common.Extensions;

public static class StringExtensions
{
  public static string WithArguments(
    this string initialString,
    params object[] args)
  {
    return string.Format(initialString, args);
  }

  public static string Encode(
    this string value)
  {
    return Encoding.UTF8.GetString(Convert.FromBase64String(value));
  }
}
