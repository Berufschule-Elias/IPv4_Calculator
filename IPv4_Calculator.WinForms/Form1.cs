using IPv4_Calculator.Library;
using Microsoft.VisualBasic.Devices;

namespace IPv4_Calculator.WinFormsUI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void AnalyseNetworkButton_Click(object sender, EventArgs e)
        {
            string? input = AnalyzeNetwork_IPv4AddressTextBox.Text + " " + AnalyzeNetwork_SNMTextBox.Text;

            (IPv4Network? network, string? errorMessage) = IPv4NetworkParser.Parse(input);
            if (network is null)
            {
                MessageBox.Show(
                    errorMessage,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }
            DisplayNetworkIntoListBox(AnalyzeNetwork_NetworkDetailsListBox, network);
        }

        private void DisplayNetworkIntoListBox(ListBox listBox, IPv4Network network)
        {
            listBox.Items.Clear();
            listBox.Items.Add($"Eingegebene IP-Adresse: {network.Address}");
            listBox.Items.Add($"Präfix: /{network.PrefixLength}");
            listBox.Items.Add($"Subnetzmaske: {network.SubnetMask}");
            listBox.Items.Add($"Netzwerkadresse: {network.NetworkAddress}");
            listBox.Items.Add($"Broadcast-Adresse: {network.BroadcastAddress}");
            listBox.Items.Add($"Erste nutzbare Hostadresse: {network.FirstHostAddress}");
            listBox.Items.Add($"Letzte nutzbare Hostadresse: {network.LastHostAddress}");
            listBox.Items.Add($"Anzahl nutzbarer Hosts: {network.UsableHostCount}");
        }

        private void CreateSubnetsCount_CreateSubnetsButton_Click(object sender, EventArgs e)
        {
            string? input = CreateSubnetsCount_IPv4AddressTextBox.Text + " " + CreateSubnetsCount_SNMTextBox.Text;

            (IPv4Network? network, string? errorMessage) = IPv4NetworkParser.Parse(input);
            if (network is null)
            {
                MessageBox.Show(
                    errorMessage,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            try
            {
                var subnets = SubnetGenerator.GenerateBySubnetCount(network, (int)CreateSubnetsCount_Count.Value);
                MessageBox.Show(
                    $"{(int)CreateSubnetsCount_Count.Value} gewünschte Subnetze werden auf {subnets.Count} /{subnets[0].PrefixLength}-Subnetze aufgerundet.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                CreateSubnetsCount_SubnetsTreeView.Nodes.Clear();
                TreeNode root = new(network.NetworkAddress.ToString() + $"/{network.PrefixLength}");

                foreach (IPv4Network subnet in subnets)
                {
                    TreeNode nodeSubnet = new(subnet.Address.ToString());
                    nodeSubnet.Nodes.Add($"Präfix: /{subnet.PrefixLength}");
                    nodeSubnet.Nodes.Add($"Subnetzmaske: {subnet.SubnetMask}");
                    nodeSubnet.Nodes.Add($"Netzwerkadresse: {subnet.NetworkAddress}");
                    nodeSubnet.Nodes.Add($"Broadcast-Adresse: {subnet.BroadcastAddress}");
                    nodeSubnet.Nodes.Add($"Erste nutzbare Hostadresse: {subnet.FirstHostAddress}");
                    nodeSubnet.Nodes.Add($"Letzte nutzbare Hostadresse: {subnet.LastHostAddress}");
                    nodeSubnet.Nodes.Add($"Anzahl nutzbarer Hosts: {subnet.UsableHostCount}");

                    root.Nodes.Add(nodeSubnet);
                }

                CreateSubnetsCount_SubnetsTreeView.Nodes.Add(root);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }
        }
        
        private void CreateSubnetsHost_CreateSubnetsButton_Click(object sender, EventArgs e)
        {
            string input = CreateSubnetsHost_IPv4AddressTextBox.Text
                           + " "
                           + CreateSubnetsHost_SNMTextBox.Text;

            (IPv4Network? network, string? errorMessage) =
                IPv4NetworkParser.Parse(input);

            if (network is null)
            {
                MessageBox.Show(
                    errorMessage,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            try
            {
                int requiredHosts = (int)CreateSubnetsHost_HostCount.Value;

                var subnets = SubnetGenerator.GenerateByHostCount(
                    network,
                    requiredHosts
                );

                MessageBox.Show(
                    $"{requiredHosts} gewünschte Hosts je Subnetz: " +
                    $"{subnets.Count} Subnetz(e) mit Präfix /{subnets[0].PrefixLength}.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                CreateSubnetsHost_SubnetsTreeView.Nodes.Clear();

                TreeNode root = new(
                    $"{network.NetworkAddress}/{network.PrefixLength}"
                );

                foreach (IPv4Network subnet in subnets)
                {
                    TreeNode nodeSubnet = new(
                        $"{subnet.NetworkAddress}/{subnet.PrefixLength}"
                    );

                    nodeSubnet.Nodes.Add($"Subnetzmaske: {subnet.SubnetMask}");
                    nodeSubnet.Nodes.Add($"Broadcast-Adresse: {subnet.BroadcastAddress}");
                    nodeSubnet.Nodes.Add($"Erste nutzbare Hostadresse: {subnet.FirstHostAddress}");
                    nodeSubnet.Nodes.Add($"Letzte nutzbare Hostadresse: {subnet.LastHostAddress}");
                    nodeSubnet.Nodes.Add($"Anzahl nutzbarer Hosts: {subnet.UsableHostCount}");

                    root.Nodes.Add(nodeSubnet);
                }

                CreateSubnetsHost_SubnetsTreeView.Nodes.Add(root);
                CreateSubnetsHost_SubnetsTreeView.ExpandAll();
            }
            catch (InvalidOperationException exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
