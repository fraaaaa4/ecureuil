using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Ecureuil.Core.Services;
using Ecureuil.Properties;
using Ecureuil.Core.Models;

namespace Ecureuil
{
    public static class DependencyHelper
    {
        public static bool Select(IWin32Window owner, AppModel app, InstallerService installerService, out List<string> selectedDependencies)
        {
            selectedDependencies = null;

            if (app == null || app.dependencies == null || app.dependencies.Count == 0)
            {
                return true;
            }

            List<string> validDeps = new List<string>();
            for (int i = 0; i < app.dependencies.Count; i++)
            {
                string raw = app.dependencies[i];
                if (!string.IsNullOrEmpty(raw))
                {
                    validDeps.Add(raw);
                }
            }

            if (validDeps.Count == 0)
            {
                return true;
            }

            InstallationRegistry registry = installerService != null ? installerService.Registry : null;
            string defaultBase = installerService != null
                ? installerService.DefaultInstallPath
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "EcureuilApps");
            string mainAppTargetFolder = !string.IsNullOrEmpty(app.id) ? Path.Combine(defaultBase, app.id) : defaultBase;

            string[] labels = new string[validDeps.Count];
            bool[] preChecked = new bool[validDeps.Count];
            for (int i = 0; i < validDeps.Count; i++)
            {
                string raw = validDeps[i];
                DependencySpec spec = DependencySpec.Parse(raw);
                bool alreadyInstalled = spec != null && IsInstalled(spec, registry, mainAppTargetFolder);
                labels[i] = raw + (alreadyInstalled ? " (already installed)" : "");
                preChecked[i] = !alreadyInstalled;
            }

            using (DependencySelectForm dlg = new DependencySelectForm(app.name, validDeps, preChecked, labels))
            {
                if (dlg.ShowDialog(owner) != DialogResult.OK)
                {
                    return false;
                }

                selectedDependencies = dlg.GetSelectedDependencies();
                return true;
            }
        }

        public static bool IsInstalled(DependencySpec spec, InstallationRegistry registry, string mainAppTargetFolder)
        {
            if (spec == null) return false;

            if (spec.Action == DependencyAction.Copy && !string.IsNullOrEmpty(mainAppTargetFolder) && !string.IsNullOrEmpty(spec.Target))
            {
                string fileName = Path.GetFileName(spec.Target);
                if (!string.IsNullOrEmpty(fileName) && File.Exists(Path.Combine(mainAppTargetFolder, fileName)))
                {
                    return true;
                }
            }
            else if (spec.Action == DependencyAction.CopySystem && !string.IsNullOrEmpty(spec.Target))
            {
                string fileName = Path.GetFileName(spec.Target);
                string sysDir = Environment.SystemDirectory;
                if (!string.IsNullOrEmpty(fileName) && !string.IsNullOrEmpty(sysDir) && File.Exists(Path.Combine(sysDir, fileName)))
                {
                    return true;
                }
            }

            if (registry != null)
            {
                if (spec.IsEcureuil && !string.IsNullOrEmpty(spec.AppId))
                {
                    return registry.IsInstalled(spec.AppId);
                }
                if (!string.IsNullOrEmpty(spec.HttpUrl))
                {
                    return registry.IsInstalled(StableId(spec.HttpUrl));
                }
            }

            return false;
        }

        public static string StableId(string url)
        {
            if (string.IsNullOrEmpty(url)) return string.Empty;

            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(url.Trim().ToLowerInvariant());
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new StringBuilder("dep_");
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
