namespace Gideon.Automation.Model.Common.Extensions;

public static class EnumExtensions
{
  public static T ToEnum<T>(this string value, bool ignoreCase = true)
  {
    var enumType = typeof(T);
    if (!enumType.IsEnum)
    {
      throw new ArgumentException("T must be an enumerated type");
    }

    foreach (var field in enumType.GetFields())
    {
      var enumMemberAttribute = (EnumMemberAttribute[])field.GetCustomAttributes(typeof(EnumMemberAttribute), false);
      if (enumMemberAttribute.Length > 0 && enumMemberAttribute[0].Value == value)
      {
        return (T)field.GetValue(null);
      }
    }

    // If not found by EnumMember value, attempt parsing by enum member name
    return (T)Enum.Parse(enumType, value, ignoreCase);
  }

  public static string GetEnumMemberValue<T>(T value)
    where T : struct, IConvertible
  {
    return typeof(T)
      .GetTypeInfo()
      .DeclaredMembers
      .SingleOrDefault(x => x.Name == value.ToString(CultureInfo.InvariantCulture))
      ?.GetCustomAttribute<EnumMemberAttribute>(false)
      ?.Value;
  }

  public static string[] GetEnumMemberValues<T>(params T[] members)
    where T : struct, IConvertible
  {
    return members.Select(GetEnumMemberValue).ToArray();
  }

  public static T[] ToEnumArray<T>(
    params string[] values)
  {
    return values.Select(value => value.ToEnum<T>())
      .ToArray();
  }

  private static T ToEnumByValue<T>(
    this string str)
  {
    var enumType = typeof(T);
    foreach (string name in Enum.GetNames(enumType))
    {
      var enumMemberAttribute = ((EnumMemberAttribute[])enumType.GetField(name)!
        .GetCustomAttributes(typeof(EnumMemberAttribute), true)).Single();

      if (enumMemberAttribute.Value == str)
      {
        return (T)Enum.Parse(enumType, name);
      }
    }

    return default;
  }

  public static T[] ToEnums<T>(
    this string[] values)
  {
    return values.Select(i => i.ToEnumByValue<T>()).ToArray();
  }
}
