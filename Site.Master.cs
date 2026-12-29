using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;

namespace TabIsolatedWebFormsMenu
{
    public partial class SiteMaster : MasterPage
    {
        private string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["DBConnection"];
                if (settings == null || String.IsNullOrWhiteSpace(settings.ConnectionString))
                    throw new ConfigurationErrorsException("Connection string 'DBConnection' was not found in Web.config.");
                return settings.ConnectionString;
            }
        }

        private sealed class MenuItem
        {
            public int Id { get; set; }
            public int TopParentId { get; set; }
            public int? ParentChildId { get; set; }
            public string Name { get; set; }
            public string Url { get; set; }
            public string IconCss { get; set; }
            public List<MenuItem> Children { get; set; } = new List<MenuItem>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BindMenu();
        }

        private void BindMenu()
        {
            List<MenuItem> roots = LoadMenu();
            var topHtml = new StringBuilder();
            var sideHtml = new StringBuilder();

            foreach (MenuItem root in roots)
            {
                string parentId = root.Id.ToString();
                string icon = String.IsNullOrWhiteSpace(root.IconCss) ? "bi-grid" : root.IconCss.Trim();
                topHtml.Append("<button type=\"button\" class=\"top-menu-item\" data-parent-id=\"")
                    .Append(HttpUtility.HtmlAttributeEncode(parentId))
                    .Append("\" title=\"").Append(HttpUtility.HtmlAttributeEncode(root.Name ?? String.Empty))
                    .Append("\" aria-label=\"").Append(HttpUtility.HtmlAttributeEncode(root.Name ?? String.Empty))
                    .Append("\" aria-pressed=\"false\"><i class=\"bi ")
                    .Append(HttpUtility.HtmlAttributeEncode(icon))
                    .Append("\" aria-hidden=\"true\"></i></button>");

                sideHtml.Append("<section class=\"parent-menu-group\" data-parent-id=\"")
                    .Append(HttpUtility.HtmlAttributeEncode(parentId)).Append("\">");
                if (root.Children.Count > 0)
                    RenderChildren(root.Children, sideHtml, parentId, 2);
                sideHtml.Append("</section>");
            }

            litTopMenu.Text = topHtml.ToString();
            litSideMenu.Text = sideHtml.ToString();
        }

        private void RenderChildren(List<MenuItem> items, StringBuilder html, string parentId, int level)
        {
            foreach (MenuItem item in items)
            {
                string menuId = "C_" + item.Id;
                bool hasChildren = item.Children != null && item.Children.Count > 0;
                string cssLevel = level == 2 ? "level-two" : "level-three";
                string safeName = HttpUtility.HtmlEncode(item.Name ?? String.Empty);
                string safeMenuId = HttpUtility.HtmlAttributeEncode(menuId);
                string safeParentId = HttpUtility.HtmlAttributeEncode(parentId);

                html.Append("<a class=\"side-link ").Append(cssLevel)
                    .Append("\" data-menu-id=\"").Append(safeMenuId)
                    .Append("\" data-parent-id=\"").Append(safeParentId).Append("\"");

                if (hasChildren)
                {
                    string target = PanelId(menuId);
                    html.Append(" href=\"#\" data-target-panel=\"")
                        .Append(HttpUtility.HtmlAttributeEncode(target))
                        .Append("\" aria-expanded=\"false\"");
                }
                else
                {
                    html.Append(" href=\"")
                        .Append(HttpUtility.HtmlAttributeEncode(ResolveUrlValue(item.Url)))
                        .Append("\"");
                }

                html.Append("><span class=\"side-link-label\">").Append(safeName).Append("</span>");
                if (hasChildren) html.Append("<i class=\"bi bi-chevron-right side-chevron\" aria-hidden=\"true\"></i>");
                html.Append("</a>");

                if (hasChildren)
                {
                    html.Append("<div class=\"menu-children\" id=\"")
                        .Append(HttpUtility.HtmlAttributeEncode(PanelId(menuId))).Append("\">");
                    RenderChildren(item.Children, html, parentId, level + 1);
                    html.Append("</div>");
                }
            }
        }

        private static string PanelId(string menuId)
        {
            return "panel_" + menuId;
        }

        private string ResolveUrlValue(string url)
        {
            if (String.IsNullOrWhiteSpace(url) || url == "#") return "#";
            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) return url;
            if (url.StartsWith("~/", StringComparison.Ordinal)) return ResolveUrl(url);
            if (url.StartsWith("/", StringComparison.Ordinal)) return url;
            return ResolveUrl("~/" + url.TrimStart('/'));
        }

        private List<MenuItem> LoadMenu()
        {
            var parents = new DataTable();
            var children = new DataTable();
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(@"
                    SELECT ParentID, ParentName, ParentURL, ParentIcon
                    FROM dbo.ParentMenu
                    WHERE IsActive = 1
                    ORDER BY DisplayOrder, ParentID;", connection))
                using (var adapter = new SqlDataAdapter(command)) adapter.Fill(parents);

                using (var command = new SqlCommand(@"
                    SELECT ChildID, ParentID, ParentChildID, ChildName, ChildURL
                    FROM dbo.ChildMenu
                    WHERE IsActive = 1
                    ORDER BY DisplayOrder, ChildID;", connection))
                using (var adapter = new SqlDataAdapter(command)) adapter.Fill(children);
            }

            var allChildren = children.Rows.Cast<DataRow>().Select(row => new MenuItem
            {
                Id = Convert.ToInt32(row["ChildID"]),
                TopParentId = Convert.ToInt32(row["ParentID"]),
                ParentChildId = row["ParentChildID"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["ParentChildID"]),
                Name = Convert.ToString(row["ChildName"]),
                Url = row["ChildURL"] == DBNull.Value ? "#" : Convert.ToString(row["ChildURL"])
            }).ToList();

            var roots = new List<MenuItem>();
            foreach (DataRow row in parents.Rows)
            {
                int parentId = Convert.ToInt32(row["ParentID"]);
                var root = new MenuItem
                {
                    Id = parentId,
                    TopParentId = parentId,
                    Name = Convert.ToString(row["ParentName"]),
                    Url = row["ParentURL"] == DBNull.Value ? "#" : Convert.ToString(row["ParentURL"]),
                    IconCss = row["ParentIcon"] == DBNull.Value ? "bi-grid" : Convert.ToString(row["ParentIcon"])
                };
                root.Children = allChildren.Where(x => x.TopParentId == parentId && x.ParentChildId == null).ToList();
                BuildChildren(root.Children, allChildren);
                roots.Add(root);
            }
            return roots;
        }

        private static void BuildChildren(List<MenuItem> nodes, List<MenuItem> allChildren)
        {
            foreach (MenuItem node in nodes)
            {
                node.Children = allChildren.Where(x => x.TopParentId == node.TopParentId && x.ParentChildId == node.Id).ToList();
                BuildChildren(node.Children, allChildren);
            }
        }
    }
}
