namespace SAD_Character_Creator
{
    public partial class frmMain : Form
    {
        private readonly Loader loader = new();

        public frmMain()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                loader.LoadAll();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to load data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lbxCources.DisplayMember = nameof(Cource.Name);
            lbxCources.DataSource = loader.Cources.Values.ToList();
            lbxCources.DoubleClick += LbxCources_DoubleClick;
        }

        private void LbxCources_DoubleClick(object? sender, EventArgs e)
        {
            if (lbxCources.SelectedItem is not Cource cource)
            {
                return;
            }

            using EditCource form = new(cource, loader.Cources, loader.Attributes, loader.Perqs);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                SaveCources();
                RefreshCources(cource);
            }
        }

        private void btnAddCource_Click(object? sender, EventArgs e)
        {
            Cource cource = new()
            {
                Id = loader.Cources.Count == 0 ? 1 : loader.Cources.Keys.Max() + 1,
                Name = "New cource"
            };

            using EditCource form = new(cource, loader.Cources, loader.Attributes, loader.Perqs);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            loader.Cources.Add(cource.Id, cource);
            SaveCources();
            RefreshCources(cource);
        }

        private void btnRemoveCource_Click(object? sender, EventArgs e)
        {
            if (lbxCources.SelectedItem is not Cource cource)
            {
                return;
            }

            List<Cource> dependents = loader.Cources.Values
                .Where(c => c.Prerequisites.Any(p => p.RequiredCourceIds.Contains(cource.Id)))
                .ToList();

            string message = $"Remove '{cource.Name}'?";
            if (dependents.Count > 0)
            {
                message += $"{Environment.NewLine}{Environment.NewLine}It will also be removed as a prerequisite from:{Environment.NewLine}"
                    + string.Join(Environment.NewLine, dependents.Select(c => " - " + c.Name));
            }

            if (MessageBox.Show(this, message, "Remove cource", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            foreach (Cource dependent in dependents)
            {
                foreach (Prerequisite prerequisite in dependent.Prerequisites)
                {
                    prerequisite.RequiredCourceIds.Remove(cource.Id);
                }
                // An alternative with no remaining requirements would make the Cource freely available, so drop it
                dependent.Prerequisites.RemoveAll(p => p.RequiredCourceIds.Count == 0);
            }

            loader.Cources.Remove(cource.Id);
            SaveCources();
            RefreshCources(null);
        }

        private void SaveCources()
        {
            try
            {
                loader.SaveCources();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to save data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshCources(Cource? select)
        {
            lbxCources.DataSource = loader.Cources.Values.ToList();
            if (select is not null)
            {
                lbxCources.SelectedItem = select;
            }
        }
    }
}
