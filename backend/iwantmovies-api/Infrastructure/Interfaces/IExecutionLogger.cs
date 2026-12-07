namespace IWantMovies.Api.Infrastructure;

public interface IExecutionLogger
{
    void Log(string operation, TimeSpan elapsed);
}