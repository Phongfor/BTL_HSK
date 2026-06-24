using System;
using System.Linq;
using System.Data;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace QuanLyLichHoc.GUI
{
    public static class CrystalReportService
    {
        public static void ShowReport(string reportPath, DataTable data, string title)
        {
            if (!File.Exists(reportPath))
            {
                string sourceReportsFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\Reports"));
                throw new FileNotFoundException(
                    "Chua co file Crystal Report:\n" + reportPath
                    + "\n\nHay tao file .rpt dung ten trong thu muc:\n" + sourceReportsFolder
                    + "\n\nSau do build lai project. File .rpt se duoc copy sang bin\\Debug\\Reports.");
            }

            Type reportDocumentType = FindType("CrystalDecisions.CrystalReports.Engine", "CrystalDecisions.CrystalReports.Engine.ReportDocument");
            Type viewerType = FindType("CrystalDecisions.Windows.Forms", "CrystalDecisions.Windows.Forms.CrystalReportViewer");

            if (reportDocumentType == null || viewerType == null)
            {
                throw new InvalidOperationException(
                    "Khong tim thay Crystal Reports runtime/assembly.\n\n"
                    + "Can cai SAP Crystal Reports runtime va Crystal Reports for Visual Studio.\n"
                    + "Neu da cai, hay kiem tra project da co reference CrystalDecisions.Windows.Forms va CrystalDecisions.CrystalReports.Engine.");
            }

            object reportDocument = Activator.CreateInstance(reportDocumentType);
            reportDocumentType.GetMethod("Load", new[] { typeof(string) }).Invoke(reportDocument, new object[] { reportPath });

            MethodInfo setDataSourceMethod = reportDocumentType
                .GetMethods()
                .FirstOrDefault(m => m.Name == "SetDataSource"
                    && m.GetParameters().Length == 1
                    && m.GetParameters()[0].ParameterType == typeof(DataTable));
            if (setDataSourceMethod == null)
            {
                throw new InvalidOperationException("Khong tim thay ham SetDataSource(DataTable) cua Crystal Report.");
            }

            setDataSourceMethod.Invoke(reportDocument, new object[] { data });

            Control viewer = (Control)Activator.CreateInstance(viewerType);
            viewer.Dock = DockStyle.Fill;
            PropertyInfo reportSourceProperty = viewerType.GetProperty("ReportSource");
            reportSourceProperty.SetValue(viewer, reportDocument, null);

            Form form = new Form();
            form.Text = title;
            form.WindowState = FormWindowState.Maximized;
            form.Controls.Add(viewer);
            form.FormClosed += delegate
            {
                MethodInfo closeMethod = reportDocumentType.GetMethod("Close");
                MethodInfo disposeMethod = reportDocumentType.GetMethod("Dispose");
                if (closeMethod != null) closeMethod.Invoke(reportDocument, null);
                if (disposeMethod != null) disposeMethod.Invoke(reportDocument, null);
            };
            form.ShowDialog();
        }

        private static Type FindType(string assemblyName, string typeName)
        {
            foreach (Assembly loadedAssembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type loadedType = loadedAssembly.GetType(typeName, false);
                if (loadedType != null)
                {
                    return loadedType;
                }
            }

            try
            {
                Assembly assembly = Assembly.Load(assemblyName);
                return assembly.GetType(typeName, false);
            }
            catch
            {
                return null;
            }
        }
    }
}
