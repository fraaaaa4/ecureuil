using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Ecureuil
{
    public partial class DependencySelectForm : Form
    {
        private List<string> _rawDependencies;

        public DependencySelectForm(string appName, List<string> rawDependencies, bool[] preChecked, string[] labels)
        {
            InitializeComponent();
            _rawDependencies = rawDependencies ?? new List<string>();

            this.Text = "Select Dependencies - " + (appName ?? "Application");
            this.lblInfo.Text = "Select the dependencies to install for " + (appName ?? "this application") + ":";

            for (int i = 0; i < _rawDependencies.Count; i++)
            {
                string label = (labels != null && i < labels.Length) ? labels[i] : _rawDependencies[i];
                bool isChecked = (preChecked != null && i < preChecked.Length) ? preChecked[i] : true;
                this.clbDependencies.Items.Add(label, isChecked);
            }
        }

        public List<string> GetSelectedDependencies()
        {
            List<string> selected = new List<string>();
            for (int i = 0; i < _rawDependencies.Count; i++)
            {
                if (this.clbDependencies.GetItemChecked(i))
                {
                    selected.Add(_rawDependencies[i]);
                }
            }
            return selected;
        }
    }
}
