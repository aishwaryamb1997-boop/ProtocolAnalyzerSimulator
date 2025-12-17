using System.Collections.Generic;
using ProtocolAnalyzer.Core.Enums;
using ProtocolAnalyzer.Core.Models;

namespace ProtocolAnalyzer.Core.Services
{
    public class TriggerController
    {
        // =========================
        // Public State
        // =========================
        public TriggerState State { get; private set; } = TriggerState.Idle;

        // =========================
        // Internal Engine
        // =========================
        private readonly TriggerEvaluator _evaluator;
        private readonly CaptureBuffer<PciePacket> _buffer;

        // =========================
        // Constructor
        // =========================
        public TriggerController(int preTrigger, int postTrigger)
        {
            _evaluator = new TriggerEvaluator();
            _buffer = new CaptureBuffer<PciePacket>(preTrigger, postTrigger);
        }

        // =========================
        // Control
        // =========================
        public void Arm()
        {
            State = TriggerState.Armed;
        }

        // =========================
        // Packet Processing
        // =========================
        public void ProcessPacket(TriggerRule rule, PciePacket packet)
        {
            if (State == TriggerState.Idle || State == TriggerState.Complete)
                return;

            _buffer.AddPacket(packet);

            if (State == TriggerState.Armed)
            {
                bool hit = _evaluator.Evaluate(rule, packet);
                if (hit)
                {
                    packet.IsTriggerPacket = true;   // 🔴 MARK THE TRIGGER PACKET
                    State = TriggerState.Triggered;
                    _buffer.MarkTriggered();
                    return;
                }

            }

            if (State == TriggerState.Triggered)
            {
                if (_buffer.CaptureComplete)
                {
                    State = TriggerState.Complete;
                }
            }
        }

        // =========================
        // Capture Exposure (READ-ONLY)
        // =========================
        public IReadOnlyList<PciePacket> PreTriggerPackets =>
            _buffer.PreTriggerPackets;

        public IReadOnlyList<PciePacket> PostTriggerPackets =>
            _buffer.PostTriggerPackets;
    }
}
