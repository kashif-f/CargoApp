using System.Web;
using System.Web.Optimization;

namespace swift
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquerybootstarp").Include(
                        "~/Scripts/jquery.js",
                         "~/Scripts/bootstrap.min.js"
                        ));

            bundles.Add(new ScriptBundle("~/bundles/datepicker3").Include(
                        "~/Scripts/bootstrap-datepicker.js"));

            
            bundles.Add(new ScriptBundle("~/bundles/theme").Include(
                        "~/Scripts/wow.min.js"
                        ));

            bundles.Add(new StyleBundle("~/Content/datepiecker3").Include(
                "~/Content/datepicekr3.css"));

            bundles.Add(new StyleBundle("~/Content/halfslider").Include(
                "~/Content/half-slider.css"));

            bundles.Add(new StyleBundle("~/Content/mastercsss").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/font-awesome.css",
                      "~/Content/font-awesome.min.css",
                      "~/Content/style.css",
                      "~/Content/animate.css")
                      );
            bundles.Add(new StyleBundle("~/Content/admincss").Include(
                      "~/Content/bootstrap2.css",
                      "~/Content/font-awesome.css",
                      "~/Content/AdminLTE.css",
                      "~/Content/skins/skin-black.css",
                      "~/Content/StarRating/theme.css",
                      "~/Content/StarRating/star-rating.css")
                      );
            bundles.Add(new ScriptBundle("~/bundle/adminjs").Include(
                        "~/Scripts/jquery-2.2.3.min.js",
                          "~/Scripts/bootstrap2.js",
                          "~/Scripts/adminlte.js",
                          "~/Scripts/app.js",
                          "~/Scripts/StarRating/star-rating.js",
                          "~/Scripts/StarRating/locales/ar.js",
                          "~/Scripts/StarRating/theme.js")
                       ); 

        }
    }
}
