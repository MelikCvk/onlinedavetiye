using System.Collections.Concurrent;

namespace DavetiyeWeb.Services;

/// <summary>Aynı IP'den bir saatte gönderilebilecek LCV yanıtı sınırı (kötüye kullanıma karşı).</summary>
public sealed class LcvSiniri() : IpSiniri(15);

/// <summary>Aynı IP'den bir saatte anı albümüne yüklenebilecek fotoğraf sınırı.</summary>
public sealed class AlbumSiniri() : IpSiniri(60);

public abstract class IpSiniri(int azami)
{
    private readonly int Azami = azami;
    private static readonly TimeSpan Pencere = TimeSpan.FromHours(1);
    private readonly ConcurrentDictionary<string, Queue<DateTime>> _kayitlar = new();

    public bool IzinVar(string ip, int adet = 1)
    {
        var simdi = DateTime.UtcNow;
        var q = _kayitlar.GetOrAdd(ip, _ => new Queue<DateTime>());
        lock (q)
        {
            while (q.Count > 0 && simdi - q.Peek() > Pencere) q.Dequeue();
            if (q.Count + adet > Azami) return false;
            for (var i = 0; i < adet; i++) q.Enqueue(simdi);
        }
        if (_kayitlar.Count > 10_000) Temizle(simdi);
        return true;
    }

    private void Temizle(DateTime simdi)
    {
        foreach (var (ip, q) in _kayitlar)
        {
            lock (q)
            {
                if (q.Count == 0 || simdi - q.Last() > Pencere) _kayitlar.TryRemove(ip, out _);
            }
        }
    }
}
