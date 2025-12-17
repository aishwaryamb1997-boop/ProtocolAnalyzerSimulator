using System.Collections.Generic;

namespace ProtocolAnalyzer.Core.Models
{
    public class CaptureBuffer<T>
    {
        public int PreTriggerSize { get; }
        public int PostTriggerSize { get; }

        public List<T> PreTriggerPackets { get; } = new List<T>();
        public List<T> PostTriggerPackets { get; } = new List<T>();

        public bool Triggered { get; private set; }

        public CaptureBuffer(int preTrigger, int postTrigger)
        {
            PreTriggerSize = preTrigger;
            PostTriggerSize = postTrigger;
        }

        public void AddPacket(T packet)
        {
            if (!Triggered)
            {
                PreTriggerPackets.Add(packet);

                if (PreTriggerPackets.Count > PreTriggerSize)
                    PreTriggerPackets.RemoveAt(0);
            }
            else
            {
                PostTriggerPackets.Add(packet);
            }
        }

        public void MarkTriggered()
        {
            Triggered = true;
        }

        public bool CaptureComplete =>
            Triggered && PostTriggerPackets.Count >= PostTriggerSize;
    }
}
