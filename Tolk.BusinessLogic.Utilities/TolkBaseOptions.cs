namespace Tolk.BusinessLogic.Utilities
{
    public class TolkBaseOptions
    {
        public int MonthsToApproveComplaints { get; set; }
        public Environment Env { get; set; } = new Environment { Name = string.Empty, Background = "background: #6B2879", Foreground = "color: white" };
        public TellusApi Tellus { get; set; }
        public SupportSettings Support { get; set; }
        public SmtpSettings Smtp { get; set; }
        public StatusCheckerSettings StatusChecker { get; set; }
        public ExternalLinksSettings ExternalLinks { get; set; }
        public bool AllowDeclineExtraInterpreterOnRequestGroups { get; set; } = false;
        public bool RoundPriceDecimals { get; set; } = true;
        public bool EnableSetLatestAnswerTimeForCustomer { get; set; } = false;
        public bool EnableCustomerApi { get; set; } = false;
        public string ExcludedNotificationTypesForCustomer { get; set; } = string.Empty;
    }
}
