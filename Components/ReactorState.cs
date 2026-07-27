using Colossal.Serialization.Entities;
using Unity.Entities;

namespace NuclearReactorSystem
{
    public enum ReactorStatus : byte { Running = 0, Renovating = 1, Destroyed = 2 }

    public struct ReactorState : IBufferElementData, ISerializable
    {
        public byte reactorIndex;
        public float efficiency;
        public ReactorStatus status;
        public float renovationTimer;
        public bool alertAcknowledged; // <-- nouveau

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(reactorIndex);
            writer.Write(efficiency);
            writer.Write((byte)status);
            writer.Write(renovationTimer);
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out reactorIndex);
            reader.Read(out efficiency);
            reader.Read(out byte s);
            status = (ReactorStatus)s;
            reader.Read(out renovationTimer);
        }
    }
}