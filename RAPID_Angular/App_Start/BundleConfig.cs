using RAPID_Angular.Helper;
using System.IO;
using System.Web;
using System.Web.Hosting;
using System.Web.Optimization;
using System.Diagnostics;
using System.Configuration;
using System.Collections.Generic;

namespace RAPID_Angular
{
    public partial class BundleConfig
    {
        // 2.1.3.0 (2021-7-13)
        // 2.2.1.0 (2021-10-20)    AppScan Fix
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            // CSS
            //bundles.Add(new StyleBundle("~/Content/css")
            //                .Include("~/Content/bootstrap.min.css")
            //                .Include("~/Content/font-awesome.min.css")
            //                .Include("~/Content/contact_module.min.css")
            //                .Include("~/Content/wijmo.min.css")
            //                .Include("~/Content/rapid.min.css")
            //                .Include("~/Content/app.min.css")
            //                .Include("~/Content/angucomplete-alt.min.css")
            //                .Include("~/Content/pretty-checkbox.min.css"));

            //bundles.Add(new StyleBundle("~/Content/css")
            //                .Include("~/Content/bootstrap.min.css", new CssRewriteUrlTransform())
            //                .Include("~/Content/font-awesome.min.css", new CssRewriteUrlTransform())
            //                .Include("~/Content/contact_module.min.css", new CssRewriteUrlTransform())
            //                .Include("~/Content/wijmo.min.css", new CssRewriteUrlTransform())
            //                .Include("~/Content/rapid.min.css", new CssRewriteUrlTransform())
            //                .Include("~/Content/app.min.css", new CssRewriteUrlTransform())
            //                .Include("~/Content/angucomplete-alt.min.css", new CssRewriteUrlTransform())
            //                .Include("~/Content/pretty-checkbox.min.css", new CssRewriteUrlTransform()));

            // Misc
            bundles.Add(new ScriptBundle("~/Scripts/misc.js")
                               .Include("~/Scripts/ng-file-upload.min.js")
                               .Include("~/Scripts/angular-ui/ui-bootstrap-tpls.min.js")
                               .Include("~/Scripts/mg/packages/angular-ui/mask.min.js")
                               .Include("~/Scripts/datalist-polyfill.js")
                               .Include("~/Scripts/ng-currency.js")
                               .Include("~/Scripts/jquery-resizable.js")
                               .Include("~/Scripts/loadingoverlay.min.js")
            );

            // Wijmo 5
            bundles.Add(new ScriptBundle("~/Scripts/wijmo.js")
                                .Include("~/scripts/vendor/wijmo.js")
                                .Include("~/scripts/vendor/wijmo.grid.min.js")
                                .Include("~/scripts/vendor/wijmo.input.min.js")
                                .Include("~/scripts/vendor/wijmo.nav.min.js")
                                .Include("~/scripts/vendor/wijmo.angular.min.js")
                                );

            // AngularJS Script
            //bundles.Add(new ScriptBundle("~/Scripts/angularjs")
            //        .Include("~/Scripts/angular.js")
            //        .Include("~/Scripts/angular-animate.js")
            //        .Include("~/Scripts/angular-sanitize.js"));

            // aes
            bundles.Add(new ScriptBundle("~/Scripts/aes.js")
                  .Include("~/Scripts/aes.js"));

            // pdfviewer
            bundles.Add(new ScriptBundle("~/Scripts/pdfviewer.js")
                .Include("~/Scripts/pdfviewer/viewer.js")
             );

            // JQUERY
            bundles.Add(new ScriptBundle("~/Scripts/jquery.js")
                  .Include("~/Scripts/jquery-3.7.1.js"));           // WC 2024-6-28 jquery 3.6.0 => 3.7.1

            // Bootstrap
            bundles.Add(new ScriptBundle("~/Scripts/bootstrap.js")
                 .Include("~/Scripts/bootstrap.js"));

            // SignalR
            bundles.Add(new ScriptBundle("~/Scripts/signalr.js")
                .Include("~/Scripts/jquery.signalR-2.4.3.js")         // WC 2024-6-28 signalR 2.4.2 => 2.4.3
                .Include("~/Scripts/signalr_hub.js")
            );

            // AngularJS Custom Directive
            bundles.Add(new ScriptBundle("~/Scripts/angularjs_dctv.js").Include("~/Scripts/directives/*.js"));

            // AngularJS Services
            bundles.Add(new ScriptBundle("~/Scripts/angularjs_services.js").Include("~/Scripts/services/*.js"));

            // AngularJS appCtrlHome Controller
            bundles.Add(new ScriptBundle("~/Scripts/angularjs_home.js").Include("~/Scripts/controllers/appCtrlHome.js"));


            // AngularJS Controller Bundle per subfolder
            var angularJS_subfolder = ConfigurationManager.AppSettings["customize_angularjs_subfolder"];

            var ctrl_folders = new List<string>();  // 2.1.5.0 (2021-9-15)
            var folders = Directory.GetDirectories(string.Format("{0}/Scripts/controllers", HostingEnvironment.ApplicationPhysicalPath));
            foreach (string f in folders) {
                var dir = new DirectoryInfo(f);
                ctrl_folders.Add(dir.Name);         // 2.1.5.0 (2021-9-15)
                string include_js = string.Format("~/Scripts/controllers/{0}/*.js", dir.Name);
                string bundle_path = string.Format("~/Scripts/angularjs_{0}.js", dir.Name.ToLower());
                var script_bundle = new ScriptBundle(bundle_path).Include(include_js);

                // Include Script from ~/Scripts/controllers/Customize/{0}/{1}
                if (!string.IsNullOrWhiteSpace(angularJS_subfolder)) {
                    try {
                        // If Customize Subfolder Exists,
                        if(Directory.Exists(string.Format("{0}/Scripts/controllers/Customize/{1}/{2}",
                                       HostingEnvironment.ApplicationPhysicalPath, angularJS_subfolder, dir.Name))){
                            string include_js_custom = string.Format("~/Scripts/controllers/Customize/{0}/{1}/*.js", angularJS_subfolder, dir.Name);
                            script_bundle.Include(include_js_custom);
                        }
                    }
                    catch {

                    }
                  
                }

                bundles.Add(script_bundle);
            }

            // 2.1.5.0 (2021-9-15)
            var custom_folders = Directory.GetDirectories(string.Format("{0}/Scripts/controllers/Customize/{1}", HostingEnvironment.ApplicationPhysicalPath, angularJS_subfolder));
            foreach(string sf in custom_folders) {
                try {
                    var dir = new DirectoryInfo(sf);
                    if (dir != null) {
                        if (!ctrl_folders.Contains(dir.Name)) {
                            string include_js = string.Format("~/Scripts/controllers/Customize/{0}/{1}/*.js", angularJS_subfolder, dir.Name);
                            string bundle_path = string.Format("~/Scripts/angularjs_{0}.js", dir.Name.ToLower());
                            var script_bundle = new ScriptBundle(bundle_path).Include(include_js);
                            bundles.Add(script_bundle);
                        }
                    }
                } catch {

                }
               
            }


            // ---------------------------------------------------------------------------
            // Additional Script Bundles
            // 2.1.1.0 (2020-9-15)
            Customize_RegisterBundles(bundles);

#if DEBUG
            BundleTable.EnableOptimizations = false;
#else
            BundleTable.EnableOptimizations = true;
#endif

        }

        // 2.1.1.0 (2020-9-15)
        static partial void Customize_RegisterBundles(BundleCollection bundles);

    }
    
}
