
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
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;

        // Menu model
        private sealed class MenuItem
        {
            public int Id { get; set; }

            // Top-level ParentMenu ID
            public int TopParentId { get; set; }

            // Immediate parent ChildMenu ID
            public int? ParentChildId { get; set; }

            public string Name { get; set; }

            public string Url { get; set; }

            public List<MenuItem> Children { get; set; } =
                new List<MenuItem>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Bind menu on every request.
            // Menu expansion state is maintained in browser sessionStorage.
            BindMenu();
        }

        // -------------------------------------------------------
        // BIND MENU
        // -------------------------------------------------------

        private void BindMenu()
        {
            List<MenuItem> roots = LoadMenu();

            var html = new StringBuilder();

            foreach (MenuItem root in roots)
            {
                string rootId = "P_" + root.Id;

                bool hasChildren = root.Children.Count > 0;

                AppendMenuLink(
                    html,
                    root.Name,
                    root.Url,
                    rootId,
                    hasChildren ? PanelId(rootId) : null,
                    hasChildren,
                    0
                );

                if (hasChildren)
                {
                    html.Append("<div class=\"menu-children\" id=\"")
                        .Append(PanelId(rootId))
                        .Append("\">");

                    RenderChildren(
                        root.Children,
                        html,
                        1
                    );

                    html.Append("</div>");
                }
            }

            litMenu.Text = html.ToString();
        }

        // -------------------------------------------------------
        // RECURSIVE CHILD MENU RENDERING
        // -------------------------------------------------------

        private void RenderChildren(
            List<MenuItem> items,
            StringBuilder html,
            int depth)
        {
            foreach (MenuItem item in items)
            {
                string menuId = "C_" + item.Id;

                bool hasChildren = item.Children.Count > 0;

                AppendMenuLink(
                    html,
                    item.Name,
                    item.Url,
                    menuId,
                    hasChildren ? PanelId(menuId) : null,
                    hasChildren,
                    depth
                );

                if (hasChildren)
                {
                    html.Append("<div class=\"menu-children\" id=\"")
                        .Append(PanelId(menuId))
                        .Append("\">");

                    RenderChildren(
                        item.Children,
                        html,
                        depth + 1
                    );

                    html.Append("</div>");
                }
            }
        }

        // -------------------------------------------------------
        // GENERATE MENU LINK
        // -------------------------------------------------------

        private static void AppendMenuLink(
            StringBuilder html,
            string name,
            string url,
            string menuId,
            string targetPanel,
            bool hasChildren,
            int depth)
        {
            string safeName =
                HttpUtility.HtmlEncode(name ?? String.Empty);

            string safeMenuId =
                HttpUtility.HtmlAttributeEncode(menuId);

            string indent = depth == 0
                ? String.Empty
                : " style=\"padding-left:" +
                  (12 + depth * 12) + "px\"";

            html.Append("<a class=\"menu-link\"")
                .Append(indent)
                .Append(" data-menu-id=\"")
                .Append(safeMenuId)
                .Append("\"");

            if (hasChildren)
            {
                html.Append(" href=\"#\" data-target-panel=\"")
                    .Append(HttpUtility.HtmlAttributeEncode(targetPanel))
                    .Append("\" aria-expanded=\"false\"");
            }
            else
            {
                string safeUrl = ResolveUrlValueStatic(url);

                html.Append(" href=\"")
                    .Append(HttpUtility.HtmlAttributeEncode(safeUrl))
                    .Append("\"");
            }

            html.Append("><span>")
                .Append(safeName)
                .Append("</span>");

            if (hasChildren)
            {
                html.Append(
                    "<span class=\"menu-chevron\">&#9662;</span>"
                );
            }

            html.Append("</a>");
        }

        // -------------------------------------------------------
        // RESOLVE URL
        // -------------------------------------------------------

        private static string ResolveUrlValueStatic(string url)
        {
            if (String.IsNullOrWhiteSpace(url) || url == "#")
                return "#";

            // External URLs
            if (url.StartsWith(
                    "http://",
                    StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith(
                    "https://",
                    StringComparison.OrdinalIgnoreCase))
            {
                return url;
            }

            // Application-relative URLs
            if (url.StartsWith("~/", StringComparison.Ordinal))
            {
                return VirtualPathUtility.ToAbsolute(url);
            }

            // Root-relative URLs
            if (url.StartsWith("/", StringComparison.Ordinal))
            {
                return url;
            }

            // Ordinary page names
            return VirtualPathUtility.ToAbsolute(
                "~/" + url.TrimStart('/')
            );
        }

        // -------------------------------------------------------
        // PANEL ID
        // -------------------------------------------------------

        private static string PanelId(string menuId)
        {
            return "panel_" + menuId;
        }

        // -------------------------------------------------------
        // LOAD MENU FROM SQL SERVER
        // -------------------------------------------------------

        private List<MenuItem> LoadMenu()
        {
            var parents = new DataTable();

            var children = new DataTable();

            using (var connection =
                new SqlConnection(_connectionString))
            {
                connection.Open();

                // Load top-level parent menus
                using (var command = new SqlCommand(@"
                    SELECT
                        ParentID,
                        ParentName,
                        ParentURL
                    FROM dbo.ParentMenu
                    WHERE IsActive = 1
                    ORDER BY DisplayOrder, ParentID;
                ", connection))
                using (var adapter =
                    new SqlDataAdapter(command))
                {
                    adapter.Fill(parents);
                }

                // Load all active child menus
                using (var command = new SqlCommand(@"
                    SELECT
                        ChildID,
                        ParentID,
                        ParentChildID,
                        ChildName,
                        ChildURL
                    FROM dbo.ChildMenu
                    WHERE IsActive = 1
                    ORDER BY DisplayOrder, ChildID;
                ", connection))
                using (var adapter =
                    new SqlDataAdapter(command))
                {
                    adapter.Fill(children);
                }
            }

            // Convert DataTable rows to MenuItem objects.
            // Does not use DataTable.AsEnumerable().
            var allChildren = children.Rows
                .Cast<DataRow>()
                .Select(row => new MenuItem
                {
                    Id = Convert.ToInt32(row["ChildID"]),

                    TopParentId =
                        Convert.ToInt32(row["ParentID"]),

                    ParentChildId =
                        row["ParentChildID"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(
                                row["ParentChildID"]
                              ),

                    Name =
                        Convert.ToString(row["ChildName"]),

                    Url =
                        row["ChildURL"] == DBNull.Value
                            ? "#"
                            : Convert.ToString(row["ChildURL"])

                })
                .ToList();

            var roots = new List<MenuItem>();

            // Build top-level parent menus
            foreach (DataRow row in parents.Rows)
            {
                int parentId =
                    Convert.ToInt32(row["ParentID"]);

                var root = new MenuItem
                {
                    Id = parentId,

                    TopParentId = parentId,

                    ParentChildId = null,

                    Name =
                        Convert.ToString(row["ParentName"]),

                    Url =
                        row["ParentURL"] == DBNull.Value
                            ? "#"
                            : Convert.ToString(row["ParentURL"])
                };

                // Get first-level children
                root.Children = allChildren
                    .Where(x =>
                        x.TopParentId == parentId &&
                        x.ParentChildId == null)
                    .ToList();

                // Build remaining hierarchy recursively
                BuildChildren(
                    root.Children,
                    allChildren
                );

                roots.Add(root);
            }

            return roots;
        }

        // -------------------------------------------------------
        // RECURSIVE CHILD BUILDING
        // -------------------------------------------------------

        private static void BuildChildren(
            List<MenuItem> nodes,
            List<MenuItem> allChildren)
        {
            foreach (MenuItem node in nodes)
            {
                node.Children = allChildren
                    .Where(x =>
                        x.TopParentId == node.TopParentId &&
                        x.ParentChildId == node.Id)
                    .ToList();

                BuildChildren(
                    node.Children,
                    allChildren
                );
            }
        }
    }
}
