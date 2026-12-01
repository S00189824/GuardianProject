using Guardian.Common.Models;

namespace Guardian.Common.Interfaces;

public interface IProcessRunner
{
    Task<ProcessResult> ExecuteAsync(
        string fileName,
        string arguments = "");
}