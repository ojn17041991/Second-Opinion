namespace Infrastructure.Abstractions;

public interface IAiResponseParser<in T>
{
    string Parse(T? response);
}
