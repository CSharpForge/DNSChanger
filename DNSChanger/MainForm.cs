using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DNSChanger.Controls;
using DNSChanger.Dns;

namespace DNSChanger
{
    public partial class MainForm : Form
    {
        private readonly IDnsBackend backend;
        private readonly List<DnsProvider> providers;

        private IList<AdapterInfo> adapters = new List<AdapterInfo>();
        private bool busy;
        private bool loading;

        // A result (success or error) stays on screen until the person changes something.
        private bool showingResult;

        public MainForm()
            : this(new WindowsDnsBackend(), ProviderCatalog.Load(AppDomain.CurrentDomain.BaseDirectory))
        {
        }

        internal MainForm(IDnsBackend backend, List<DnsProvider> providers)
        {
            this.backend = backend;
            this.providers = providers ?? ProviderCatalog.BuiltIn();
            InitializeComponent();
        }

        private AdapterInfo SelectedAdapter
        {
            get { return adapterComboBox.SelectedItem as AdapterInfo; }
        }

        private DnsProvider SelectedProvider
        {
            get { return providerComboBox.SelectedItem as DnsProvider; }
        }

        // ---- Start-up ----

        private void MainForm_Load(object sender, EventArgs e)
        {
            ApplyTheme();

            providerComboBox.Items.AddRange(providers.Cast<object>().ToArray());
            if (providerComboBox.Items.Count > 0) providerComboBox.SelectedIndex = 0;

            if (!backend.IsElevated)
            {
                applyButton.Image = ShieldImage();
                toolTip.SetToolTip(applyButton, "Windows will ask for administrator permission to change DNS settings (Enter)");
            }
            else
            {
                toolTip.SetToolTip(applyButton, "Change this adapter's DNS servers (Enter)");
            }

            LoadAdapters(null);
        }

        private void ApplyTheme()
        {
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            rootLayout.BackColor = Theme.Background;

            foreach (var label in new[] { subtitleLabel, currentCaptionLabel, currentDetailLabel, providerDetailLabel, ipv4ColumnLabel, ipv6ColumnLabel })
                label.ForeColor = Theme.MutedText;

            currentPanel.BackColor = Theme.Surface;

            Theme.StyleButton(applyButton, true);
            Theme.StyleButton(flushButton, false);
            Theme.StyleButton(refreshButton, false);
        }

        private Image ShieldImage()
        {
            float dpi;
            using (var graphics = CreateGraphics()) dpi = graphics.DpiX;
            var size = (int)Math.Round(16 * dpi / 96f);
            using (var icon = new Icon(SystemIcons.Shield, new Size(size, size)))
            {
                return icon.ToBitmap();
            }
        }

        // ---- Adapters ----

        private void LoadAdapters(string keepAdapterId)
        {
            loading = true;
            try
            {
                adapters = backend.GetAdapters();
                adapterComboBox.Items.Clear();
                adapterComboBox.Items.AddRange(adapters.Cast<object>().ToArray());

                var keep = adapters.FirstOrDefault(a => a.Id == keepAdapterId)
                    ?? adapters.FirstOrDefault(a => a.IsConnected)
                    ?? adapters.FirstOrDefault();
                if (keep != null) adapterComboBox.SelectedItem = keep;
            }
            finally
            {
                loading = false;
            }

            ShowAdapter(SelectedAdapter);
        }

