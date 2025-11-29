using System;
using System.Collections.Generic;
using System.Text;
using Umbraco.Cms.Web.Common;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;

namespace SellingTime.Core.Helpers
{
    public interface ISiteContextHelper
    {
        Homepage GetHomepage();
        SiteSettings GetSiteSettings();
        Footer GetFooter();
        Header GetHeader();
    }

    public class SiteContextHelper : ISiteContextHelper
    {
        private readonly UmbracoHelper _umbracoHelper;

        public SiteContextHelper(UmbracoHelper umbracoHelper)
        {
            _umbracoHelper = umbracoHelper;
        }

        public Homepage GetHomepage()
        {
            var rootContent = _umbracoHelper.ContentAtRoot();
            if (rootContent == null || !rootContent.Any())
                return null;

            return rootContent.OfType<Homepage>().FirstOrDefault();
        }

        public SiteSettings GetSiteSettings()
        {
            var homepage = GetHomepage();
            if (homepage == null)
                return null;

            var siteSettings = homepage.Children<SiteSettings>().FirstOrDefault();
            return siteSettings; 
        }

        public Footer GetFooter()
        {
            var siteSettings = GetSiteSettings();
            if (siteSettings == null)
                return null;

            return siteSettings.Children<Footer>().FirstOrDefault();
        }

        public Header GetHeader()
        {
            var siteSettings = GetSiteSettings();
            if (siteSettings == null)
                return null;

            return siteSettings.ChildrenOfType(Header.ModelTypeAlias).FirstOrDefault() as Header;
        }
    }
}
