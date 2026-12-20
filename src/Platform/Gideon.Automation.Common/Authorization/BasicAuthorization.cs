using Newtonsoft.Json;

namespace Gideon.Automation.Model.Common.Authorization;

public interface IHaveBasicCredentials
{
  public BasicCredentials Credentials { get; set; }
}

public class BasicCredentials
{
  [JsonProperty("username")]
  public string UserName { get; set; }

  [JsonProperty("password")]
  public string Password { get; set; }
}

public interface IHaveEnvironmentTag
{
  string EnvironmentTag { get; set; }
}
