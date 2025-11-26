namespace APIArt.core.Contracts;

public interface ICacheService
{
    void Set<T>(string key, T value, int? expSeconds = null);

    T Get<T>(string key);
}
