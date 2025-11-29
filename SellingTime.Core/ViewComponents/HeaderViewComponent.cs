using Microsoft.AspNetCore.Mvc;
using SellingTime.Core.Helpers;
using SellingTime.Core.ViewModels;
using Umbraco.Cms.Web.Common;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;

namespace SellingTime.Core.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        private readonly ISiteContextHelper _siteContextHelper;

        public HeaderViewComponent(ISiteContextHelper siteContextHelper)
        {
            _siteContextHelper = siteContextHelper;
        }

        public IViewComponentResult Invoke()
        {
            var siteSettings = _siteContextHelper.GetSiteSettings();
            var header = _siteContextHelper.GetHeader();

            if (siteSettings == null || header == null)
                return Content("Header / SiteSettings not configured");

            var vm = new HeaderViewModel(siteSettings, header);
            return View("Header", vm);
        }
    }
}
