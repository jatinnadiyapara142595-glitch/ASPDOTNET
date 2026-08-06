using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Configuration;

namespace WebConfigDemo
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var rows = new List<AppSettingRow>();
            foreach (string key in ConfigurationManager.AppSettings.AllKeys)
            {
                rows.Add(new AppSettingRow { Key = key, Value = ConfigurationManager.AppSettings[key] });
            }
            gvAppSettings.DataSource = rows;
            gvAppSettings.DataBind();

            var connSettings = ConfigurationManager.ConnectionStrings["MarksheetDB"];
            lblConnStr.Text = connSettings != null
                ? "Name: " + connSettings.Name + " | Provider: " + connSettings.ProviderName
                : "Not found.";

            CompilationSection compilation =
                (CompilationSection)WebConfigurationManager.GetSection("system.web/compilation");
            lblCompilation.Text = "debug=" + compilation.Debug + ", targetFramework=" + compilation.TargetFramework;

            CustomErrorsSection customErrors =
                (CustomErrorsSection)WebConfigurationManager.GetSection("system.web/customErrors");
            lblCustomErrors.Text = "mode=" + customErrors.Mode + ", defaultRedirect=" + customErrors.DefaultRedirect;

            SessionStateSection sessionState =
                (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
            lblSessionState.Text = "mode=" + sessionState.Mode + ", timeout=" + sessionState.Timeout + " min";
        }

        private class AppSettingRow
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }
    }
}
