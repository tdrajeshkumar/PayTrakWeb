using PayTrakWeb.Business.Imports.Enums;

using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportWorkflowGuard
{
    void EnsureCanTransition(ImportWorkflowState currentState, ImportWorkflowState nextState);

    void EnsureOperationAllowed(ImportSession session, string operationName);
}
