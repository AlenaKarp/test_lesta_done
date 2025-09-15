using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Storage
{
    static class Serializer
    {
        public static string ToString(object obj)
        {
            return ObjectToString(obj);
        }

        public static T FromString<T>(string str)
        {
            return (T)StringToObject(str);
        }

        static string ObjectToString(object obj)
        {
            byte[] arr = ObjectToByteArray(obj);
            return Convert.ToBase64String(arr);
        }

        static object StringToObject(string str)
        {
            byte[] arr = Convert.FromBase64String(str);
            return ByteArrayToObject(arr);
        }

        static byte[] ObjectToByteArray(object obj)
        {
            var bf = new BinaryFormatter();
            using var ms = new MemoryStream();
            bf.Serialize(ms, obj);
            return ms.ToArray();
        }

        static object ByteArrayToObject(byte[] arrBytes)
        {
            using var memStream = new MemoryStream();
            var binForm = new BinaryFormatter();
            memStream.Write(arrBytes, offset: 0, arrBytes.Length);
            memStream.Seek(offset: 0, SeekOrigin.Begin);
            return binForm.Deserialize(memStream);
        }
    }
}
