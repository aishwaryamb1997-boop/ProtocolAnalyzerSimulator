using ProtocolAnalyzer.Core.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ProtocolAnalyzer.Wpf.ViewModels
{
    public class PacketTraceViewModel : BaseViewModel
    {
        public ObservableCollection<PciePacket> Packets { get; }
            = new ObservableCollection<PciePacket>();

        public void LoadPackets(
            IEnumerable<PciePacket> pre,
            IEnumerable<PciePacket> post)
        {
            Packets.Clear();

            foreach (var p in pre)
                Packets.Add(p);

            foreach (var p in post)
                Packets.Add(p);
        }
    }
}
