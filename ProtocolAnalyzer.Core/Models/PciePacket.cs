using ProtocolAnalyzer.Core.Enums;

namespace ProtocolAnalyzer.Core.Models
{
    public class PciePacket
    {
        public PacketCategory PacketCategory { get; set; }
        public int SequenceNumber { get; set; }
        public bool IsTriggerPacket { get; set; }

    }
}
