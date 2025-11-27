using Umbraco.Cms.Web.Common.PublishedModels;

namespace SellingTime.Core.ViewModels
{
    public class HeaderViewModel
    {
        public SiteSettings SiteSettings { get; }
        public Header Header { get; }

        public HeaderViewModel(SiteSettings siteSettings, Header header)
        {
            SiteSettings = siteSettings;
            Header = header;
        }
    }
}
