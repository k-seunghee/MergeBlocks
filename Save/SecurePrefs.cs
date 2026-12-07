using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class SecurePrefs
{
    private static byte[] _encryptionKey = null; 
    private static byte[] _hmacKey = null;     

    private static void EnsureKeys()
    {
        if (_encryptionKey != null && _hmacKey != null) return;

        string devSeed = Application.identifier + SystemInfo.deviceUniqueIdentifier;
        using (var sha = SHA256.Create())
        {
            var seed = sha.ComputeHash(Encoding.UTF8.GetBytes(devSeed));
            _encryptionKey = seed; 
            var concat = new byte[seed.Length + 4];
            Array.Copy(seed, concat, seed.Length);
            var tail = Encoding.UTF8.GetBytes("HMAC");
            Array.Copy(tail, 0, concat, seed.Length, tail.Length);
            _hmacKey = SHA256.Create().ComputeHash(concat);
        }
    }

    private static string EncryptToBase64(string plain)
    {
        EnsureKeys();
        using (Aes aes = Aes.Create())
        {
            aes.Key = _encryptionKey;
            aes.GenerateIV();
            using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
            using (var ms = new System.IO.MemoryStream())
            {
                ms.Write(aes.IV, 0, aes.IV.Length);
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                using (var sw = new System.IO.StreamWriter(cs, Encoding.UTF8))
                {
                    sw.Write(plain);
                }
                return Convert.ToBase64String(ms.ToArray());
            }
        }
    }

    private static string DecryptFromBase64(string base64)
    {
        EnsureKeys();
        var all = Convert.FromBase64String(base64);
        using (Aes aes = Aes.Create())
        {
            aes.Key = _encryptionKey;
            var ivLen = aes.BlockSize / 8;
            var iv = new byte[ivLen];
            Array.Copy(all, 0, iv, 0, ivLen);
            aes.IV = iv;
            using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
            using (var ms = new System.IO.MemoryStream(all, ivLen, all.Length - ivLen))
            using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
            using (var sr = new System.IO.StreamReader(cs, Encoding.UTF8))
            {
                return sr.ReadToEnd();
            }
        }
    }

    private static string ComputeHMAC(string message)
    {
        EnsureKeys();
        using (var hmac = new HMACSHA256(_hmacKey))
        {
            var data = Encoding.UTF8.GetBytes(message);
            var mac = hmac.ComputeHash(data);
            return Convert.ToBase64String(mac);
        }
    }

    private static bool VerifyHMAC(string message, string base64Hmac)
    {
        EnsureKeys();
        var expected = ComputeHMAC(message);
        return SlowEquals(Convert.FromBase64String(expected), Convert.FromBase64String(base64Hmac));
    }

    private static bool SlowEquals(byte[] a, byte[] b)
    {
        int diff = a.Length ^ b.Length;
        for (int i = 0; i < Math.Min(a.Length, b.Length); i++)
            diff |= a[i] ^ b[i];
        return diff == 0;
    }

    public static void SetString(string key, string value)
    {
        var cipher = EncryptToBase64(value);
        var hmac = ComputeHMAC(cipher);
        var payload = cipher + ":" + hmac;
        PlayerPrefs.SetString(key, payload);
        PlayerPrefs.Save();
    }

    public static string GetString(string key, string fallback = null)
    {
        if (!PlayerPrefs.HasKey(key)) return fallback;
        var payload = PlayerPrefs.GetString(key);
        var parts = payload.Split(':');
        if (parts.Length != 2) return fallback;
        var cipher = parts[0];
        var hmac = parts[1];
        try
        {
            if (!VerifyHMAC(cipher, hmac))
            {
                Debug.LogWarning($"SecurePrefs: HMAC 불일치(key={key}) — 데이터가 변조되었을 수 있습니다.");
                return fallback;
            }
            return DecryptFromBase64(cipher);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"SecurePrefs: 복호화 실패(key={key}) : {ex.Message}");
            return fallback;
        }
    }

    public static void SetInt(string key, int value)
    {
        SetString(key, value.ToString());
    }

    public static int GetInt(string key, int fallback = 0)
    {
        var s = GetString(key, null);
        if (s == null) return fallback;
        if (int.TryParse(s, out var v)) return v;
        return fallback;
    }

    public static bool HasKey(string key)
    {
        return PlayerPrefs.HasKey(key);
    }

    public static void DeleteKey(string key)
    {
        PlayerPrefs.DeleteKey(key);
        PlayerPrefs.Save();
    }
}
