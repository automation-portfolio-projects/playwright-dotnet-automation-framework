namespace Gideon.Automation.Model.Common.Configuration.Report;

public interface IReportSentFlag
{
  public bool IsReportSent { get; set; }
}

public class ReportSentFlag : IReportSentFlag
{
  public bool IsReportSent { get; set; }
}
