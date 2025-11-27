using Microsoft.AspNetCore.Mvc;
using SellingTime.Core.ViewModels;
using Umbraco.Cms.Web.Common;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;

namespace SellingTime.Core.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        private readonly UmbracoHelper _umbracoHelper;

        public HeaderViewComponent(UmbracoHelper umbracoHelper)
        {
            _umbracoHelper = umbracoHelper;
        }

        public IViewComponentResult Invoke()
        {

            var root = _umbracoHelper.ContentAtRoot()?.FirstOrDefault();
            if (root == null)
                return Content("No root content");

            var siteSettings = root.DescendantOfType(SiteSettings.ModelTypeAlias) as SiteSettings;
            var header = siteSettings?.ChildrenOfType(Header.ModelTypeAlias).FirstOrDefault() as Header;

            if (siteSettings == null || header == null)
                return Content("Header / SiteSettings not configured");

            var vm = new HeaderViewModel(siteSettings, header);

            return View("Header", vm); 
        }
    }
}
