using System;
using UnityEngine;

namespace Storage
{
    static class Driver
    {
        public static void Write(string key, object value)
        {
            Type t = value.GetType();

            if (t == typeof(int)
             || t == typeof(short)
             || t == typeof(ushort)
             || t == typeof(byte))
            {
                PlayerPrefs.SetInt(key, (int)value);
            }
            else if (t == typeof(float))
            {
                PlayerPrefs.SetFloat(key, (float)value);
            }
            else if (t == typeof(string))
            {
                PlayerPrefs.SetString(key, (string)value);
            }
            else
            {
                PlayerPrefs.SetString(key, Serializer.ToString(value));
            }

            PlayerPrefs.Save();
        }

        public static T Read<T>(string key)
        {
            T value = default;

            if (PlayerPrefs.HasKey(key))
            {
                try
                {
                    Type t = typeof(T);

                    if (t == typeof(int)
                     || t == typeof(short)
                     || t == typeof(ushort)
                     || t == typeof(byte))
                    {
                        value = (T)(object)PlayerPrefs.GetInt(key);
                    }
                    else if (t == typeof(float))
                    {
                        value = (T)(object)PlayerPrefs.GetFloat(key);
                    }
                    else if (t == typeof(string))
                    {
                        value = (T)(object)PlayerPrefs.GetString(key);
                    }
                    else
                    {
                        string playerPrefsValue = PlayerPrefs.GetString(key);
                        value = Serializer.FromString<T>(playerPrefsValue);
                    }
                }
                catch (Exception ex)
                {
                    PlayerPrefs.DeleteKey(key);
                    PlayerPrefs.Save();
                    Debug.Log($"Storage '{key}' load error: {ex.Message}");
                }
            }

            return value;
        }

        public static void Remove(string key)
        {
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
    }
}
