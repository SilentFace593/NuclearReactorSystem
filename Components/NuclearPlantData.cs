// Components/NuclearPlantData.cs
using Colossal.Serialization.Entities;
using Unity.Entities;

namespace NuclearReactorSystem
{
    public struct NuclearPlantData : IComponentData, ISerializable
    {
        public int baseCapacity; // capacité vanilla nominale (100% efficacité, 2 réacteurs)

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(baseCapacity);
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out baseCapacity);
        }
    }
}