        private void adapterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading) return;
            showingResult = false;
            ShowAdapter(SelectedAdapter);
        }

        private void ShowAdapter(AdapterInfo adapter)
        {
            loading = true;
            try
            {
                currentValueLabel.Text = Describe(adapter);
                currentDetailLabel.Text = Details(adapter);
                SelectChoiceFor(adapter);
            }
            finally
            {
                loading = false;
            }

            UpdateState();
        }

        private string Describe(AdapterInfo adapter)
        {
            if (adapter == null) return "No network adapters found";
            if (adapter.IPv4Automatic) return "Automatic (from your network)";
            var provider = providers.FirstOrDefault(p => p.Matches(adapter));
            return provider != null ? provider.Name : "Custom servers";
        }

        private static string Details(AdapterInfo adapter)
        {
            if (adapter == null) return "Connect a network adapter, then press Refresh.";

            var lines = new List<string>();
            if (adapter.IPv4Index != null) lines.Add("IPv4:  " + OperationResult.JoinServers(adapter.IPv4Servers));
            if (adapter.IPv6Index != null)
                lines.Add("IPv6:  " + (adapter.IPv6Servers.Count == 0 && adapter.IPv6Automatic ? "automatic" : OperationResult.JoinServers(adapter.IPv6Servers)));
            if (!adapter.IsConnected) lines.Add("This adapter isn't connected right now.");
            if (!string.IsNullOrEmpty(adapter.Description)) lines.Add(adapter.Description);
            return string.Join(Environment.NewLine, lines);
        }

        /// <summary>Pre-selects the choice that matches what the adapter uses now.</summary>
        private void SelectChoiceFor(AdapterInfo adapter)
        {
            ipv4PreferredTextBox.Text = ipv4AlternateTextBox.Text = ipv6PreferredTextBox.Text = ipv6AlternateTextBox.Text = string.Empty;

            if (adapter == null || adapter.IPv4Automatic)
            {
                automaticRadio.Checked = true;
                return;
            }

            var provider = providers.FirstOrDefault(p => p.Matches(adapter));
            if (provider != null)
            {
                providerComboBox.SelectedItem = provider;
                providerRadio.Checked = true;
                return;
            }

            ipv4PreferredTextBox.Text = adapter.IPv4Servers.ElementAtOrDefault(0) ?? string.Empty;
            ipv4AlternateTextBox.Text = adapter.IPv4Servers.ElementAtOrDefault(1) ?? string.Empty;
            if (!adapter.IPv6Automatic)
            {
                ipv6PreferredTextBox.Text = adapter.IPv6Servers.ElementAtOrDefault(0) ?? string.Empty;
                ipv6AlternateTextBox.Text = adapter.IPv6Servers.ElementAtOrDefault(1) ?? string.Empty;
            }

            customRadio.Checked = true;
        }

        // ---- Choosing ----

        private void choice_CheckedChanged(object sender, EventArgs e)
        {
            var radio = sender as RadioButton;
            if (radio != null && !radio.Checked) return;

            if (!loading)
            {
                showingResult = false;
                if (radio == customRadio && ipv4PreferredTextBox.Text.Length == 0) ipv4PreferredTextBox.Focus();
            }

            UpdateState();
        }

        private void providerComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var provider = SelectedProvider;
            providerDetailLabel.Text = provider == null
                ? string.Empty
                : (string.IsNullOrEmpty(provider.Description) ? string.Empty : provider.Description + Environment.NewLine)
                    + string.Join(", ", provider.IPv4.Concat(provider.IPv6));

            if (loading) return;
            showingResult = false;
            if (!providerRadio.Checked) providerRadio.Checked = true;
            UpdateState();
        }

        private void customTextBox_TextChanged(object sender, EventArgs e)
        {
            if (loading) return;
            showingResult = false;
            if (!customRadio.Checked) customRadio.Checked = true;
            UpdateState();
        }

        /// <summary>Turns the current choice into a change, or explains what's missing.</summary>
        private DnsChange BuildChange(AdapterInfo adapter, out string problem)
        {
            problem = null;
            if (adapter == null) return null;

            var change = new DnsChange
            {
                AdapterId = adapter.Id,
                AdapterName = adapter.Name,
                IPv4Index = adapter.IPv4Index,
                IPv6Index = adapter.IPv6Index,
            };

            if (automaticRadio.Checked)
            {
                change.Automatic = true;
                return change;
            }

            if (providerRadio.Checked)
            {
                var provider = SelectedProvider;
                if (provider == null)
                {
                    problem = "Choose a DNS service from the list.";
                    return null;
                }

                change.IPv4.AddRange(provider.IPv4);
                if (adapter.IPv6Index != null) change.IPv6.AddRange(provider.IPv6);
                return change;
            }

            if (!ReadPair(ipv4PreferredTextBox, ipv4AlternateTextBox, true, change.IPv4, out problem)) return null;
            if (change.IPv4.Count == 0)
            {
                problem = "Type at least the preferred IPv4 server, for example 1.1.1.1.";
                return null;
            }

            if (!ReadPair(ipv6PreferredTextBox, ipv6AlternateTextBox, false, change.IPv6, out problem)) return null;
            if (adapter.IPv6Index == null) change.IPv6.Clear();
            return change;
        }

        private static bool ReadPair(TextBox preferred, TextBox alternate, bool ipv4, List<string> into, out string problem)
        {
            problem = null;
            var first = preferred.Text.Trim();
            var second = alternate.Text.Trim();
            var family = ipv4 ? "IPv4" : "IPv6";

            if (first.Length == 0 && second.Length > 0)
            {
                problem = "Fill in the preferred " + family + " server before the alternate one.";
                return false;
            }

            foreach (var text in new[] { first, second })
            {
                if (text.Length == 0) continue;
                string value;
                var ok = ipv4 ? DnsAddress.TryParseIPv4(text, out value, out problem) : DnsAddress.TryParseIPv6(text, out value, out problem);
                if (!ok) return false;
                if (into.Contains(value))
                {
                    problem = "The preferred and alternate " + family + " servers are the same.";
                    return false;
                }

                into.Add(value);
            }

            return true;
        }

        private void UpdateState()
        {
            var adapter = SelectedAdapter;
            var hasAdapter = adapter != null;

            adapterComboBox.Enabled = !busy && adapters.Count > 0;
            refreshButton.Enabled = !busy;
            automaticRadio.Enabled = providerRadio.Enabled = customRadio.Enabled = !busy && hasAdapter;
            providerComboBox.Enabled = !busy && hasAdapter && providerRadio.Checked;
            foreach (var box in new[] { ipv4PreferredTextBox, ipv4AlternateTextBox, ipv6PreferredTextBox, ipv6AlternateTextBox })
                box.Enabled = !busy && hasAdapter && customRadio.Checked;
            ipv6PreferredTextBox.Enabled = ipv6AlternateTextBox.Enabled = ipv6PreferredTextBox.Enabled && adapter != null && adapter.IPv6Index != null;
            flushButton.Enabled = !busy;

            string problem;
            var change = BuildChange(adapter, out problem);
            var alreadyApplied = change != null && change.IsAlreadyApplied(adapter);

            // Only nag about typing once the person has started typing.
            var typedSomething = new[] { ipv4PreferredTextBox, ipv4AlternateTextBox, ipv6PreferredTextBox, ipv6AlternateTextBox }.Any(b => b.Text.Trim().Length > 0);
            validationLabel.ForeColor = typedSomething ? Theme.Error : Theme.MutedText;
            validationLabel.Text = customRadio.Checked && problem != null ? problem : string.Empty;

            applyButton.Enabled = !busy && change != null && !alreadyApplied;

            if (!busy && !showingResult)
            {
                if (hasAdapter && alreadyApplied) SetStatus(adapter.Name + " already uses these servers.", Theme.MutedText);
                else SetStatus(string.Empty, Theme.MutedText);
            }
        }

        private void SetStatus(string text, Color color)
        {
            statusLabel.ForeColor = color;
            statusLabel.Text = text;
        }

        // ---- Actions ----

        private async void applyButton_Click(object sender, EventArgs e)
        {
            var adapter = SelectedAdapter;
            string problem;
            var change = BuildChange(adapter, out problem);
            if (busy || change == null) return;

            var target = providerRadio.Checked && SelectedProvider != null ? SelectedProvider.Name
                : change.Automatic ? "automatic DNS" : OperationResult.JoinServers(change.IPv4);

            busy = true;
            showingResult = true;
            SetStatus(backend.IsElevated ? "Applying..." : "Applying... approve the Windows prompt to continue.", Theme.MutedText);
            UpdateState();
            Cursor = Cursors.WaitCursor;

            OperationResult result;
            AdapterInfo after = null;
            try
            {
                result = await backend.ApplyAsync(change);
                if (result.Success) after = await WaitForAdapterAsync(change);
            }
            catch (Exception ex)
            {
                result = OperationResult.Fail("Something went wrong: " + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
                busy = false;
            }

            LoadAdapters(change.AdapterId);
            showingResult = true;

            if (result.Cancelled) SetStatus(result.Message, Theme.MutedText);
            else if (!result.Success) SetStatus(result.Message, Theme.Error);
            else if (after != null && change.IsAlreadyApplied(after)) SetStatus("Done. " + change.AdapterName + " now uses " + target + ".", Theme.Success);
            else SetStatus("Windows accepted the change, but " + change.AdapterName + " still reports its old servers. Press Refresh in a few seconds to check again.", Theme.Warning);

            UpdateState();
        }

        /// <summary>Windows can take a moment to report new servers, so check a few times.</summary>
        private async Task<AdapterInfo> WaitForAdapterAsync(DnsChange change)
        {
            AdapterInfo latest = null;
            for (int attempt = 0; attempt < 8; attempt++)
            {
                var list = await Task.Run(() => backend.GetAdapters());
                latest = list.FirstOrDefault(a => a.Id == change.AdapterId);
                if (latest != null && change.IsAlreadyApplied(latest)) return latest;
                await Task.Delay(400);
            }

            return latest;
        }

        private async void flushButton_Click(object sender, EventArgs e)
        {
            if (busy) return;

            busy = true;
            showingResult = true;
            SetStatus("Clearing the DNS cache...", Theme.MutedText);
            UpdateState();

            OperationResult result;
            try
            {
                result = await backend.FlushCacheAsync();
            }
            catch (Exception ex)
            {
                result = OperationResult.Fail("Something went wrong: " + ex.Message);
            }
            finally
            {
                busy = false;
            }

            if (result.Cancelled) SetStatus(result.Message, Theme.MutedText);
            else if (result.Success) SetStatus("DNS cache cleared. Websites will be looked up fresh.", Theme.Success);
            else SetStatus(result.Message, Theme.Error);
            UpdateState();
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            if (busy) return;
            showingResult = false;
            var adapter = SelectedAdapter;
            LoadAdapters(adapter == null ? null : adapter.Id);
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                refreshButton_Click(sender, e);
                e.Handled = true;
            }
        }

        private void currentPanel_Paint(object sender, PaintEventArgs e)
        {
            var bounds = currentPanel.ClientRectangle;
            bounds.Width -= 1;
            bounds.Height -= 1;
            using (var pen = new Pen(Theme.Border))
            {
                e.Graphics.DrawRectangle(pen, bounds);
            }
        }
    }
}
