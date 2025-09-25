using System;

namespace HaiitoCorp.LittleTypeReference
{
    [Serializable]
    public class TypeReference
    {
        public Type UnderlyingType { get; private set; }
    }
}
